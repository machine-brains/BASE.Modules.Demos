using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Persistence.EF;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Repositories.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Diagnostics;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.Repositories.Implementations
{
    /// <summary>EF Core CRUST repository for <see cref="ReputationProfile"/>.</summary>
    /// <remarks>
    /// Objective: the standard governed CRUST seam for the profile and nothing more. Ownership: this repository does not
    /// decide who may write a profile or see its private tags; <c>ReputationAccessPolicy</c> in the application layer does,
    /// because the repositories do not check writes (ADR-027 leaves the check to the application service).
    /// </remarks>
    public sealed class ReputationProfileRepository : CrustStateRepositoryBase<ReputationProfile>, IReputationProfileRepository
    {
        /// <summary>Initialises a new instance of the <see cref="ReputationProfileRepository"/> class.</summary>
        /// <param name="logger">Logger instance for diagnostics.</param>
        /// <param name="dbContext">The Demos module database context.</param>
        public ReputationProfileRepository(IAppLogger logger, ModuleDbContext dbContext)
            : base(logger, dbContext)
        {
        }
    }
}
