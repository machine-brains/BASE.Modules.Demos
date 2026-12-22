using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>Application service contract for the profile-and-tag join, the same CRUST contract as every join.</summary>
    /// <remarks>
    /// A join is a record. Its extra rules (both ends exist, one row per pair, only an editor of the profile writes, an end
    /// never moves) are enforced inside the implementation, so a consumer needs nothing join-specific. Typical read:
    /// <c>GET ?$filter=ReputationProfileFK eq {id}</c> lists the tags of one profile that the caller may see.
    /// </remarks>
    public interface IReputationProfileTagApplicationService
        : ICrudStateAppService<ReputationProfileTagReadDto, ReputationProfileTagWriteDto, ReputationProfileTagWriteDto>
    {
    }
}
