using App.Modules.Sys.Shared.Domains.Access.Declarations;
using App.Modules.Sys.Shared.Domains.Access.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations
{
    /// <summary>
    /// One word in the tree of things a person may be known for, such as Creators, Seekers, Believers or Stoics.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: a Reputation Profile is tagged with one or more of these. The top of the tree is the set of collections
    /// the Galaxy of Character names (Courage, Creators, Discoverers, Seekers, Character) plus Conquerors; the old
    /// kind-specific profile fields (a creative medium, a field of study, a tradition) are sub-tags beneath them.
    /// </para>
    /// <para>
    /// Constellation: modelled on the Sys catalogue category: <c>IHasParentNullable</c> gives the tree, <see cref="Path"/>
    /// is the stored list of keys from the top down so a whole branch is one prefix match, and <see cref="DisplayPath"/>
    /// is the same branch written in titles for people. <c>ReputationTagApplicationService</c> owns both columns: it
    /// writes them on create and re-writes a branch on rename or move, so no caller sets them.
    /// </para>
    /// <para>
    /// Ownership: the six top tags are seeded and locked. Anyone who may edit a profile may add a sub-tag; only an
    /// administrator renames, moves or removes one. Whether a profile's use of a tag is private is not a property of the
    /// tag alone: <see cref="IsPrivateByDefault"/> says it starts private, and the join row's <c>IsPublished</c> says the
    /// person chose to show it. The branch under a private-by-default tag inherits the flag from its root.
    /// </para>
    /// <para>
    /// Invariants: a tag is never its own ancestor; <see cref="Key"/> is unique across the whole tree and never contains
    /// the path separator; the tree is shared vocabulary, so the tag rows themselves are share-filter exempt.
    /// </para>
    /// </remarks>
    [ClassifiedByDefault(ClassificationLevelKeys.Public, "Published content, or read by the signed-out shell.")]
    [AccessRule(AccessRuleKind.LabelOpen, "A tag vocabulary.")]
    public class ReputationTag : DefaultAggregateRootBase, IHasKey, IHasTitle, IHasDescriptionNullable, IHasEnabled, IHasParentNullable<ReputationTag>
    {
        /// <inheritdoc/>
        public string Key { get; set; } = string.Empty;

        /// <inheritdoc/>
        public string Title { get; set; } = string.Empty;

        /// <inheritdoc/>
        public string? Description { get; set; }

        /// <summary>Gets or sets the plural wording used as a page title (for example "Seekers"); null means the tag's own title is used instead.</summary>
        public string? CollectionTitle { get; set; }

        /// <inheritdoc/>
        public bool Enabled { get; set; } = true;

        /// <inheritdoc/>
        public Guid? ParentFK { get; set; }

        /// <inheritdoc/>
        public ReputationTag? Parent { get; set; }

        /// <summary>Gets or sets the tags directly beneath this one.</summary>
        public ICollection<ReputationTag> Children { get; set; } = new List<ReputationTag>();

        /// <summary>Gets or sets the stored keys from the top down, each followed by the path separator (for example <c>/seekers/believers/</c>).</summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>Gets or sets the titles from the top down for people to read (for example <c>Seekers &gt; Believers</c>).</summary>
        public string DisplayPath { get; set; } = string.Empty;

        /// <summary>Gets or sets whether a profile's use of this tag starts private until its owner publishes it.</summary>
        public bool IsPrivateByDefault { get; set; }
    }
}
