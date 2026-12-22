using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Application.Domains.Trees.Structures.InTransit.Dtos;
using App.Modules.Sys.Interfaces.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Reputations
{
    /// <summary>REST API controller for the Reputation Tag tree: CRUST with OData, plus the tree read.</summary>
    /// <remarks>
    /// Objective: the tag picker and the hub read the tree on demand. Constellation: <c>GET reputation-tags/tree</c> answers
    /// one tree question (the same shape every BASE tree answers), and the standard CRUST routes serve the flat list. The
    /// service decides who may add, rename, move or remove a tag; this controller adds no authorisation of its own.
    /// </remarks>
    [Route(ApiRoutes.Rest.V1.ReputationTags.Base)]
    public class ReputationTagsController
        : CrudStateControllerBase<ReputationTagReadDto, ReputationTagWriteDto, ReputationTagWriteDto>
    {
        private readonly IReputationTagApplicationService _tags;

        /// <summary>Initialises a new instance of the <see cref="ReputationTagsController"/> class.</summary>
        /// <param name="service">The Reputation Tag application service.</param>
        public ReputationTagsController(IReputationTagApplicationService service)
            : base(service)
        {
            this._tags = service;
        }

        /// <summary>Answers one tree question: a page of the top level, one tag's children, matches with their path, or named tags with their ancestors.</summary>
        /// <param name="request">The question.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The nodes that answer the question.</returns>
        /// <response code="200">Returns the nodes.</response>
        /// <response code="400">The question is malformed.</response>
        [HttpGet(ApiRoutes.Rest.V1.ReputationTags.Tree)]
        [ProducesResponseType(typeof(TreePageDto), 200)]
        [ProducesResponseType(400)]
        public Task<ActionResult<TreePageDto>> GetTree(
            [FromQuery] TreeReadRequestDto request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return this.ReadTreeOrRefuseAsync(request, cancellationToken);
        }

        // Split from GetTree so a missing request throws at the call, and the guard-clause quality check (which reads the
        // public method's IL) sees it.
        private async Task<ActionResult<TreePageDto>> ReadTreeOrRefuseAsync(
            TreeReadRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                return this.Ok(await this._tags.ReadTreeAsync(request, cancellationToken).ConfigureAwait(false));
            }
            catch (ArgumentException exception)
            {
                // A question the tree reader refuses is the caller's mistake, not a server fault.
                return this.BadRequest(new { exception.Message });
            }
        }
    }
}
