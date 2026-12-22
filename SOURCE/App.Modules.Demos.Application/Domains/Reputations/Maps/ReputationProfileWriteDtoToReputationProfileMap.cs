using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps <see cref="ReputationProfileWriteDto"/> to <see cref="ReputationProfile"/> for create and update.</summary>
    /// <remarks>
    /// Only what a client may supply is mapped. The media columns, audit fields and record state stay at their entity
    /// defaults (the framework sets them on save), and <c>TagIds</c> and <c>PublishedTagIds</c> are not profile columns: the service writes the tag
    /// joins itself, in the same all-or-nothing write.
    /// </remarks>
    public sealed class ReputationProfileWriteDtoToReputationProfileMap : ObjectMapBase<ReputationProfileWriteDto, ReputationProfile>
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
                .MapFrom(destination => destination.ClassificationLevelFK, source => source.ClassificationLevelFK);
        }
    }
}
