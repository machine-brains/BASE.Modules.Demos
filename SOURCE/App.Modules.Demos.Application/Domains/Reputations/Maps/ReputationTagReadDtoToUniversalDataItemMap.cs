using System.Linq.Expressions;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.ObjectMaps.Models.Summaries;
using App.Modules.Sys.Substrate.Domains.Models.Dtos;
using App.Modules.Sys.Substrate.Domains.RecordSummaries.Constants;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>
    /// Summary map (ADR-031) for <see cref="ReputationTagReadDto"/>: the "default" row for the tag picker, the tree and a
    /// page header.
    /// </summary>
    /// <remarks>
    /// Objective: one row says what a page needs to name a tag: the title is the collection wording (never empty), the
    /// description is the place in the tree ("Seekers &gt; Believers"), and the stored path travels in <c>Data</c> so a
    /// client can tell a branch from a leaf without a second request. The tag's own description travels as <c>Data["description"]</c>, which a page uses to word its header when it is addressed by this tag's key. Invariant: nothing here is private, because the
    /// tree is shared vocabulary; whether a profile uses a tag privately is a property of the join.
    /// </remarks>
    [SummaryMap(entityKey: DemosRecordTypeKeyConstants.ReputationTag, mapKey: RecordSummaryConstants.DefaultSummaryMapKey)]
    public sealed class ReputationTagReadDtoToUniversalDataItemMap : SummaryMapBase<ReputationTagReadDto>
    {
        /// <inheritdoc/>
        public override Expression<Func<ReputationTagReadDto, UniversalDataItemDto>> Projection =>
            source => new UniversalDataItemDto
            {
                Id = source.Id,
                Title = source.CollectionTitle,
                Description = source.DisplayPath,
                IconKey = DemosRecordTypeDisplayConstants.ReputationTagIconKey,
                EntityType = DemosRecordTypeKeyConstants.ReputationTag,
                Data = new Dictionary<string, object?>
                {
                    { DemosRecordSummaryConstants.TagPathDataKey, source.Path },
                    { DemosRecordSummaryConstants.IsPrivateByDefaultDataKey, source.IsPrivateByDefault },
                    { DemosRecordSummaryConstants.DescriptionDataKey, source.Description },
                },
                Tags = new List<UniversalTagDto>(),
            };
    }
}
