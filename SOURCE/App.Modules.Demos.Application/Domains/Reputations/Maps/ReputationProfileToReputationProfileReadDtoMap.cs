using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps a bare <see cref="ReputationProfile"/> to <see cref="ReputationProfileReadDto"/>, with no tags.</summary>
    /// <remarks>
    /// Objective: the inherited CRUST plumbing maps a tracked entity after a write. The reads the API serves never use this
    /// map (they go through the source map, which carries the visible tags); the service reads back by query after a write
    /// so the reply shows what the caller is allowed to see.
    /// </remarks>
    public sealed class ReputationProfileToReputationProfileReadDtoMap : ObjectMapBase<ReputationProfile, ReputationProfileReadDto>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Id)
                .MapFrom(dest => dest.Title, src => src.Title)
                .MapFrom(dest => dest.Description, src => src.Description)
                .MapFrom(dest => dest.EraFrom, src => src.EraFrom)
                .MapFrom(dest => dest.EraTo, src => src.EraTo)
                .MapFrom(dest => dest.Nationality, src => src.Nationality)
                .MapFrom(dest => dest.MediaContentId, src => src.MediaContentFK)
                .MapFrom(dest => dest.Tags, src => new List<ReputationProfileTagSummaryDto>())
                .MapFrom(destination => destination.ClassificationLevelFK, source => source.ClassificationLevelFK);
        }
    }
}
