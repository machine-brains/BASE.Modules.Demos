using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Creations.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="CreatorProfile"/> persistence operations.
    /// </summary>
    public interface ICreatorProfileRepository : ICrustStateRepository<CreatorProfile>
    {
    }
}
