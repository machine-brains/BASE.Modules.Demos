using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Application.Base;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <summary>Implementation of <see cref="IReputationProfileTagApplicationService"/>: the profile-and-tag join with its own CRUST seam.</summary>
    /// <remarks>
    /// <para>
    /// Objective: give the join the same seam as every BASE join, so a client lists a profile's tags, tags a profile,
    /// publishes or hides one tag and unlinks it through one registered Data Agent.
    /// Constellation: <c>ReputationProfileTagController -&gt; this service -&gt; IReputationProfileTagRepository</c>, with
    /// <see cref="IReputationAccessPolicy"/> deciding both what is listed and who may write.
    /// </para>
    /// <para>
    /// Rules added to the standard base, on create and on any update: both ends exist and are visible to the caller; the
    /// caller may edit the profile; one row per pair, ever (an archived duplicate says to restore it); an update never moves
    /// an end. Reads are the policy's visible assignments, so a private tag the caller may not see is not listed.
    /// </para>
    /// <para>
    /// Invariant: a join never changes either end. Unlinking is the record-state transition; restoring an archived join by
    /// someone who is not an editor of every profile is refused, because the archived row is hidden from the lookup that
    /// finds its profile (re-saving the profile with the tag restores it instead).
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileTagApplicationService
        : CrustStateAppServiceBase<ReputationProfileTag, ReputationProfileTagReadDto, ReputationProfileTagWriteDto, ReputationProfileTagWriteDto>,
          IReputationProfileTagApplicationService
    {
        private const string ProfileFieldPath = "reputationProfileFK";
        private const string TagFieldPath = "reputationTagFK";

        private readonly IReputationProfileTagRepository _assignments;
        private readonly IReputationProfileRepository _profiles;
        private readonly IReputationAccessPolicy _policy;
        private readonly IReputationChildRules _childRules;

        /// <summary>Initialises a new instance of the <see cref="ReputationProfileTagApplicationService"/> class.</summary>
        /// <param name="assignments">The join repository, which also finds a pair including archived rows.</param>
        /// <param name="profiles">The profile repository, used only to confirm the profile exists.</param>
        /// <param name="policy">Decides what the caller may see and write.</param>
        /// <param name="childRules">Says which top tag a child kind needs, so a top tag still in use is never removed.</param>
        /// <param name="mapper">The object mapping service for ProjectTo and Map.</param>
        /// <param name="logger">Logger instance for diagnostics.</param>
        public ReputationProfileTagApplicationService(
            IReputationProfileTagRepository assignments,
            IReputationProfileRepository profiles,
            IReputationAccessPolicy policy,
            IReputationChildRules childRules,
            IObjectMappingService mapper,
            IAppLogger logger)
            : base(assignments, mapper, logger)
        {
            this._assignments = assignments ?? throw new ArgumentNullException(nameof(assignments));
            this._profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
            this._policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this._childRules = childRules ?? throw new ArgumentNullException(nameof(childRules));
        }

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileTagReadDto> Query() => this.Project(this._policy.QueryVisibleAssignments());

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileTagReadDto> QueryById(Guid id) =>
            this.Project(this._policy.QueryVisibleAssignments().Where(assignment => assignment.Id == id));

        /// <inheritdoc/>
        public override IQueryable<ReputationProfileTagReadDto> QueryByIds(IEnumerable<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);
            Guid[] wanted = ids.ToArray();
            return this.Project(this._policy.QueryVisibleAssignments().Where(assignment => wanted.Contains(assignment.Id)));
        }

        /// <inheritdoc/>
        /// <remarks>A join has no key; the lookup matches nothing rather than guessing.</remarks>
        public override IQueryable<ReputationProfileTagReadDto> QueryByKey(string key) =>
            this.Project(this._policy.QueryVisibleAssignments().Where(_ => false));

        /// <inheritdoc/>
        public override async Task<ReputationProfileTagReadDto> CreateAsync(ReputationProfileTagWriteDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            ReputationProfileTagReadDto created = await base.CreateAsync(dto, cancellationToken).ConfigureAwait(false);
            return this.QueryById(created.Id).FirstOrDefault() ?? created;
        }

        /// <inheritdoc/>
        public override async Task TransitionRecordStateAsync(Guid id, string recordState, CancellationToken cancellationToken = default)
        {
            var stored = this._assignments.Query()
                .Where(assignment => assignment.Id == id)
                .Select(assignment => new { assignment.ReputationProfileFK, assignment.ReputationTagFK })
                .FirstOrDefault();
            if (stored is not null)
            {
                await this._policy.DemandEditProfileAsync(stored.ReputationProfileFK, cancellationToken).ConfigureAwait(false);
                if (!string.Equals(recordState, nameof(RecordPersistenceState.Active), StringComparison.OrdinalIgnoreCase))
                {
                    // Taking a tag off is a state change on the join; a top tag stays while its children exist (plan D7).
                    await this._childRules.DemandTopTagsRemovableAsync(stored.ReputationProfileFK, [stored.ReputationTagFK], cancellationToken).ConfigureAwait(false);
                }
            }
            else if (!this._policy.CanEditAnyProfile)
            {
                throw new ResourceNotFoundException("Reputation Profile tag", id);
            }

            await base.TransitionRecordStateAsync(id, recordState, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        protected override async Task BeforeCreateAsync(ReputationProfileTag entity, ReputationProfileTagWriteDto dto, CancellationToken cancellationToken)
        {
            await base.BeforeCreateAsync(entity, dto, cancellationToken).ConfigureAwait(false);
            await this.RequireWritableAsync(entity, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        protected override async Task BeforeUpdateAsync(ReputationProfileTag entity, ReputationProfileTagWriteDto dto, CancellationToken cancellationToken)
        {
            await base.BeforeUpdateAsync(entity, dto, cancellationToken).ConfigureAwait(false);

            // An end left empty was not sent (the tag form sends only the switch and the parent), so the stored end stands.
            // Only a different end that was actually sent is a move: a join never moves.
            // The entity already carries the sent ends, so compare with what is stored: a join never moves.
            var stored = this._assignments.Query()
                .Where(assignment => assignment.Id == entity.Id)
                .Select(assignment => new { assignment.ReputationProfileFK, assignment.ReputationTagFK })
                .FirstOrDefault();
            if (stored is null)
            {
                throw new ResourceNotFoundException("Reputation Profile tag", entity.Id);
            }

            if (entity.ReputationProfileFK == Guid.Empty)
            {
                entity.ReputationProfileFK = stored.ReputationProfileFK;
            }

            if (entity.ReputationTagFK == Guid.Empty)
            {
                entity.ReputationTagFK = stored.ReputationTagFK;
            }

            if (stored.ReputationProfileFK != entity.ReputationProfileFK || stored.ReputationTagFK != entity.ReputationTagFK)
            {
                throw ApplicationValidationException.For(TagFieldPath, "A tag assignment cannot move to another profile or tag.");
            }

            await this._policy.DemandEditProfileAsync(entity.ReputationProfileFK, cancellationToken).ConfigureAwait(false);
        }

        private IQueryable<ReputationProfileTagReadDto> Project(IQueryable<ReputationProfileTag> assignments) =>
            this.ObjectMappingService.ProjectTo<ReputationProfileTag, ReputationProfileTagReadDto>(assignments);

        // Confirms the caller may edit the profile, both ends exist, and no other row already holds this pair.
        private async Task RequireWritableAsync(ReputationProfileTag entity, CancellationToken cancellationToken)
        {
            await this._policy.DemandEditProfileAsync(entity.ReputationProfileFK, cancellationToken).ConfigureAwait(false);

            if (!this._profiles.Query().Any(profile => profile.Id == entity.ReputationProfileFK))
            {
                throw ApplicationValidationException.For(ProfileFieldPath, "Choose a Reputation Profile that exists.");
            }

            if (!this._policy.QueryVisibleTags().Any(tag => tag.Id == entity.ReputationTagFK))
            {
                throw ApplicationValidationException.For(TagFieldPath, "Choose a Reputation Tag that exists.");
            }

            ReputationProfileTag? existing = await this._assignments
                .FindByPairIncludingArchivedAsync(entity.ReputationProfileFK, entity.ReputationTagFK, cancellationToken)
                .ConfigureAwait(false);
            if (existing is null || existing.Id == entity.Id)
            {
                return;
            }

            throw ApplicationValidationException.For(
                TagFieldPath,
                existing.RecordState == RecordPersistenceState.Active
                    ? "This profile already carries this tag."
                    : "This tag was removed from the profile earlier. Restore it instead of adding it again.");
        }
    }
}
