using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Application.Base;
using App.Modules.Sys.Domain.Domains.PersonaProfiles.Repositories;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <summary>Reads and writes a <see cref="ReputationProfile"/> together with the set of tags it carries.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a person saves a story and its tags in one action, and a reader sees the profile with the tags they are
    /// allowed to see. Constellation: <c>ReputationProfilesController -&gt; this service -&gt; profile, assignment and tag
    /// repositories + IReputationAccessPolicy + IAtomicWriteService</c>.
    /// </para>
    /// <para>
    /// Ownership: this service owns the write rules (who may add or change a profile, which tags exist) and the
    /// all-or-nothing reconcile of the join rows; <see cref="IReputationAccessPolicy"/> owns what each caller may see. A
    /// read never decides visibility itself: it composes the profile query with the policy's assignment query and projects
    /// the pair through one map.
    /// </para>
    /// <para>
    /// Invariants: the profile row and its join rows commit together or not at all; a new assignment starts private
    /// (publishing is the person's act, through the join); an update that sends no tag list leaves the tags alone. The
    /// reply to a write is read back through the same governed query, so a caller never receives a tag they could not
    /// list. Rejected alternative: the composite base class, because the tags are many rows, not one part with the
    /// profile's id.
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileApplicationService
        : CrustStateAppServiceBase<ReputationProfile, ReputationProfileReadDto, ReputationProfileWriteDto, ReputationProfileWriteDto>,
          IReputationProfileApplicationService
    {
        private const string TagIdsFieldPath = "tagIds";
        private const string PublishedTagIdsFieldPath = "publishedTagIds";

        private readonly IReputationProfileRepository _profiles;
        private readonly IReputationProfileTagRepository _assignments;
        private readonly IPersonaProfileLinkRepository _links;
        private readonly IReputationAccessPolicy _policy;
        private readonly IReputationChildRules _childRules;
        private readonly IAtomicWriteService _atomicWrites;

        /// <summary>Initialises a new instance of the <see cref="ReputationProfileApplicationService"/> class.</summary>
        /// <param name="profiles">The profile repository.</param>
        /// <param name="assignments">The profile-and-tag join repository.</param>
        /// <param name="links">The Persona-to-profile link repository (Sys), used to link a new profile to its author.</param>
        /// <param name="policy">Decides who may see which tags and who may write.</param>
        /// <param name="childRules">Keeps a top tag on a profile while a child of its kind exists.</param>
        /// <param name="atomicWrites">Makes the profile and tag writes one.</param>
        /// <param name="mapper">The object mapping service for ProjectTo and Map.</param>
        /// <param name="logger">Logger instance for diagnostics.</param>
        public ReputationProfileApplicationService(
            IReputationProfileRepository profiles,
            IReputationProfileTagRepository assignments,
            IPersonaProfileLinkRepository links,
            IReputationAccessPolicy policy,
            IReputationChildRules childRules,
            IAtomicWriteService atomicWrites,
            IObjectMappingService mapper,
            IAppLogger logger)
            : base(profiles, mapper, logger)
        {
            this._profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
            this._assignments = assignments ?? throw new ArgumentNullException(nameof(assignments));
            this._links = links ?? throw new ArgumentNullException(nameof(links));
            this._policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this._childRules = childRules ?? throw new ArgumentNullException(nameof(childRules));
            this._atomicWrites = atomicWrites ?? throw new ArgumentNullException(nameof(atomicWrites));
        }

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileReadDto> Query() => this.Project(this._profiles.Query());

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileReadDto> QueryById(Guid id) =>
            this.Project(this._profiles.Query().Where(profile => profile.Id == id));

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileReadDto> QueryByIds(IEnumerable<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);
            Guid[] wanted = ids.ToArray();
            return this.Project(this._profiles.Query().Where(profile => wanted.Contains(profile.Id)));
        }

        /// <inheritdoc/>
        /// <remarks>A profile has no key; the lookup matches nothing rather than guessing.</remarks>
        public override IQueryable<ReputationProfileReadDto> QueryByKey(string key) =>
            this.Project(this._profiles.Query().Where(_ => false));

        /// <inheritdoc/>
        public IQueryable<ReputationProfileReadDto> QueryUnderTag(Guid tagId) =>
            this.QueryUnderBranch(this._policy.QueryVisibleTags().Where(tag => tag.Id == tagId));

        /// <inheritdoc/>
        public IQueryable<ReputationProfileReadDto> QueryUnderTagKey(string tagKey)
        {
            string normalised = (tagKey ?? string.Empty).Trim().ToLowerInvariant();
            return this.QueryUnderBranch(this._policy.QueryVisibleTags().Where(tag => tag.Key.ToLower() == normalised));
        }

        private IQueryable<ReputationProfileReadDto> QueryUnderBranch(IQueryable<ReputationTag> matching)
        {
            IQueryable<ReputationProfile> profiles = this._profiles.Query();
            string? branchPath = matching
                .Select(tag => tag.Path)
                .FirstOrDefault();
            if (branchPath is null)
            {
                return this.Project(profiles.Where(_ => false));
            }

            // "Under" a tag means the tag or any tag beneath it, so the match is a prefix on the stored path. Only the
            // assignments the caller may see can match, which is what keeps a private tag out of a filter and a count.
            IQueryable<ReputationProfileTag> visible = this._policy.QueryVisibleAssignments();
            return this.Project(profiles.Where(profile => visible.Any(assignment =>
                assignment.ReputationProfileFK == profile.Id && assignment.ReputationTag!.Path.StartsWith(branchPath))));
        }

        /// <inheritdoc/>
        public override async Task<ReputationProfileReadDto> CreateAsync(ReputationProfileWriteDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await this._policy.DemandAddProfileAsync(cancellationToken).ConfigureAwait(false);
            Guid[]? tagIds = this.RequireTags(dto.TagIds);
            Guid[]? published = this.RequirePublished(dto.PublishedTagIds, tagIds);

            Guid id = await this._atomicWrites.ExecuteAsync(
                typeof(ReputationProfile),
                async token =>
                {
                    ReputationProfile profile = this.ObjectMappingService.Map<ReputationProfileWriteDto, ReputationProfile>(dto);
                    profile.Id = dto.Id == Guid.Empty ? UUIDFactory.NewGuid() : dto.Id;
                    profile.RecordState = RecordPersistenceState.Active;
                    await this._profiles.CreateAsync(profile, token).ConfigureAwait(false);
                    await this.ReconcileTagsAsync(profile.Id, tagIds ?? Array.Empty<Guid>(), published, token).ConfigureAwait(false);
                    return profile.Id;
                },
                cancellationToken).ConfigureAwait(false);

            await this.LinkAuthorAsync(id, cancellationToken).ConfigureAwait(false);
            return this.ReadBack(id);
        }

        /// <inheritdoc/>
        public override async Task<ReputationProfileReadDto> UpdateAsync(Guid id, ReputationProfileWriteDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await this._policy.DemandEditProfileAsync(id, cancellationToken).ConfigureAwait(false);
            Guid[]? tagIds = this.RequireTags(dto.TagIds);
            Guid[]? published = this.RequirePublished(dto.PublishedTagIds, tagIds);

            await this._atomicWrites.ExecuteAsync(
                typeof(ReputationProfile),
                async token =>
                {
                    ReputationProfile profile = await this._profiles.GetForUpdateAsync(id, token).ConfigureAwait(false)
                        ?? throw new ResourceNotFoundException("Reputation Profile", id);
                    this.ObjectMappingService.Map<ReputationProfileWriteDto, ReputationProfile>(dto, profile);
                    profile.Id = id;
                    await this._profiles.UpdateAsync(profile, token).ConfigureAwait(false);
                    if (tagIds is not null)
                    {
                        await this.ReconcileTagsAsync(id, tagIds, published, token).ConfigureAwait(false);
                    }

                    return id;
                },
                cancellationToken).ConfigureAwait(false);

            return this.ReadBack(id);
        }

        /// <inheritdoc/>
        public override async Task TransitionRecordStateAsync(Guid id, string recordState, CancellationToken cancellationToken = default)
        {
            await this._policy.DemandEditProfileAsync(id, cancellationToken).ConfigureAwait(false);
            await base.TransitionRecordStateAsync(id, recordState, cancellationToken).ConfigureAwait(false);
        }

        // The profiles with the caller's visible assignments. The assignment query is correlated per profile, so a list of
        // profiles costs one statement, not one per profile.
        private IQueryable<ReputationProfileReadDto> Project(IQueryable<ReputationProfile> profiles)
        {
            IQueryable<ReputationProfileTag> visible = this._policy.QueryVisibleAssignments();
            IQueryable<ReputationProfileSource> source = profiles.Select(profile => new ReputationProfileSource
            {
                Profile = profile,
                Assignments = visible.Where(assignment => assignment.ReputationProfileFK == profile.Id).ToList(),
            });
            return this.ObjectMappingService.ProjectTo<ReputationProfileSource, ReputationProfileReadDto>(source);
        }

        // The reply to a write is the governed read, so it never carries a tag the caller could not list. A caller who just
        // wrote a profile and cannot read it back (a profile they may add but not see) gets the bare record.
        private ReputationProfileReadDto ReadBack(Guid id) =>
            this.QueryById(id).FirstOrDefault()
            ?? new ReputationProfileReadDto { Id = id };

        // Every id must be a tag the caller may use; an unknown or hidden one is a field error, never silently dropped.
        private Guid[]? RequireTags(IReadOnlyList<Guid>? tagIds)
        {
            if (tagIds is null)
            {
                return null;
            }

            Guid[] wanted = tagIds.Distinct().ToArray();
            int found = this._policy.QueryVisibleTags().Count(tag => wanted.Contains(tag.Id));
            if (found != wanted.Length)
            {
                throw ApplicationValidationException.For(TagIdsFieldPath, "Choose tags that exist.");
            }

            return wanted;
        }

        // The tags the person shows to everyone must be among the tags the same save carries; naming one that is not is a field error.
        private Guid[]? RequirePublished(IReadOnlyList<Guid>? publishedTagIds, Guid[]? tagIds)
        {
            if (publishedTagIds is null)
            {
                return null;
            }

            if (tagIds is null)
            {
                throw ApplicationValidationException.For(PublishedTagIdsFieldPath, "Send the tags the profile carries together with the ones shown.");
            }

            Guid[] shown = publishedTagIds.Distinct().ToArray();
            if (shown.Any(tagId => !tagIds.Contains(tagId)))
            {
                throw ApplicationValidationException.For(PublishedTagIdsFieldPath, "Only a tag the profile carries can be shown.");
            }

            return shown;
        }

        // Makes the profile carry exactly the wanted tags: archive the rest, restore an archived pair, add a new one. A new
        // assignment starts private unless the same save names it in `published`; a kept assignment follows `published` when it is
        // given and stays as it is when it is not. Runs inside the caller's atomic write.
        private async Task ReconcileTagsAsync(Guid profileId, Guid[] wanted, Guid[]? published, CancellationToken cancellationToken)
        {
            List<ReputationProfileTag> current = this._assignments.Query()
                .Where(assignment => assignment.ReputationProfileFK == profileId)
                .ToList();

            // A top tag stays while a Creation, Discovery or Contribution of its kind exists (plan D7).
            ReputationProfileTag[] leaving = current.Where(row => !wanted.Contains(row.ReputationTagFK)).ToArray();
            await this._childRules.DemandTopTagsRemovableAsync(profileId, leaving.Select(row => row.ReputationTagFK).ToArray(), cancellationToken).ConfigureAwait(false);

            foreach (ReputationProfileTag row in leaving)
            {
                await this._assignments.TransitionRecordStateAsync(row.Id, nameof(RecordPersistenceState.Archived), cancellationToken).ConfigureAwait(false);
            }

            if (published is not null)
            {
                foreach (ReputationProfileTag row in current.Where(row => wanted.Contains(row.ReputationTagFK) && row.IsPublished != published.Contains(row.ReputationTagFK)))
                {
                    ReputationProfileTag tracked = await this._assignments.GetForUpdateAsync(row.Id, cancellationToken).ConfigureAwait(false)
                        ?? throw new ResourceNotFoundException("Reputation Profile tag", row.Id);
                    tracked.IsPublished = published.Contains(row.ReputationTagFK);
                    await this._assignments.UpdateAsync(tracked, cancellationToken).ConfigureAwait(false);
                }
            }

            foreach (Guid tagId in wanted.Where(tagId => current.All(row => row.ReputationTagFK != tagId)))
            {
                ReputationProfileTag? existing = await this._assignments
                    .FindByPairIncludingArchivedAsync(profileId, tagId, cancellationToken).ConfigureAwait(false);
                if (existing is not null)
                {
                    await this._assignments.TransitionRecordStateAsync(existing.Id, nameof(RecordPersistenceState.Active), cancellationToken).ConfigureAwait(false);
                    continue;
                }

                await this._assignments.CreateAsync(
                    new ReputationProfileTag
                    {
                        Id = UUIDFactory.NewGuid(),
                        ReputationProfileFK = profileId,
                        ReputationTagFK = tagId,
                        IsPublished = published?.Contains(tagId) == true,
                        RecordState = RecordPersistenceState.Active,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        // The author's acting Persona becomes a linked Persona of the new profile, so they may edit it and see their own
        // private tags. The link is in Sys (another database context), so it cannot join the atomic write; it is idempotent,
        // and a failure is logged and leaves the profile saved (an administrator can still link it).
        private async Task LinkAuthorAsync(Guid profileId, CancellationToken cancellationToken)
        {
            Guid personaId = this._policy.CallerPersonaId;
            if (personaId == Guid.Empty)
            {
                return;
            }

            try
            {
                await this._links.EnsureLinkedAsync(personaId, DemosRecordTypeKeyConstants.ReputationProfile, profileId, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                this.LoggingService.LogWarning(exception, "Reputation Profile " + profileId + " was saved but could not be linked to its author's Persona.");
            }
        }
    }
}
