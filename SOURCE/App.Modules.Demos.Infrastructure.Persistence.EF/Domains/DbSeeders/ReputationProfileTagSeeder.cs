using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Initialisation.Services.Seeding;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>Seeds the tags each seeded profile carries.</summary>
    /// <remarks>
    /// Objective: the Reputation demonstration data is declared once in <see cref="ReputationSeedData"/> and handed to the
    /// post-migration reconciler here, so a restart upserts the same deterministic rows and never duplicates them. The
    /// reconciler orders this seeder after the entities it depends on by the EF foreign-key graph (tags, then profiles,
    /// then the joins), so no order is declared here.
    /// </remarks>
    public sealed class ReputationProfileTagSeeder : IEntityDataSeeder<ReputationProfileTag>, ISampleDataSeeder
    {
        /// <inheritdoc/>
        public Task<IEnumerable<ReputationProfileTag>> GetSeedDeclarationsAsync(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);

            return Task.FromResult<IEnumerable<ReputationProfileTag>>(ReputationSeedData.Assignments);
        }
    }
}
