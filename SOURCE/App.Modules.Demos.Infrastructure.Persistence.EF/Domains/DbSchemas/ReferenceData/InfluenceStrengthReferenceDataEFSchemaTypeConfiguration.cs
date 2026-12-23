using App.Modules.Demos.Domain.Domains.Influences.Structures.Entities;
using App.Modules.Demos.Infrastructure.Constants;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Modules.Demos.Infrastructure.Domains.DbSchemas.ReferenceData
{
    /// <summary>
    /// EF Core schema configuration for <see cref="InfluenceStrengthReferenceData"/>.
    /// <para>
    /// Maps the influence strength reference data table in the ReferenceData schema.
    /// Seed data is provided by <c>InfluenceStrengthReferenceDataSeeder</c>.
    /// </para>
    /// </summary>
    public sealed class InfluenceStrengthReferenceDataEFSchemaTypeConfiguration : IEFSchemaTypeConfiguration<InfluenceStrengthReferenceData>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<InfluenceStrengthReferenceData> builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            int order = 0;

            builder.DefineTable(DbSchemaTableNameConstants.InfluenceStrengthReferenceData, DbSchemaSchemaNameConstants.ReferenceData);
            builder.DefineDefaultReferenceDataEntityBase(ref order);
            builder.DefineIHasGuidId(ref order);
            builder.DefineIHasTimestampMutabilityRecordStateAndAuditability(ref order);
            builder.DefineInt(x => x.EnumValue, ref order, isRequired: false);
            builder.DefineIndex(e => e.EnumValue, isUnique: true, filter: "[EnumValue] IS NOT NULL");
        }
    }
}
