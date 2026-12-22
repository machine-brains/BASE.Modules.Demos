using App.Modules.Sys.Shared.Domains.Access.Declarations;
using App.Modules.Sys.Shared.Domains.Access.Models.Enums;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Influences.Structures.Entities
{
    /// <summary>
    /// Directional influence relationship between two Reputation Profiles.
    /// Captures who influenced whom, the nature of that influence, and its strength.
    /// Both profile references are opaque boundary ids (the same module, no navigation properties); the kind of person is no longer stored because the profile's tags say it.
    /// </summary>
    // Global historical demo edges have no workspace owner or per-principal grant.
    [AccessRule(AccessRuleKind.LabelOpen, "A join between catalogue entries.")]
    public class Influence : DefaultEntityBase, IHasDescriptionNullable, IAssociationEntity
    {
        /// <summary>Boundary FK of the profile that exerted the influence.</summary>
        public Guid InfluencerProfileId { get; set; }

        /// <summary>Boundary FK of the profile that was influenced.</summary>
        public Guid InfluencedProfileId { get; set; }

        /// <inheritdoc/>
        public string? Description { get; set; }

        /// <summary>FK to the <c>InfluenceTypeReferenceData</c> record categorising the nature of influence.</summary>
        public Guid InfluenceTypeId { get; set; }

        /// <summary>FK to the <c>InfluenceStrengthReferenceData</c> record quantifying the magnitude of influence.</summary>
        public Guid InfluenceStrengthId { get; set; }
    }
}
