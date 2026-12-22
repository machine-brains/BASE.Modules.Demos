using App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Creators.Maps
{
    /// <summary>Maps CreationReadDto to Creation (for create/update operations). Discovered via IObjectMap scan.</summary>
    public class CreationDtoToCreationMap : ObjectMapBase<CreationReadDto, Creation>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Id)
                .MapFrom(dest => dest.ReputationProfileId, src => src.ReputationProfileId)
                .MapFrom(dest => dest.Title, src => src.Title)
                .MapFrom(dest => dest.Description, src => src.Description)
                .MapFrom(dest => dest.Year, src => src.Year)
                .MapFrom(dest => dest.CreativeMediumId, src => src.CreativeMediumId)
                .MapFrom(dest => dest.Genre, src => src.Genre)
                .MapFrom(dest => dest.Significance, src => src.Significance)
                .MapFrom(destination => destination.ClassificationLevelFK, source => source.ClassificationLevelFK);
        }
    }
}
