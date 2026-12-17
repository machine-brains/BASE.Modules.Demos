using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Write DTO for one profile-and-tag join. Used to tag a profile and to publish or hide the tag.</summary>
    /// <remarks>The ends are chosen by id; their shapes are never supplied by a client. Only the profile's editors may write a join.</remarks>
    public class ReputationProfileTagWriteDto : IHasGuidId
    {
        /// <summary>Gets or sets the join's own identifier; empty on create.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the profile end.</summary>
        public Guid ReputationProfileFK { get; set; }

        /// <summary>Gets or sets the tag end.</summary>
        public Guid ReputationTagFK { get; set; }

        /// <summary>Gets or sets whether the person chose to show the tag to everyone.</summary>
        public bool IsPublished { get; set; }
    }
}
