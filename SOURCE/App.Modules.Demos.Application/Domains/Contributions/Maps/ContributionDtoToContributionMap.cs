using App.Modules.Demos.Application.Domains.Contributions.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Contributions.Structures.AtRest.Entities;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Contributions.Maps
{
    /// <summary>Maps ContributionReadDto to Contribution (for create/update operations). Discovered via IObjectMap scan.</summary>
    public class ContributionDtoToContributionMap : ObjectMapBase<ContributionReadDto, Contribution>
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
                .MapFrom(dest => dest.TraditionName, src => src.TraditionName)
                .MapFrom(dest => dest.Significance, src => src.Significance)
                .MapFrom(destination => destination.ClassificationLevelFK, source => source.ClassificationLevelFK);
        }
    }
}
