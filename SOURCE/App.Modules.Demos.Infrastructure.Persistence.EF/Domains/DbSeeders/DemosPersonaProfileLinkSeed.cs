namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>One seeded link from a Demos profile to its historical person's Social Persona.</summary>
    /// <param name="ProfileTypeKey">The profile's record-type key (<c>DemosRecordTypeKeyConstants</c>).</param>
    /// <param name="ProfileId">The seeded profile id.</param>
    /// <param name="PersonaId">The Persona id (an opaque copy, see <see cref="DemosHistoricalPersonaIds"/>).</param>
    public sealed record DemosPersonaProfileLinkSeed(string ProfileTypeKey, Guid ProfileId, Guid PersonaId);
}
