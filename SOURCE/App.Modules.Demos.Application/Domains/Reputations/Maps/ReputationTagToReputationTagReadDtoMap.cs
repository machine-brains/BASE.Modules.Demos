using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps <see cref="ReputationTag"/> to <see cref="ReputationTagReadDto"/>. Used for every tag read.</summary>
    /// <remarks>
    /// The collection title falls back to the title in the map, so a page title built from it is never empty and a client
    /// never repeats the rule. The tree itself is read through <c>ReadTreeAsync</c>, which projects its own rows.
    /// </remarks>
    public sealed class ReputationTagToReputationTagReadDtoMap : ObjectMapBase<ReputationTag, ReputationTagReadDto>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Id)
                .MapFrom(dest => dest.ParentId, src => src.ParentFK)
                .MapFrom(dest => dest.Key, src => src.Key)
                .MapFrom(dest => dest.Title, src => src.Title)
                .MapFrom(dest => dest.CollectionTitle, src => string.IsNullOrEmpty(src.CollectionTitle) ? src.Title : src.CollectionTitle)
                .MapFrom(dest => dest.Description, src => src.Description)
                .MapFrom(dest => dest.Path, src => src.Path)
                .MapFrom(dest => dest.DisplayPath, src => src.DisplayPath)
                .MapFrom(dest => dest.IsPrivateByDefault, src => src.IsPrivateByDefault)
                .MapFrom(dest => dest.Enabled, src => src.Enabled)
                .MapFrom(destination => destination.ClassificationLevelFK, source => source.ClassificationLevelFK);
        }
    }
}
