using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Knowledge.Services
{
	/// <summary>
	/// Answers bounded natural-language questions about the Demos knowledge profiles.
	/// </summary>
	/// <remarks>
	/// The service owns the allowed subject area: Discoverer, Creator and Believer
	/// profiles. It queries those governed Application services first, then passes
	/// only the bounded evidence packet to the provider-neutral AI contract. The
	/// model never receives database access, an unrestricted query or another module's
	/// records, so a prompt cannot expand the authorized knowledge boundary.
	/// </remarks>
	public interface IDemosKnowledgeQuestionService : IHasApplicationScopeService
	{
		/// <summary>
		/// Computes exact structured facts from governed Demos query surfaces.
		/// </summary>
		Task<App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos.DemosKnowledgeFacts> QueryFactsAsync(
			string subject,
			CancellationToken cancellationToken = default);

		/// <summary>
		/// Answers a question about a named Demos subject using matched profile evidence.
		/// </summary>
		/// <param name="subject">The named subject, for example <c>Galileo</c>.</param>
		/// <param name="question">The natural-language question to answer.</param>
		/// <param name="cancellationToken">Cancellation requested by the caller.</param>
		/// <returns>A provider-neutral AI response grounded in matched Demos records.</returns>
		Task<App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models.AIChatResponse> AskAsync(
			string subject,
			string question,
			CancellationToken cancellationToken = default);
	}
}
