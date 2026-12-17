namespace App.Modules.Demos.Shared.Domains.RecordTypes.Constants
{
	/// <summary>Titles and icons for the Demos profile record types.</summary>
	/// <remarks>
	/// Read by the record summary sources and the <c>default</c> summary maps, so a profile
	/// looks the same in search results and in a Persona's Profiles list. Icons are Remix
	/// Icon class names, the set the client renders.
	/// </remarks>
	public static class DemosRecordTypeDisplayConstants
	{
		/// <summary>Title of the Creator Profile record type.</summary>
		public const string CreatorProfileTitle = "Creator";

		/// <summary>Icon of the Creator Profile record type.</summary>
		public const string CreatorProfileIconKey = "ri-palette-line";

		/// <summary>Title of the Discoverer Profile record type.</summary>
		public const string DiscovererProfileTitle = "Discoverer";

		/// <summary>Icon of the Discoverer Profile record type.</summary>
		public const string DiscovererProfileIconKey = "ri-lightbulb-flash-line";

		/// <summary>Title of the Believer Profile record type.</summary>
		public const string BelieverProfileTitle = "Believer";

		/// <summary>Icon of the Believer Profile record type.</summary>
		public const string BelieverProfileIconKey = "ri-hand-heart-line";

		/// <summary>Title of the Reputation Profile record type.</summary>
		public const string ReputationProfileTitle = "Reputation";

		/// <summary>Icon of the Reputation Profile record type.</summary>
		public const string ReputationProfileIconKey = "ri-medal-line";

		/// <summary>Title of the Reputation Tag record type.</summary>
		public const string ReputationTagTitle = "Reputation tag";

		/// <summary>Icon of the Reputation Tag record type.</summary>
		public const string ReputationTagIconKey = "ri-price-tag-3-line";
	}
}
