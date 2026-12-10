using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Infrastructure.Models.Implementations;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Substrate.Domains.Models;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models
{
    /// <summary>
    /// Creator profile (Boorstin Trilogy): what a historical person made.
    /// </summary>
    /// <remarks>
    /// A profile is a bounded-context record about a historical person; it holds no person id.
    /// The Personas it refers to are Sys <c>PersonaProfileLink</c> rows (record-type key
    /// <c>demos.creator-profile</c>), so one profile can refer to several Personas and be listed from either end
    /// (Persona Profile plan, owner decisions D1 and D3, 2026-11-28).
    /// </remarks>
    // Global historical demo data has no workspace owner or per-principal grant.
    public class CreatorProfile : DefaultEntityBase, IHasTitle, IHasDescriptionNullable, IHasMediaReference, IShareFilterExemptEntity
    {
        public MediaReferenceKind MediaReferenceKind { get; set; } = MediaReferenceKind.None;
        public string? MediaFontKey { get; set; }
        public Guid? MediaContentFK { get; set; }
        public MediaContent? MediaContent { get; set; }
        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;
        /// <inheritdoc/>
        public string? Description { get; set; }
        /// <summary>Approximate start year of active era. Negative = BCE.</summary>
        public int? EraFrom { get; set; }
        /// <summary>Approximate end year of active era. Negative = BCE.</summary>
        public int? EraTo { get; set; }
        /// <summary>FK to the <c>CreativeMediumReferenceData</c> record identifying the primary creative medium.</summary>
        public Guid CreativeMediumId { get; set; }
        /// <summary>Nationality or cultural origin.</summary>
        public string? Nationality { get; set; }
    }
}
