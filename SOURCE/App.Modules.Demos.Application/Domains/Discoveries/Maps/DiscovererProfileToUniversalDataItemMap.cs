using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Discoveries.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="DiscovererProfileReadDto"/>: the "default" card for a
    /// Discoverer Profile in search results and in a Persona's Profiles list.
    /// </summary>
    /// <remarks>
    /// The person's name is the profile title and the profile description is the card text.
    /// Icon and <c>EntityType</c> come from the Demos record-type constants, so a click opens the
    /// Discoverer Profile Read Player on the client (<c>demos.discoverer-profile</c> is declared there with the same value).
    /// The era, field of study and nationality are the <c>Data</c> facts (keys in
    /// <c>DemosRecordSummaryConstants</c>), the same facts the client's list rows showed before
    /// the server built them (owner decision F18). <c>ImageUrl</c> stays null: the DTO carries
    /// only <c>MediaContentId</c>, and the server has no established id-to-URL resolution yet
    /// (ADR-031 §2.1); the media id is machine data and never a <c>Data</c> fact.
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.DiscovererProfile, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class DiscovererProfileToUniversalDataItemMap : SummaryMapBase<DiscovererProfileReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<DiscovererProfileReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                IconKey = DemosRecordTypeDisplayConstants.DiscovererProfileIconKey,
                EntityType = DemosRecordTypeKeyConstants.DiscovererProfile,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.EraFromDataKey, source.EraFrom },
                    { DemosRecordSummaryConstants.EraToDataKey, source.EraTo },
                    { DemosRecordSummaryConstants.FieldOfStudyDataKey, source.FieldOfStudy },
                    { DemosRecordSummaryConstants.NationalityDataKey, source.Nationality },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
