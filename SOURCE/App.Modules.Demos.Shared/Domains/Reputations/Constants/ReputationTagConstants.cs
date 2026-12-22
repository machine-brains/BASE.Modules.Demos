using App.Modules.Sys.Shared.Domains.Persistence.Relational.Constants.Constants;

namespace App.Modules.Demos.Shared.Domains.Reputations.Constants
{
    /// <summary>The fixed words and sizes of the Reputation tag tree.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the tag tree is stored with a materialised path so "everything under Seekers" is one prefix match. The
    /// separator, the sizes and the six top keys are named once here, so the entity schema, the application service, the
    /// seeders and the tests never repeat a literal.
    /// </para>
    /// <para>
    /// Constellation: <c>ReputationTag.Key</c> (one stable word per tag) -&gt; <c>ReputationTag.Path</c> (the keys from the top
    /// down, each followed by <see cref="PathSeparator"/>, for example <c>/seekers/believers/</c>) and
    /// <c>ReputationTag.DisplayPath</c> (the titles joined by <see cref="DisplayPathSeparator"/>, for example
    /// <c>Seekers &gt; Believers</c>). A profile is "under" a tag when one of its tags has a <c>Path</c> that starts with the
    /// tag's <c>Path</c>.
    /// </para>
    /// <para>
    /// Invariant: a key never contains <see cref="PathSeparator"/>, so one tag's path can never be a prefix of an unrelated
    /// tag's path. The top keys are seeded and locked; the owner chose them (Courage, Creators, Discoverers, Seekers and
    /// Character from the Galaxy of Character, plus Conquerors).
    /// </para>
    /// </remarks>
    public static class ReputationTagConstants
    {
        /// <summary>The character that opens and closes every key in a path.</summary>
        public const char PathSeparator = '/';

        /// <summary>The words placed between titles in a display path.</summary>
        public const string DisplayPathSeparator = " > ";

        /// <summary>The longest key a tag may have.</summary>
        public const int KeyMaximumLength = DefaultDbSchemaFieldSizeConstants.x64;

        /// <summary>The longest materialised key path; it is indexed, so it stays small.</summary>
        public const int PathMaximumLength = DefaultDbSchemaFieldSizeConstants.x256;

        /// <summary>The longest display path.</summary>
        public const int DisplayPathMaximumLength = DefaultDbSchemaFieldSizeConstants.x512;

        /// <summary>The keys of the six top tags.</summary>
        public static class TopKeys
        {
            /// <summary>Courage.</summary>
            public const string Courage = "courage";

            /// <summary>Creators: what a person made.</summary>
            public const string Creators = "creators";

            /// <summary>Discoverers: what a person found.</summary>
            public const string Discoverers = "discoverers";

            /// <summary>Seekers: what a person believed, taught or searched for. Private by default.</summary>
            public const string Seekers = "seekers";

            /// <summary>Character.</summary>
            public const string Character = "character";

            /// <summary>Conquerors.</summary>
            public const string Conquerors = "conquerors";
        }

        /// <summary>The keys of the first sub-tags the seeders create beneath the top tags.</summary>
        /// <remarks>
        /// A sub-tag key is one word that never contains <see cref="PathSeparator"/>. Anyone who may edit a profile may add more
        /// sub-tags at run time; these are only the starting set, so the demonstration profiles can say Painter or Believer.
        /// </remarks>
        public static class SeedSubKeys
        {
            /// <summary>Painters, beneath Creators.</summary>
            public const string Painters = "painters";

            /// <summary>Writers, beneath Creators.</summary>
            public const string Writers = "writers";

            /// <summary>Composers, beneath Creators.</summary>
            public const string Composers = "composers";

            /// <summary>Astronomers, beneath Discoverers.</summary>
            public const string Astronomers = "astronomers";

            /// <summary>Explorers, beneath Discoverers.</summary>
            public const string Explorers = "explorers";

            /// <summary>Believers, beneath Seekers.</summary>
            public const string Believers = "believers";

            /// <summary>Philosophers, beneath Seekers.</summary>
            public const string Philosophers = "philosophers";
        }
    }
}
