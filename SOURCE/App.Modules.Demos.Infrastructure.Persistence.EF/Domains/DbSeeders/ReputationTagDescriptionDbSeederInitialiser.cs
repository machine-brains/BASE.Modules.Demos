using App.Modules.Demos.Domain.Domains.Reputations.Repositories;
using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Sys.Shared.Domains.Initialisation.Services.Seeding;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Demos.Infrastructure.Domains.DbSeeders.DbSeeders
{
    /// <summary>Brings the description of each of the six locked top tags up to the seeded wording in a database that already holds them.</summary>
    /// <remarks>
    /// <para>
    /// Objective: the collection introductions (Courage, Creators, Discoverers, Seekers, Character) live in the top tags' descriptions
    /// and the list page header shows them. The generic entity reconciler only adds rows that are missing, so a database seeded
    /// before the wording was settled would keep its old text for ever. This step updates the description, and nothing else, of a
    /// seeded top tag whose stored text differs from <see cref="ReputationSeedData"/>.
    /// </para>
    /// <para>
    /// Constellation: <c>ReputationSeedData.Tags (top tags only) -> IReputationTagRepository.FindByKeyIncludingArchivedAsync ->
    /// GetForUpdateAsync -> UpdateAsync</c>. Ordering: after the entity reconciler (order 150), so a first run finds the row it just
    /// inserted already correct and changes nothing.
    /// </para>
    /// <para>
    /// Invariants: only the six locked top tags are touched (the service never renames, moves or removes them, so their seeded text
    /// is the one source of truth); a sub-tag, which a person may add and describe, is never overwritten; running it twice changes
    /// nothing the second time. Rejected alternative: making the generic reconciler update existing rows, which would overwrite
    /// operator-edited values across every module.
    /// </para>
    /// </remarks>
    public sealed class ReputationTagDescriptionDbSeederInitialiser : IModuleDbSeederInitialiser, ISampleDataSeeder
    {
        /// <inheritdoc />
        public string InitialiserName => "ReputationTopTagDescriptions";

        /// <inheritdoc />
        public int Order => 170;

        /// <inheritdoc />
        public void Initialise(IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);
            using IServiceScope scope = serviceProvider.CreateScope();
            InitialiseAsync(scope.ServiceProvider).GetAwaiter().GetResult();
        }

        private static async Task InitialiseAsync(IServiceProvider serviceProvider)
        {
            IReputationTagRepository tags = serviceProvider.GetRequiredService<IReputationTagRepository>();
            foreach (ReputationTag seeded in ReputationSeedData.Tags.Where(tag => tag.ParentFK is null))
            {
                ReputationTag? stored = await tags.FindByKeyIncludingArchivedAsync(seeded.Key).ConfigureAwait(false);
                if (stored is null || string.Equals(stored.Description, seeded.Description, StringComparison.Ordinal))
                {
                    continue;
                }

                ReputationTag? tracked = await tags.GetForUpdateAsync(stored.Id).ConfigureAwait(false);
                if (tracked is null)
                {
                    continue;
                }

                tracked.Description = seeded.Description;
                await tags.UpdateAsync(tracked).ConfigureAwait(false);
            }
        }
    }
}
