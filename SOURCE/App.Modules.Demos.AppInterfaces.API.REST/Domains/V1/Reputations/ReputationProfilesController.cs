using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Reputations
{
    /// <summary>REST API controller for Reputation Profile operations: CRUST with OData, narrowed by a <c>tag</c> parameter.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the Reputation hub opens one list page with a different tag each time, so the list, the summaries and the
    /// count must all narrow the same way: <c>GET reputation-profiles?tag={id or key}</c> lists the profiles under that tag and every
    /// tag beneath it. The narrowing overrides <c>ListNarrowing</c>, never <c>GetAll</c> alone, so rows, cards and total
    /// cannot disagree.
    /// </para>
    /// <para>
    /// Invariant: an unknown, hidden or malformed tag id or key gives an empty list, never an error that reveals whether the id
    /// exists; the narrowing only ever matches the tag assignments the caller may see (the service enforces it).
    /// Authorisation is not done with role attributes: the service and its access policy decide who may write.
    /// </para>
    /// </remarks>
    [Route(ApiRoutes.Rest.V1.ReputationProfiles.Base)]
    public class ReputationProfilesController
        : CrudStateControllerBase<ReputationProfileReadDto, ReputationProfileWriteDto, ReputationProfileWriteDto>
    {
        private readonly IReputationProfileApplicationService _profiles;

        /// <summary>Initialises a new instance of the <see cref="ReputationProfilesController"/> class.</summary>
        /// <param name="service">The Reputation Profile application service.</param>
        public ReputationProfilesController(IReputationProfileApplicationService service)
            : base(service)
        {
            this._profiles = service;
        }

        /// <inheritdoc/>
        protected override IQueryable<ReputationProfileReadDto>? ListNarrowing()
        {
            string? tag = this.Request.Query[ApiRoutes.Rest.V1.ReputationProfiles.TagQueryParameter];
            if (string.IsNullOrWhiteSpace(tag))
            {
                return null;
            }

            // The value is a tag id or a tag key (a page may address its tag as /profiles/courage); both are compared as values, never joined into text.
            return Guid.TryParse(tag, out Guid tagId) ? this._profiles.QueryUnderTag(tagId) : this._profiles.QueryUnderTagKey(tag);
        }
    }
}
