using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Application;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>Who may see which tags on a Reputation Profile, and who may change a profile or the tag tree.</summary>
    /// <remarks>
    /// <para>
    /// Objective: belief is sensitive. A person is not to be listed under a private tag (the Seekers branch) unless they
    /// chose to show it. The rule is written once, here, and the profile read, the tag list, the profile-tag list, the tag
    /// filter and the count all compose their queries from it, so they cannot disagree.
    /// </para>
    /// <para>
    /// Constellation: <c>services and controller -&gt; this policy -&gt; assignment, tag and Persona-link repositories</c>
    /// (the same shape as Sys <c>IGroupAccessPolicy</c>). Who "may edit a profile" is: the holder of the edit permission (an
    /// administrator), or the active Persona of the caller when it is linked to the profile through the Sys
    /// <c>PersonaProfileLink</c>.
    /// </para>
    /// <para>
    /// Invariants: a signed-out caller sees only tags that are not private by default, or that were published; a caller
    /// never sees another person's unpublished private tag; the repositories do not check writes, so every write demands
    /// here first. Rejected alternative: every Persona of the same Person counts as an owner, because that needs the Social
    /// repositories and Demos does not depend on Social; only the active Persona counts.
    /// </para>
    /// </remarks>
    public interface IReputationAccessPolicy : IHasApplicationScopeService
    {
        /// <summary>Gets whether the caller is signed in.</summary>
        bool IsSignedIn { get; }

        /// <summary>Gets the caller's acting Persona, or <see cref="Guid.Empty"/> when signed out.</summary>
        Guid CallerPersonaId { get; }

        /// <summary>Gets whether the caller holds the permission to edit any Reputation Profile.</summary>
        bool CanEditAnyProfile { get; }

        /// <summary>Gets whether the caller holds the permission to administer the tag tree.</summary>
        bool CanAdministerTags { get; }

        /// <summary>The tag rows the caller may see: every enabled tag, and disabled ones too for a tag administrator.</summary>
        /// <returns>A governed query.</returns>
        IQueryable<ReputationTag> QueryVisibleTags();

        /// <summary>
        /// The profile-and-tag joins the caller may see: those on a tag that is not private by default, those the person
        /// published, and every join on a profile the caller may edit.
        /// </summary>
        /// <returns>A governed query.</returns>
        IQueryable<ReputationProfileTag> QueryVisibleAssignments();

        /// <summary>Says whether the caller may edit the profile.</summary>
        /// <param name="profileId">The profile.</param>
        /// <returns><c>true</c> for an editor of any profile or a Persona linked to this one.</returns>
        bool CanEditProfile(Guid profileId);

        /// <summary>Refuses a caller who may not add Reputation Profiles.</summary>
        /// <param name="cancellationToken">Cancels the check.</param>
        /// <returns>A task that completes when allowed.</returns>
        Task DemandAddProfileAsync(CancellationToken cancellationToken = default);

        /// <summary>Refuses a caller who may not edit the profile.</summary>
        /// <param name="profileId">The profile.</param>
        /// <param name="cancellationToken">Cancels the check.</param>
        /// <returns>A task that completes when allowed.</returns>
        Task DemandEditProfileAsync(Guid profileId, CancellationToken cancellationToken = default);

        /// <summary>Refuses a caller who may not add a sub-tag: anyone who may add or edit a profile may.</summary>
        /// <param name="cancellationToken">Cancels the check.</param>
        /// <returns>A task that completes when allowed.</returns>
        Task DemandAddTagAsync(CancellationToken cancellationToken = default);

        /// <summary>Refuses a caller who may not rename, move or remove a tag.</summary>
        /// <param name="cancellationToken">Cancels the check.</param>
        /// <returns>A task that completes when allowed.</returns>
        Task DemandAdministerTagsAsync(CancellationToken cancellationToken = default);
    }
}
