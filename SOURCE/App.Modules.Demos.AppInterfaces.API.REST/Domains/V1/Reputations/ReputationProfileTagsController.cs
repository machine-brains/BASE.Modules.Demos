using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Reputations
{
    /// <summary>REST API controller for the profile-and-tag join: the same CRUST endpoints as any other entity.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a join is a record, so it is listable, readable, creatable, editable and unlinkable on its own. For
    /// example <c>?$filter=ReputationProfileFK eq {id}</c> lists one profile's tags that the caller may see, and a
    /// <c>PUT</c> that sets <c>isPublished</c> is how a person shows or hides one private tag.
    /// </para>
    /// <para>
    /// Constellation: <c>this -&gt; IReputationProfileTagApplicationService -&gt; repository</c>. Security is the service's
    /// access policy, not role attributes.
    /// </para>
    /// </remarks>
    [Route(ApiRoutes.Rest.V1.ReputationProfileTags.Base)]
    public class ReputationProfileTagsController
        : CrudStateControllerBase<ReputationProfileTagReadDto, ReputationProfileTagWriteDto, ReputationProfileTagWriteDto>
    {
        /// <summary>Initialises a new instance of the <see cref="ReputationProfileTagsController"/> class.</summary>
        /// <param name="service">The profile-and-tag join application service.</param>
        public ReputationProfileTagsController(IReputationProfileTagApplicationService service)
            : base(service)
        {
        }
    }
}
