using App.Modules.Sys.Infrastructure.Domains.AI.Chats.Models;

namespace App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos
{
	/// <summary>
	/// API response pairing the AI narration with exact structured Demos facts.
	/// </summary>
	public sealed class DemosKnowledgeAnswerResponse
	{
		/// <summary>Provider-neutral narrated answer.</summary>
		public AIChatResponse Response { get; init; } = AIChatResponse.Failed("No response was produced.");

		/// <summary>Exact facts computed by governed Demos queries.</summary>
		public DemosKnowledgeFacts Facts { get; init; } = new DemosKnowledgeFacts();
	}
}
