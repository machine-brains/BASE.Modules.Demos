using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Infrastructure.Models.Implementations;
using App.Modules.Sys.Substrate.Domains.Models;
using App.Modules.Sys.Substrate.Domains.Models.Enums;

namespace App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations
{
    /// <summary>
    /// One person's reputation story: who they were, when they lived, where they came from, and the tags that say what
    /// they were known for.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: the Creator, Discoverer and Believer profiles held the same nine fields and differed by one. A person
    /// who was all three (Leonardo da Vinci) was told three times, in three tables. This record is that one life, told
    /// once; what the person was known for is carried by tags (<see cref="ReputationTag"/>) through the join
    /// <see cref="ReputationProfileTag"/>, and the old kind-specific field became a sub-tag.
    /// </para>
    /// <para>
    /// Constellation: <c>ReputationProfile -&lt; ReputationProfileTag &gt;- ReputationTag</c>. The Creation, Discovery and
    /// Contribution children hang off a profile by id. A Persona refers to a profile through the Sys
    /// <c>PersonaProfileLink</c> (record type <c>recordType!demos.reputation-profile@1.0</c>); the profile holds no person
    /// id, so one story can be linked from several Personas, and a Persona may have several profiles (owner, Q1 option c).
    /// </para>
    /// <para>
    /// Ownership: global historical demonstration data has no workspace owner or per-principal grant, so the record is
    /// share-filter exempt, exactly as the three profiles it replaces. Who may change it is decided by the application
    /// service (administrator, or a Persona linked to the profile), not by the share filter.
    /// </para>
    /// <para>Invariant: the story is Markdown the person owns; nothing here is a per-kind column.</para>
    /// </remarks>
    [ClassifiedByDefault(ClassificationLevelKeys.PersonallyIdentifiable, "Identifies a person.")]
    public class ReputationProfile : DefaultAggregateRootBase, IHasTitle, IHasDescriptionNullable, IHasMediaReference
    {
        /// <inheritdoc/>
        public MediaReferenceKind MediaReferenceKind { get; set; } = MediaReferenceKind.None;

        /// <inheritdoc/>
        public string? MediaFontKey { get; set; }

        /// <inheritdoc/>
        public Guid? MediaContentFK { get; set; }

        /// <inheritdoc/>
        public MediaContent? MediaContent { get; set; }

        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the person's story, written as Markdown.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets the approximate start year of the person's active era. Negative means BCE.</summary>
        public int? EraFrom { get; set; }

        /// <summary>Gets or sets the approximate end year of the person's active era. Negative means BCE.</summary>
        public int? EraTo { get; set; }

        /// <summary>Gets or sets the nationality or cultural origin.</summary>
        public string? Nationality { get; set; }
    }
}
