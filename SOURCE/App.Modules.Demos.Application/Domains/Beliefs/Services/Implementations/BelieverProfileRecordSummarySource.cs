using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Believers.Services;
using App.Modules.Demos.Domain.Domains.Beliefs.Models;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Services.Implementations;

namespace App.Modules.Demos.Application.Domains.Beliefs.Services.Implementations
{
    /// <summary>Record summary source for Believer Profiles (<c>demos.believer-profile</c>): what a historical person believed or taught.</summary>
    /// <remarks>
    /// Reads through <see cref="IBelieverProfileApplicationService"/> with the <c>default</c> summary map
    /// (<c>BelieverProfileToUniversalDataItemMap</c>), so Sys lists (a Persona's Profiles, Universal
    /// Search) get the same governed card as the Demos API. Demos profiles are global historical demo
    /// data (share-exempt), and the Demos client sources stay non-production (Persona Profile plan F13).
    /// </remarks>
    public sealed class BelieverProfileRecordSummarySource : ReadServiceRecordSummarySourceBase<BelieverProfileReadDto>
    {
        /// <summary>Initialises the source over the Believer Profile application service.</summary>
        /// <param name="profiles">The Believer Profile application service.</param>
        public BelieverProfileRecordSummarySource(IBelieverProfileApplicationService profiles)
            : base(profiles)
        {
        }

        /// <inheritdoc />
        public override string TypeKey => DemosRecordTypeKeyConstants.BelieverProfile;

        /// <inheritdoc />
        public override string SourceKey => DemosDataSourceKeyConstants.BelieverProfiles;

        /// <inheritdoc />
        public override string Title => DemosRecordTypeDisplayConstants.BelieverProfileTitle;

        /// <inheritdoc />
        public override string IconKey => DemosRecordTypeDisplayConstants.BelieverProfileIconKey;

        /// <inheritdoc />
        public override Type RecordEntityType => typeof(BelieverProfile);
    }
}
