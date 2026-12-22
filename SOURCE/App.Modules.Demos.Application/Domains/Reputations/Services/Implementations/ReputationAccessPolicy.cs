using App.Modules.Demos.Application.Domains.Reputations.Permissions;
using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Domain.Domains.PersonaProfiles.Repositories;
using App.Modules.Sys.Domains.Exceptions;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.AccessControl.Services;
using App.Modules.Sys.Shared.Shared.Domains.Identity;
using App.Modules.Sys.Substrate.Domains.Lifecycles;

namespace App.Modules.Demos.Application.Domains.Reputations.Services.Implementations
{
    /// <inheritdoc cref="IReputationAccessPolicy"/>
    /// <remarks>
    /// <para>
    /// Ownership: this class owns the privacy rule and the write rules of the Reputation slice; the repositories own
    /// nothing of either. The Persona links are read once per request and held, so a list of fifty profiles asks the
    /// database for the caller's links once, not fifty times.
    /// </para>
    /// <para>
    /// Invariant: <see cref="QueryVisibleAssignments"/> is the only place the "private until published" rule is written.
    /// A new read of tags that does not compose from it is a defect.
    /// </para>
    /// </remarks>
    public sealed class ReputationAccessPolicy : IReputationAccessPolicy, IHasScopedLifecycle
    {
        private readonly IReputationProfileTagRepository _assignments;
        private readonly IReputationTagRepository _tags;
        private readonly IPersonaProfileLinkRepository _links;
        private readonly IPermissionEvaluationService _permissions;
        private readonly IUserContextService _userContext;
        private readonly IActiveContextAccessor _activeContext;
        private Guid[]? _linkedProfileIds;

        /// <summary>Initialises a new instance of the <see cref="ReputationAccessPolicy"/> class.</summary>
        /// <param name="assignments">The profile-and-tag join repository.</param>
        /// <param name="tags">The tag repository.</param>
        /// <param name="links">The Persona-to-profile link repository (Sys).</param>
        /// <param name="permissions">Evaluates permissions.</param>
        /// <param name="userContext">The signed-in caller.</param>
        /// <param name="activeContext">The caller's acting Persona.</param>
        public ReputationAccessPolicy(
            IReputationProfileTagRepository assignments,
            IReputationTagRepository tags,
            IPersonaProfileLinkRepository links,
            IPermissionEvaluationService permissions,
            IUserContextService userContext,
            IActiveContextAccessor activeContext)
        {
            this._assignments = assignments ?? throw new ArgumentNullException(nameof(assignments));
            this._tags = tags ?? throw new ArgumentNullException(nameof(tags));
            this._links = links ?? throw new ArgumentNullException(nameof(links));
            this._permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
            this._userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
            this._activeContext = activeContext ?? throw new ArgumentNullException(nameof(activeContext));
        }

        /// <inheritdoc/>
        public bool IsSignedIn => this._userContext.IsAuthenticated;

        /// <inheritdoc/>
        public Guid CallerPersonaId => this.IsSignedIn ? this._activeContext.Current.PersonaId : Guid.Empty;

        /// <inheritdoc/>
        public bool CanEditAnyProfile =>
            this.IsSignedIn
            && this._permissions.HasPermission(
                this._userContext.CurrentUserId, ReputationProfilesPermissionsGroup.Edit, RoleScope.Platform, null);

        /// <inheritdoc/>
        public bool CanAdministerTags =>
            this.IsSignedIn
            && this._permissions.HasPermission(
                this._userContext.CurrentUserId, ReputationTagsPermissionsGroup.Administer, RoleScope.Platform, null);

        /// <inheritdoc/>
        public IQueryable<ReputationTag> QueryVisibleTags() =>
            this.CanAdministerTags ? this._tags.Query() : this._tags.Query().Where(tag => tag.Enabled);

