using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Discoverers.Services;
using App.Modules.Demos.Domain.Domains.Discoverers.Structures.AtRest;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Services.Implementations;

namespace App.Modules.Demos.Application.Domains.Discoveries.Services.Implementations
{
    /// <summary>Record summary source for Discoverer Profiles (<c>demos.discoverer-profile</c>): what a historical person discovered.</summary>
    /// <remarks>
    /// Reads through <see cref="IDiscovererProfileApplicationService"/> with the <c>default</c> summary map
    /// (<c>DiscovererProfileToUniversalDataItemMap</c>), so Sys lists (a Persona's Profiles, Universal
    /// Search) get the same governed card as the Demos API. Demos profiles are global historical demo
    /// data (share-exempt), and the Demos client sources stay non-production (Persona Profile plan F13).
    /// </remarks>
    public sealed class DiscovererProfileRecordSummarySource : ReadServiceRecordSummarySourceBase<DiscovererProfileReadDto>
    {
        /// <summary>Initialises the source over the Discoverer Profile application service.</summary>
        /// <param name="profiles">The Discoverer Profile application service.</param>
        public DiscovererProfileRecordSummarySource(IDiscovererProfileApplicationService profiles)
            : base(profiles)
        {
        }

        /// <inheritdoc />
        public override string TypeKey => DemosRecordTypeKeyConstants.DiscovererProfile;

        /// <inheritdoc />
        public override string SourceKey => DemosDataSourceKeyConstants.DiscovererProfiles;

        /// <inheritdoc />
        public override string Title => DemosRecordTypeDisplayConstants.DiscovererProfileTitle;

        /// <inheritdoc />
        public override string IconKey => DemosRecordTypeDisplayConstants.DiscovererProfileIconKey;

        /// <inheritdoc />
        public override Type RecordEntityType => typeof(DiscovererProfile);
    }
}
