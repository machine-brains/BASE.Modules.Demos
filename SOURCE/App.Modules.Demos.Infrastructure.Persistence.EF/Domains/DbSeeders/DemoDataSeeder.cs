using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Models;
using App.Modules.Demos.Domain.Domains.Creations.Structures.AtRest.Enums;
using App.Modules.Demos.Domain.Domains.Contributions.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Discoveries.Structures.AtRest.Entities;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Entities;
using App.Modules.Demos.Domain.Domains.Influences.Structures.Enums;
using App.Modules.Sys.Substrate.Domains.Indexes;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>
    /// Seeds the Demos module with rich historical data from the Boorstin Trilogy.
    /// <para>
    /// Populates the discoveries, creations and belief-system contributions of the Reputation Profiles
    /// (one per historical person, declared in <see cref="ReputationSeedData"/>) and a network of influence chains
    /// demonstrating how ideas propagate across disciplines and centuries.
    /// </para>
    /// <para>
    /// All GUIDs are deterministic to ensure idempotent seeding across
    /// environments. Profiles hold no person id: each refers to its historical person's Social
    /// Persona through a Sys <c>PersonaProfileLink</c> (<see cref="GetPersonaProfileLinks"/>), so a
    /// cross-kind figure (Leonardo da Vinci as both Discoverer and Creator) is one profile with one
    /// link. The private fields below are the person each child row belongs to: every one is the same
    /// person's merged Reputation Profile id, whichever kind of child it hangs off.
    /// </para>
    /// </summary>
    internal static class DemoDataSeedData
    {
        // ------------------------------------------------------------------
        //  Discoverer Profile GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _discovererColumbus = ReputationProfileSeedIds.Columbus;
        private static readonly Guid _discovererCopernicus = ReputationProfileSeedIds.Copernicus;
        private static readonly Guid _discovererGalileo = ReputationProfileSeedIds.Galileo;
        private static readonly Guid _discovererNewton = ReputationProfileSeedIds.Newton;
        private static readonly Guid _discovererDarwin = ReputationProfileSeedIds.Darwin;
        private static readonly Guid _discovererLeonardo = ReputationProfileSeedIds.Leonardo;
        private static readonly Guid _discovererAristotle = ReputationProfileSeedIds.Aristotle;
        private static readonly Guid _discovererLeeuwenhoek = ReputationProfileSeedIds.Leeuwenhoek;
        private static readonly Guid _discovererCurie = ReputationProfileSeedIds.Curie;
        private static readonly Guid _discovererWatt = ReputationProfileSeedIds.Watt;

        // ------------------------------------------------------------------
        //  Creator Profile GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _creatorShakespeare = ReputationProfileSeedIds.Shakespeare;
        private static readonly Guid _creatorMichelangelo = ReputationProfileSeedIds.Michelangelo;
        private static readonly Guid _creatorBach = ReputationProfileSeedIds.Bach;
        private static readonly Guid _creatorLeonardo = ReputationProfileSeedIds.Leonardo;
        private static readonly Guid _creatorGutenberg = ReputationProfileSeedIds.Gutenberg;
        private static readonly Guid _creatorMozart = ReputationProfileSeedIds.Mozart;
        private static readonly Guid _creatorNewton = ReputationProfileSeedIds.Newton;
        private static readonly Guid _creatorWatt = ReputationProfileSeedIds.Watt;

        // ------------------------------------------------------------------
        //  Believer Profile GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _believerAquinas = ReputationProfileSeedIds.Aquinas;
        private static readonly Guid _believerLuther = ReputationProfileSeedIds.Luther;
        private static readonly Guid _believerConfucius = ReputationProfileSeedIds.Confucius;
        private static readonly Guid _believerBuddha = ReputationProfileSeedIds.Buddha;
        private static readonly Guid _believerMaimonides = ReputationProfileSeedIds.Maimonides;
        private static readonly Guid _believerAristotle = ReputationProfileSeedIds.Aristotle;
        private static readonly Guid _believerPlato = ReputationProfileSeedIds.Plato;

        // ------------------------------------------------------------------
        //  Discovery GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _discoveryNewWorld = Guid.Parse("30000001-0001-0001-0001-000000000001");
        private static readonly Guid _discoveryHeliocentrism = Guid.Parse("30000001-0001-0001-0001-000000000002");
        private static readonly Guid _discoveryMoonsOfJupiter = Guid.Parse("30000001-0001-0001-0001-000000000003");
        private static readonly Guid _discoveryPhasesOfVenus = Guid.Parse("30000001-0001-0001-0001-000000000004");
        private static readonly Guid _discoveryLawsOfMotion = Guid.Parse("30000001-0001-0001-0001-000000000005");
        private static readonly Guid _discoveryWhiteLight = Guid.Parse("30000001-0001-0001-0001-000000000006");
        private static readonly Guid _discoveryNaturalSelection = Guid.Parse("30000001-0001-0001-0001-000000000007");
        private static readonly Guid _discoveryHumanAnatomy = Guid.Parse("30000001-0001-0001-0001-000000000008");
        private static readonly Guid _discoveryPrinciplesOfFlight = Guid.Parse("30000001-0001-0001-0001-000000000009");
        private static readonly Guid _discoveryFormalLogic = Guid.Parse("30000001-0001-0001-0001-000000000010");
        private static readonly Guid _discoveryClassificationOfLiving = Guid.Parse("30000001-0001-0001-0001-000000000011");
        private static readonly Guid _discoveryMicroorganisms = Guid.Parse("30000001-0001-0001-0001-000000000012");
        private static readonly Guid _discoveryRadioactivity = Guid.Parse("30000001-0001-0001-0001-000000000013");
        private static readonly Guid _discoverySeparateCondenser = Guid.Parse("30000001-0001-0001-0001-000000000014");

        // ------------------------------------------------------------------
        //  Creation GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _creationHamlet = Guid.Parse("30000002-0002-0002-0002-000000000001");
        private static readonly Guid _creationTempest = Guid.Parse("30000002-0002-0002-0002-000000000002");
        private static readonly Guid _creationSistineChapel = Guid.Parse("30000002-0002-0002-0002-000000000003");
        private static readonly Guid _creationDavid = Guid.Parse("30000002-0002-0002-0002-000000000004");
        private static readonly Guid _creationWellTemperedClavier = Guid.Parse("30000002-0002-0002-0002-000000000005");
        private static readonly Guid _creationMassInBMinor = Guid.Parse("30000002-0002-0002-0002-000000000006");
        private static readonly Guid _creationMonaLisa = Guid.Parse("30000002-0002-0002-0002-000000000007");
        private static readonly Guid _creationLastSupper = Guid.Parse("30000002-0002-0002-0002-000000000008");
        private static readonly Guid _creationPrintingPress = Guid.Parse("30000002-0002-0002-0002-000000000009");
        private static readonly Guid _creationGutenbergBible = Guid.Parse("30000002-0002-0002-0002-000000000010");
        private static readonly Guid _creationMarriageOfFigaro = Guid.Parse("30000002-0002-0002-0002-000000000011");
        private static readonly Guid _creationRequiem = Guid.Parse("30000002-0002-0002-0002-000000000012");
        private static readonly Guid _creationPrincipia = Guid.Parse("30000002-0002-0002-0002-000000000013");
        private static readonly Guid _creationFluxions = Guid.Parse("30000002-0002-0002-0002-000000000014");
        private static readonly Guid _creationSteamEngine = Guid.Parse("30000002-0002-0002-0002-000000000015");

        // ------------------------------------------------------------------
        //  Contribution GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _contributionSummaTheologica = Guid.Parse("30000003-0003-0003-0003-000000000001");
        private static readonly Guid _contribution95Theses = Guid.Parse("30000003-0003-0003-0003-000000000002");
        private static readonly Guid _contributionGermanBible = Guid.Parse("30000003-0003-0003-0003-000000000003");
        private static readonly Guid _contributionAnalects = Guid.Parse("30000003-0003-0003-0003-000000000004");
        private static readonly Guid _contributionFourNobleTruths = Guid.Parse("30000003-0003-0003-0003-000000000005");
        private static readonly Guid _contributionGuidePerplexed = Guid.Parse("30000003-0003-0003-0003-000000000006");
        private static readonly Guid _contributionNicomacheanEthics = Guid.Parse("30000003-0003-0003-0003-000000000007");
        private static readonly Guid _contributionMetaphysics = Guid.Parse("30000003-0003-0003-0003-000000000008");
        private static readonly Guid _contributionRepublic = Guid.Parse("30000003-0003-0003-0003-000000000009");

        // ------------------------------------------------------------------
        //  Influence GUIDs
        // ------------------------------------------------------------------

        private static readonly Guid _influenceAristotleToPtolemy = Guid.Parse("40000001-0001-0001-0001-000000000001");
        private static readonly Guid _influenceAristotleToAquinas = Guid.Parse("40000001-0001-0001-0001-000000000002");
        private static readonly Guid _influencePlatoToAristotle = Guid.Parse("40000001-0001-0001-0001-000000000003");
        private static readonly Guid _influenceCopernicusToGalileo = Guid.Parse("40000001-0001-0001-0001-000000000004");
        private static readonly Guid _influenceGalileoToNewton = Guid.Parse("40000001-0001-0001-0001-000000000005");
        private static readonly Guid _influenceNewtonToDarwin = Guid.Parse("40000001-0001-0001-0001-000000000006");
        private static readonly Guid _influenceGutenbergToLuther = Guid.Parse("40000001-0001-0001-0001-000000000007");
        private static readonly Guid _influenceGutenbergToShakespeare = Guid.Parse("40000001-0001-0001-0001-000000000008");
        private static readonly Guid _influenceGutenbergToCopernicus = Guid.Parse("40000001-0001-0001-0001-000000000009");
        private static readonly Guid _influenceLeonardoToGalileo = Guid.Parse("40000001-0001-0001-0001-000000000010");
        private static readonly Guid _influenceLeonardoToMichelangelo = Guid.Parse("40000001-0001-0001-0001-000000000011");
        private static readonly Guid _influenceBachToMozart = Guid.Parse("40000001-0001-0001-0001-000000000012");
        private static readonly Guid _influenceWattToDarwin = Guid.Parse("40000001-0001-0001-0001-000000000013");
        private static readonly Guid _influenceLeeuwenhoekToCurie = Guid.Parse("40000001-0001-0001-0001-000000000014");
        private static readonly Guid _influenceConfuciusToBuddha = Guid.Parse("40000001-0001-0001-0001-000000000015");
        private static readonly Guid _influenceAristotleToMaimonides = Guid.Parse("40000001-0001-0001-0001-000000000016");
        private static readonly Guid _influenceMaimonidesToAquinas = Guid.Parse("40000001-0001-0001-0001-000000000017");

        // ------------------------------------------------------------------
        //  Ptolemy — referenced in influence chains but not in the primary
        //  discoverer list. Included as a minimal discoverer so the
        //  influence from Aristotle → Ptolemy has a valid target profile.
        // ------------------------------------------------------------------

        private static readonly Guid _discovererPtolemy = ReputationProfileSeedIds.Ptolemy;

        // ==================================================================
        //  Persona links
        // ==================================================================

        /// <summary>
        /// Links every seeded Reputation Profile to its historical person's default Social Persona.
        /// </summary>
        /// <remarks>
        /// Written to the Sys link table by <c>DemosPersonaProfileLinksDbSeederInitialiser</c>. Each person has one profile and so
        /// one link, however many kinds they were (Leonardo, Newton and Watt used to have two, Aristotle two). The list itself is
        /// <see cref="ReputationSeedData.PersonaLinks"/>.
        /// </remarks>
        internal static IReadOnlyList<DemosPersonaProfileLinkSeed> GetPersonaProfileLinks()
        {
            return ReputationSeedData.PersonaLinks;
        }

        // ==================================================================
        //  Discoveries
        // ==================================================================

        /// <summary>
        /// Seeds <see cref="Discovery"/> entities representing landmark
        /// moments of empirical insight and exploration.
        /// </summary>
        internal static IEnumerable<Discovery> GetDiscoveries()
        {
            return new[]
            {
                new Discovery
                {
                    Id = _discoveryNewWorld,
                    ReputationProfileId = _discovererColumbus,
                    Title = "New World",
                    Description = "First sustained European contact with the American continents following the transatlantic voyage of 1492.",
                    Year = 1492,
                    LocationName = "Caribbean Sea",
                    Latitude = 18.2,
                    Longitude = -66.5,
                    Significance = "Initiated the Columbian Exchange and permanently linked the Eastern and Western hemispheres."
                },
                new Discovery
                {
                    Id = _discoveryHeliocentrism,
                    ReputationProfileId = _discovererCopernicus,
                    Title = "Heliocentrism",
                    Description = "The model placing the Sun rather than the Earth at the centre of the universe, published in De Revolutionibus Orbium Coelestium.",
                    Year = 1543,
                    LocationName = "Frombork, Poland",
                    Latitude = 54.35,
                    Longitude = 19.68,
                    Significance = "Overturned the Ptolemaic geocentric model and launched the Scientific Revolution."
                },
                new Discovery
                {
                    Id = _discoveryMoonsOfJupiter,
                    ReputationProfileId = _discovererGalileo,
                    Title = "Moons of Jupiter",
                    Description = "Telescopic observation of four moons orbiting Jupiter, demonstrating that not all celestial bodies revolve around the Earth.",
                    Year = 1610,
                    LocationName = "Padua, Italy",
                    Latitude = 45.41,
                    Longitude = 11.88,
                    Significance = "Provided direct observational evidence against geocentrism and bolstered the Copernican model."
                },
                new Discovery
                {
                    Id = _discoveryPhasesOfVenus,
                    ReputationProfileId = _discovererGalileo,
                    Title = "Phases of Venus",
                    Description = "Telescopic observation that Venus exhibits a full set of phases, consistent only with an orbit around the Sun.",
                    Year = 1610,
                    LocationName = "Padua, Italy",
                    Latitude = 45.41,
                    Longitude = 11.88,
                    Significance = "Decisively refuted the Ptolemaic model and confirmed a heliocentric arrangement of the inner planets."
                },
                new Discovery
                {
                    Id = _discoveryLawsOfMotion,
                    ReputationProfileId = _discovererNewton,
                    Title = "Laws of Motion and Universal Gravitation",
                    Description = "Three laws of motion and the inverse-square law of gravitational attraction, unifying terrestrial and celestial mechanics.",
                    Year = 1687,
                    LocationName = "Cambridge, England",
                    Latitude = 52.2,
                    Longitude = 0.12,
                    Significance = "Established the foundation of classical mechanics and dominated physics for over two centuries."
                },
                new Discovery
                {
                    Id = _discoveryWhiteLight,
                    ReputationProfileId = _discovererNewton,
                    Title = "Composition of White Light",
                    Description = "Prism experiments demonstrating that white light is composed of a spectrum of colours that can be separated and recombined.",
                    Year = 1672,
                    LocationName = "Cambridge, England",
                    Latitude = 52.2,
                    Longitude = 0.12,
                    Significance = "Founded the science of optics and overturned the ancient theory that colour is a modification of white light."
                },
                new Discovery
                {
                    Id = _discoveryNaturalSelection,
                    ReputationProfileId = _discovererDarwin,
                    Title = "Natural Selection",
                    Description = "The mechanism by which organisms with favourable traits are more likely to survive and reproduce, driving evolutionary change.",
                    Year = 1859,
                    LocationName = "Down House, Kent",
                    Latitude = 51.33,
                    Longitude = 0.05,
                    Significance = "Provided a unifying explanatory framework for the diversity and adaptation of life on Earth."
                },
                new Discovery
                {
                    Id = _discoveryHumanAnatomy,
                    ReputationProfileId = _discovererLeonardo,
                    Title = "Human Anatomy Studies",
                    Description = "Detailed dissections and anatomical drawings revealing the structure of the human body with unprecedented accuracy.",
                    Year = 1489,
                    LocationName = "Milan, Italy",
                    Latitude = 45.46,
                    Longitude = 9.19,
                    Significance = "Advanced understanding of human anatomy centuries ahead of formal medical science."
                },
                new Discovery
                {
                    Id = _discoveryPrinciplesOfFlight,
                    ReputationProfileId = _discovererLeonardo,
                    Title = "Principles of Flight",
                    Description = "Studies of bird flight and designs for flying machines based on empirical observation of aerodynamic principles.",
                    Year = 1505,
                    LocationName = "Florence, Italy",
                    Latitude = 43.77,
                    Longitude = 11.25,
                    Significance = "Anticipated principles of aerodynamics and inspired centuries of flight research."
                },
                new Discovery
                {
                    Id = _discoveryFormalLogic,
                    ReputationProfileId = _discovererAristotle,
                    Title = "Formal Logic and Syllogism",
                    Description = "The system of deductive reasoning through syllogisms, establishing logic as a formal discipline.",
                    Year = -340,
                    LocationName = "Athens, Greece",
                    Latitude = 37.97,
                    Longitude = 23.72,
                    Significance = "Created the foundation of Western logic that remained definitive until the advent of modern mathematical logic."
                },
                new Discovery
                {
                    Id = _discoveryClassificationOfLiving,
                    ReputationProfileId = _discovererAristotle,
                    Title = "Classification of Living Things",
                    Description = "Systematic observation and categorisation of animal species, distinguishing genera and species by shared characteristics.",
                    Year = -340,
                    LocationName = "Athens, Greece",
                    Latitude = 37.97,
                    Longitude = 23.72,
                    Significance = "Pioneered biological taxonomy and remained the basis of natural history classification until Linnaeus."
                },
                new Discovery
                {
                    Id = _discoveryMicroorganisms,
                    ReputationProfileId = _discovererLeeuwenhoek,
                    Title = "Microorganisms",
                    Description = "First observation of single-celled organisms through hand-crafted high-powered microscope lenses.",
                    Year = 1676,
                    LocationName = "Delft, Netherlands",
                    Latitude = 52.01,
                    Longitude = 4.36,
                    Significance = "Revealed an invisible world of microbial life and founded the discipline of microbiology."
                },
                new Discovery
                {
                    Id = _discoveryRadioactivity,
                    ReputationProfileId = _discovererCurie,
                    Title = "Radioactivity / Polonium and Radium",
                    Description = "Isolation of two new radioactive elements and pioneering research into the nature of radioactive decay.",
                    Year = 1898,
                    LocationName = "Paris, France",
                    Latitude = 48.85,
                    Longitude = 2.35,
                    Significance = "Opened the field of nuclear physics and earned the first Nobel Prizes awarded to a woman."
                },
                new Discovery
                {
                    Id = _discoverySeparateCondenser,
                    ReputationProfileId = _discovererWatt,
                    Title = "Separate Condenser Principle",
                    Description = "The insight that condensing steam in a separate vessel dramatically improves the efficiency of the steam engine.",
                    Year = 1765,
                    LocationName = "Glasgow, Scotland",
                    Latitude = 55.86,
                    Longitude = -4.25,
                    Significance = "Multiplied the efficiency of steam power and catalysed the Industrial Revolution."
                }
            };
        }

        // ==================================================================
        //  Creations
        // ==================================================================

        /// <summary>
        /// Seeds <see cref="Creation"/> entities representing enduring
        /// works of art, literature, music, science, and technology.
        /// </summary>
        internal static IEnumerable<Creation> GetCreations()
        {
            return new[]
            {
                new Creation
                {
                    Id = _creationHamlet,
                    ReputationProfileId = _creatorShakespeare,
                    Title = "Hamlet",
                    Description = "Tragedy exploring the moral complexities of revenge, madness, and mortality through the Prince of Denmark.",
                    Year = 1601,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Literature),
                    Genre = "Tragedy",
                    Significance = "Considered the most influential play in the English language and a cornerstone of Western drama."
                },
                new Creation
                {
                    Id = _creationTempest,
                    ReputationProfileId = _creatorShakespeare,
                    Title = "The Tempest",
                    Description = "Romance exploring themes of power, magic, forgiveness, and colonial encounter on an enchanted island.",
                    Year = 1611,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Literature),
                    Genre = "Romance",
                    Significance = "Shakespeare's final solo play and a profound meditation on art, authority, and reconciliation."
                },
                new Creation
                {
                    Id = _creationSistineChapel,
                    ReputationProfileId = _creatorMichelangelo,
                    Title = "Sistine Chapel Ceiling",
                    Description = "Monumental fresco cycle depicting scenes from Genesis, painted on the vault of the Sistine Chapel in Vatican City.",
                    Year = 1512,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.VisualArt),
                    Genre = "Fresco",
                    Significance = "One of the supreme achievements of Renaissance art and a defining masterpiece of Western visual culture."
                },
                new Creation
                {
                    Id = _creationDavid,
                    ReputationProfileId = _creatorMichelangelo,
                    Title = "David",
                    Description = "Monumental marble sculpture of the biblical hero David, embodying the Renaissance ideal of human beauty and civic virtue.",
                    Year = 1504,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.VisualArt),
                    Genre = "Sculpture",
                    Significance = "A symbol of Florentine strength and one of the most recognised works of sculpture in history."
                },
                new Creation
                {
                    Id = _creationWellTemperedClavier,
                    ReputationProfileId = _creatorBach,
                    Title = "Well-Tempered Clavier",
                    Description = "Collection of preludes and fugues in all 24 major and minor keys, demonstrating the viability of well temperament.",
                    Year = 1722,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Music),
                    Genre = "Keyboard",
                    Significance = "A foundational work for keyboard technique and a touchstone for every subsequent generation of composers."
                },
                new Creation
                {
                    Id = _creationMassInBMinor,
                    ReputationProfileId = _creatorBach,
                    Title = "Mass in B Minor",
                    Description = "Monumental choral setting of the Latin Mass regarded as one of the greatest compositions in the history of music.",
                    Year = 1749,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Music),
                    Genre = "Choral / Sacred",
                    Significance = "Represents the culmination of Baroque choral writing and a universal statement of musical faith."
                },
                new Creation
                {
                    Id = _creationMonaLisa,
                    ReputationProfileId = _creatorLeonardo,
                    Title = "Mona Lisa",
                    Description = "Half-length portrait renowned for its sfumato technique, enigmatic expression, and atmospheric landscape.",
                    Year = 1503,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.VisualArt),
                    Genre = "Portrait",
                    Significance = "The most famous painting in the world and an enduring icon of Renaissance art."
                },
                new Creation
                {
                    Id = _creationLastSupper,
                    ReputationProfileId = _creatorLeonardo,
                    Title = "The Last Supper",
                    Description = "Mural depicting the moment Christ announces one of his disciples will betray him, painted in the refectory of Santa Maria delle Grazie.",
                    Year = 1498,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.VisualArt),
                    Genre = "Mural",
                    Significance = "A masterpiece of narrative composition and one of the most studied works in art history."
                },
                new Creation
                {
                    Id = _creationPrintingPress,
                    ReputationProfileId = _creatorGutenberg,
                    Title = "Printing Press",
                    Description = "Mechanical movable-type printing system that enabled the mass production of books and printed material.",
                    Year = 1440,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Technology),
                    Genre = "Mechanical Innovation",
                    Significance = "Arguably the most transformative invention of the second millennium, enabling the democratisation of knowledge."
                },
                new Creation
                {
                    Id = _creationGutenbergBible,
                    ReputationProfileId = _creatorGutenberg,
                    Title = "Gutenberg Bible",
                    Description = "The first major book printed using movable type in the West, a Latin Vulgate Bible of extraordinary craftsmanship.",
                    Year = 1455,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Literature),
                    Genre = "Sacred Text",
                    Significance = "Demonstrated the commercial and cultural viability of printed books, launching the print revolution."
                },
                new Creation
                {
                    Id = _creationMarriageOfFigaro,
                    ReputationProfileId = _creatorMozart,
                    Title = "The Marriage of Figaro",
                    Description = "Comic opera in four acts based on Beaumarchais's play, blending wit, emotional depth, and social commentary.",
                    Year = 1786,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Music),
                    Genre = "Opera",
                    Significance = "A pinnacle of operatic art that redefined the integration of music and dramatic characterisation."
                },
                new Creation
                {
                    Id = _creationRequiem,
                    ReputationProfileId = _creatorMozart,
                    Title = "Requiem",
                    Description = "Unfinished Requiem Mass in D minor composed in the final weeks of Mozart's life, completed posthumously.",
                    Year = 1791,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Music),
                    Genre = "Choral / Sacred",
                    Significance = "One of the most celebrated and emotionally powerful sacred choral works ever composed."
                },
                new Creation
                {
                    Id = _creationPrincipia,
                    ReputationProfileId = _creatorNewton,
                    Title = "Principia Mathematica",
                    Description = "Philosophiæ Naturalis Principia Mathematica, laying out the laws of motion and universal gravitation in mathematical form.",
                    Year = 1687,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Science),
                    Genre = "Treatise",
                    Significance = "The single most influential scientific publication in history, unifying terrestrial and celestial mechanics."
                },
                new Creation
                {
                    Id = _creationFluxions,
                    ReputationProfileId = _creatorNewton,
                    Title = "Method of Fluxions (Calculus)",
                    Description = "Development of the mathematical method of fluxions, Newton's formulation of infinitesimal calculus.",
                    Year = 1671,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Science),
                    Genre = "Mathematical Method",
                    Significance = "Provided the mathematical language essential for physics, engineering, and the modern sciences."
                },
                new Creation
                {
                    Id = _creationSteamEngine,
                    ReputationProfileId = _creatorWatt,
                    Title = "Steam Engine (Improved)",
                    Description = "Watt's improved steam engine with a separate condenser, dramatically increasing thermal efficiency.",
                    Year = 1776,
                    CreativeMediumId = DeterministicGuid.FromEnum(CreativeMedium.Technology),
                    Genre = "Mechanical Engineering",
                    Significance = "Powered the factories, mines, and transport networks of the Industrial Revolution."
                }
            };
        }

        // ==================================================================
        //  Contributions (Believers)
        // ==================================================================

        /// <summary>
        /// Seeds <see cref="Contribution"/> entities representing landmark
        /// works of faith, philosophy, and ideological vision.
        /// </summary>
        internal static IEnumerable<Contribution> GetContributions()
        {
            return new[]
            {
                new Contribution
                {
                    Id = _contributionSummaTheologica,
                    ReputationProfileId = _believerAquinas,
                    Title = "Summa Theologica",
                    Description = "Comprehensive theological treatise synthesising Aristotelian philosophy with Christian doctrine across five volumes.",
                    Year = 1274,
                    TraditionName = "Christianity / Scholasticism",
                    Significance = "The most influential work of medieval theology and a pillar of Catholic intellectual tradition."
                },
                new Contribution
                {
                    Id = _contribution95Theses,
                    ReputationProfileId = _believerLuther,
                    Title = "95 Theses",
                    Description = "List of propositions challenging the sale of indulgences and papal authority, posted at Wittenberg in 1517.",
                    Year = 1517,
                    TraditionName = "Protestantism",
                    Significance = "Ignited the Protestant Reformation and permanently fractured Western Christendom."
                },
                new Contribution
                {
                    Id = _contributionGermanBible,
                    ReputationProfileId = _believerLuther,
                    Title = "German Translation of Bible",
                    Description = "Luther's translation of the Bible into vernacular German, making scripture accessible to ordinary readers.",
                    Year = 1534,
                    TraditionName = "Protestantism",
                    Significance = "Standardised the German language and advanced the principle of individual scriptural engagement."
                },
                new Contribution
                {
                    Id = _contributionAnalects,
                    ReputationProfileId = _believerConfucius,
                    Title = "Analects",
                    Description = "Collection of sayings and ideas attributed to Confucius, covering ethics, governance, and personal cultivation.",
                    Year = -500,
                    TraditionName = "Confucianism",
                    Significance = "The foundational text of Confucian thought, shaping East Asian civilisation for over two millennia."
                },
                new Contribution
                {
                    Id = _contributionFourNobleTruths,
                    ReputationProfileId = _believerBuddha,
                    Title = "Four Noble Truths",
                    Description = "The core teaching of Buddhism: the truth of suffering, its origin, its cessation, and the path leading to cessation.",
                    Year = -500,
                    TraditionName = "Buddhism",
                    Significance = "The cornerstone of Buddhist philosophy and practice, adopted across Asia and beyond."
                },
                new Contribution
                {
                    Id = _contributionGuidePerplexed,
                    ReputationProfileId = _believerMaimonides,
                    Title = "Guide for the Perplexed",
                    Description = "Philosophical work harmonising Aristotelian rationalism with Jewish theology for intellectually troubled believers.",
                    Year = 1190,
                    TraditionName = "Judaism",
                    Significance = "The foremost work of medieval Jewish philosophy, influential in both Jewish and Christian scholasticism."
                },
                new Contribution
                {
                    Id = _contributionNicomacheanEthics,
                    ReputationProfileId = _believerAristotle,
                    Title = "Nicomachean Ethics",
                    Description = "Treatise on the nature of the good life, virtue, and human flourishing through rational activity of the soul.",
                    Year = -340,
                    TraditionName = "Aristotelian Philosophy",
                    Significance = "The most influential work of Western ethical philosophy and a foundation of virtue ethics."
                },
                new Contribution
                {
                    Id = _contributionMetaphysics,
                    ReputationProfileId = _believerAristotle,
                    Title = "Metaphysics",
                    Description = "Investigation into the nature of being, substance, causation, and the first principles of reality.",
                    Year = -340,
                    TraditionName = "Aristotelian Philosophy",
                    Significance = "Defined the discipline of metaphysics and shaped ontological inquiry for two millennia."
                },
                new Contribution
                {
                    Id = _contributionRepublic,
                    ReputationProfileId = _believerPlato,
                    Title = "The Republic",
                    Description = "Dialogue exploring justice, the ideal state, and the philosopher-king, centred on the Allegory of the Cave.",
                    Year = -375,
                    TraditionName = "Platonism",
                    Significance = "One of the most influential works of philosophy and political theory in Western history."
                }
            };
        }

        // ==================================================================
        //  Influences
        // ==================================================================

        /// <summary>
        /// Seeds <see cref="Influence"/> entities representing directional
        /// chains of intellectual, creative, and spiritual influence
        /// across historical figures and their profile roles.
        /// <para>
        /// Influence chains illustrate how ideas propagate and transform
        /// across disciplines and centuries — from ancient philosophy
        /// through the Scientific Revolution, the printing revolution,
        /// the Renaissance, musical inheritance, and technological
        /// catalysis.
        /// </para>
        /// </summary>
        internal static IEnumerable<Influence> GetInfluences()
        {
            return new[]
            {

                // ----------------------------------------------------------
                //  The Great Chain of Scientific Method
                // ----------------------------------------------------------

                // 1. Aristotle → Ptolemy (logic → astronomy)
                new Influence
                {
                    Id = _influenceAristotleToPtolemy,
                    InfluencerProfileId = _discovererAristotle,
                    InfluencedProfileId = _discovererPtolemy,
                    Description = "Aristotle's cosmological and logical framework provided the philosophical scaffolding for Ptolemy's geocentric astronomical model.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Intellectual),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 2. Aristotle → Aquinas (philosophy → theology)
                new Influence
                {
                    Id = _influenceAristotleToAquinas,
                    InfluencerProfileId = _believerAristotle,
                    InfluencedProfileId = _believerAquinas,
                    Description = "Aristotle's metaphysics and ethics were the intellectual bedrock on which Aquinas constructed the Summa Theologica.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Intellectual),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Transformative)
                },

                // 3. Plato → Aristotle (philosophy → philosophy)
                new Influence
                {
                    Id = _influencePlatoToAristotle,
                    InfluencerProfileId = _believerPlato,
                    InfluencedProfileId = _believerAristotle,
                    Description = "Plato's Academy shaped Aristotle's formative intellectual development; Aristotle's philosophy arose partly in critical dialogue with Plato's theory of Forms.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Transformative)
                },

                // 4. Copernicus → Galileo (heliocentrism → telescopic proof)
                new Influence
                {
                    Id = _influenceCopernicusToGalileo,
                    InfluencerProfileId = _discovererCopernicus,
                    InfluencedProfileId = _discovererGalileo,
                    Description = "Copernicus's heliocentric model motivated Galileo's telescopic observations that provided the first empirical confirmation.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Transformative)
                },

                // 5. Galileo → Newton (experimental method → laws of motion)
                new Influence
                {
                    Id = _influenceGalileoToNewton,
                    InfluencerProfileId = _discovererGalileo,
                    InfluencedProfileId = _discovererNewton,
                    Description = "Galileo's kinematics and experimental methodology laid the groundwork on which Newton built his three laws of motion.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 6. Newton → Darwin (systematic observation → natural philosophy)
                new Influence
                {
                    Id = _influenceNewtonToDarwin,
                    InfluencerProfileId = _discovererNewton,
                    InfluencedProfileId = _discovererDarwin,
                    Description = "Newton's example of explaining natural phenomena through universal laws inspired Darwin's ambition to find a comparable law for biology.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Moderate)
                },

                // ----------------------------------------------------------
                //  The Printing Revolution Chain
                // ----------------------------------------------------------

                // 7. Gutenberg → Luther (printing press → mass distribution of 95 Theses)
                new Influence
                {
                    Id = _influenceGutenbergToLuther,
                    InfluencerProfileId = _creatorGutenberg,
                    InfluencedProfileId = _believerLuther,
                    Description = "Gutenberg's printing press enabled the rapid mass reproduction of Luther's 95 Theses, amplifying the Reformation across Europe.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Transformative)
                },

                // 8. Gutenberg → Shakespeare (printing → mass literacy → theatre audiences)
                new Influence
                {
                    Id = _influenceGutenbergToShakespeare,
                    InfluencerProfileId = _creatorGutenberg,
                    InfluencedProfileId = _creatorShakespeare,
                    Description = "The print revolution expanded literacy and created the reading public that sustained Elizabethan theatre and Shakespeare's audience.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 9. Gutenberg → Copernicus (printing → dissemination of De Revolutionibus)
                new Influence
                {
                    Id = _influenceGutenbergToCopernicus,
                    InfluencerProfileId = _creatorGutenberg,
                    InfluencedProfileId = _discovererCopernicus,
                    Description = "Gutenberg's press enabled the wide dissemination of De Revolutionibus, ensuring Copernicus's heliocentric theory reached scholars across Europe.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // ----------------------------------------------------------
                //  The Renaissance Chain
                // ----------------------------------------------------------

                // 10. Leonardo → Galileo (empirical observation → scientific method)
                new Influence
                {
                    Id = _influenceLeonardoToGalileo,
                    InfluencerProfileId = _discovererLeonardo,
                    InfluencedProfileId = _discovererGalileo,
                    Description = "Leonardo's insistence on empirical observation and systematic experimentation foreshadowed and influenced Galileo's scientific method.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 11. Leonardo → Michelangelo (anatomical study → artistic form)
                new Influence
                {
                    Id = _influenceLeonardoToMichelangelo,
                    InfluencerProfileId = _creatorLeonardo,
                    InfluencedProfileId = _creatorMichelangelo,
                    Description = "Leonardo's anatomical studies and mastery of human proportion influenced Michelangelo's sculptural and painted depiction of the human form.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Moderate)
                },

                // ----------------------------------------------------------
                //  The Music Chain
                // ----------------------------------------------------------

                // 12. Bach → Mozart (counterpoint mastery → classical synthesis)
                new Influence
                {
                    Id = _influenceBachToMozart,
                    InfluencerProfileId = _creatorBach,
                    InfluencedProfileId = _creatorMozart,
                    Description = "Bach's contrapuntal mastery deeply influenced Mozart's later works, particularly his integration of fugal techniques into the Classical style.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Direct),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // ----------------------------------------------------------
                //  The Technology Revolution Chain
                // ----------------------------------------------------------

                // 13. Watt → Darwin (steam engine → global shipping → Voyage of the Beagle)
                new Influence
                {
                    Id = _influenceWattToDarwin,
                    InfluencerProfileId = _discovererWatt,
                    InfluencedProfileId = _discovererDarwin,
                    Description = "Watt's steam engine powered the global shipping networks that enabled Darwin's Voyage of the Beagle and his collection of worldwide specimens.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 14. Leeuwenhoek → Curie (microscopy → scientific instruments → radiation study)
                new Influence
                {
                    Id = _influenceLeeuwenhoekToCurie,
                    InfluencerProfileId = _discovererLeeuwenhoek,
                    InfluencedProfileId = _discovererCurie,
                    Description = "Leeuwenhoek's pioneering use of precision instruments to reveal invisible phenomena established the tradition of instrument-driven discovery that Curie continued.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Moderate)
                },

                // ----------------------------------------------------------
                //  The Philosophy Chain
                // ----------------------------------------------------------

                // 15. Confucius → Buddha (Eastern wisdom traditions, parallel development)
                new Influence
                {
                    Id = _influenceConfuciusToBuddha,
                    InfluencerProfileId = _believerConfucius,
                    InfluencedProfileId = _believerBuddha,
                    Description = "Confucius and Buddha developed parallel Eastern wisdom traditions; their shared cultural milieu fostered complementary ethical frameworks.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Indirect),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Minor)
                },

                // 16. Aristotle → Maimonides (Greek philosophy → Jewish philosophy)
                new Influence
                {
                    Id = _influenceAristotleToMaimonides,
                    InfluencerProfileId = _believerAristotle,
                    InfluencedProfileId = _believerMaimonides,
                    Description = "Aristotle's rational philosophy was the primary intellectual source for Maimonides's Guide for the Perplexed.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Intellectual),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                },

                // 17. Maimonides → Aquinas (Jewish philosophy → Christian philosophy)
                new Influence
                {
                    Id = _influenceMaimonidesToAquinas,
                    InfluencerProfileId = _believerMaimonides,
                    InfluencedProfileId = _believerAquinas,
                    Description = "Maimonides's synthesis of Aristotelian philosophy with monotheistic theology directly informed Aquinas's own scholastic project.",
                    InfluenceTypeId = DeterministicGuid.FromEnum(InfluenceType.Intellectual),
                    InfluenceStrengthId = DeterministicGuid.FromEnum(InfluenceStrength.Major)
                }
            };
        }
    }
}
