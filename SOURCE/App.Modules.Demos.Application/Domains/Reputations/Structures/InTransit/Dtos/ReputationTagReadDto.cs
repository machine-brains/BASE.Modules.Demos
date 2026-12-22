using App.Modules.Sys.Substrate.Domains.Records.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Read DTO for a Reputation Tag, returned by the list, the tree and the tag picker.</summary>
    /// <remarks>
    /// <see cref="CollectionTitle"/> is never empty: the plural wording falls back to <see cref="Title"/>, so a page title
    /// built from it always has words. <see cref="Path"/> is the stored key path used for branch filtering;
    /// <see cref="DisplayPath"/> is the same place written in titles for people.
    /// </remarks>
    public class ReputationTagReadDto : IHasGuidId, IAggregateRootDto
    {
        /// <summary>The classification level; when adding, none means the default of the record type.</summary>
        public Guid? ClassificationLevelFK { get; set; }

        /// <summary>Gets or sets the unique identifier.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the parent tag's id; null for a top tag.</summary>
        public Guid? ParentId { get; set; }

        /// <summary>Gets or sets the stable key.</summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>Gets or sets the singular or general title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the plural wording used as a page title; the title when none was set.</summary>
        public string CollectionTitle { get; set; } = string.Empty;

        /// <summary>Gets or sets the short explanation of the tag.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets the stored key path from the top down (for example <c>/seekers/believers/</c>).</summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>Gets or sets the place in the tree written in titles (for example "Seekers &gt; Believers").</summary>
        public string DisplayPath { get; set; } = string.Empty;

        /// <summary>Gets or sets whether a profile's use of this tag starts private.</summary>
        public bool IsPrivateByDefault { get; set; }

        /// <summary>Gets or sets whether the tag may be chosen.</summary>
        public bool Enabled { get; set; }
    }
}
