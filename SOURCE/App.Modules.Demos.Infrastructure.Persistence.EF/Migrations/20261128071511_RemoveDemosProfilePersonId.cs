using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Modules.Demos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDemosProfilePersonId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DiscovererProfile_PersonId",
                schema: "demos_profiles",
                table: "discoverer_profile");

            migrationBuilder.DropIndex(
                name: "IX_CreatorProfile_PersonId",
                schema: "demos_profiles",
                table: "creator_profile");

            migrationBuilder.DropIndex(
                name: "IX_BelieverProfile_PersonId",
                schema: "demos_profiles",
                table: "believer_profile");

            migrationBuilder.DropColumn(
                name: "PersonId",
                schema: "demos_profiles",
                table: "discoverer_profile");

            migrationBuilder.DropColumn(
                name: "PersonId",
                schema: "demos_profiles",
                table: "creator_profile");

            migrationBuilder.DropColumn(
                name: "PersonId",
                schema: "demos_profiles",
                table: "believer_profile");

            migrationBuilder.AlterTable(
                name: "creator_profile",
                schema: "demos_profiles",
                comment: "Creator profile (Boorstin Trilogy): what a historical person made.",
                oldComment: "Creator profile (Boorstin Trilogy). About a Person; PersonId is the boundary FK.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creator_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "creator_profileHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.AlterTable(
                name: "believer_profile",
                schema: "demos_profiles",
                comment: "Believer profile (Boorstin Trilogy): what a historical person believed or taught.",
                oldComment: "Believer profile (Boorstin Trilogy). About a Person; PersonId is the boundary FK.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "believer_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "believer_profileHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Gets or sets the nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Gets or sets the nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<string>(
                name: "FieldOfStudy",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Gets or sets the primary field of study or area of discovery.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Gets or sets the primary field of study or area of discovery.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: true,
                comment: "Gets or sets the approximate end year of the era in which this person was active (negative for BCE).",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Gets or sets the approximate end year of the era in which this person was active (negative for BCE).")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 19);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: true,
                comment: "Gets or sets the approximate start year of the era in which this person was active (negative for BCE).",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Gets or sets the approximate start year of the era in which this person was active (negative for BCE).")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: true,
                comment: "Approximate end year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate end year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 19);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: true,
                comment: "Approximate start year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate start year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreativeMediumId",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "uniqueidentifier",
                nullable: false,
                comment: "Opaque identifier for the related Creative Medium aggregate.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldComment: "Opaque identifier for the related Creative Medium aggregate.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<string>(
                name: "TraditionName",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Name of the religious, philosophical, or ideological tradition.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Name of the religious, philosophical, or ideological tradition.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: true,
                comment: "Approximate end year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate end year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 19);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: true,
                comment: "Approximate start year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate start year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 12);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "creator_profile",
                schema: "demos_profiles",
                comment: "Creator profile (Boorstin Trilogy). About a Person; PersonId is the boundary FK.",
                oldComment: "Creator profile (Boorstin Trilogy): what a historical person made.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creator_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "creator_profileHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.AlterTable(
                name: "believer_profile",
                schema: "demos_profiles",
                comment: "Believer profile (Boorstin Trilogy). About a Person; PersonId is the boundary FK.",
                oldComment: "Believer profile (Boorstin Trilogy): what a historical person believed or taught.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "believer_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "believer_profileHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "demos_profiles")
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Gets or sets the nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Gets or sets the nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<string>(
                name: "FieldOfStudy",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Gets or sets the primary field of study or area of discovery.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Gets or sets the primary field of study or area of discovery.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: true,
                comment: "Gets or sets the approximate end year of the era in which this person was active (negative for BCE).",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Gets or sets the approximate end year of the era in which this person was active (negative for BCE).")
                .Annotation("Relational:ColumnOrder", 19)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "int",
                nullable: true,
                comment: "Gets or sets the approximate start year of the era in which this person was active (negative for BCE).",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Gets or sets the approximate start year of the era in which this person was active (negative for BCE).")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AddColumn<Guid>(
                name: "PersonId",
                schema: "demos_profiles",
                table: "discoverer_profile",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Opaque identifier for the related Person aggregate.")
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: true,
                comment: "Approximate end year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate end year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 19)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "int",
                nullable: true,
                comment: "Approximate start year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate start year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreativeMediumId",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "uniqueidentifier",
                nullable: false,
                comment: "Opaque identifier for the related Creative Medium aggregate.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldComment: "Opaque identifier for the related Creative Medium aggregate.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AddColumn<Guid>(
                name: "PersonId",
                schema: "demos_profiles",
                table: "creator_profile",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Opaque identifier for the related Person aggregate.")
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "TraditionName",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Name of the religious, philosophical, or ideological tradition.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Name of the religious, philosophical, or ideological tradition.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "The (display) title.",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "The (display) title.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "Nationality",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "Nationality or cultural origin.",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "Nationality or cultural origin.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<int>(
                name: "MediaReferenceKind",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Discriminator that declares which media source field is active (None, Font, Media).",
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0,
                oldComment: "Discriminator that declares which media source field is active (None, Font, Media).")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<string>(
                name: "MediaFontKey",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: true,
                comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<Guid>(
                name: "MediaContentFK",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "uniqueidentifier",
                nullable: true,
                comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true,
                oldComment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<int>(
                name: "EraTo",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: true,
                comment: "Approximate end year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate end year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 19)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<int>(
                name: "EraFrom",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "int",
                nullable: true,
                comment: "Approximate start year of active era. Negative = BCE.",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "Approximate start year of active era. Negative = BCE.")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                comment: "The textual Description.",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true,
                oldComment: "The textual Description.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AddColumn<Guid>(
                name: "PersonId",
                schema: "demos_profiles",
                table: "believer_profile",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Opaque identifier for the related Person aggregate.")
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.CreateIndex(
                name: "IX_DiscovererProfile_PersonId",
                schema: "demos_profiles",
                table: "discoverer_profile",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatorProfile_PersonId",
                schema: "demos_profiles",
                table: "creator_profile",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_BelieverProfile_PersonId",
                schema: "demos_profiles",
                table: "believer_profile",
                column: "PersonId");
        }
    }
}