        /// <inheritdoc/>
        public IQueryable<ReputationProfileTag> QueryVisibleAssignments()
        {
            IQueryable<ReputationProfileTag> all = this._assignments.Query();
            if (this.CanEditAnyProfile)
            {
                return all;
            }

            Guid[] mine = this.LinkedProfileIds();
            return all.Where(assignment =>
                !assignment.ReputationTag!.IsPrivateByDefault
                || assignment.IsPublished
                || mine.Contains(assignment.ReputationProfileFK));
        }

        /// <inheritdoc/>
        public bool CanEditProfile(Guid profileId) =>
            this.IsSignedIn && (this.CanEditAnyProfile || this.LinkedProfileIds().Contains(profileId));

        /// <inheritdoc/>
        public async Task DemandAddProfileAsync(CancellationToken cancellationToken = default)
        {
            this.DemandSignedIn("Sign in to add a Reputation Profile.");
            if (!await this.HasAsync(ReputationProfilesPermissionsGroup.Add, cancellationToken).ConfigureAwait(false))
            {
                throw new AuthorizationDeniedException(
                    "The permission to add Reputation Profiles is required.",
                    this._userContext.CurrentUserId,
                    ReputationProfilesPermissionsGroup.Add);
            }
        }

        /// <inheritdoc/>
        public Task DemandEditProfileAsync(Guid profileId, CancellationToken cancellationToken = default)
        {
            this.DemandSignedIn("Sign in to change a Reputation Profile.");
            if (!this.CanEditProfile(profileId))
            {
                throw new AuthorizationDeniedException(
                    "Only the person a Reputation Profile belongs to, or someone permitted to edit profiles, may change it.",
                    this._userContext.CurrentUserId,
                    ReputationProfilesPermissionsGroup.Edit);
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public async Task DemandAddTagAsync(CancellationToken cancellationToken = default)
        {
            this.DemandSignedIn("Sign in to add a Reputation Tag.");
            bool allowed = this.CanEditAnyProfile
                || this.LinkedProfileIds().Length > 0
                || await this.HasAsync(ReputationProfilesPermissionsGroup.Add, cancellationToken).ConfigureAwait(false);
            if (!allowed)
            {
                throw new AuthorizationDeniedException(
                    "Only someone who may add or edit a Reputation Profile may add a Reputation Tag.",
                    this._userContext.CurrentUserId,
                    ReputationProfilesPermissionsGroup.Edit);
            }
        }

        /// <inheritdoc/>
        public Task DemandAdministerTagsAsync(CancellationToken cancellationToken = default)
        {
            this.DemandSignedIn("Sign in to change a Reputation Tag.");
            if (!this.CanAdministerTags)
            {
                throw new AuthorizationDeniedException(
                    "The permission to administer Reputation Tags is required to rename, move or remove one.",
                    this._userContext.CurrentUserId,
                    ReputationTagsPermissionsGroup.Administer);
            }

            return Task.CompletedTask;
        }

        private void DemandSignedIn(string message)
        {
            if (!this.IsSignedIn)
            {
                throw new AuthenticationRequiredException(message);
            }
        }

        private Task<bool> HasAsync(string permissionKey, CancellationToken cancellationToken) =>
            this._permissions.HasPermissionAsync(
                this._userContext.CurrentUserId, permissionKey, RoleScope.Platform, null, cancellationToken);

        // The profiles the caller's acting Persona is linked to, read once per request. The links live in Sys, a different
        // database context, so they are brought in as a small list of ids rather than joined in the query.
        private Guid[] LinkedProfileIds()
        {
            if (this._linkedProfileIds is not null)
            {
                return this._linkedProfileIds;
            }

            Guid personaId = this.CallerPersonaId;
            this._linkedProfileIds = personaId == Guid.Empty
                ? Array.Empty<Guid>()
                : this._links.Query()
                    .Where(link => link.PersonaId == personaId && link.ProfileTypeKey == DemosRecordTypeKeyConstants.ReputationProfile)
                    .Select(link => link.ProfileId)
                    .ToArray();
            return this._linkedProfileIds;
        }
    }
}
