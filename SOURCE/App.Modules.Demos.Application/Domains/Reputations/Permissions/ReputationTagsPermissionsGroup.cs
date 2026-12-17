using App.Modules.Demos.Constants;
using App.Modules.Sys.Shared.Permissions.Attributes;
using App.Modules.Sys.Shared.Permissions.Models;

namespace App.Modules.Demos.Application.Domains.Reputations.Permissions
{
    /// <summary>The permission over the Reputation Tag tree itself.</summary>
    /// <remarks>
    /// Objective: the tag tree is shared vocabulary, so changing a word that other people's profiles use is reserved. Adding
    /// a sub-tag is open to anyone who may edit a profile; renaming, moving or removing one needs this permission.
    /// </remarks>
    public sealed class ReputationTagsPermissionsGroup : IPermissionsGroup
    {
        private const string Grouping = DemosPermissionConstants.ReputationTagsGrouping;

        /// <summary>Rename, move or remove a Reputation Tag.</summary>
        [PermissionDescription("Administer Reputation Tags", "Allow renaming, moving and removing Reputation Tags.", Grouping = Grouping)]
        public const string Administer = DemosPermissionConstants.ReputationTagsAdminister;
    }
}
