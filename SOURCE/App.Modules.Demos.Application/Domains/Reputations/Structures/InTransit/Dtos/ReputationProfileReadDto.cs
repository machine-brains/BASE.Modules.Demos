using App.Modules.Sys.Substrate.Domains.Records.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Structures.InTransit.Dtos
{
    /// <summary>Read DTO for a Reputation Profile, returned by the API and used by the Read Player.</summary>
    /// <remarks>
    /// A standalone type: it repeats the write fields instead of inheriting them, because a read shape that derives from a
    /// write shape breaks OData (Persona Profile plan E3). It carries the tags the caller may see, never the whole set.
    /// </remarks>
    public class ReputationProfileReadDto : IHasGuidId, IAggregateRootDto
    {
        /// <summary>The classification level; when adding, none means the default of the record type.</summary>
        public Guid? ClassificationLevelFK { get; set; }

        /// <summary>Gets or sets the unique identifier.</summary>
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

        /// <summary>Gets or sets the authorised media content identity of the portrait.</summary>
        public Guid? MediaContentId { get; set; }

        /// <summary>Gets or sets the tags the caller may see on this profile.</summary>
        public IReadOnlyList<ReputationProfileTagSummaryDto> Tags { get; set; } = Array.Empty<ReputationProfileTagSummaryDto>();
    }
}
