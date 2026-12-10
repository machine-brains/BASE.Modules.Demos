using App.Modules.Demos.Application.Domains.Knowledge.Services;
using App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos;
using App.Modules.Demos.Interfaces.API.REST.Domains.Constants;
using App.Modules.Sys.Shared.Attributes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.V1.Knowledge
{
	/// <summary>
	/// Development-only endpoint for the grounded Demos AI proof.
	/// </summary>
	/// <remarks>
	/// This endpoint deliberately exists only in Development while the platform
	/// authorization system is unavailable. It queries the marked global demo
	/// dataset through the Demos Application coordinator and never exposes the
	/// provider key or an unrestricted database-search operation.
	/// </remarks>
	[ApiController]
	[ForDemoOnly]
	[Route(ApiRoutes.Rest.V1.Knowledge.Base)]
	public sealed class KnowledgeController : ControllerBase
	{
		private readonly IDemosKnowledgeQuestionService _service;
		private readonly IWebHostEnvironment _environment;

		/// <summary>Initializes the development-only knowledge controller.</summary>
		public KnowledgeController(
			IDemosKnowledgeQuestionService service,
			IWebHostEnvironment environment)
		{
			this._service = service ?? throw new ArgumentNullException(nameof(service));
			this._environment = environment ?? throw new ArgumentNullException(nameof(environment));
		}

		/// <summary>
		/// Answers one question from matched Discoverer, Creator and Believer records.
		/// </summary>
		[HttpPost(ApiRoutes.Rest.V1.Knowledge.Ask)]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<object>> Ask(
			[FromBody] DemosKnowledgeQuestionRequest request,
			CancellationToken cancellationToken = default)
		{
			if (!string.Equals(this._environment.EnvironmentName, Environments.Development, StringComparison.OrdinalIgnoreCase))
			{
				return this.NotFound();
			}

			ArgumentNullException.ThrowIfNull(request);
			App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models.AIChatResponse response =
				await this._service.AskAsync(request.Subject, request.Question, cancellationToken)
					.ConfigureAwait(false);
			DemosKnowledgeFacts facts = await this._service.QueryFactsAsync(request.Subject, cancellationToken)
				.ConfigureAwait(false);
			return this.Ok(new DemosKnowledgeAnswerResponse
			{
				Response = response,
				Facts = facts,
			});
		}
	}
}
