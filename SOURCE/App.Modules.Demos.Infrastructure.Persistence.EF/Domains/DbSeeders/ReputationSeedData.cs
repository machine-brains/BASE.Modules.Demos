using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;
using App.Modules.Sys.Substrate.Domains.Indexes;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>The seed data of the Reputation capability: the tag tree, one profile per historical person and their tags.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the Boorstin demonstration people used to be three tables (Discoverers, Creators, Believers) with three
    /// stories for a person who was two or three of them. This class declares them once, as one Reputation Profile per person
    /// tagged with what they were known for (Reputation Profile plan, Phase 4; owner answers Q1 to Q4).
    /// </para>
    /// <para>
    /// Constellation: <c>this -&gt; ReputationTagSeeder, ReputationProfileSeeder, ReputationProfileTagSeeder (one
    /// IEntityDataSeeder each)</c>, and <c>ReputationProfileSeedIds</c> names the ids the child seeders and the Persona links
    /// use. Path and display path are built here from the keys and titles exactly as the application's tag rules build them at
    /// run time (<c>/seekers/believers/</c> and <c>Seekers &gt; Believers</c>); the EF project cannot reference the Application
    /// project, so the two builders are held equal by a seed test rather than by sharing code.
    /// </para>
    /// <para>
    /// Decisions: a person who was one kind keeps the old text as it was; a person who was several gets the old texts joined
    /// under a short heading per kind (Q4a), and the owner can edit them on screen afterwards. Era, nationality and portrait
    /// come from the first kind that had them (Discoverer, then Creator, then Believer). The Seekers branch is private by
    /// default, and the seeded Seekers assignments are published so the demonstration shows them (plan 4.2). Invariants: every
    /// person with a Creation carries Creators, with a Discovery Discoverers, with a Contribution Seekers (decision D7), so the
    /// seeded data already obeys the rule the services enforce.
    /// </para>
    /// </remarks>
    public static class ReputationSeedData
    {
        private const string TagIdPrefix = "demos:reputation-tag:";
        private const string AssignmentIdPrefix = "demos:reputation-profile-tag:";
        private const string DiscovererHeading = "### Discoverer";
        private const string CreatorHeading = "### Creator";
        private const string SeekerHeading = "### Seeker";

        // The five collection introductions are the owner's Galaxy of Character wording (DOCUMENTATION/02.Purpose/CONTINUUM, 3.1 to 3.5),
        // kept word for word: a sentence saying who the collection is about, then what each profile looks for. They were the
        // text of the four Continuum collection pages (and the old Discoverers page) before those pages were retired, so the
        // tag is now the one place the text lives and the list page header shows it (owner, 2026-12-17).
        private const string CourageDescription =
            "Individuals who acted despite fear, uncertainty, opposition or personal risk."
            + "\n\nParticular attention is given to moral, intellectual and physical courage, and to the distinction between courage, bravery, recklessness and conviction.";

        private const string CreatorsDescription =
            "Individuals who brought into existence new forms of expression, technologies, institutions, methods and possibilities."
            + "\n\nAttention is given to imagination, experimentation, synthesis, refinement and the ability to recognise possibilities not yet apparent to others.";

        private const string DiscoverersDescription =
            "Individuals who extended humanity's understanding of the natural, physical, social and intellectual worlds."
            + "\n\nAttention is given to observation, curiosity, questioning, experimentation and the willingness to reconsider established understanding.";

        // The last sentence is not part of the Galaxy text: it keeps the privacy rule the Seekers tag has always carried.
        private const string SeekersDescription =
            "Individuals who sought understanding, meaning, truth, wisdom and principles by which to live."
            + "\n\nThe undertaking also explores the tension between seeking and believing: how inquiry becomes conviction, how conviction may sustain endeavour, and how attachment to conviction may sometimes inhibit further inquiry."
            + "\n\nA person's Seekers tags are private to them until they choose to show each one.";

        private const string CharacterDescription =
            "Individuals whose choices and conduct provide insight into the development and application of character."
            + "\n\nThe emphasis is not on presenting flawless individuals, but on understanding how character is formed, exercised, tested and sometimes compromised.";

        private static readonly IReadOnlyList<SeedTag> SeedTags =
        [
            new(ReputationTagConstants.TopKeys.Courage, "Courage", null, CourageDescription, false),
            new(ReputationTagConstants.TopKeys.Creators, "Creators", null, CreatorsDescription, false),
            new(ReputationTagConstants.TopKeys.Discoverers, "Discoverers", null, DiscoverersDescription, false),
            new(ReputationTagConstants.TopKeys.Seekers, "Seekers", null, SeekersDescription, true),
            new(ReputationTagConstants.TopKeys.Character, "Character", null, CharacterDescription, false),
            new(ReputationTagConstants.TopKeys.Conquerors, "Conquerors", null, "People known for what they won, by arms or by will.", false),
            new(ReputationTagConstants.SeedSubKeys.Painters, "Painters", ReputationTagConstants.TopKeys.Creators, "Creators in paint, stone and line.", false),
            new(ReputationTagConstants.SeedSubKeys.Writers, "Writers", ReputationTagConstants.TopKeys.Creators, "Creators in words.", false),
            new(ReputationTagConstants.SeedSubKeys.Composers, "Composers", ReputationTagConstants.TopKeys.Creators, "Creators in music.", false),
            new(ReputationTagConstants.SeedSubKeys.Astronomers, "Astronomers", ReputationTagConstants.TopKeys.Discoverers, "Discoverers of the heavens.", false),
            new(ReputationTagConstants.SeedSubKeys.Explorers, "Explorers", ReputationTagConstants.TopKeys.Discoverers, "Discoverers of places.", false),
            new(ReputationTagConstants.SeedSubKeys.Believers, "Believers", ReputationTagConstants.TopKeys.Seekers, "Seekers within a faith or tradition.", true),
            new(ReputationTagConstants.SeedSubKeys.Philosophers, "Philosophers", ReputationTagConstants.TopKeys.Seekers, "Seekers of wisdom by reason.", true),
        ];

        private static readonly IReadOnlyList<SeedPerson> People =
        [
            new("columbus", ReputationProfileSeedIds.Columbus, DemosHistoricalPersonaIds.Columbus, "Christopher Columbus", 1451, 1506, "Genoese",
                "Genoese navigator whose transatlantic voyages opened sustained European contact with the Americas.", null, null,
                [ReputationTagConstants.SeedSubKeys.Explorers]),
            new("copernicus", ReputationProfileSeedIds.Copernicus, DemosHistoricalPersonaIds.Copernicus, "Nicolaus Copernicus", 1473, 1543, "Polish",
                "Renaissance polymath who formulated the heliocentric model of the universe, displacing the Earth from the centre of the cosmos.", null, null,
                [ReputationTagConstants.SeedSubKeys.Astronomers]),
            new("galileo", ReputationProfileSeedIds.Galileo, DemosHistoricalPersonaIds.Galileo, "Galileo Galilei", 1564, 1642, "Italian",
                "Italian astronomer and physicist whose telescopic observations and experiments laid the groundwork for modern observational science.", null, null,
                [ReputationTagConstants.SeedSubKeys.Astronomers]),
            new("newton", ReputationProfileSeedIds.Newton, DemosHistoricalPersonaIds.Newton, "Isaac Newton", 1643, 1727, "English",
                "English mathematician and natural philosopher who unified celestial and terrestrial mechanics through the laws of motion and universal gravitation.",
                "English polymath whose Principia Mathematica and invention of calculus rank among the most influential intellectual creations in history.", null,
                []),
            new("darwin", ReputationProfileSeedIds.Darwin, DemosHistoricalPersonaIds.Darwin, "Charles Darwin", 1809, 1882, "English",
                "English naturalist whose theory of evolution by natural selection transformed the understanding of biological diversity.", null, null,
                []),
            new("leonardo", ReputationProfileSeedIds.Leonardo, DemosHistoricalPersonaIds.Leonardo, "Leonardo da Vinci", 1452, 1519, "Italian",
                "Florentine polymath whose empirical investigations of anatomy, flight, and engineering anticipated modern scientific method.",
                "Florentine polymath whose paintings, including the Mona Lisa and The Last Supper, set enduring standards for artistic achievement.", null,
                [ReputationTagConstants.SeedSubKeys.Painters]),
            new("aristotle", ReputationProfileSeedIds.Aristotle, DemosHistoricalPersonaIds.Aristotle, "Aristotle", -384, -322, "Greek",
                "Greek philosopher who established formal logic and pioneered the systematic classification of knowledge across natural philosophy, ethics, and politics.", null,
                "Greek philosopher whose ethical and metaphysical writings shaped Western philosophy, Christian scholasticism, and Islamic thought for two millennia.",
                [ReputationTagConstants.SeedSubKeys.Philosophers]),
            new("leeuwenhoek", ReputationProfileSeedIds.Leeuwenhoek, DemosHistoricalPersonaIds.Leeuwenhoek, "Antonie van Leeuwenhoek", 1632, 1723, "Dutch",
                "Dutch tradesman and self-taught lens grinder who first observed microorganisms, founding the discipline of microbiology.", null, null,
                []),
            new("curie", ReputationProfileSeedIds.Curie, DemosHistoricalPersonaIds.Curie, "Marie Curie", 1867, 1934, "Polish-French",
                "Polish-French physicist and chemist who conducted pioneering research on radioactivity, discovering polonium and radium.", null, null,
                []),
            new("watt", ReputationProfileSeedIds.Watt, DemosHistoricalPersonaIds.Watt, "James Watt", 1736, 1819, "Scottish",
                "Scottish inventor and mechanical engineer whose separate condenser transformed steam power and catalysed the Industrial Revolution.",
                "Scottish inventor whose improved steam engine with a separate condenser was a decisive technological creation of the Industrial Revolution.", null,
                []),
            new("ptolemy", ReputationProfileSeedIds.Ptolemy, DemosHistoricalPersonaIds.Ptolemy, "Claudius Ptolemy", 100, 170, "Greco-Egyptian",
                "Greco-Egyptian astronomer and mathematician whose geocentric model dominated Western and Islamic astronomy for over a millennium.", null, null,
                [ReputationTagConstants.SeedSubKeys.Astronomers]),
            new("shakespeare", ReputationProfileSeedIds.Shakespeare, DemosHistoricalPersonaIds.Shakespeare, "William Shakespeare", 1564, 1616, "English",
                null, "English playwright and poet widely regarded as the greatest writer in the English language and the world's pre-eminent dramatist.", null,
                [ReputationTagConstants.SeedSubKeys.Writers]),
            new("michelangelo", ReputationProfileSeedIds.Michelangelo, DemosHistoricalPersonaIds.Michelangelo, "Michelangelo Buonarroti", 1475, 1564, "Italian",
                null, "Italian sculptor, painter, and architect whose works in the Sistine Chapel and the statue of David epitomise Renaissance art.", null,
                [ReputationTagConstants.SeedSubKeys.Painters]),
            new("bach", ReputationProfileSeedIds.Bach, DemosHistoricalPersonaIds.Bach, "Johann Sebastian Bach", 1685, 1750, "German",
                null, "German composer and musician whose mastery of counterpoint and harmonic organisation profoundly shaped Western classical music.", null,
                [ReputationTagConstants.SeedSubKeys.Composers]),
            new("gutenberg", ReputationProfileSeedIds.Gutenberg, DemosHistoricalPersonaIds.Gutenberg, "Johannes Gutenberg", 1400, 1468, "German",
                null, "German blacksmith and inventor who introduced mechanical movable-type printing to Europe, revolutionising the dissemination of knowledge.", null,
                []),
            new("mozart", ReputationProfileSeedIds.Mozart, DemosHistoricalPersonaIds.Mozart, "Wolfgang Amadeus Mozart", 1756, 1791, "Austrian",
                null, "Austrian composer and child prodigy whose prolific output in symphonies, operas, and chamber music epitomises the Classical era.", null,
                [ReputationTagConstants.SeedSubKeys.Composers]),
            new("aquinas", ReputationProfileSeedIds.Aquinas, DemosHistoricalPersonaIds.Aquinas, "Thomas Aquinas", 1225, 1274, "Italian",
                null, null, "Italian Dominican friar and theologian who synthesised Aristotelian philosophy with Christian doctrine in the Summa Theologica.",
                [ReputationTagConstants.SeedSubKeys.Believers]),
            new("luther", ReputationProfileSeedIds.Luther, DemosHistoricalPersonaIds.Luther, "Martin Luther", 1483, 1546, "German",
                null, null, "German theologian and reformer whose 95 Theses ignited the Protestant Reformation and reshaped Western Christianity.",
                [ReputationTagConstants.SeedSubKeys.Believers]),
            new("confucius", ReputationProfileSeedIds.Confucius, DemosHistoricalPersonaIds.Confucius, "Confucius", -551, -479, "Chinese",
                null, null, "Chinese philosopher whose teachings on ethics, family loyalty, and governance became the foundation of East Asian moral and political thought.",
                [ReputationTagConstants.SeedSubKeys.Believers]),
            new("buddha", ReputationProfileSeedIds.Buddha, DemosHistoricalPersonaIds.Buddha, "Siddhartha Gautama (Buddha)", -563, -483, "Indian",
                null, null, "Indian spiritual teacher whose Four Noble Truths and Eightfold Path founded Buddhism, one of the world's major wisdom traditions.",
                [ReputationTagConstants.SeedSubKeys.Believers]),
            new("maimonides", ReputationProfileSeedIds.Maimonides, DemosHistoricalPersonaIds.Maimonides, "Moses Maimonides", 1138, 1204, "Andalusian",
                null, null, "Medieval Sephardic Jewish philosopher and Torah scholar whose Guide for the Perplexed harmonised Aristotelian philosophy with Jewish theology.",
                [ReputationTagConstants.SeedSubKeys.Believers]),
            new("plato", ReputationProfileSeedIds.Plato, DemosHistoricalPersonaIds.Plato, "Plato", -428, -348, "Greek",
                null, null, "Athenian philosopher and founder of the Academy whose theory of Forms and political philosophy profoundly influenced Western thought.",
                [ReputationTagConstants.SeedSubKeys.Philosophers]),
        ];

        /// <summary>Gets the tag tree: the six top tags and the first sub-tags, parents before children.</summary>
        public static IReadOnlyList<ReputationTag> Tags { get; } = BuildTags();

        /// <summary>Gets one merged Reputation Profile per historical person.</summary>
        public static IReadOnlyList<ReputationProfile> Profiles { get; } = BuildProfiles();

        /// <summary>Gets the tags each seeded profile carries: its top tags and its sub-tag, the Seekers ones published.</summary>
        public static IReadOnlyList<ReputationProfileTag> Assignments { get; } = BuildAssignments();

        /// <summary>Gets the link from each seeded profile to its historical person's Social Persona.</summary>
        public static IReadOnlyList<DemosPersonaProfileLinkSeed> PersonaLinks { get; } = People
            .Select(person => new DemosPersonaProfileLinkSeed(DemosRecordTypeKeyConstants.ReputationProfile, person.ProfileId, person.PersonaId))
            .ToArray();

        /// <summary>The deterministic id of the tag with <paramref name="key"/>.</summary>
        /// <param name="key">The tag's stable key.</param>
        /// <returns>The id every machine derives.</returns>
        public static Guid TagIdOf(string key) => DeterministicGuid.FromString(TagIdPrefix + key);

        private static Guid AssignmentIdOf(string personKey, string tagKey) =>
            DeterministicGuid.FromString(AssignmentIdPrefix + personKey + ":" + tagKey);

        private static IReadOnlyList<ReputationTag> BuildTags()
        {
            Dictionary<string, SeedTag> byKey = SeedTags.ToDictionary(tag => tag.Key, StringComparer.Ordinal);
            return SeedTags.Select(tag =>
            {
                SeedTag? parent = tag.ParentKey is null ? null : byKey[tag.ParentKey];
                string path = ReputationTagConstants.PathSeparator + (parent is null ? string.Empty : parent.Key + ReputationTagConstants.PathSeparator)
                    + tag.Key + ReputationTagConstants.PathSeparator;
                string displayPath = parent is null ? tag.Title : parent.Title + ReputationTagConstants.DisplayPathSeparator + tag.Title;
                return new ReputationTag
                {
                    Id = TagIdOf(tag.Key),
                    Key = tag.Key,
                    Title = tag.Title,
                    Description = tag.Description,
                    CollectionTitle = null,
                    ParentFK = parent is null ? null : TagIdOf(parent.Key),
                    Path = path,
                    DisplayPath = displayPath,
                    IsPrivateByDefault = tag.IsPrivate,
                    Enabled = true,
                };
            }).ToArray();
        }

        private static IReadOnlyList<ReputationProfile> BuildProfiles() =>
            People.Select(person => new ReputationProfile
            {
                Id = person.ProfileId,
                Title = person.Title,
                Description = person.Story(),
                EraFrom = person.EraFrom,
                EraTo = person.EraTo,
                Nationality = person.Nationality,
            }).ToArray();

        private static IReadOnlyList<ReputationProfileTag> BuildAssignments()
        {
            Dictionary<string, SeedTag> byKey = SeedTags.ToDictionary(tag => tag.Key, StringComparer.Ordinal);
            List<ReputationProfileTag> rows = [];
            foreach (SeedPerson person in People)
            {
                foreach (string tagKey in person.TagKeys())
                {
                    rows.Add(new ReputationProfileTag
                    {
                        Id = AssignmentIdOf(person.Key, tagKey),
                        ReputationProfileFK = person.ProfileId,
                        ReputationTagFK = TagIdOf(tagKey),
                        IsPublished = byKey[tagKey].IsPrivate,
                    });
                }
            }

            return rows;
        }

        private sealed record SeedTag(string Key, string Title, string? ParentKey, string Description, bool IsPrivate);

        private sealed record SeedPerson(
            string Key,
            Guid ProfileId,
            Guid PersonaId,
            string Title,
            int EraFrom,
            int EraTo,
            string Nationality,
            string? DiscovererText,
            string? CreatorText,
            string? SeekerText,
            string[] SubTagKeys)
        {
            public string Story()
            {
                List<(string Heading, string Text)> parts = [];
                if (this.DiscovererText is not null)
                {
                    parts.Add((DiscovererHeading, this.DiscovererText));
                }

                if (this.CreatorText is not null)
                {
                    parts.Add((CreatorHeading, this.CreatorText));
                }

                if (this.SeekerText is not null)
                {
                    parts.Add((SeekerHeading, this.SeekerText));
                }

                return parts.Count == 1
                    ? parts[0].Text
                    : string.Join("\n\n", parts.Select(part => part.Heading + "\n\n" + part.Text));
            }

            public IEnumerable<string> TagKeys()
            {
                if (this.DiscovererText is not null)
                {
                    yield return ReputationTagConstants.TopKeys.Discoverers;
                }

                if (this.CreatorText is not null)
                {
                    yield return ReputationTagConstants.TopKeys.Creators;
                }

                if (this.SeekerText is not null)
                {
                    yield return ReputationTagConstants.TopKeys.Seekers;
                }

                foreach (string sub in this.SubTagKeys)
                {
                    yield return sub;
                }
            }
        }
    }
}
