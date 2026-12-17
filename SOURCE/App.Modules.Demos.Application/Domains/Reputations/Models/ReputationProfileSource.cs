using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;

namespace App.Modules.Demos.Application.Domains.Reputations.Models
{
    /// <summary>A profile together with the tag assignments the caller may see: the shape the profile read is projected from.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the profile's <c>Tags</c> depend on who is asking, so they cannot hang off a fixed navigation. The service
    /// composes this shape from the profile query and the policy's visible-assignment query, and one map turns it into the
    /// read DTO (the same idea as the Template showcase source, which composes a lead and a part).
    /// </para>
    /// <para>
    /// Invariant: <see cref="Assignments"/> only ever holds assignments the policy let through; nothing else may fill it.
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileSource
    {
        /// <summary>Gets or sets the profile.</summary>
        public ReputationProfile Profile { get; set; } = null!;

        /// <summary>Gets or sets the assignments the caller may see, each carrying its tag.</summary>
        public ICollection<ReputationProfileTag> Assignments { get; set; } = new List<ReputationProfileTag>();
    }
}
