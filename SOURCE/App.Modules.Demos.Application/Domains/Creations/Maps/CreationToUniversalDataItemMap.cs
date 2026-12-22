using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Creations.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="CreationReadDto"/>: the <c>default</c> list row for
    /// a Creation, served by <c>GET {endpoint}/summaries/default</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: the server builds every list row (owner decision F18). Without this map the
    /// structural default would stamp <c>EntityType</c> with the DTO class name, and the client,
    /// which routes rows by record-type key, could not open the row.
    /// </para>
    /// <para>
    /// Constellation: <c>CreationsController</c> → read query → this projection →
    /// <see cref="UniversalDataItemDto"/> with <c>EntityType = demos.creation</c>
    /// (<see cref="DemosRecordTypeKeyConstants.Creation"/>), which the client's Demos broker for
    /// Creations declares. Title and description are the creation's own; nationality is the one
    /// <c>Data</c> fact (key in <see cref="DemosRecordSummaryConstants"/>).
    /// </para>
    /// <para>
    /// Invariant: <c>CreativeMediumId</c> and <c>ReputationProfileId</c> are foreign keys, machine
    /// data that never goes in <c>Data</c> (Social plan 6.9). <c>ImageUrl</c> stays null: a
    /// Creation carries no media reference.
    /// </para>
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.Creation, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class CreationToUniversalDataItemMap : SummaryMapBase<CreationReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<CreationReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                EntityType = DemosRecordTypeKeyConstants.Creation,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.NationalityDataKey, source.Nationality },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
