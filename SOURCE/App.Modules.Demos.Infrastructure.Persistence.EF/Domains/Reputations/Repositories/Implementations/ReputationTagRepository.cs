using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Persistence.EF;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Repositories.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.Repositories.Implementations
{
    /// <summary>EF Core CRUST repository for <see cref="ReputationTag"/>, with the two tree questions a service needs.</summary>
    /// <remarks>
    /// <para>
    /// Ownership: the repository owns governed visibility, so both extra reads keep the base security filters; only the
    /// soft-delete exclusion is dropped, because a removed tag still holds its unique key and its place in a branch.
    /// </para>
    /// <para>
    /// Invariant: the unique key and path indexes remain the final guard; a concurrent insert that collides is rejected by
    /// the database rather than stored twice.
    /// </para>
    /// </remarks>
    public sealed class ReputationTagRepository : CrustStateRepositoryBase<ReputationTag>, IReputationTagRepository
    {
        /// <summary>Initialises a new instance of the <see cref="ReputationTagRepository"/> class.</summary>
        /// <param name="logger">Logger instance for diagnostics.</param>
        /// <param name="dbContext">The Demos module database context.</param>
        public ReputationTagRepository(IAppLogger logger, ModuleDbContext dbContext)
            : base(logger, dbContext)
        {
        }

        /// <inheritdoc/>
        public async Task<ReputationTag?> FindByKeyIncludingArchivedAsync(string key, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            IQueryable<ReputationTag> query = this.ApplySecurityFilters(this.DbContext.Set<ReputationTag>().AsNoTracking());
            return await query.Where(tag => tag.Key == key).FirstOrDefaultAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<ReputationTag>> GetBranchForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            ReputationTag? top = await this.GetForUpdateAsync(id, cancellationToken);
            if (top is null)
            {
                return Array.Empty<ReputationTag>();
            }

            string topPath = top.Path;
            List<ReputationTag> branch = await this.ApplySecurityFilters(this.DbContext.Set<ReputationTag>())
                .Where(tag => tag.Path.StartsWith(topPath))
                .OrderBy(tag => tag.Path.Length)
                .ToListAsync(cancellationToken);
            return branch;
        }
    }
}
