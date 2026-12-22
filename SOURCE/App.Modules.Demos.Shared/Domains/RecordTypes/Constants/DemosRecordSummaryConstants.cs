namespace App.Modules.Demos.Shared.Domains.RecordTypes.Constants
{
	/// <summary>The <c>Data</c> keys the Demos summary maps put on a record row.</summary>
	/// <remarks>
	/// <para>
	/// Objective: the Demos <c>default</c> summary maps (the three profile maps,
	/// <c>CreationToUniversalDataItemMap</c> and <c>DiscoveryToUniversalDataItemMap</c>) name each
	/// row fact once, here, instead of repeating literals per map. Same shape as Social's
	/// <c>SocialRecordSummaryConstants</c>.
	/// </para>
	/// <para>
	/// Invariant (Social remediation plan 6.9): <c>UniversalDataItemDto.Data</c> holds display
	/// facts only, because the client renders every entry as a labelled fact. Foreign keys (for
	/// example <c>CreativeMediumId</c>) and media ids never go in <c>Data</c>. Data keys are also
	/// the client's label resource suffixes (<c>BASE.RECORD_SUMMARY.DATA.*</c>), so renaming one
	/// needs its resource renamed too.
	/// </para>
	/// </remarks>
	public static class DemosRecordSummaryConstants
	{
		/// <summary>Data key: the first year of the person's era (negative = BCE).</summary>
		public const string EraFromDataKey = "eraFrom";

		/// <summary>Data key: the last year of the person's era (negative = BCE).</summary>
		public const string EraToDataKey = "eraTo";

		/// <summary>Data key: nationality or cultural origin.</summary>
		public const string NationalityDataKey = "nationality";

		/// <summary>Data key: the tag path a Reputation Tag sits at, such as "Seekers &gt; Believers".</summary>
		public const string TagPathDataKey = "tagPath";

		/// <summary>Data key: whether a Reputation Tag is private to the profile's owner until published.</summary>
		public const string IsPrivateByDefaultDataKey = "isPrivateByDefault";

		/// <summary>The <c>Data</c> key that says whether the person shows a tag assignment to everyone.</summary>
		public const string IsPublishedDataKey = "isPublished";

		/// <summary>Data key: the record's own description, for a row whose <c>Description</c> says something else (a tag row's says where it sits in the tree).</summary>
		public const string DescriptionDataKey = "description";
	}
}
