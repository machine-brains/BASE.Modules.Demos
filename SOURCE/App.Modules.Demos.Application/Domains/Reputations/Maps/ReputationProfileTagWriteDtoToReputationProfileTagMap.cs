using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps <see cref="ReputationProfileTagWriteDto"/> to the <see cref="ReputationProfileTag"/> join for create and update.</summary>
    /// <remarks>
    /// Only the two ends (by id) and the join's own fact are mapped. The ends' navigations are never mapped, so a join can
    /// never change either end's data; audit fields and record state stay at their entity defaults.
    /// </remarks>
    public sealed class ReputationProfileTagWriteDtoToReputationProfileTagMap : ObjectMapBase<ReputationProfileTagWriteDto, ReputationProfileTag>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Id)
                .MapFrom(dest => dest.ReputationProfileFK, src => src.ReputationProfileFK)
                .MapFrom(dest => dest.ReputationTagFK, src => src.ReputationTagFK)
                .MapFrom(dest => dest.IsPublished, src => src.IsPublished);
        }
    }
}
