using App.Modules.Demos.Domain.Domains.Discoverers.Structures.AtRest;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Discoveries.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="DiscovererProfile"/> persistence operations.
    /// </summary>
    public interface IDiscovererProfileRepository : ICrustStateRepository<DiscovererProfile>
    {
    }
}
