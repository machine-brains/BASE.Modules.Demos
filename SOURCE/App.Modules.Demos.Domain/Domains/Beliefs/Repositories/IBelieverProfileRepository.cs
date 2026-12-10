using App.Modules.Demos.Domain.Domains.Beliefs.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Beliefs.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="BelieverProfile"/> persistence operations.
    /// </summary>
    public interface IBelieverProfileRepository : ICrustStateRepository<BelieverProfile>
    {
    }
}
