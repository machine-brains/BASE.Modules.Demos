using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;

namespace App.Modules.Demos.Domain.Domains.Reputations.Repositories
{
    /// <summary>Repository contract for <see cref="ReputationProfile"/> persistence operations.</summary>
    /// <remarks>
    /// Nothing is added to the standard CRUST contract: the profile has no lookup of its own. Which profiles a caller may
    /// change, and which of their tags a caller may see, is decided in the application service, never here.
    /// </remarks>
    public interface IReputationProfileRepository : ICrustStateRepository<ReputationProfile>
    {
    }
}
