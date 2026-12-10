namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>The Persona links of the seeded Demos profiles, for the link seeder and the solution tests.</summary>
    /// <remarks>
    /// A public view over the internal seed data (<c>DemoDataSeedData.GetPersonaProfileLinks</c>), so
    /// <c>HistoricalPersonaLinkSeedTests</c> can prove every link names a seeded profile and a Persona
    /// that Social seeds, without reflection.
    /// </remarks>
    public static class DemosPersonaProfileLinkSeedData
    {
        /// <summary>Gets every seeded profile-to-Persona link.</summary>
        public static IReadOnlyList<DemosPersonaProfileLinkSeed> All { get; } = DemoDataSeedData.GetPersonaProfileLinks();
    }
}
