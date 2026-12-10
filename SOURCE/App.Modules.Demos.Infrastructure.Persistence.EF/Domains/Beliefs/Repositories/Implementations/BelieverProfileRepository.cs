using App.Modules.Demos.Domain.Domains.Beliefs.Repositories;
using App.Modules.Demos.Domain.Domains.Beliefs.Models;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Repositories.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Diagnostics;

namespace App.Modules.Demos.Infrastructure.Domains.Beliefs.Repositories.Implementations
{
    /// <summary>
    /// EF Core CRUST repository for <see cref="BelieverProfile"/>.
    /// </summary>
    public class BelieverProfileRepository : CrustStateRepositoryBase<BelieverProfile>, IBelieverProfileRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BelieverProfileRepository"/> class.
        /// </summary>
        public BelieverProfileRepository(IAppLogger logger, App.Modules.Demos.Infrastructure.Persistence.EF.ModuleDbContext dbContext)
            : base(logger, dbContext)
        {
        }
    }
}

