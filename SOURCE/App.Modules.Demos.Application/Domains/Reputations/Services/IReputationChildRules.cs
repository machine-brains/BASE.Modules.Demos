using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>The rules that tie a Reputation Profile's children (Creations, Discoveries, Contributions) to its top tags.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a person with a Creation is a Creator, so adding the child puts the Creators tag on the profile in the same
    /// write, and that tag then cannot be taken off while a Creation remains. The rule is the old "three profile types"
    /// meaning kept alive on one record (Reputation Profile plan, D7).
    /// </para>
    /// <para>
    /// Constellation: <c>CreationApplicationService / DiscoveryApplicationService / ContributionApplicationService -&gt; this
    /// -&gt; profile, tag, assignment and child repositories + IReputationAccessPolicy</c>; the profile and join services
    /// call <see cref="DemandTopTagsRemovableAsync"/> before they take a tag off.
    /// </para>
    /// <para>
    /// Invariants: a child is written only for a profile that exists and that the caller may edit; the matching top tag is
    /// added inside the caller's atomic write, never after it; a top tag is never removed while a child of its kind exists.
    /// A sub-tag (Seekers &gt; Believers) is not protected: only the six seeded top tags are.
    /// </para>
    /// </remarks>
    public interface IReputationChildRules : IHasApplicationScopeService
    {
        /// <summary>
        /// Checks the profile exists and the caller may edit it, then makes sure the profile carries the top tag of
        /// <paramref name="kind"/>. Call it inside the atomic write that also writes the child.
        /// </summary>
        /// <param name="profileId">The profile the child belongs to.</param>
        /// <param name="kind">Which child is being written.</param>
        /// <param name="cancellationToken">Cancels the work.</param>
        /// <returns>A task that completes when the profile carries the tag.</returns>
        Task EnsureChildAllowedAsync(Guid profileId, ReputationChildKind kind, CancellationToken cancellationToken = default);

        /// <summary>Refuses the removal of a top tag while a child of its kind still exists on the profile.</summary>
        /// <param name="profileId">The profile losing tags.</param>
        /// <param name="tagIdsToRemove">The tags about to be taken off.</param>
        /// <param name="cancellationToken">Cancels the work.</param>
        /// <returns>A task that completes when every removal is allowed.</returns>
        Task DemandTopTagsRemovableAsync(Guid profileId, IReadOnlyCollection<Guid> tagIdsToRemove, CancellationToken cancellationToken = default);
    }
}
