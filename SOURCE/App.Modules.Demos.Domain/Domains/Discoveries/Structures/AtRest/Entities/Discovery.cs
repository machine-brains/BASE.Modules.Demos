using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Discoveries.Structures.AtRest.Entities
{
    /// <summary>
    /// A specific discovery made by a Reputation Profile.
    /// </summary>
    [ClassifiedByDefault(ClassificationLevelKeys.Confidential, "A business record; its creator and the cleared read it.")]
    public class Discovery : DefaultAggregateRootBase, IHasTitle, IHasDescriptionNullable
    {
        /// <summary>Boundary id of the Reputation Profile (the same module) that made this discovery.</summary>
        public Guid ReputationProfileId { get; set; }
        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;
        /// <inheritdoc/>
        public string? Description { get; set; }
        /// <summary>Year of discovery. Negative = BCE.</summary>
        public int Year { get; set; }
        /// <summary>Name of the location where the discovery occurred.</summary>
        public string? LocationName { get; set; }
        /// <summary>Latitude coordinate of the discovery location.</summary>
        public double? Latitude { get; set; }
        /// <summary>Longitude coordinate of the discovery location.</summary>
        public double? Longitude { get; set; }
        /// <summary>Statement of historical or scientific significance.</summary>
        public string? Significance { get; set; }
    }
}
