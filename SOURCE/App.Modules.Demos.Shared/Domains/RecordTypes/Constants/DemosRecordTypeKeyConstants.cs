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
		public const string CreatorProfile = "dataSource!demos.creator-profile@1.0";

		/// <summary>A Discoverer Profile: what a person discovered.</summary>
		public const string DiscovererProfile = "dataSource!demos.discoverer-profile@1.0";

		/// <summary>A Believer Profile: what a person believed or taught.</summary>
		public const string BelieverProfile = "dataSource!demos.believer-profile@1.0";

		/// <summary>A Creation: one work a Creator Profile made.</summary>
		/// <remarks>Not a Profile type: used only as the <c>EntityType</c> of its list rows, which the client routes by this key.</remarks>
		public const string Creation = "dataSource!demos.creation@1.0";

		/// <summary>A Discovery: one finding a Discoverer Profile made.</summary>
		/// <remarks>Not a Profile type: used only as the <c>EntityType</c> of its list rows, which the client routes by this key.</remarks>
		public const string Discovery = "dataSource!demos.discovery@1.0";
	}
}
