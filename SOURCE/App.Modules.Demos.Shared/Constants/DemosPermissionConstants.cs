using App.Modules.Sys.Substrate.Domains.RegisteredNames.Constants;
namespace App.Modules.Demos.Constants
{
    /// <summary>
    /// Permission keys owned by the Demos logical module.
    /// </summary>
    public static class DemosPermissionConstants
    {
        private const string DiscoveriesPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/Discoveries/";
        private const string CreationsPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/Creations/";
        private const string ContributionsPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/Contributions/";
        private const string InfluencesPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/Influences/";
        private const string ExamplesPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/Examples/";
        private const string ReputationProfilesPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/ReputationProfiles/";
        private const string ReputationTagsPrefix = RegisteredNameConstants.PermissionPrefix + ModuleConstants.Name + "/ReputationTags/";

        /// <summary>Permission grouping for the Demos discoverer domain.</summary>
        public const string DiscoveriesGrouping = ModuleConstants.Key + ";Discoverers";

        /// <summary>Permission grouping for discoveries.</summary>
        public const string DiscoveriesPermissionGrouping = DiscoveriesGrouping + ";Discoveries";

        /// <summary>Permission grouping for the Demos creator domain.</summary>
        public const string CreationsGrouping = ModuleConstants.Key + ";Creators";

        /// <summary>Permission grouping for creations.</summary>
        public const string CreationsPermissionGrouping = CreationsGrouping + ";Creations";

        /// <summary>Permission grouping for contributions.</summary>
        public const string ContributionsGrouping = ModuleConstants.Key + ";Contributions";

        /// <summary>Permission grouping for contribution records.</summary>
        public const string ContributionsPermissionGrouping = ContributionsGrouping + ";Contributions";

        /// <summary>Permission grouping for influences.</summary>
        public const string InfluencesGrouping = ModuleConstants.Key + ";Influences";

        /// <summary>Permission grouping for influence records.</summary>
        public const string InfluencesPermissionGrouping = InfluencesGrouping + ";Influences";

        /// <summary>Permission grouping for the Demos Examples capability.</summary>
        public const string ExamplesGrouping = ModuleConstants.Key + ";Examples";

        /// <summary>Permission grouping for ExampleA and ExampleB records.</summary>
        public const string ExamplesPermissionGrouping = ExamplesGrouping + ";Examples";

        /// <summary>Read creation records.</summary>
        public const string CreationsRead = CreationsPrefix + "Read";

        /// <summary>Create creation records.</summary>
        public const string CreationsCreate = CreationsPrefix + "Create";

        /// <summary>Update creation records.</summary>
        public const string CreationsUpdate = CreationsPrefix + "Update";

        /// <summary>Delete creation records.</summary>
        public const string CreationsDelete = CreationsPrefix + "Delete";

        /// <summary>Read contribution records.</summary>
        public const string ContributionsRead = ContributionsPrefix + "Read";

        /// <summary>Create contribution records.</summary>
        public const string ContributionsCreate = ContributionsPrefix + "Create";

        /// <summary>Update contribution records.</summary>
        public const string ContributionsUpdate = ContributionsPrefix + "Update";

        /// <summary>Delete contribution records.</summary>
        public const string ContributionsDelete = ContributionsPrefix + "Delete";

        /// <summary>Read influence relationship records.</summary>
        public const string InfluencesRead = InfluencesPrefix + "Read";

        /// <summary>Create influence relationship records.</summary>
        public const string InfluencesCreate = InfluencesPrefix + "Create";

        /// <summary>Update influence relationship records.</summary>
        public const string InfluencesUpdate = InfluencesPrefix + "Update";

        /// <summary>Delete influence relationship records.</summary>
        public const string InfluencesDelete = InfluencesPrefix + "Delete";

        /// <summary>Read ExampleA and ExampleB records.</summary>
        public const string ExamplesRead = ExamplesPrefix + "Read";

        /// <summary>Create ExampleA and ExampleB records.</summary>
        public const string ExamplesCreate = ExamplesPrefix + "Create";

        /// <summary>Update ExampleA and ExampleB records.</summary>
        public const string ExamplesUpdate = ExamplesPrefix + "Update";

        /// <summary>Delete ExampleA and ExampleB records.</summary>
        public const string ExamplesDelete = ExamplesPrefix + "Delete";


        /// <summary>Permission grouping for the Reputation capability.</summary>
        public const string ReputationsGrouping = ModuleConstants.Key + ";Reputations";

        /// <summary>Permission grouping for Reputation Profiles.</summary>
        public const string ReputationProfilesGrouping = ReputationsGrouping + ";ReputationProfiles";

        /// <summary>Permission grouping for the Reputation Tag tree.</summary>
        public const string ReputationTagsGrouping = ReputationsGrouping + ";ReputationTags";

        /// <summary>Add a Reputation Profile.</summary>
        public const string ReputationProfilesAdd = ReputationProfilesPrefix + "Add";

        /// <summary>Edit any Reputation Profile, not only one linked to the caller's Persona.</summary>
        public const string ReputationProfilesEdit = ReputationProfilesPrefix + "Edit";

        /// <summary>Rename, move or remove a Reputation Tag. Adding a sub-tag needs only the right to edit a profile.</summary>
        public const string ReputationTagsAdminister = ReputationTagsPrefix + "Administer";

        /// <summary>Read discovery records.</summary>
        public const string DiscoveriesRead = DiscoveriesPrefix + "Read";

        /// <summary>Create discovery records.</summary>
        public const string DiscoveriesCreate = DiscoveriesPrefix + "Create";

        /// <summary>Update discovery records.</summary>
        public const string DiscoveriesUpdate = DiscoveriesPrefix + "Update";

        /// <summary>Delete discovery records.</summary>
        public const string DiscoveriesDelete = DiscoveriesPrefix + "Delete";
    }
}
