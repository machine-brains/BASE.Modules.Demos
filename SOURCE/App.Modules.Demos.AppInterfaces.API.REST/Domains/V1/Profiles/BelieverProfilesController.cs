using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Believers.Services;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Profiles
{
    /// <summary>
    /// REST API controller for BelieverProfile operations.
    /// Provides CRUST endpoints with OData queryability.
    /// </summary>
    [Route(ApiRoutes.Rest.V1.BelieverProfiles.Base)]
    public class BelieverProfilesController
    : SimpleCrudStateControllerBase<BelieverProfileReadDto>
    {
        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="BelieverProfilesController"/> class.
        /// </summary>
        /// <param name="service">The believer profile application service.</param>
        public BelieverProfilesController(
        IBelieverProfileApplicationService service)
        : base(service)
        {
        }
    }
}
