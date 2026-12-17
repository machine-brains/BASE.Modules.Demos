using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Constants;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Schema;
using App.Modules.Sys.Shared.Domains.Persistence.Relational.Constants.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.DbSchemas
{
    /// <summary>EF Core schema configuration for <see cref="ReputationProfile"/>.</summary>
    /// <remarks>
    /// <para>
    /// Objective: store the nine fields the Creator, Discoverer and Believer profiles shared, once. Constellation: the
    /// tags are not columns; they are rows of <see cref="ReputationProfileTag"/> that point here, so this schema declares
    /// no collection and no tag column.
    /// </para>
    /// <para>
    /// Invariant: the schema is built in the BASE order (table, base, Sys contracts, residual properties) so a regenerated
    /// migration stays predictable; the media reference contract supplies the media columns and their navigation.
    /// </para>
    /// </remarks>
    public sealed class ReputationProfileEFSchemaTypeConfiguration : IEFSchemaTypeConfiguration<ReputationProfile>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ReputationProfile> builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            int order = 0;

            builder.DefineTable(DbSchemaTableNameConstants.ReputationProfile, DbSchemaSchemaNameConstants.Reputations);
            builder.DefineDefaultEntityBase(ref order);
            builder.DefineIHasTitle(ref order);
            builder.DefineIHasDescriptionNullable(ref order);
            builder.DefineIHasMediaReference(ref order);
            builder.DefineString(x => x.Nationality, ref order, isRequired: false, maxLength: DefaultDbSchemaFieldSizeConstants.x256);
            builder.DefineInt(x => x.EraFrom, ref order, isRequired: false);
            builder.DefineInt(x => x.EraTo, ref order, isRequired: false);
        }
    }
}
