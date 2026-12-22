using App.Modules.Sys.Substrate.Domains.Records.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Write DTO for a Reputation Profile. Used for create and update.</summary>
    /// <remarks>
    /// <para>
    /// Objective: one save writes the profile and the set of tags it carries, all or nothing.
    /// </para>
    /// <para>
    /// Invariant: <see cref="TagIds"/> is the whole set the profile should carry. <c>null</c> leaves the tags as they are
    /// (an update that only changes the story); an empty list removes them all. <see cref="PublishedTagIds"/> says which of those
    /// tags the person shows to everyone: <c>null</c> leaves every assignment as it is (a new one starts private), a list sets each
    /// carried tag shown or private to match it.
    /// </para>
    /// </remarks>
    public class ReputationProfileWriteDto : IHasGuidId, IAggregateRootDto
    {
        /// <summary>The classification level; when adding, none means the default of the record type.</summary>
        public Guid? ClassificationLevelFK { get; set; }

        /// <summary>Gets or sets the unique identifier; empty on create unless the caller supplies one.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the display title (the person's name).</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the person's story, written as Markdown.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets the approximate start year of the active era. Negative means BCE.</summary>
        public int? EraFrom { get; set; }

        /// <summary>Gets or sets the approximate end year of the active era. Negative means BCE.</summary>
        public int? EraTo { get; set; }

        /// <summary>Gets or sets the nationality or cultural origin.</summary>
        public string? Nationality { get; set; }

        /// <summary>Gets or sets the ids of the tags the profile should carry; <c>null</c> leaves them unchanged.</summary>
        public IReadOnlyList<Guid>? TagIds { get; set; }

        /// <summary>Gets or sets the ids of the carried tags shown to everyone; <c>null</c> leaves every assignment as it is.</summary>
        public IReadOnlyList<Guid>? PublishedTagIds { get; set; }
    }
}
