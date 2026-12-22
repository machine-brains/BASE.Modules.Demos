using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Discoveries.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Discoveries.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="DiscoveryReadDto"/>: the <c>default</c> list row for
    /// a Discovery, served by <c>GET {endpoint}/summaries/default</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: the server builds every list row (owner decision F18). Without this map the
    /// structural default would stamp <c>EntityType</c> with the DTO class name, and the client,
    /// which routes rows by record-type key, could not open the row.
    /// </para>
    /// <para>
    /// Constellation: <c>DiscoveriesController</c> → read query → this projection →
    /// <see cref="UniversalDataItemDto"/> with <c>EntityType = demos.discovery</c>
    /// (<see cref="DemosRecordTypeKeyConstants.Discovery"/>), which the client's Demos broker for
    /// Discoveries declares. Title and description are the discovery's own.
    /// </para>
    /// <para>
    /// Invariant: no <c>Data</c> facts. The client's former rows offered field of study,
    /// nationality, tradition and creative medium, none of which a Discovery has;
    /// <c>ReputationProfileId</c> is a foreign key, machine data (Social plan 6.9).
    /// <c>ImageUrl</c> stays null: a Discovery carries no media reference.
    /// </para>
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.Discovery, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class DiscoveryToUniversalDataItemMap : SummaryMapBase<DiscoveryReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<DiscoveryReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                EntityType = DemosRecordTypeKeyConstants.Discovery,
                Data = new Dictionary<string, object?>(),
                Tags = new List<UniversalTagDto>(),
            };
    }
}
