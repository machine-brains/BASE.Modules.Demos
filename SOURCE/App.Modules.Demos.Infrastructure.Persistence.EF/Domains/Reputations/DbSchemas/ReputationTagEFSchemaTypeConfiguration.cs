using App.Modules.Demos.Domain.Domains.Reputations.Structures.AtRest.Entities.Implementations;
using App.Modules.Demos.Infrastructure.Constants;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Enums;
using App.Modules.Sys.Infrastructure.Domains.Persistence.Relational.EF.Schema;
using App.Modules.Sys.Shared.Domains.Persistence.Relational.Constants.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Modules.Demos.Infrastructure.Domains.Reputations.DbSchemas
{
    /// <summary>EF Core schema configuration for <see cref="ReputationTag"/>.</summary>
    /// <remarks>
    /// <para>
    /// Objective: store the tag tree so a whole branch is one prefix match on <c>Path</c>. Constellation: modelled on the
    /// Sys catalogue category: the self-reference gives <c>Parent</c>, <c>Children</c> and <c>ParentFK</c>; <c>Path</c> holds
    /// the keys from the top down and <c>DisplayPath</c> the titles, both written by the application service.
    /// </para>
    /// <para>
    /// Invariants: the key is unique across the whole tree (the key contract's unique index), and so is the path, which makes
    /// "one tag per place in the tree" a database fact. The parent relationship restricts deletion: a tag with children
    /// cannot be physically removed from under them. <c>Path</c> is kept short because it is indexed
    /// (<see cref="ReputationTagConstants.PathMaximumLength"/>).
    /// </para>
    /// </remarks>
    public sealed class ReputationTagEFSchemaTypeConfiguration : IEFSchemaTypeConfiguration<ReputationTag>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<ReputationTag> builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            int order = 0;

            builder.DefineTable(DbSchemaTableNameConstants.ReputationTag, DbSchemaSchemaNameConstants.Reputations);
            builder.DefineDefaultEntityBase(ref order);
            builder.DefineIHasKey(ref order);
            builder.DefineIHasTitle(ref order);
            builder.DefineIHasDescriptionNullable(ref order);
            builder.DefineIHasEnabled(ref order);
            builder.DefineSelfReferenceHierarchyWithConfiguredFK(
                x => x.Parent,
                x => x.Children,
                x => x.ParentFK,
                ref order,
                DeleteBehavior.Restrict,
                optionalIndexType: IndexType.NonUnique);
            builder.DefineString(x => x.CollectionTitle, ref order, isRequired: false, maxLength: DefaultDbSchemaFieldSizeConstants.x128);
            builder.DefineString(x => x.Path, ref order, isRequired: true, maxLength: ReputationTagConstants.PathMaximumLength, unicode: true);
            builder.DefineString(x => x.DisplayPath, ref order, isRequired: true, maxLength: ReputationTagConstants.DisplayPathMaximumLength);
            builder.DefineBool(x => x.IsPrivateByDefault, ref order, isRequired: true, defaultValue: false);
            builder.DefineIndex(x => x.Path, isUnique: true);
        }
    }
}
