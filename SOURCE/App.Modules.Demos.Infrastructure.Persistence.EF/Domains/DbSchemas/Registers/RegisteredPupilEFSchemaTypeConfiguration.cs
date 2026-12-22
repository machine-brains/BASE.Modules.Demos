using App.Modules.Demos.Domain.Domains.Registers.Models;
using App.Modules.Demos.Infrastructure.Constants;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Schema;
using App.Modules.Sys.Shared.Domains.Persistence.Relational.Constants.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Modules.Demos.Infrastructure.Domains.DbSchemas.Registers
{
	/// <summary>Schema of the example register; the index serves a list limited by region in one seek per home.</summary>
	public class RegisteredPupilEFSchemaTypeConfiguration : IEFSchemaTypeConfiguration<RegisteredPupil>
	{
		/// <inheritdoc />
		public void Configure(EntityTypeBuilder<RegisteredPupil> builder)
		{
			ArgumentNullException.ThrowIfNull(builder);
			int order = 0;

			builder.DefineTable(DbSchemaTableNameConstants.RegisteredPupils, DbSchemaSchemaNameConstants.Examples);
			builder.DefineDefaultEntityBase(ref order);
			builder.DefineString(x => x.Title, ref order, isRequired: true, maxLength: DefaultDbSchemaFieldSizeConstants.x256);
			builder.DefineString(x => x.NationalNumber, ref order, isRequired: true, maxLength: DefaultDbSchemaFieldSizeConstants.x32);
			builder.DefineString(x => x.DateOfBirth, ref order, isRequired: true, maxLength: DefaultDbSchemaFieldSizeConstants.x16);
			builder.DefineGuid(x => x.RegisterAttributeFK, ref order, isRequired: false, optionalComment: "The region the pupil is filed under.");

			builder.DefineIndex(x => new { x.NationalNumber, x.DateOfBirth });
			builder.DefineIndex(x => new { x.HomeContextFK, x.RegisterAttributeFK, x.ClassificationLevelFK, x.Title });
		}
	}
}
