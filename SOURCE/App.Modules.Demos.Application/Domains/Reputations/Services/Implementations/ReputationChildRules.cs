using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Domain.Domains.Contributions.Repositories;
using App.Modules.Demos.Domain.Domains.Creators.Repositories;
using App.Modules.Demos.Domain.Domains.Discoverers.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Sys.Substrate.Domains.Lifecycles;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <inheritdoc cref="IReputationChildRules"/>
    /// <remarks>
    /// <para>
    /// Ownership: this class owns the pairing of child kind and top tag key, and the "top tag stays while a child exists"
    /// rule. Who may edit a profile stays with <see cref="IReputationAccessPolicy"/>; how tags are stored stays with the
    /// repositories. The new assignment starts private like every assignment the profile service writes (publishing is the
    /// person's act), which matters only for the Seekers tag.
    /// </para>
    /// <para>
    /// Rejected alternative: a database trigger or a join-table constraint, because the rule depends on three child tables
    /// in this module and on the caller's right to edit, which only the application layer knows.
    /// </para>
    /// </remarks>
    public sealed class ReputationChildRules : IReputationChildRules, IHasScopedLifecycle
    {
        private const string TagFieldPath = "tagIds";

        private readonly IReputationProfileRepository _profiles;
        private readonly IReputationTagRepository _tags;
        private readonly IReputationProfileTagRepository _assignments;
        private readonly ICreationRepository _creations;
        private readonly IDiscoveryRepository _discoveries;
        private readonly IContributionRepository _contributions;
        private readonly IReputationAccessPolicy _policy;

        /// <summary>Initialises a new instance of the <see cref="ReputationChildRules"/> class.</summary>
        /// <param name="profiles">The profile repository.</param>
        /// <param name="tags">The tag repository.</param>
        /// <param name="assignments">The profile-and-tag join repository.</param>
        /// <param name="creations">The Creation repository.</param>
        /// <param name="discoveries">The Discovery repository.</param>
        /// <param name="contributions">The Contribution repository.</param>
        /// <param name="policy">Decides who may edit a profile.</param>
        public ReputationChildRules(
            IReputationProfileRepository profiles,
            IReputationTagRepository tags,
            IReputationProfileTagRepository assignments,
            ICreationRepository creations,
            IDiscoveryRepository discoveries,
            IContributionRepository contributions,
            IReputationAccessPolicy policy)
        {
            this._profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
            this._tags = tags ?? throw new ArgumentNullException(nameof(tags));
            this._assignments = assignments ?? throw new ArgumentNullException(nameof(assignments));
            this._creations = creations ?? throw new ArgumentNullException(nameof(creations));
            this._discoveries = discoveries ?? throw new ArgumentNullException(nameof(discoveries));
            this._contributions = contributions ?? throw new ArgumentNullException(nameof(contributions));
            this._policy = policy ?? throw new ArgumentNullException(nameof(policy));
        }

        /// <summary>The top tag a child of <paramref name="kind"/> implies: the one place the pairing is written.</summary>
        /// <param name="kind">The kind of child.</param>
        /// <returns>The stable key of the top tag.</returns>
        public static string TopTagKeyFor(ReputationChildKind kind) => kind switch
        {
            ReputationChildKind.Creation => ReputationTagConstants.TopKeys.Creators,
            ReputationChildKind.Discovery => ReputationTagConstants.TopKeys.Discoverers,
            ReputationChildKind.Contribution => ReputationTagConstants.TopKeys.Seekers,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown kind of Reputation child."),
        };

        /// <inheritdoc/>
        public async Task EnsureChildAllowedAsync(Guid profileId, ReputationChildKind kind, CancellationToken cancellationToken = default)
        {
            if (!this._profiles.Query().Any(profile => profile.Id == profileId))
            {
                throw new ResourceNotFoundException("Reputation Profile", profileId);
            }

            await this._policy.DemandEditProfileAsync(profileId, cancellationToken).ConfigureAwait(false);

            string topKey = TopTagKeyFor(kind);
            ReputationTag top = this._tags.Query().FirstOrDefault(tag => tag.Key == topKey)
                ?? throw new InvalidOperationException("The Reputation top tag '" + topKey + "' has not been seeded.");

            ReputationProfileTag? existing = await this._assignments
                .FindByPairIncludingArchivedAsync(profileId, top.Id, cancellationToken).ConfigureAwait(false);
            if (existing is null)
            {
                await this._assignments.CreateAsync(
                    new ReputationProfileTag
                    {
                        Id = UUIDFactory.NewGuid(),
                        ReputationProfileFK = profileId,
                        ReputationTagFK = top.Id,
                        IsPublished = false,
                        RecordState = RecordPersistenceState.Active,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
            else if (existing.RecordState != RecordPersistenceState.Active)
            {
                await this._assignments.TransitionRecordStateAsync(existing.Id, nameof(RecordPersistenceState.Active), cancellationToken).ConfigureAwait(false);
            }
        }

        /// <inheritdoc/>
        public Task DemandTopTagsRemovableAsync(Guid profileId, IReadOnlyCollection<Guid> tagIdsToRemove, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(tagIdsToRemove);
            if (tagIdsToRemove.Count == 0)
            {
                return Task.CompletedTask;
            }

            Guid[] removing = tagIdsToRemove.ToArray();
            string[] removedKeys = this._tags.Query()
                .Where(tag => removing.Contains(tag.Id))
                .Select(tag => tag.Key)
                .ToArray();

            foreach (ReputationChildKind kind in Enum.GetValues<ReputationChildKind>())
            {
                if (removedKeys.Contains(TopTagKeyFor(kind), StringComparer.Ordinal) && this.HasChildren(profileId, kind))
                {
                    throw ApplicationValidationException.For(
                        TagFieldPath,
                        "This tag cannot be removed while the profile still has " + Describe(kind) + ". Remove them first.");
                }
            }

            return Task.CompletedTask;
        }

        private bool HasChildren(Guid profileId, ReputationChildKind kind) => kind switch
        {
            ReputationChildKind.Creation => this._creations.Query().Any(child => child.ReputationProfileId == profileId),
            ReputationChildKind.Discovery => this._discoveries.Query().Any(child => child.ReputationProfileId == profileId),
            ReputationChildKind.Contribution => this._contributions.Query().Any(child => child.ReputationProfileId == profileId),
            _ => false,
        };

        private static string Describe(ReputationChildKind kind) => kind switch
        {
            ReputationChildKind.Creation => "creations",
            ReputationChildKind.Discovery => "discoveries",
            _ => "contributions",
        };
    }
}
