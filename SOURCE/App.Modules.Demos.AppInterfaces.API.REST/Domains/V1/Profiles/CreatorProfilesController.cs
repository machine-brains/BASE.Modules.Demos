using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Creators.Services;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Profiles
{
    /// <summary>
    /// REST API controller for CreatorProfile operations.
    /// Provides CRUST endpoints with OData queryability.
    /// </summary>
    [Route(ApiRoutes.Rest.V1.CreatorProfiles.Base)]
    public class CreatorProfilesController
    : SimpleCrudStateControllerBase<CreatorProfileReadDto>
    {
        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="CreatorProfilesController"/> class.
        /// </summary>
        /// <param name="service">The creator profile application service.</param>
        public CreatorProfilesController(
        ICreatorProfileApplicationService service)
        : base(service)
        {
        }
    }
}
