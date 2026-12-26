using App.Modules.Sys.Domain.Domains.PersonaProfiles.Repositories;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Configuration;
using App.Modules.Sys.Shared.Domains.Initialisation.Services.Seeding;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>
    /// Seeds the Sys Persona links of the Demos profiles when development runtime seeding is enabled.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Objective: Galileo's Persona lists his Discoverer profile, Leonardo's lists Discoverer and
    /// Creator, and so on (Persona Profile plan steps 3.6 and 6.5). Each row comes from
    /// <see cref="DemosPersonaProfileLinkSeedData"/> and is written through the Sys
    /// <see cref="IPersonaProfileLinkRepository"/>, whose <c>EnsureLinkedAsync</c> is idempotent.
    /// </para>
    /// <para>
    /// Ordering: after Social's demo seeder (order 260), which creates the historical Personas.
    /// The links are opaque, so order is not required for correctness; it only keeps the
    /// development database tidy on a first run. Gated like Social's demo Personas, because outside
    /// Development those Personas do not exist.
    /// </para>
    /// </remarks>
    public sealed class DemosPersonaProfileLinksDbSeederInitialiser : IModuleDbSeederInitialiser, ISampleDataSeeder
    {
        /// <inheritdoc />
        public string InitialiserName => "DemosPersonaProfileLinks";

        /// <inheritdoc />
        public int Order => 270;

        /// <inheritdoc />
        public void Initialise(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);
            using IServiceScope scope = serviceProvider.CreateScope();
            InitialiseAsync(scope.ServiceProvider).GetAwaiter().GetResult();
        }

        private static async Task InitialiseAsync(IServiceProvider serviceProvider)
        {
            PersistenceSeedingConfigurationsGroup seeding = serviceProvider.GetRequiredService<PersistenceSeedingConfigurationsGroup>();
            if (!seeding.Development)
            {
                return;
            }

            IPersonaProfileLinkRepository links = serviceProvider.GetRequiredService<IPersonaProfileLinkRepository>();
            foreach (DemosPersonaProfileLinkSeed link in DemosPersonaProfileLinkSeedData.All)
            {
                await links.EnsureLinkedAsync(link.PersonaId, link.ProfileTypeKey, link.ProfileId).ConfigureAwait(false);
            }
        }
    }
}
