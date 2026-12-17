using App.Modules.Demos.Application.Domains.Discoverers.Services;
using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Profiles
{
    /// <summary>
    /// REST API controller for DiscovererProfile operations.
    /// Provides CRUST endpoints with OData queryability.
    /// </summary>
    [Route(ApiRoutes.Rest.V1.DiscovererProfiles.Base)]
    public class DiscovererProfilesController
    : SimpleCrudStateControllerBase<DiscovererProfileReadDto>
    {
        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="DiscovererProfilesController"/> class.
        /// </summary>
        /// <param name="service">The discoverer profile application service.</param>
        public DiscovererProfilesController(
        IDiscovererProfileApplicationService service)
        : base(service)
        {
        }
    }
}
