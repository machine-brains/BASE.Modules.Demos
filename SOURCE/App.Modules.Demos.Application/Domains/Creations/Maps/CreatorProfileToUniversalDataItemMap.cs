using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Creations.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="CreatorProfileReadDto"/>: the "default" card for a
    /// Creator Profile in search results and in a Persona's Profiles list.
    /// </summary>
    /// <remarks>
    /// The person's name is the profile title and the profile description is the card text.
    /// Icon and <c>EntityType</c> come from the Demos record-type constants, so a click opens the
    /// Creator Profile Read Player on the client (<c>demos.creator-profile</c> is declared there with the same value).
    /// The era and nationality are the <c>Data</c> facts (keys in
    /// <c>DemosRecordSummaryConstants</c>), as the client's list rows showed them before the
    /// server built them (owner decision F18). <c>CreativeMediumId</c> is a foreign key, machine
    /// data that never goes in <c>Data</c>; showing the medium needs its title on the read DTO.
    /// <c>ImageUrl</c> stays null: the DTO carries only <c>MediaContentId</c>, and the server has
    /// no established id-to-URL resolution yet (ADR-031 §2.1).
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.CreatorProfile, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class CreatorProfileToUniversalDataItemMap : SummaryMapBase<CreatorProfileReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<CreatorProfileReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                IconKey = DemosRecordTypeDisplayConstants.CreatorProfileIconKey,
                EntityType = DemosRecordTypeKeyConstants.CreatorProfile,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.EraFromDataKey, source.EraFrom },
                    { DemosRecordSummaryConstants.EraToDataKey, source.EraTo },
                    { DemosRecordSummaryConstants.NationalityDataKey, source.Nationality },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
