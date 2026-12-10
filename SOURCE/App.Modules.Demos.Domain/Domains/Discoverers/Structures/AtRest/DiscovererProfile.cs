using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Infrastructure.Models.Implementations;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Substrate.Domains.Models;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Domain.Domains.Discoverers.Structures.AtRest
{
    /// <summary>
    /// Represents a Discoverer profile — one who expands the boundaries
    /// of knowledge through exploration and inquiry, as described in
    /// Daniel J. Boorstin's <em>The Discoverers</em>.
    /// </summary>
    /// <remarks>
    /// A profile is a bounded-context record about a historical person; it holds no person id.
    /// The Personas it refers to are Sys <c>PersonaProfileLink</c> rows (record-type key
    /// <c>demos.discoverer-profile</c>), so one profile can refer to several Personas and be listed from either end
    /// (Persona Profile plan, owner decisions D1 and D3, 2026-11-28).
    /// </remarks>
    // Global historical demo data has no workspace owner or per-principal grant.
    public class DiscovererProfile : DefaultEntityBase, IHasTitle, IHasDescriptionNullable, IHasMediaReference, IShareFilterExemptEntity
    {
        public MediaReferenceKind MediaReferenceKind { get; set; } = MediaReferenceKind.None;
        public string? MediaFontKey { get; set; }
        public Guid? MediaContentFK { get; set; }
        public MediaContent? MediaContent { get; set; }

        /// <summary>
        /// Gets or sets the display title, typically the person's
        /// full name or known historical name.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets an optional biographical summary.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the approximate start year of the era in which
        /// this person was active (negative for BCE).
        /// </summary>
        public int? EraFrom { get; set; }

        /// <summary>
        /// Gets or sets the approximate end year of the era in which
        /// this person was active (negative for BCE).
        /// </summary>
        public int? EraTo { get; set; }

        /// <summary>
        /// Gets or sets the primary field of study or area of discovery.
        /// </summary>
        public string? FieldOfStudy { get; set; }

        /// <summary>
        /// Gets or sets the nationality or cultural origin.
        /// </summary>
        public string? Nationality { get; set; }
    }
}
