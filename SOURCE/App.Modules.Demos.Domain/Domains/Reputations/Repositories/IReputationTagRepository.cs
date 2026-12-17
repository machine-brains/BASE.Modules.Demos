using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Reputations.Repositories
{
    /// <summary>Repository contract for <see cref="ReputationTag"/> persistence operations.</summary>
    /// <remarks>
    /// <para>
    /// A tree adds two questions to the standard contract. Both include removed (archived) rows without tracking them,
    /// because the stored key must stay unique and the stored path must stay accurate whatever a row's record state.
    /// </para>
    /// </remarks>
    public interface IReputationTagRepository : ICrustStateRepository<ReputationTag>
    {
        /// <summary>Finds a tag by its key, whatever its record state, without tracking it.</summary>
        /// <param name="key">The tag's stable key.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The tag, or <c>null</c> when no tag has the key.</returns>
        Task<ReputationTag?> FindByKeyIncludingArchivedAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reads the tag and every tag beneath it (by the stored path), tracked, so a rename or move can rewrite the branch.
        /// </summary>
        /// <param name="id">The top of the branch.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The branch, the tag itself first; empty when the tag does not exist.</returns>
        Task<IReadOnlyList<ReputationTag>> GetBranchForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
