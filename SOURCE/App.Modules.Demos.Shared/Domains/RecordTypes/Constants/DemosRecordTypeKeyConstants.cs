using App.Modules.Sys.Substrate.Domains.RegisteredNames.Constants;
namespace App.Modules.Demos.Shared.Domains.RecordTypes.Constants
{
	/// <summary>Record-type keys for the Demos profiles and contributions that appear in lists.</summary>
	/// <remarks>
	/// <para>
	/// One key per record type, shared by the summary rows' <c>EntityType</c>, the record
	/// summary source's <c>TypeKey</c> and the Persona Profile link table. The client
	/// declares the same values (<c>demos.creator-profile</c> and the rest), which is how a
	/// click on a Profile row opens the right Read Player.
	/// </para>
	/// <para>
	/// Further Profile types (Health, Education, CV) will live in their own modules with
	/// their own keys; none is defined here.
	/// </para>
	/// </remarks>
	public static class DemosRecordTypeKeyConstants
	{
		/// <summary>A Creator Profile: what a person made.</summary>
		public const string CreatorProfile = RegisteredNameConstants.RecordTypePrefix + "demos.creator-profile@1.0";

		/// <summary>A Discoverer Profile: what a person discovered.</summary>
		public const string DiscovererProfile = RegisteredNameConstants.RecordTypePrefix + "demos.discoverer-profile@1.0";

		/// <summary>A Believer Profile: what a person believed or taught.</summary>
		public const string BelieverProfile = RegisteredNameConstants.RecordTypePrefix + "demos.believer-profile@1.0";

		/// <summary>A Creation: one work a Creator Profile made.</summary>
		/// <remarks>Not a Profile type: used only as the <c>EntityType</c> of its list rows, which the client routes by this key.</remarks>
		public const string Creation = RegisteredNameConstants.RecordTypePrefix + "demos.creation@1.0";

		/// <summary>A Discovery: one finding a Discoverer Profile made.</summary>
		/// <remarks>Not a Profile type: used only as the <c>EntityType</c> of its list rows, which the client routes by this key.</remarks>
		public const string Discovery = RegisteredNameConstants.RecordTypePrefix + "demos.discovery@1.0";

		/// <summary>A Reputation Profile: one person's reputation story, with one or more tags.</summary>
		/// <remarks>Replaces the Creator, Discoverer and Believer profile types (Reputation Profile plan).</remarks>
		public const string ReputationProfile = RegisteredNameConstants.RecordTypePrefix + "demos.reputation-profile@1.0";

		/// <summary>A Reputation Tag: one node of the tree a Reputation Profile is tagged from (Creators, Seekers, Stoics).</summary>
		public const string ReputationTag = RegisteredNameConstants.RecordTypePrefix + "demos.reputation-tag@1.0";
	}
}
