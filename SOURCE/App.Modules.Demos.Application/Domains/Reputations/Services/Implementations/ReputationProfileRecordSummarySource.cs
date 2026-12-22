using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Services.Implementations;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <summary>Record summary source for Reputation Profiles (<c>demos.reputation-profile</c>): one person's reputation story.</summary>
    /// <remarks>
    /// <para>
    /// Objective: Sys lists that mix record types (a Persona's Profiles, Universal Search) get the same governed card for a
    /// Reputation Profile as the Demos API gives, replacing the three cards the Creator, Discoverer and Believer profiles had.
    /// </para>
    /// <para>
    /// Constellation: <c>Sys list or search -&gt; IRecordSummarySourceRegistry -&gt; this -&gt; IReputationProfileApplicationService
    /// (QuerySummariesByIds) -&gt; the default summary map</c>. Invariant: a summary never carries a tag. The default summary map
    /// (<c>ReputationProfileReadDtoToUniversalDataItemMap</c>) projects title, story, era and nationality and leaves the tags
    /// list empty, and the profile service's own query is built from the access policy, so a private tag a caller may not see
    /// can reach neither the card nor a search over it (plan non-negotiable, decision D12: tag names are not searched).
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileRecordSummarySource : ReadServiceRecordSummarySourceBase<ReputationProfileReadDto>
    {
        /// <summary>Initialises the source over the Reputation Profile application service.</summary>
        /// <param name="profiles">The Reputation Profile application service.</param>
        public ReputationProfileRecordSummarySource(IReputationProfileApplicationService profiles)
            : base(profiles)
        {
        }

        /// <inheritdoc />
        public override string TypeKey => DemosRecordTypeKeyConstants.ReputationProfile;

        /// <inheritdoc />
        public override string SourceKey => DemosDataSourceKeyConstants.ReputationProfiles;

        /// <inheritdoc />
        public override string Title => DemosRecordTypeDisplayConstants.ReputationProfileTitle;

        /// <inheritdoc />
        public override string IconKey => DemosRecordTypeDisplayConstants.ReputationProfileIconKey;

        /// <inheritdoc />
        public override Type RecordEntityType => typeof(ReputationProfile);
    }
}
