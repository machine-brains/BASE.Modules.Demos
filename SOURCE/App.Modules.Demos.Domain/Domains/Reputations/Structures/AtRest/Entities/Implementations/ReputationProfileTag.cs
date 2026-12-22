using App.Modules.Sys.Shared.Domains.Access.Declarations;
using App.Modules.Sys.Shared.Domains.Access.Models.Enums;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations
{
    /// <summary>
    /// The fact that one Reputation Profile carries one Reputation Tag, and whether the person has chosen to show it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: a profile has many tags and a tag is on many profiles, and the person decides which of their private
    /// tags other people may see. That choice belongs to the pair, so it lives on this join.
    /// </para>
    /// <para>
    /// Identity: the join has its own <c>Id</c> and a unique index on its pair of foreign keys, as every BASE join with a
    /// seam does (see Template <c>ExampleAExampleB</c>). One row per pair, ever: an archived pair is restored, never
    /// duplicated.
    /// </para>
    /// <para>
    /// Invariant: <see cref="IsPublished"/> only matters on a tag that is private by default; any other tag is visible to
    /// everyone who can see the profile. The visibility rule is written once, in <c>ReputationAccessPolicy</c>, and every
    /// read of this join (the profile, the tag list, the filter, the count) goes through it.
    /// </para>
    /// <para>Foreign keys use the <c>FK</c> suffix because both relationships are navigable.</para>
    /// </remarks>
    [AccessRule(AccessRuleKind.LabelOpen, "A join to a tag vocabulary.")]
    public class ReputationProfileTag : DefaultEntityBase, IAssociationEntity
    {
        /// <summary>Gets or sets the <see cref="ReputationProfile"/> foreign key.</summary>
        public Guid ReputationProfileFK { get; set; }

        /// <summary>Gets or sets the <see cref="ReputationTag"/> foreign key.</summary>
        public Guid ReputationTagFK { get; set; }

        /// <summary>Gets or sets the profile end.</summary>
        public ReputationProfile? ReputationProfile { get; set; }

        /// <summary>Gets or sets the tag end.</summary>
        public ReputationTag? ReputationTag { get; set; }

        /// <summary>Gets or sets whether the person chose to show this tag to everyone who can see the profile.</summary>
        public bool IsPublished { get; set; }
    }
}
