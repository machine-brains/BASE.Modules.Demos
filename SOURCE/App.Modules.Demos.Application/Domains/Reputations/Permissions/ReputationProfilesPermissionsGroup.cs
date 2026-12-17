using App.Modules.Demos.Constants;
using App.Modules.Sys.Shared.Permissions.Attributes;
using App.Modules.Sys.Shared.Permissions.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Permissions
{
    /// <summary>Permissions over Reputation Profiles: who may add one, and who may change any one.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the repositories do not check writes, so the application service demands these. Adding needs the add
    /// permission. A person edits a profile their own Persona is linked to without any permission; editing anyone's profile
    /// needs the edit permission, which an administrator also uses to see every private tag.
    /// </para>
    /// <para>Constellation: <c>ReputationAccessPolicy</c> reads these; <c>ReputationsDefaultRolePermissionGrants</c> says who holds them out of the box.</para>
    /// </remarks>
    public sealed class ReputationProfilesPermissionsGroup : IPermissionsGroup
    {
        private const string Grouping = DemosPermissionConstants.ReputationProfilesGrouping;

        /// <summary>Add a Reputation Profile.</summary>
        [PermissionDescription("Add Reputation Profiles", "Allow adding a new Reputation Profile.", Grouping = Grouping)]
        public const string Add = DemosPermissionConstants.ReputationProfilesAdd;

        /// <summary>Edit any Reputation Profile.</summary>
        [PermissionDescription("Edit any Reputation Profile", "Allow editing, tagging and removing any Reputation Profile, and seeing every private tag on it.", Grouping = Grouping)]
        public const string Edit = DemosPermissionConstants.ReputationProfilesEdit;
    }
}
