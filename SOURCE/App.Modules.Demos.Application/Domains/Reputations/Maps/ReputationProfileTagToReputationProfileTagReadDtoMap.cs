using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps the <see cref="ReputationProfileTag"/> join to <see cref="ReputationProfileTagReadDto"/>.</summary>
    /// <remarks>
    /// The tag's title and path are read from the navigation's scalar properties. In a <c>ProjectTo</c> query this becomes
    /// a join in the same SQL statement, so a list of joins arrives titled. The null guard keeps the map valid in memory
    /// after a create, when the navigation is not loaded; the service re-reads through the query path when it needs it.
    /// </remarks>
    public sealed class ReputationProfileTagToReputationProfileTagReadDtoMap : ObjectMapBase<ReputationProfileTag, ReputationProfileTagReadDto>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Id)
                .MapFrom(dest => dest.ReputationProfileFK, src => src.ReputationProfileFK)
                .MapFrom(dest => dest.ReputationTagFK, src => src.ReputationTagFK)
                .MapFrom(dest => dest.IsPublished, src => src.IsPublished)
                .MapFrom(dest => dest.TagTitle, src => src.ReputationTag != null ? src.ReputationTag.Title : string.Empty)
                .MapFrom(dest => dest.TagPath, src => src.ReputationTag != null ? src.ReputationTag.DisplayPath : string.Empty)
                .MapFrom(dest => dest.IsPrivateByDefault, src => src.ReputationTag != null && src.ReputationTag.IsPrivateByDefault);
        }
    }
}
