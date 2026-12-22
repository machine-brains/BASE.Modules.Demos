using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;
using App.Modules.Sys.Application.Base;
using App.Modules.Sys.Application.Domains.Trees.Models;
using App.Modules.Sys.Application.Domains.Trees.Services;
using App.Modules.Sys.Application.Domains.Trees.Structures.InTransit.Dtos;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Sys.Substrate.Domains.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <summary>Reads and writes the Reputation Tag tree, and answers the tree questions.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a tag tree that people can grow (anyone who may edit a profile may add a sub-tag) while the words other
    /// people's profiles already use stay stable (only an administrator renames, moves or removes one), and the six top tags
    /// stay as seeded. Constellation: <c>ReputationTagsController -&gt; this service -&gt; IReputationTagRepository +
    /// IReputationAccessPolicy + TreeReader</c>; the Sys catalogue category is the tree this follows.
    /// </para>
    /// <para>
    /// Ownership: this service owns the tree's derived columns. It builds <c>Key</c>, <c>Path</c>, <c>DisplayPath</c> and
    /// <c>IsPrivateByDefault</c> from the parent (<see cref="ReputationTagPaths"/>) and never takes them from a caller, so
    /// they cannot disagree with <c>ParentFK</c>.
    /// </para>
    /// <para>
    /// Invariants: a tag is never its own ancestor (a move beneath the tag or one of its descendants is refused); a branch
    /// is rewritten as a whole in one all-or-nothing write; a sub-tag under a private-by-default tag is private by default
    /// too; a top tag is locked (never renamed, moved or removed here); a tag with children or with profiles using it is not
    /// removed. The key never changes after create, so a rename rewrites display paths only and stored paths stay stable.
    /// </para>
    /// </remarks>
    public sealed class ReputationTagApplicationService
        : CrustStateAppServiceBase<ReputationTag, ReputationTagReadDto, ReputationTagWriteDto, ReputationTagWriteDto>,
          IReputationTagApplicationService
    {
        private const string ParentFieldPath = "parentId";
        private const string TitleFieldPath = "title";
        private const string KeyFieldPath = "key";

        private readonly IReputationTagRepository _tags;
        private readonly IReputationProfileTagRepository _assignments;
        private readonly IReputationAccessPolicy _policy;
        private readonly IAtomicWriteService _atomicWrites;

        /// <summary>Initialises a new instance of the <see cref="ReputationTagApplicationService"/> class.</summary>
        /// <param name="tags">The tag repository, which also finds a key including archived rows and reads a branch.</param>
        /// <param name="assignments">The join repository, used to refuse removing a tag that profiles use.</param>
        /// <param name="policy">Decides what the caller may see and write.</param>
        /// <param name="atomicWrites">Makes a branch rewrite one write.</param>
        /// <param name="mapper">The object mapping service for ProjectTo and Map.</param>
        /// <param name="logger">Logger instance for diagnostics.</param>
        public ReputationTagApplicationService(
            IReputationTagRepository tags,
            IReputationProfileTagRepository assignments,
            IReputationAccessPolicy policy,
            IAtomicWriteService atomicWrites,
            IObjectMappingService mapper,
            IAppLogger logger)
            : base(tags, mapper, logger)
        {
            this._tags = tags ?? throw new ArgumentNullException(nameof(tags));
            this._assignments = assignments ?? throw new ArgumentNullException(nameof(assignments));
            this._policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this._atomicWrites = atomicWrites ?? throw new ArgumentNullException(nameof(atomicWrites));
        }

        /// <inheritdoc/>
        public override IQueryable<ReputationTagReadDto> Query() => this.Project(this._policy.QueryVisibleTags());

        /// <inheritdoc/>
        public override IQueryable<ReputationTagReadDto> QueryById(Guid id) =>
            this.Project(this._policy.QueryVisibleTags().Where(tag => tag.Id == id));

        /// <inheritdoc/>
        public override IQueryable<ReputationTagReadDto> QueryByIds(IEnumerable<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);
            Guid[] wanted = ids.ToArray();
            return this.Project(this._policy.QueryVisibleTags().Where(tag => wanted.Contains(tag.Id)));
        }

        /// <inheritdoc/>
        public override IQueryable<ReputationTagReadDto> QueryByKey(string key) =>
            this.Project(this._policy.QueryVisibleTags().Where(tag => tag.Key == key));

        /// <inheritdoc/>
        public Task<TreePageDto> ReadTreeAsync(TreeReadRequestDto request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            return this.ReadVisibleTreeAsync(request, cancellationToken);
        }

        /// <inheritdoc/>
        public override async Task<ReputationTagReadDto> CreateAsync(ReputationTagWriteDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await this._policy.DemandAddTagAsync(cancellationToken).ConfigureAwait(false);
            string title = RequireTitle(dto.Title);
            ReputationTag parent = this.RequireParent(dto.ParentId);

            Guid id = await this._atomicWrites.ExecuteAsync(
                typeof(ReputationTag),
                async token =>
                {
                    string key = await this.ResolveKeyAsync(dto.Key, title, token).ConfigureAwait(false);
                    ReputationTag tag = this.ObjectMappingService.Map<ReputationTagWriteDto, ReputationTag>(dto);
                    tag.Id = dto.Id == Guid.Empty ? UUIDFactory.NewGuid() : dto.Id;
                    tag.Key = key;
                    tag.Title = title;
                    tag.ParentFK = parent.Id;
                    tag.Path = RequirePathFits(ReputationTagPaths.BuildPath(parent.Path, key));
                    tag.DisplayPath = RequireDisplayPathFits(ReputationTagPaths.BuildDisplayPath(parent.DisplayPath, title));
                    tag.IsPrivateByDefault = parent.IsPrivateByDefault;
                    tag.Enabled = true;
                    tag.RecordState = RecordPersistenceState.Active;
                    await this._tags.CreateAsync(tag, token).ConfigureAwait(false);
                    return tag.Id;
                },
                cancellationToken).ConfigureAwait(false);

            return this.QueryById(id).FirstOrDefault() ?? new ReputationTagReadDto { Id = id };
        }

        /// <inheritdoc/>
        public override async Task<ReputationTagReadDto> UpdateAsync(Guid id, ReputationTagWriteDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await this._policy.DemandAdministerTagsAsync(cancellationToken).ConfigureAwait(false);
            string title = RequireTitle(dto.Title);

            await this._atomicWrites.ExecuteAsync(
                typeof(ReputationTag),
                async token =>
                {
                    IReadOnlyList<ReputationTag> branch = await this._tags.GetBranchForUpdateAsync(id, token).ConfigureAwait(false);
                    ReputationTag tag = branch.FirstOrDefault(candidate => candidate.Id == id)
                        ?? throw new ResourceNotFoundException("Reputation Tag", id);
                    RequireNotTop(tag);

                    string oldPath = tag.Path;
                    string oldDisplayPath = tag.DisplayPath;
                    ReputationTag parent = dto.ParentId is Guid requested && requested != tag.ParentFK
                        ? this.RequireParent(requested)
                        : this.RequireParent(tag.ParentFK);
                    if (ReputationTagPaths.WouldCreateCycle(oldPath, parent.Path))
                    {
                        throw ApplicationValidationException.For(ParentFieldPath, "A tag cannot be moved beneath itself or one of its own sub-tags.");
                    }

                    string newPath = RequirePathFits(ReputationTagPaths.BuildPath(parent.Path, tag.Key));
                    string newDisplayPath = RequireDisplayPathFits(ReputationTagPaths.BuildDisplayPath(parent.DisplayPath, title));

                    this.ObjectMappingService.Map<ReputationTagWriteDto, ReputationTag>(dto, tag);
                    tag.Id = id;
                    tag.Title = title;
                    tag.ParentFK = parent.Id;

                    // The whole branch follows: every descendant's stored path and display path change by the same prefix, and
                    // a branch moved under a private-by-default tag becomes private by default with it.
                    foreach (ReputationTag member in branch)
                    {
                        member.Path = RequirePathFits(ReputationTagPaths.Rebase(member.Path, oldPath, newPath));
                        member.DisplayPath = RequireDisplayPathFits(ReputationTagPaths.Rebase(member.DisplayPath, oldDisplayPath, newDisplayPath));
                        member.IsPrivateByDefault = parent.IsPrivateByDefault;
                        await this._tags.UpdateAsync(member, token).ConfigureAwait(false);
                    }

                    return id;
                },
                cancellationToken).ConfigureAwait(false);

            return this.QueryById(id).FirstOrDefault() ?? new ReputationTagReadDto { Id = id };
        }

        /// <inheritdoc/>
        public override async Task TransitionRecordStateAsync(Guid id, string recordState, CancellationToken cancellationToken = default)
        {
            await this._policy.DemandAdministerTagsAsync(cancellationToken).ConfigureAwait(false);
            ReputationTag? tag = this._tags.Query().FirstOrDefault(candidate => candidate.Id == id);
            if (tag is not null)
            {
                RequireNotTop(tag);
                if (!string.Equals(recordState, nameof(RecordPersistenceState.Active), StringComparison.OrdinalIgnoreCase))
                {
                    this.RequireUnused(tag);
                }
            }

            await base.TransitionRecordStateAsync(id, recordState, cancellationToken).ConfigureAwait(false);
        }

        private IQueryable<ReputationTagReadDto> Project(IQueryable<ReputationTag> tags) =>
            this.ObjectMappingService.ProjectTo<ReputationTag, ReputationTagReadDto>(tags);

        // Split from ReadTreeAsync so a missing request throws at the call, and the guard-clause quality check (which reads the
        // public method's IL) sees it.
        private Task<TreePageDto> ReadVisibleTreeAsync(TreeReadRequestDto request, CancellationToken cancellationToken)
        {
            IQueryable<ReputationTag> tags = this._policy.QueryVisibleTags();
            return TreeReader.ReadAsync(
                ToTreeRows(tags),
                term => ToTreeRows(tags.Where(tag =>
                    tag.Title.Contains(term) || tag.Key.Contains(term) || (tag.Description != null && tag.Description.Contains(term)))),
                static (query, token) => query.ToListAsync(token),
                request,
                cancellationToken);
        }

        private static IQueryable<TreeRow> ToTreeRows(IQueryable<ReputationTag> tags) =>
            tags.Select(tag => new TreeRow
            {
                Id = tag.Id,
                ParentId = tag.ParentFK,
                Title = string.IsNullOrEmpty(tag.CollectionTitle) ? tag.Title : tag.CollectionTitle,
                Description = tag.Description ?? string.Empty,
            });

        private static string RequireTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw ApplicationValidationException.For(TitleFieldPath, "Give the tag a title.");
            }

            return title.Trim();
        }

        // Every tag made here sits beneath another; the six top tags are seeded and locked.
        private ReputationTag RequireParent(Guid? parentId)
        {
            if (parentId is not Guid id)
            {
                throw ApplicationValidationException.For(ParentFieldPath, "Choose the tag this one sits beneath. The top tags are fixed.");
            }

            return this._policy.QueryVisibleTags().FirstOrDefault(tag => tag.Id == id)
                ?? throw ApplicationValidationException.For(ParentFieldPath, "Choose a tag that exists.");
        }

        private static void RequireNotTop(ReputationTag tag)
        {
            if (tag.ParentFK is null)
            {
                throw ApplicationValidationException.For(TitleFieldPath, "The top tags are fixed and cannot be renamed, moved or removed.");
            }
        }

        private void RequireUnused(ReputationTag tag)
        {
            if (this._tags.Query().Any(child => child.ParentFK == tag.Id))
            {
                throw ApplicationValidationException.For(ParentFieldPath, "Remove or move the tag's sub-tags first.");
            }

            if (this._assignments.Query().Any(assignment => assignment.ReputationTagFK == tag.Id))
            {
                throw ApplicationValidationException.For(ParentFieldPath, "Profiles still carry this tag. Remove it from them first.");
            }
        }

        // An authored key must be well formed and unused; a derived key gets a numeric suffix until it is free (a removed
        // tag still holds its key, so archived rows count).
        private async Task<string> ResolveKeyAsync(string? authored, string title, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(authored))
            {
                string wanted = authored.Trim();
                if (!ReputationTagPaths.IsWellFormedKey(wanted))
                {
                    throw ApplicationValidationException.For(KeyFieldPath, "A key uses lower-case letters, digits and single hyphens only.");
                }

                if (await this._tags.FindByKeyIncludingArchivedAsync(wanted, cancellationToken).ConfigureAwait(false) is not null)
                {
                    throw ApplicationValidationException.For(KeyFieldPath, "Another tag already uses this key.");
                }

                return wanted;
            }

            string baseKey = ReputationTagPaths.KeyFromTitle(title);
            string candidate = baseKey;
            for (int suffix = 2; await this._tags.FindByKeyIncludingArchivedAsync(candidate, cancellationToken).ConfigureAwait(false) is not null; suffix++)
            {
                string tail = "-" + suffix;
                int room = ReputationTagConstants.KeyMaximumLength - tail.Length;
                candidate = (baseKey.Length > room ? baseKey[..room].TrimEnd('-') : baseKey) + tail;
            }

            return candidate;
        }

        private static string RequirePathFits(string path) =>
            path.Length <= ReputationTagConstants.PathMaximumLength
                ? path
                : throw ApplicationValidationException.For(ParentFieldPath, "The tag tree is too deep here. Choose a tag nearer the top.");

        private static string RequireDisplayPathFits(string displayPath) =>
            displayPath.Length <= ReputationTagConstants.DisplayPathMaximumLength
                ? displayPath
                : throw ApplicationValidationException.For(TitleFieldPath, "The title is too long for this place in the tree.");
    }
}
