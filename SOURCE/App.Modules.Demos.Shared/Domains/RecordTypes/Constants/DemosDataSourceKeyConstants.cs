using App.Modules.Sys.Substrate.Domains.RegisteredNames.Constants;

namespace App.Modules.Demos.Shared.Domains.RecordTypes.Constants
{
	/// <summary>The data sources the Demos records are read from.</summary>
	/// <remarks>Where each record is read; what it is lives in the record type constants beside this file.</remarks>
	public static class DemosDataSourceKeyConstants
	{
		/// <summary>Discoverer profiles.</summary>
		public const string DiscovererProfiles = RegisteredNameConstants.DataSourcePrefix + "demos.discoverer-profile@1.0";

		/// <summary>Creator profiles.</summary>
		public const string CreatorProfiles = RegisteredNameConstants.DataSourcePrefix + "demos.creator-profile@1.0";

		/// <summary>Believer profiles.</summary>
		public const string BelieverProfiles = RegisteredNameConstants.DataSourcePrefix + "demos.believer-profile@1.0";

		/// <summary>Discoveries.</summary>
		public const string Discoveries = RegisteredNameConstants.DataSourcePrefix + "demos.discovery@1.0";

		/// <summary>Creations.</summary>
		public const string Creations = RegisteredNameConstants.DataSourcePrefix + "demos.creation@1.0";

		/// <summary>Reputation profiles.</summary>
		public const string ReputationProfiles = RegisteredNameConstants.DataSourcePrefix + "demos.reputation-profile@1.0";

		/// <summary>Reputation tags.</summary>
		public const string ReputationTags = RegisteredNameConstants.DataSourcePrefix + "demos.reputation-tag@1.0";

		/// <summary>The tags a Reputation Profile carries (the join between a profile and a tag).</summary>
		public const string ReputationProfileTags = RegisteredNameConstants.DataSourcePrefix + "demos.reputation-profile-tag@1.0";
	}
}
