using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Believers.Services
{
    /// <summary>
    /// Application service contract for BelieverProfile CRUST operations.
    /// </summary>
    public interface IBelieverProfileApplicationService : ICrudStateAppService<BelieverProfileReadDto, BelieverProfileReadDto, BelieverProfileReadDto>
    {
    }
}
