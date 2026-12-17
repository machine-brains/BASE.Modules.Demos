using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="ReputationProfileReadDto"/>: the "default" card for a Reputation Profile in
    /// lists, search results and a Persona's Profiles.
    /// </summary>
    /// <remarks>
    /// The person's name is the title and the story is the card text. The era and nationality are the <c>Data</c> facts
    /// (keys in <c>DemosRecordSummaryConstants</c>). <c>Tags</c> stays empty on purpose: a card is a list row, and what
    /// tags a caller may see belongs to the profile's own read, so a summary can never reveal a private tag.
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.ReputationProfile, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class ReputationProfileReadDtoToUniversalDataItemMap : SummaryMapBase<ReputationProfileReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<ReputationProfileReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                IconKey = DemosRecordTypeDisplayConstants.ReputationProfileIconKey,
                EntityType = DemosRecordTypeKeyConstants.ReputationProfile,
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
