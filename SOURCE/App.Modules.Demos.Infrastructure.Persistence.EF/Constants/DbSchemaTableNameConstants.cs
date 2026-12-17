namespace App.Modules.Demos.Infrastructure.Constants
{
    /// <summary>
    /// Constants for database table names within the Demos module.
    /// All table names use snake_case to follow database naming conventions.
    /// </summary>
    public static class DbSchemaTableNameConstants
    {
        /// <summary>
        /// Table name for <see cref="Domain.Domains.Discoverers.Structures.AtRest.DiscovererProfile"/> entities.
        /// </summary>
        public const string DiscovererProfile = "discoverer_profile";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Creations.Structures.AtRest.Models.CreatorProfile"/> entities.
        /// </summary>
        public const string CreatorProfile = "creator_profile";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Beliefs.Models.BelieverProfile"/> entities.
        /// </summary>
        public const string BelieverProfile = "believer_profile";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Discoveries.Structures.AtRest.Entities.Discovery"/> entities.
        /// </summary>
        public const string Discovery = "discovery";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Creations.Structures.AtRest.Models.Creation"/> entities.
        /// </summary>
        public const string Creation = "creation";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Contributions.Structures.AtRest.Entities.Contribution"/> entities.
        /// </summary>
        public const string Contribution = "contribution";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Influences.Structures.Entities.Influence"/> entities.
        /// </summary>
        public const string Influence = "influence";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Structures.ReferenceData.ProfileTypeReferenceData"/> reference data.
        /// </summary>
        public const string ProfileTypeReferenceData = "profile_type";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Influences.Structures.Entities.InfluenceTypeReferenceData"/> reference data.
        /// </summary>
        public const string InfluenceTypeReferenceData = "influence_type";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Influences.Structures.Entities.InfluenceStrengthReferenceData"/> reference data.
        /// </summary>
        public const string InfluenceStrengthReferenceData = "influence_strength";

        /// <summary>
        /// Table name for <see cref="Domain.Domains.Creations.Structures.AtRest.Models.CreativeMediumReferenceData"/> reference data.
        /// </summary>
        public const string CreativeMediumReferenceData = "creative_medium";

        /// <summary>Table name for Demos ExampleA parent records.</summary>
        public const string ExampleA = "example_a";

        /// <summary>Table name for Demos ExampleB child records.</summary>
        public const string ExampleB = "example_b";

        /// <summary>Table name for explicit peer relationships between Demos operations.</summary>
        public const string DemosOperationRelationship = "operation_relationship";

        /// <summary>Table name for Reputation Profile records.</summary>
        public const string ReputationProfile = "reputation_profile";

        /// <summary>Table name for the Reputation Tag tree.</summary>
        public const string ReputationTag = "reputation_tag";

        /// <summary>Table name for the join between a Reputation Profile and a Reputation Tag.</summary>
        public const string ReputationProfileTag = "reputation_profile_tag";
    }
}
