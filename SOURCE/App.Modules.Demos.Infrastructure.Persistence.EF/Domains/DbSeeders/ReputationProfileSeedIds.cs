using App.Modules.Sys.Substrate.Domains.Indexes;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>The deterministic ids of the seeded Reputation Profiles, one per historical person.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the demonstration data used to hold one record per kind (a Discoverer Newton and a Creator Newton). It now
    /// holds one Reputation Profile per person, so each person has exactly one id that the profile seeder, the child seeders
    /// (Creations, Discoveries, Contributions), the Influence seeder, the Persona-link seeder and the tests all name the same
    /// way.
    /// </para>
    /// <para>
    /// Constellation: <c>this -&gt; ReputationSeedData (profiles and tag assignments), DemoDataSeedData (children, influences,
    /// Persona links)</c>. Invariant: an id is derived from a fixed text key, so it is the same on every machine and every run,
    /// which is what makes seeding idempotent. A person's key is lower-case and never changes after release.
    /// </para>
    /// </remarks>
    public static class ReputationProfileSeedIds
    {
        /// <summary>Christopher Columbus.</summary>
        public static readonly Guid Columbus = IdOf("columbus");

        /// <summary>Nicolaus Copernicus.</summary>
        public static readonly Guid Copernicus = IdOf("copernicus");

        /// <summary>Galileo Galilei.</summary>
        public static readonly Guid Galileo = IdOf("galileo");

        /// <summary>Isaac Newton (was a Discoverer profile and a Creator profile).</summary>
        public static readonly Guid Newton = IdOf("newton");

        /// <summary>Charles Darwin.</summary>
        public static readonly Guid Darwin = IdOf("darwin");

        /// <summary>Leonardo da Vinci (was a Discoverer profile and a Creator profile).</summary>
        public static readonly Guid Leonardo = IdOf("leonardo");

        /// <summary>Aristotle (was a Discoverer profile and a Believer profile).</summary>
        public static readonly Guid Aristotle = IdOf("aristotle");

        /// <summary>Antonie van Leeuwenhoek.</summary>
        public static readonly Guid Leeuwenhoek = IdOf("leeuwenhoek");

        /// <summary>Marie Curie.</summary>
        public static readonly Guid Curie = IdOf("curie");

        /// <summary>James Watt (was a Discoverer profile and a Creator profile).</summary>
        public static readonly Guid Watt = IdOf("watt");

        /// <summary>Claudius Ptolemy.</summary>
        public static readonly Guid Ptolemy = IdOf("ptolemy");

        /// <summary>William Shakespeare.</summary>
        public static readonly Guid Shakespeare = IdOf("shakespeare");

        /// <summary>Michelangelo Buonarroti.</summary>
        public static readonly Guid Michelangelo = IdOf("michelangelo");

        /// <summary>Johann Sebastian Bach.</summary>
        public static readonly Guid Bach = IdOf("bach");

        /// <summary>Johannes Gutenberg.</summary>
        public static readonly Guid Gutenberg = IdOf("gutenberg");

        /// <summary>Wolfgang Amadeus Mozart.</summary>
        public static readonly Guid Mozart = IdOf("mozart");

        /// <summary>Thomas Aquinas.</summary>
        public static readonly Guid Aquinas = IdOf("aquinas");

        /// <summary>Martin Luther.</summary>
        public static readonly Guid Luther = IdOf("luther");

        /// <summary>Confucius.</summary>
        public static readonly Guid Confucius = IdOf("confucius");

        /// <summary>Siddhartha Gautama (Buddha).</summary>
        public static readonly Guid Buddha = IdOf("buddha");

        /// <summary>Moses Maimonides.</summary>
        public static readonly Guid Maimonides = IdOf("maimonides");

        /// <summary>Plato.</summary>
        public static readonly Guid Plato = IdOf("plato");

        /// <summary>The id of the profile seeded for the person with <paramref name="personKey"/>.</summary>
        /// <param name="personKey">The lower-case key of the person.</param>
        /// <returns>The deterministic id.</returns>
        public static Guid IdOf(string personKey) => DeterministicGuid.FromString("demos:reputation-profile:" + personKey);
    }
}
