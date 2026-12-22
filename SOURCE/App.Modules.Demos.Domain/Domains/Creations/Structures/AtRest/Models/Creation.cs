using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models
{
    /// <summary>
    /// A specific creative work produced by a Reputation Profile.
    /// </summary>
    [ClassifiedByDefault(ClassificationLevelKeys.Confidential, "A business record; its creator and the cleared read it.")]
    public class Creation : DefaultAggregateRootBase, IHasTitle, IHasDescriptionNullable
    {
        /// <summary>Boundary id of the Reputation Profile (the same module) that produced this work.</summary>
        public Guid ReputationProfileId { get; set; }

        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;

        /// <inheritdoc/>
        public string? Description { get; set; }

        /// <summary>Year of creation. Negative = BCE.</summary>
        public int Year { get; set; }

        /// <summary>FK to the <c>CreativeMediumReferenceData</c> record identifying the medium through which this work was expressed.</summary>
        public Guid CreativeMediumId { get; set; }

        /// <summary>Genre or sub-category within the medium.</summary>
        public string? Genre { get; set; }

        /// <summary>Statement of cultural or artistic significance.</summary>
        public string? Significance { get; set; }
    }
}
