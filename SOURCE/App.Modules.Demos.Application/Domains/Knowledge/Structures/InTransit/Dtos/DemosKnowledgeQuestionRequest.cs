namespace App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos
{
	/// <summary>
	/// Development-only bounded question request for the Demos knowledge proof.
	/// </summary>
	public sealed class DemosKnowledgeQuestionRequest
	{
		/// <summary>Named Demos subject, for example <c>Galileo</c>.</summary>
		public string Subject { get; set; } = string.Empty;

		/// <summary>Question answered from matched Demos profile evidence.</summary>
		public string Question { get; set; } = string.Empty;
	}
}
