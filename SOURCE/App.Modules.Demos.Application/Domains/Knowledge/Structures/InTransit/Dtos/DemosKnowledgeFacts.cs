namespace App.Modules.Demos.Application.Domains.Knowledge.Structures.InTransit.Dtos
{
	/// <summary>
	/// Exact structured facts computed by governed Demos queries before AI narration.
	/// </summary>
	public sealed class DemosKnowledgeFacts
	{
		/// <summary>Number of Reputation Profiles the caller may see.</summary>
		public int ProfileCount { get; init; }

		/// <summary>The number of those profiles under each top collection (Creators, Discoverers, Seekers and so on), by collection title; a profile with several tags under one collection is counted once there.</summary>
		public IReadOnlyDictionary<string, int> ProfilesByCollection { get; init; } = new Dictionary<string, int>();

		/// <summary>Distinct people connected to the requested subject.</summary>
		public IReadOnlyList<string> ConnectedPeople { get; init; } = Array.Empty<string>();

		/// <summary>Directional influence edges relevant to the requested subject.</summary>
		public IReadOnlyList<string> InfluenceEdges { get; init; } = Array.Empty<string>();
	}
}
