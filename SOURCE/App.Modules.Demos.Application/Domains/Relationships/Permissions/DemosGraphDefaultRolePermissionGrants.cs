using App.Modules.Demos.Constants;
using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.AccessControl.Definitions;
using App.Modules.Sys.Shared.Domains.AccessControl.Models;

namespace App.Modules.Demos.Application.Domains.Relationships.Permissions
{
	/// <summary>Default grants required for the Demos graph projection and its links.</summary>
	/// <remarks>
	/// The Demos graph provider reads four owned relationship families together,
	/// so the default platform administrator/developer roles receive all four
	/// read permissions as one module-owned contribution. They also receive the
	/// influence create and delete permissions that <c>DemosGraphLinkProvider</c> checks before it links or unlinks
	/// two historical profiles (owner, 2026-12-09: link and unlink from the graph halo); a role without them is
	/// refused, which is the intended fail-closed outcome. Runtime provider
	/// authorization remains fail-closed; these grants only seed the existing
	/// role-permission catalogue and do not bypass application policy.
	/// </remarks>
	public sealed class DemosGraphDefaultRolePermissionGrants : IDefaultRolePermissionGrants
	{
		/// <inheritdoc />
		public IReadOnlyList<DefaultRolePermissionGrant> Grants { get; } =
		[
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.DiscovererProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.CreatorProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.BelieverProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.InfluencesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.DiscovererProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.CreatorProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.BelieverProfilesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.InfluencesRead),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.InfluencesCreate),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Administrator, DemosPermissionConstants.InfluencesDelete),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.InfluencesCreate),
			new DefaultRolePermissionGrant(SystemRoleKeys.Platform.Developer, DemosPermissionConstants.InfluencesDelete),
		];
	}
}
