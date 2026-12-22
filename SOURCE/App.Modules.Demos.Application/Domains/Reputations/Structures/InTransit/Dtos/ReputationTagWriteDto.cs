using App.Modules.Sys.Substrate.Domains.Records.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Write DTO for a Reputation Tag. Used to add a sub-tag and, by an administrator, to rename or move one.</summary>
    /// <remarks>
    /// <para>
    /// Invariant: the stored path, the display path and the private-by-default flag are never supplied: the application
    /// service works them out from the parent, so they cannot disagree with the tree. A top tag (no parent) cannot be
    /// created through this DTO; the six top tags are seeded.
    /// </para>
    /// </remarks>
    public class ReputationTagWriteDto : IHasGuidId, IAggregateRootDto
    {
        /// <summary>The classification level; when adding, none means the default of the record type.</summary>
        public Guid? ClassificationLevelFK { get; set; }

        /// <summary>Gets or sets the unique identifier; empty on create.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the parent tag's id; required.</summary>
        public Guid? ParentId { get; set; }

        /// <summary>Gets or sets the stable key; on create, left empty to derive it from the title. Ignored on update.</summary>
        public string? Key { get; set; }

        /// <summary>Gets or sets the title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the plural wording; null uses the title.</summary>
        public string? CollectionTitle { get; set; }

        /// <summary>Gets or sets the short explanation of the tag.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets whether the tag may be chosen.</summary>
        public bool Enabled { get; set; } = true;
    }
}
