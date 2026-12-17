using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Constants;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Enums;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.DbSchemas
{
    /// <summary>EF Core schema configuration for the <see cref="ReputationProfileTag"/> join.</summary>
    /// <remarks>
    /// <para>
    /// Objective: store a join with its own identity, so it travels the standard seam, while keeping what a composite key
    /// guaranteed: one row per pair and fast lookup by pair (Template <c>ExampleAExampleB</c>).
    /// </para>
    /// <para>
    /// Constellation: each end is a required navigation with its <c>...FK</c> field and no inverse collection; the unique
    /// pair index (derived by <c>DefineIndex</c>) is led by the profile, so "this profile's tags" needs no separate profile
    /// index, and the tag end keeps its own index for "every profile with this tag".
    /// </para>
    /// <para>Invariant: both relationships restrict deletion, so removing a join never removes an end.</para>
    /// </remarks>
    public sealed class ReputationProfileTagEFSchemaTypeConfiguration : IEFSchemaTypeConfiguration<ReputationProfileTag>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ReputationProfileTag> builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            int order = 0;

            builder.DefineTable(DbSchemaTableNameConstants.ReputationProfileTag, DbSchemaSchemaNameConstants.Reputations);
            builder.DefineDefaultEntityBase(ref order);
            builder.DefineRequiredReferenceWithConfiguredFK<ReputationProfileTag, ReputationProfile>(
                x => x.ReputationProfile,
                x => x.ReputationProfileFK,
                ref order,
                onDelete: DeleteBehavior.Restrict,
                optionalIndexType: IndexType.None);
            builder.DefineRequiredReferenceWithConfiguredFK<ReputationProfileTag, ReputationTag>(
                x => x.ReputationTag,
                x => x.ReputationTagFK,
                ref order,
                onDelete: DeleteBehavior.Restrict);
            builder.DefineBool(x => x.IsPublished, ref order, isRequired: true, defaultValue: false);
            builder.DefineIndex(x => new { x.ReputationProfileFK, x.ReputationTagFK }, isUnique: true);
        }
    }
}
