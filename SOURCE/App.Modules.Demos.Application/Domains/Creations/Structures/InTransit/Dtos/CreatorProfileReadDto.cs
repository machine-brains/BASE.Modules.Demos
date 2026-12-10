using App.Modules.Sys.Shared.Domains.Persistence.Models;

namespace App.Modules.Demos.Application.Domains.Creations.Structures.InTransit.Dtos
{
    /// <summary>
    /// Read DTO for <c>CreatorProfile</c>, returned by the API and used by the Read Player.
    /// </summary>
    /// <remarks>
    /// A standalone type: it repeats the CreatorProfileWriteDto fields instead of inheriting
    /// them, because a read shape that derives from a write shape breaks OData (Persona Profile
    /// plan E3). The profile no longer carries a person id; the people it refers to are its
    /// Persona links in Sys (<c>PersonaProfileLink</c>), listed from either end.
    /// </remarks>
    public class CreatorProfileReadDto : IHasGuidId
    {
        /// <summary>Unique identifier.</summary>
        public Guid Id { get; set; }

        /// <summary>Display title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Optional description.</summary>
        public string? Description { get; set; }

        /// <summary>Approximate start year of active era. Negative = BCE.</summary>
        public int? EraFrom { get; set; }

        /// <summary>Approximate end year of active era. Negative = BCE.</summary>
        public int? EraTo { get; set; }

        /// <summary>FK to the CreativeMediumReferenceData record identifying the primary creative medium.</summary>
        public Guid CreativeMediumId { get; set; }

        /// <summary>Nationality or cultural origin.</summary>
        public string? Nationality { get; set; }

        /// <summary>Authorised MediaContent identity for the seeded portrait.</summary>
        public Guid? MediaContentId { get; set; }
    }
}
