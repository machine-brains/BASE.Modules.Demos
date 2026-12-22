using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="ReputationProfileTagReadDto"/>: the "default" row for a profile's list of tags.
    /// </summary>
    /// <remarks>
    /// Objective: a profile's Tags section lists its joins through the one broker like any child list, so each row says
    /// which tag it is (the title), where the tag sits in the tree (the description) and whether the person shows it
    /// (<c>isPublished</c> in <c>Data</c>). Constellation: the list is read through the join application service's
    /// <c>Query</c>, which already hides assignments the caller may not see, so this map can never reveal a private tag.
    /// Invariant: the row's id is the join's id, so a toggle edits the join and not the tag. Whether the tag starts private is a
    /// property of the tag (its own summary says it), never of a profile's row, so it is not repeated here.
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.ReputationProfileTag, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class ReputationProfileTagReadDtoToUniversalDataItemMap : SummaryMapBase<ReputationProfileTagReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<ReputationProfileTagReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.TagTitle,
                Description = source.TagPath,
                IconKey = DemosRecordTypeDisplayConstants.ReputationTagIconKey,
                EntityType = DemosRecordTypeKeyConstants.ReputationProfileTag,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.IsPublishedDataKey, source.IsPublished },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
