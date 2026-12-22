using App.Modules.Sys.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Configuration.Constants;

using App.Modules.Sys.Shared.Domains.Presentation.Constants;

namespace App.Modules.Demos.Interfaces.API.REST.Domains.Constants
{
    /// <summary>
    /// Demos module API route constants.
    /// NO MAGIC STRINGS — all routes composed from constants.
    /// Organized by: {root}/{api-type}/{module}/{version}/{path}.
    /// </summary>
    /// <remarks>
    /// Pattern: api/rest/demos/v1/{controller-path}.
    /// Built on shared <see cref="ApiConstants"/> from Substrate.
    /// </remarks>
    public static class ApiRoutes
    {
        private const string ModuleId = App.Modules.Demos.ModuleConstants.Key;

        private const string RestModuleBase = ApiConstants.RestPrefix + ModuleId;

        /// <summary>
        /// REST API routes for the Demos module.
        /// </summary>
        public static class Rest
        {
            /// <summary>
            /// Version 1 routes.
            /// </summary>
            public static class V1
            {
                internal const string VersionBase = RestModuleBase + ApiConstants.RouteSeparator + ApiConstants.Versions.V1;

                /// <summary>
                /// Standard controller route template for the Demos module.
                /// Format: <c>api/rest/demos/v1/{controller}</c>.
                /// </summary>
                public const string ControllerRoute = VersionBase + "/{controller}";

                /// <summary>
                /// Discovery endpoint routes.
                /// </summary>
                public static class Discoveries
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/discoveries</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/discoveries";

                    /// <summary>
                    /// Gets the relative route for discoveries belonging to a profile.
                    /// </summary>
                    public const string ByProfile = "by-profile/{profileId:guid}";
                }

                /// <summary>
                /// Creation endpoint routes.
                /// </summary>
                public static class Creations
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/creations</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/creations";

                    /// <summary>
                    /// Gets the relative route for creations belonging to a profile.
                    /// </summary>
                    public const string ByProfile = "by-profile/{profileId:guid}";
                }

                /// <summary>
                /// Reputation Profile endpoint routes.
                /// </summary>
                public static class ReputationProfiles
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/reputation-profiles</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/reputation-profiles";

                    /// <summary>The query parameter that narrows the list to a tag and every tag beneath it.</summary>
                    public const string TagQueryParameter = "tag";
                }

                /// <summary>
                /// Reputation Tag endpoint routes.
                /// </summary>
                public static class ReputationTags
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/reputation-tags</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/reputation-tags";

                    /// <summary>Relative route of the tree read: <c>reputation-tags/tree?of=roots|children|matches|ancestors</c>.</summary>
                    public const string Tree = "tree";
                }

                /// <summary>
                /// Reputation Profile tag (the join between a profile and a tag) endpoint routes.
                /// </summary>
                public static class ReputationProfileTags
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/reputation-profile-tags</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/reputation-profile-tags";
                }

                /// <summary>
                /// Development-only grounded knowledge question routes.
                /// </summary>
                public static class Knowledge
                {
                    /// <summary>Base path for the Demos knowledge proof.</summary>
                    public const string Base = VersionBase + "/knowledge";

                    /// <summary>Posts one bounded question about global Demos records.</summary>
                    public const string Ask = "ask";
                }

                /// <summary>
                /// Contribution endpoint routes.
                /// </summary>
                public static class Contributions
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/contributions</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/contributions";

                    /// <summary>
                    /// Gets the relative route for contributions belonging to a profile.
                    /// </summary>
                    public const string ByProfile = "by-profile/{profileId:guid}";
                }

                /// <summary>
                /// Influence endpoint routes.
                /// </summary>
                public static class Influences
                {
                    /// <summary>
                    /// Base path: <c>api/rest/demos/v1/influences</c>.
                    /// </summary>
                    public const string Base = VersionBase + "/influences";

                    /// <summary>
                    /// Gets the relative route for relationships by influencing profile.
                    /// </summary>
                    public const string ByInfluencer = "by-influencer/{profileId:guid}";

                    /// <summary>
                    /// Gets the relative route for relationships by influenced profile.
                    /// </summary>
                    public const string ByInfluenced = "by-influenced/{profileId:guid}";
                }

                /// <summary>Explicit peer relationship endpoint routes for Demos operations.</summary>
                public static class OperationRelationships
                {
                    /// <summary>Base path: <c>api/rest/demos/v1/operation-relationships</c>.</summary>
                    public const string Base = VersionBase + "/operation-relationships";

                    /// <summary>Gets relationships by source ExampleA operation.</summary>
                    public const string BySource = "by-source/{exampleAId:guid}";

                    /// <summary>Gets relationships by target ExampleA operation.</summary>
                    public const string ByTarget = "by-target/{exampleAId:guid}";
                }

                /// <summary>ExampleA parent endpoint routes.</summary>
                public static class Examples
                {
                    /// <summary>Base path: <c>api/rest/demos/v1/examples</c>.</summary>
                    public const string Base = VersionBase + "/examples";

                    /// <summary>Source-aware query capability descriptor route.</summary>
                    public const string QueryCapability = "query-capability";

                    /// <summary>Canonical Coordinator query-intent route.</summary>
                    public const string Query = "query";
                }

                /// <summary>ExampleB child endpoint routes.</summary>
                public static class ExampleItems
                {
                    /// <summary>Base path: <c>api/rest/demos/v1/examples/items</c>.</summary>
                    public const string Base = Examples.Base + "/items";
                }
            }
        }
    }
}
