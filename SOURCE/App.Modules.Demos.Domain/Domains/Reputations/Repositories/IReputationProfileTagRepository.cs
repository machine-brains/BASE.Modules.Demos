using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Reputations.Repositories
{
    /// <summary>Repository contract for <see cref="ReputationProfileTag"/> join entities.</summary>
    /// <remarks>
    /// A join adds one lookup to the standard contract, the same one every BASE join has:
    /// <see cref="FindByPairIncludingArchivedAsync"/>. The standard queries hide archived rows, yet the unique pair index
    /// still holds them, so the application service must see an archived pair to restore it instead of inserting a second
    /// row (Template <c>IExampleAExampleBRepository</c>).
    /// </remarks>
    public interface IReputationProfileTagRepository : ICrustStateRepository<ReputationProfileTag>
    {
        /// <summary>Finds the join for one pair, whatever its record state, without tracking it.</summary>
        /// <param name="reputationProfileFK">The profile end.</param>
        /// <param name="reputationTagFK">The tag end.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The existing join, including an archived one, or <c>null</c>.</returns>
        Task<ReputationProfileTag?> FindByPairIncludingArchivedAsync(
            Guid reputationProfileFK,
            Guid reputationTagFK,
            CancellationToken cancellationToken = default);
    }
}
