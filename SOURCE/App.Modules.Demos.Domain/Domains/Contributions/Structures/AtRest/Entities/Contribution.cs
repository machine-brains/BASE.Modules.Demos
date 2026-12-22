using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Contributions.Structures.AtRest.Entities
{
    /// <summary>
    /// A specific contribution made by a Reputation Profile.
    /// Captures the act of faith, philosophical insight,
    /// or ideological initiative and its significance.
    /// </summary>
    [ClassifiedByDefault(ClassificationLevelKeys.Confidential, "A business record; its creator and the cleared read it.")]
    public class Contribution : DefaultAggregateRootBase, IHasTitle, IHasDescriptionNullable
    {
        /// <summary>Boundary id of the Reputation Profile (the same module) that made this contribution.</summary>
        public Guid ReputationProfileId { get; set; }

        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;

        /// <inheritdoc/>
        public string? Description { get; set; }

        /// <summary>Year of contribution. Negative = BCE.</summary>
        public int Year { get; set; }

        /// <summary>Name of the tradition associated with this contribution.</summary>
        public string? TraditionName { get; set; }

        /// <summary>Statement of historical or cultural significance.</summary>
        public string? Significance { get; set; }
    }
}
