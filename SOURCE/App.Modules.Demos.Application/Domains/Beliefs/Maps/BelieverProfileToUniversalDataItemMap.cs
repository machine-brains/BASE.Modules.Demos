using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Beliefs.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Beliefs.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="BelieverProfileReadDto"/>: the "default" card for a
    /// Believer Profile in search results and in a Persona's Profiles list.
    /// </summary>
    /// <remarks>
    /// The person's name is the profile title and the profile description is the card text.
    /// Icon and <c>EntityType</c> come from the Demos record-type constants, so a click opens the
    /// Believer Profile Read Player on the client (<c>demos.believer-profile</c> is declared there with the same value).
    /// The era, tradition and nationality are the <c>Data</c> facts (keys in
    /// <c>DemosRecordSummaryConstants</c>), the same facts the client's list rows showed before
    /// the server built them (owner decision F18). <c>ImageUrl</c> stays null: the DTO carries
    /// only <c>MediaContentId</c>, and the server has no established id-to-URL resolution yet
    /// (ADR-031 §2.1); the media id is machine data and never a <c>Data</c> fact.
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.BelieverProfile, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class BelieverProfileToUniversalDataItemMap : SummaryMapBase<BelieverProfileReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<BelieverProfileReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                IconKey = DemosRecordTypeDisplayConstants.BelieverProfileIconKey,
                EntityType = DemosRecordTypeKeyConstants.BelieverProfile,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.EraFromDataKey, source.EraFrom },
                    { DemosRecordSummaryConstants.EraToDataKey, source.EraTo },
                    { DemosRecordSummaryConstants.TraditionNameDataKey, source.TraditionName },
                    { DemosRecordSummaryConstants.NationalityDataKey, source.Nationality },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
