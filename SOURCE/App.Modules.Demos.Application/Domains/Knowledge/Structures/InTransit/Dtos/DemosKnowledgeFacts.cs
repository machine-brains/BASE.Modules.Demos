namespace App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos
{
	/// <summary>
	/// Exact structured facts computed by governed Demos queries before AI narration.
	/// </summary>
	public sealed class DemosKnowledgeFacts
	{
		/// <summary>Number of Discoverer profiles.</summary>
		public int DiscovererCount { get; init; }

		/// <summary>Number of Creator profiles.</summary>
		public int CreatorCount { get; init; }

		/// <summary>Number of Believer profiles.</summary>
		public int BelieverCount { get; init; }

		/// <summary>Distinct people connected to the requested subject.</summary>
		public IReadOnlyList<string> ConnectedPeople { get; init; } = Array.Empty<string>();

		/// <summary>Directional influence edges relevant to the requested subject.</summary>
		public IReadOnlyList<string> InfluenceEdges { get; init; } = Array.Empty<string>();
	}
}
