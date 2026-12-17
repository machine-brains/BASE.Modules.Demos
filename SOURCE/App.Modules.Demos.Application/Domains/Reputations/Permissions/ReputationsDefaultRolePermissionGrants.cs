using App.Modules.Demos.Constants;
using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.AccessControl.Definitions;
using App.Modules.Sys.Shared.Domains.AccessControl.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Permissions
{
    /// <summary>Who holds the Reputation permissions out of the box.</summary>
    /// <remarks>
    /// The platform administrator and developer roles receive all three permissions, as they do for the Demos influence
    /// links. These grants only seed the role-permission catalogue; the application service stays fail-closed, so a role
    /// without them is refused. Whether ordinary signed-in people may add their own profile is an owner decision (the
    /// Reputation plan does not grant it by default).
    /// </remarks>
    public sealed class ReputationsDefaultRolePermissionGrants : IDefaultRolePermissionGrants
    {
        /// <inheritdoc />
        public IReadOnlyList<DefaultRolePermissionGrant> Grants { get; } =
        [
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.ReputationProfilesAdd),
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.ReputationProfilesEdit),
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.ReputationTagsAdminister),
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.ReputationProfilesAdd),
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.ReputationProfilesEdit),
            new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.ReputationTagsAdminister),
        ];
    }
}
