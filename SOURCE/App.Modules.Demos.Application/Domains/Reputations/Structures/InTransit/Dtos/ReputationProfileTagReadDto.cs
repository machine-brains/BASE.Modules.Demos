using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Read DTO for one profile-and-tag join, already titled by the tag it points at.</summary>
    /// <remarks>
    /// A list of joins arrives titled from one request (the same shape as the Template join). Typical read:
    /// <c>?$filter=ReputationProfileFK eq {id}</c> lists one profile's visible tags.
    /// </remarks>
    public class ReputationProfileTagReadDto : IHasGuidId
    {
        /// <summary>Gets or sets the join's own identifier.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the profile end.</summary>
        public Guid ReputationProfileFK { get; set; }

        /// <summary>Gets or sets the tag end.</summary>
        public Guid ReputationTagFK { get; set; }

        /// <summary>Gets or sets whether the person chose to show the tag to everyone.</summary>
        public bool IsPublished { get; set; }

        /// <summary>Gets or sets the tag's title.</summary>
        public string TagTitle { get; set; } = string.Empty;

        /// <summary>Gets or sets the tag's place in the tree written in titles.</summary>
        public string TagPath { get; set; } = string.Empty;

        /// <summary>Gets or sets whether the tag starts private.</summary>
        public bool IsPrivateByDefault { get; set; }
    }
}
