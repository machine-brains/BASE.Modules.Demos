namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>
    /// Opaque copy of the default Persona ids that Social seeds for the 22 historical people behind
    /// the Demos profiles.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Demos must not reference Social (sibling modules depend only on Sys), so it keeps these ids
    /// as opaque values, exactly as it used to keep a person id on each profile. Social is the
    /// owner: its <c>HistoricalPersonaSeedData</c> creates the Persons, identities and Personas
    /// under the same values (Persona Profile plan, owner decision D1, 2026-11-28).
    /// </para>
    /// <para>
    /// Consistency: the solution test <c>HistoricalPersonaLinkSeedTests</c> fails when a value
    /// here has no matching Social Persona, so the two copies cannot drift silently. A link to a
    /// Persona that does not exist is never shown: the Persona Profiles service checks both ends.
    /// </para>
    /// </remarks>
    public static class DemosHistoricalPersonaIds
    {
        /// <summary>Christopher Columbus.</summary>
        public static readonly Guid Columbus = new("21000001-0001-0001-0001-000000000001");

        /// <summary>Nicolaus Copernicus.</summary>
        public static readonly Guid Copernicus = new("21000001-0001-0001-0001-000000000002");

        /// <summary>Galileo Galilei.</summary>
        public static readonly Guid Galileo = new("21000001-0001-0001-0001-000000000003");

        /// <summary>Isaac Newton (Discoverer and Creator).</summary>
        public static readonly Guid Newton = new("21000001-0001-0001-0001-000000000004");

        /// <summary>Charles Darwin.</summary>
        public static readonly Guid Darwin = new("21000001-0001-0001-0001-000000000005");

        /// <summary>Leonardo da Vinci (Discoverer and Creator).</summary>
        public static readonly Guid Leonardo = new("21000001-0001-0001-0001-000000000006");

        /// <summary>Aristotle (Discoverer and Believer).</summary>
        public static readonly Guid Aristotle = new("21000001-0001-0001-0001-000000000007");

        /// <summary>Antonie van Leeuwenhoek.</summary>
        public static readonly Guid Leeuwenhoek = new("21000001-0001-0001-0001-000000000008");

        /// <summary>Marie Curie.</summary>
        public static readonly Guid Curie = new("21000001-0001-0001-0001-000000000009");

        /// <summary>James Watt (Discoverer and Creator).</summary>
        public static readonly Guid Watt = new("21000001-0001-0001-0001-000000000010");

        /// <summary>Claudius Ptolemy.</summary>
        public static readonly Guid Ptolemy = new("21000001-0001-0001-0001-000000000011");

        /// <summary>William Shakespeare.</summary>
        public static readonly Guid Shakespeare = new("21000002-0002-0002-0002-000000000001");

        /// <summary>Michelangelo Buonarroti.</summary>
        public static readonly Guid Michelangelo = new("21000002-0002-0002-0002-000000000002");

        /// <summary>Johann Sebastian Bach.</summary>
        public static readonly Guid Bach = new("21000002-0002-0002-0002-000000000003");

        /// <summary>Johannes Gutenberg.</summary>
        public static readonly Guid Gutenberg = new("21000002-0002-0002-0002-000000000005");

        /// <summary>Wolfgang Amadeus Mozart.</summary>
        public static readonly Guid Mozart = new("21000002-0002-0002-0002-000000000006");

        /// <summary>Thomas Aquinas.</summary>
        public static readonly Guid Aquinas = new("21000003-0003-0003-0003-000000000001");

        /// <summary>Martin Luther.</summary>
        public static readonly Guid Luther = new("21000003-0003-0003-0003-000000000002");

        /// <summary>Confucius.</summary>
        public static readonly Guid Confucius = new("21000003-0003-0003-0003-000000000003");

        /// <summary>Siddhartha Gautama (Buddha).</summary>
        public static readonly Guid Buddha = new("21000003-0003-0003-0003-000000000004");

        /// <summary>Moses Maimonides.</summary>
        public static readonly Guid Maimonides = new("21000003-0003-0003-0003-000000000005");

        /// <summary>Plato.</summary>
        public static readonly Guid Plato = new("21000003-0003-0003-0003-000000000007");
    }
}
