using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Persistence.EF;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Repositories.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.Repositories.Implementations
{
    /// <summary>CRUST repository for the <see cref="ReputationProfileTag"/> join, with the pair lookup every BASE join has.</summary>
    /// <remarks>
    /// <para>
    /// Ownership: the repository owns governed visibility, so the pair lookup keeps the base security filters and drops only
    /// the soft-delete exclusion: an archived pair is found (to be restored), a pair the caller may not see is not.
    /// </para>
    /// <para>
    /// Invariant: the unique pair index remains the final guard. If a concurrent request collides on insert, the database
    /// rejects it rather than storing a second row.
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileTagRepository : CrustStateRepositoryBase<ReputationProfileTag>, IReputationProfileTagRepository
    {
        /// <summary>Initialises a new instance of the <see cref="ReputationProfileTagRepository"/> class.</summary>
        /// <param name="logger">Logger instance for diagnostics.</param>
        /// <param name="dbContext">The Demos module database context.</param>
        public ReputationProfileTagRepository(IAppLogger logger, ModuleDbContext dbContext)
            : base(logger, dbContext)
        {
        }

        /// <inheritdoc/>
        public async Task<ReputationProfileTag?> FindByPairIncludingArchivedAsync(
            Guid reputationProfileFK,
            Guid reputationTagFK,
            CancellationToken cancellationToken = default)
        {
            IQueryable<ReputationProfileTag> query = this.ApplySecurityFilters(this.DbContext.Set<ReputationProfileTag>().AsNoTracking());
            return await query
                .Where(join => join.ReputationProfileFK == reputationProfileFK && join.ReputationTagFK == reputationTagFK)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
