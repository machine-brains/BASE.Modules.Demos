using App.Modules.Demos.Application.Domains.Reputations.Models;
using App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos;
using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;

namespace App.Modules.Demos.Application.Domains.Reputations.Maps
{
    /// <summary>Maps a profile with its visible tag assignments to <see cref="ReputationProfileReadDto"/>. Used for every read.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the one read shape of a Reputation Profile, with the tags the caller may see. Constellation:
    /// <c>ReputationProfileApplicationService.Project -&gt; this map</c>; the assignments were already narrowed by the access
    /// policy, so this map never decides visibility.
    /// </para>
    /// <para>
    /// In a <c>ProjectTo</c> query the tag title and path become a join in the same SQL statement. The null guards keep the
    /// same map valid in memory (the navigation is then not loaded and the title is empty).
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileSourceToReputationProfileReadDtoMap : ObjectMapBase<ReputationProfileSource, ReputationProfileReadDto>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.Id, src => src.Profile.Id)
                .MapFrom(dest => dest.Title, src => src.Profile.Title)
                .MapFrom(dest => dest.Description, src => src.Profile.Description)
                .MapFrom(dest => dest.EraFrom, src => src.Profile.EraFrom)
                .MapFrom(dest => dest.EraTo, src => src.Profile.EraTo)
                .MapFrom(dest => dest.Nationality, src => src.Profile.Nationality)
                .MapFrom(dest => dest.MediaContentId, src => src.Profile.MediaContentFK)
                .MapFrom(dest => dest.Tags, src => src.Assignments
                    .Select(assignment => new ReputationProfileTagSummaryDto
                    {
                        Id = assignment.ReputationTagFK,
                        Title = assignment.ReputationTag != null ? assignment.ReputationTag.Title : string.Empty,
                        Path = assignment.ReputationTag != null ? assignment.ReputationTag.DisplayPath : string.Empty,
                        IsPublished = assignment.IsPublished,
                        IsPrivateByDefault = assignment.ReputationTag != null && assignment.ReputationTag.IsPrivateByDefault,
                    })
                    .ToList());
        }
    }
}
