using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Application.Domains.Creators.Services;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Services.Implementations;

namespace App.Modules.Demos.Application.Domains.Creations.Services.Implementations
{
    /// <summary>Record summary source for Creator Profiles (<c>demos.creator-profile</c>): what a historical person made.</summary>
    /// <remarks>
    /// Reads through <see cref="ICreatorProfileApplicationService"/> with the <c>default</c> summary map
    /// (<c>CreatorProfileToUniversalDataItemMap</c>), so Sys lists (a Persona's Profiles, Universal
    /// Search) get the same governed card as the Demos API. Demos profiles are global historical demo
    /// data (share-exempt), and the Demos client sources stay non-production (Persona Profile plan F13).
    /// </remarks>
    public sealed class CreatorProfileRecordSummarySource : ReadServiceRecordSummarySourceBase<CreatorProfileReadDto>
    {
        /// <summary>Initialises the source over the Creator Profile application service.</summary>
        /// <param name="profiles">The Creator Profile application service.</param>
        public CreatorProfileRecordSummarySource(ICreatorProfileApplicationService profiles)
            : base(profiles)
        {
        }

        /// <inheritdoc />
        public override string TypeKey => DemosRecordTypeKeyConstants.CreatorProfile;

        /// <inheritdoc />
        public override string SourceKey => DemosDataSourceKeyConstants.CreatorProfiles;

        /// <inheritdoc />
        public override string Title => DemosRecordTypeDisplayConstants.CreatorProfileTitle;

        /// <inheritdoc />
        public override string IconKey => DemosRecordTypeDisplayConstants.CreatorProfileIconKey;

        /// <inheritdoc />
        public override Type RecordEntityType => typeof(CreatorProfile);
    }
}
