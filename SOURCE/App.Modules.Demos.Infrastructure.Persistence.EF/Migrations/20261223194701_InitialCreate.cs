using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Modules.Demos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "demos_contributions");

            migrationBuilder.EnsureSchema(
                name: "demos_ref");

            migrationBuilder.EnsureSchema(
                name: "demos_examples");

            migrationBuilder.EnsureSchema(
                name: "demos_relationships");

            migrationBuilder.EnsureSchema(
                name: "demos");

            migrationBuilder.EnsureSchema(
                name: "demos_reputations");

            migrationBuilder.CreateTable(
                name: "contribution",
                schema: "demos_contributions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    ReputationProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Reputation Profile aggregate."),
                    Year = table.Column<int>(type: "int", nullable: false, comment: "Year of contribution. Negative = BCE."),
                    TraditionName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Name of the tradition associated with this contribution."),
                    Significance = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "Statement of historical or cultural significance."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Contribution record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Contribution record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contribution", x => x.Id);
                },
                comment: "A specific contribution made by a Reputation Profile. Captures the act of faith, philosophical insight, or ideological initiative and its significance.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "contributionHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "creation",
                schema: "demos_contributions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    ReputationProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Reputation Profile aggregate."),
                    CreativeMediumId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Creative Medium aggregate."),
                    Year = table.Column<int>(type: "int", nullable: false, comment: "Year of creation. Negative = BCE."),
                    Genre = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Genre or sub-category within the medium."),
                    Significance = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "Statement of cultural or artistic significance."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Creation record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Creation record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_creation", x => x.Id);
                },
                comment: "A specific creative work produced by a Reputation Profile.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creationHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "creative_medium",
                schema: "demos_ref",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    MediaReferenceKind = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "Discriminator that declares which media source field is active (None, Font, Media)."),
                    MediaFontKey = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true, comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font."),
                    MediaContentFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise."),
                    DisplayStyleHint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true, comment: "A Hint on how to display the item. Consider using the field for a Classname that will mean something to the UX interface."),
                    DisplayOrderHint = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "A Hint to the Interface (UI/API) to organise item order on initial display. Non-unique. May be overridden by MRU settings."),
                    Value = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Stores the Value value for the Creative Medium Reference Data record."),
                    FromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the start datetime."),
                    ToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the end datetime."),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    EnumValue = table.Column<int>(type: "int", nullable: true, comment: "The integer value from the enum. For system-seeded records, this matches the enum value exactly."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Creative Medium Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Creative Medium Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_creative_medium", x => x.Id);
                    table.ForeignKey(
                        name: "FK_creative_medium_MediaContents_MediaContentFK",
                        column: x => x.MediaContentFK,
                        principalSchema: "sys_core",
                        principalTable: "MediaContents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Reference data entity representing a creative medium (Literature, VisualArt, Music, Architecture, Science, Technology, Philosophy). Converts the enum into a reference data table so that referential integrity can be enforced at the database level and UX can display medium labels dynamically. Deterministic GUIDs: System-seeded entries use GUIDs derived from the enum integer value via DeterministicGuid.FromEnum.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creative_mediumHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "discovery",
                schema: "demos_contributions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    ReputationProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Reputation Profile aggregate."),
                    Year = table.Column<int>(type: "int", nullable: false, comment: "Year of discovery. Negative = BCE."),
                    LocationName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "Name of the location where the discovery occurred."),
                    Latitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Latitude coordinate of the discovery location."),
                    Longitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Longitude coordinate of the discovery location."),
                    Significance = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "Statement of historical or scientific significance."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Discovery record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Discovery record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_discovery", x => x.Id);
                },
                comment: "A specific discovery made by a Reputation Profile.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "discoveryHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "example_a",
                schema: "demos_examples",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    WorkspaceFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The FK of the related Workspace."),
                    FromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the start datetime."),
                    ToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the end datetime."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    Latitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Optional WGS84 latitude in degrees."),
                    Longitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Optional WGS84 longitude in degrees."),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "Gets or sets whether this example is active."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Example A record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Example A record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_example_a", x => x.Id);
                },
                comment: "Stable parent example used by Demos and consumed by Spike.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "example_aHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "example_b",
                schema: "demos_examples",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    WorkspaceFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The FK of the related Workspace."),
                    FromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the start datetime."),
                    ToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the end datetime."),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The name of the model."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    ExampleAId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Example A aggregate."),
                    Latitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Optional WGS84 latitude in degrees."),
                    Longitude = table.Column<double>(type: "float(10)", precision: 10, scale: 7, nullable: true, comment: "Optional WGS84 longitude in degrees."),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "Gets or sets the deterministic display order within the parent."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Example B record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Example B record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_example_b", x => x.Id);
                },
                comment: "Ordered child example belonging to an ExampleA parent.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "example_bHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "influence",
                schema: "demos_relationships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    InfluencerProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Influencer Profile aggregate."),
                    InfluencedProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Influenced Profile aggregate."),
                    InfluenceTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Influence Type aggregate."),
                    InfluenceStrengthId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Influence Strength aggregate."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Influence record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Influence record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_influence", x => x.Id);
                },
                comment: "Directional influence relationship between two Reputation Profiles. Captures who influenced whom, the nature of that influence, and its strength. Both profile references are opaque boundary ids (the same module, no navigation properties); the kind of person is no longer stored because the profile's tags say it.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influenceHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_relationships")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "influence_strength",
                schema: "demos_ref",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    MediaReferenceKind = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "Discriminator that declares which media source field is active (None, Font, Media)."),
                    MediaFontKey = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true, comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font."),
                    MediaContentFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise."),
                    DisplayStyleHint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true, comment: "A Hint on how to display the item. Consider using the field for a Classname that will mean something to the UX interface."),
                    DisplayOrderHint = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "A Hint to the Interface (UI/API) to organise item order on initial display. Non-unique. May be overridden by MRU settings."),
                    Value = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Stores the Value value for the Influence Strength Reference Data record."),
                    FromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the start datetime."),
                    ToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the end datetime."),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    EnumValue = table.Column<int>(type: "int", nullable: true, comment: "The integer value from the enum. For system-seeded records, this matches the enum value exactly."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Influence Strength Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Influence Strength Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_influence_strength", x => x.Id);
                    table.ForeignKey(
                        name: "FK_influence_strength_MediaContents_MediaContentFK",
                        column: x => x.MediaContentFK,
                        principalSchema: "sys_core",
                        principalTable: "MediaContents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Reference data entity representing the magnitude of an influence relationship (Minor, Moderate, Major, Transformative). Converts the enum into a reference data table so that referential integrity can be enforced at the database level and UX can display strength labels dynamically. Deterministic GUIDs: System-seeded entries use GUIDs derived from the enum integer value via DeterministicGuid.FromEnum.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influence_strengthHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "influence_type",
                schema: "demos_ref",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    MediaReferenceKind = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "Discriminator that declares which media source field is active (None, Font, Media)."),
                    MediaFontKey = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true, comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font."),
                    MediaContentFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise."),
                    DisplayStyleHint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true, comment: "A Hint on how to display the item. Consider using the field for a Classname that will mean something to the UX interface."),
                    DisplayOrderHint = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "A Hint to the Interface (UI/API) to organise item order on initial display. Non-unique. May be overridden by MRU settings."),
                    Value = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Stores the Value value for the Influence Type Reference Data record."),
                    FromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the start datetime."),
                    ToUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the end datetime."),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    EnumValue = table.Column<int>(type: "int", nullable: true, comment: "The integer value from the enum. For system-seeded records, this matches the enum value exactly."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Influence Type Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Influence Type Reference Data record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_influence_type", x => x.Id);
                    table.ForeignKey(
                        name: "FK_influence_type_MediaContents_MediaContentFK",
                        column: x => x.MediaContentFK,
                        principalSchema: "sys_core",
                        principalTable: "MediaContents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Reference data entity representing the nature of an influence relationship (Direct, Indirect, Intellectual, Spiritual, Artistic, Scientific, Philosophical). Converts the enum into a reference data table so that referential integrity can be enforced at the database level and UX can display influence type labels dynamically. Deterministic GUIDs: System-seeded entries use GUIDs derived from the enum integer value via DeterministicGuid.FromEnum.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influence_typeHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "operation_relationship",
                schema: "demos_relationships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    WorkspaceFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The FK of the related Workspace."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    SourceExampleAId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Source Example A aggregate."),
                    TargetExampleAId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Opaque identifier for the related Target Example A aggregate."),
                    RelationshipKind = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "Gets or sets the domain-owned relationship kind."),
                    Label = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Gets or sets the human-readable relationship label."),
                    IsDirected = table.Column<bool>(type: "bit", nullable: false, comment: "Gets or sets whether the edge has a source-to-target direction."),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "Gets or sets the stable display order among related edges."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Demos Operation Relationship record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Demos Operation Relationship record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operation_relationship", x => x.Id);
                },
                comment: "Explicit peer relationship between two Demos ExampleA operation records.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "operation_relationshipHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_relationships")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "RecordShares",
                schema: "demos",
                columns: table => new
                {
                    GrantFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The grant this row was worked out from."),
                    RecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The shared record."),
                    AudiencePrincipalFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Who it is shared to: a person, an organisation membership or a group node."),
                    ReachFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "How widely the audience reaches (the reference row of the access reach: individual, members, within, members and guests)."),
                    RecordTypeKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The registered record type of the shared record, as it appears in a stored permission key."),
                    RoleDefinitionFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The record role whose actions the share allows; a group share carries the viewing role until each member accepts more."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The record's classification level now."),
                    OpensToLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The highest classification level the share opens."),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false, comment: "True while the record is active and within the level the share opens; false keeps the row but hides it from lists."),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "When the share starts."),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "When the share ends, if it does."),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "The record's title, shortened, so a list sorts shares without joining the record."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "When the record was created."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "When the record last changed.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordShares", x => new { x.GrantFK, x.RecordId });
                },
                comment: "One record shared to one audience, written next to the record so a list can find \"shared with me\" by seeking an index.");

            migrationBuilder.CreateTable(
                name: "registered_pupils",
                schema: "demos_examples",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The pupil's name."),
                    NationalNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, comment: "The national pupil number."),
                    DateOfBirth = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false, comment: "Date of birth, written yyyy-MM-dd, matched exactly."),
                    RegisterAttributeFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The region the pupil is filed under."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Registered Pupil record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Registered Pupil record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registered_pupils", x => x.Id);
                },
                comment: "The example register (access plan step 19.4): a pupil held by one school, findable by another by exact details.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "registered_pupilsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "reputation_profile",
                schema: "demos_reputations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    MediaReferenceKind = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "Discriminator that declares which media source field is active (None, Font, Media)."),
                    MediaFontKey = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true, comment: "Font/icon key media source. Should be set only when MediaReferenceKind is Font."),
                    MediaContentFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to MediaContent when MediaReferenceKind is Media. Null otherwise."),
                    Nationality = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Gets or sets the nationality or cultural origin."),
                    EraFrom = table.Column<int>(type: "int", nullable: true, comment: "Gets or sets the approximate start year of the person's active era. Negative means BCE."),
                    EraTo = table.Column<int>(type: "int", nullable: true, comment: "Gets or sets the approximate end year of the person's active era. Negative means BCE."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Reputation Profile record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Reputation Profile record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reputation_profile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reputation_profile_MediaContents_MediaContentFK",
                        column: x => x.MediaContentFK,
                        principalSchema: "sys_core",
                        principalTable: "MediaContents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "One person's reputation story: who they were, when they lived, where they came from, and the tags that say what they were known for.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "reputation_tag",
                schema: "demos_reputations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ClassificationLevelFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The classification level of the record; null only on rows no rule covers."),
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    ParentFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "The FK of the record's parent record -- if there is one."),
                    CollectionTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "Gets or sets the plural wording used as a page title (for example \"Seekers\"); null means the tag's own title is used instead."),
                    Path = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Gets or sets the stored keys from the top down, each followed by the path separator (for example /seekers/believers/)."),
                    DisplayPath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Gets or sets the titles from the top down for people to read (for example Seekers > Believers)."),
                    IsPrivateByDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Gets or sets whether a profile's use of this tag starts private until its owner publishes it."),
                    HomeContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node the record lives in; roles held on it (or above it, and below) reach the record. Platform when nothing better is known."),
                    ReferenceContextFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("ba5ec0de-0000-0000-0000-000000000001"), comment: "The principal id of the node whose drop-down lists and settings the record uses; the home unless it says otherwise."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Reputation Tag record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Reputation Tag record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reputation_tag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reputation_tag_reputation_tag_ParentFK",
                        column: x => x.ParentFK,
                        principalSchema: "demos_reputations",
                        principalTable: "reputation_tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "One word in the tree of things a person may be known for, such as Creators, Seekers, Believers or Stoics.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_tagHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "reputation_profile_tag",
                schema: "demos_reputations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    ReputationProfileFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the foreign key."),
                    ReputationTagFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the foreign key."),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Gets or sets whether the person chose to show this tag to everyone who can see the profile."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Reputation Profile Tag record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Reputation Profile Tag record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reputation_profile_tag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reputation_profile_tag_reputation_profile_ReputationProfileFK",
                        column: x => x.ReputationProfileFK,
                        principalSchema: "demos_reputations",
                        principalTable: "reputation_profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reputation_profile_tag_reputation_tag_ReputationTagFK",
                        column: x => x.ReputationTagFK,
                        principalSchema: "demos_reputations",
                        principalTable: "reputation_tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "The fact that one Reputation Profile carries one Reputation Tag, and whether the person has chosen to show it.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_profile_tagHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_Access_Archived",
                schema: "demos_contributions",
                table: "contribution",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_contributions",
                table: "contribution",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_Access_HomeContextFK_Level_Title",
                schema: "demos_contributions",
                table: "contribution",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_Access_Walk_CreatedOnUtc",
                schema: "demos_contributions",
                table: "contribution",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_Access_Walk_Title",
                schema: "demos_contributions",
                table: "contribution",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_contribution_ClassificationLevelFK",
                schema: "demos_contributions",
                table: "contribution",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_contribution_Id",
                schema: "demos_contributions",
                table: "contribution",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contribution_RecordState",
                schema: "demos_contributions",
                table: "contribution",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_Contribution_ReputationProfileId",
                schema: "demos_contributions",
                table: "contribution",
                column: "ReputationProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_Access_Archived",
                schema: "demos_contributions",
                table: "creation",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_contributions",
                table: "creation",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_Access_HomeContextFK_Level_Title",
                schema: "demos_contributions",
                table: "creation",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_Access_Walk_CreatedOnUtc",
                schema: "demos_contributions",
                table: "creation",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_Creation_Access_Walk_Title",
                schema: "demos_contributions",
                table: "creation",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_creation_ClassificationLevelFK",
                schema: "demos_contributions",
                table: "creation",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_CreativeMediumId",
                schema: "demos_contributions",
                table: "creation",
                column: "CreativeMediumId");

            migrationBuilder.CreateIndex(
                name: "IX_creation_Id",
                schema: "demos_contributions",
                table: "creation",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_creation_RecordState",
                schema: "demos_contributions",
                table: "creation",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_Creation_ReputationProfileId",
                schema: "demos_contributions",
                table: "creation",
                column: "ReputationProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_creative_medium_Id",
                schema: "demos_ref",
                table: "creative_medium",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_creative_medium_RecordState",
                schema: "demos_ref",
                table: "creative_medium",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeMediumReferenceData_Enabled",
                schema: "demos_ref",
                table: "creative_medium",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeMediumReferenceData_FromUtc",
                schema: "demos_ref",
                table: "creative_medium",
                column: "FromUtc");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeMediumReferenceData_Key",
                schema: "demos_ref",
                table: "creative_medium",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreativeMediumReferenceData_MediaContentFK",
                schema: "demos_ref",
                table: "creative_medium",
                column: "MediaContentFK");

            migrationBuilder.CreateIndex(
                name: "IX_CreativeMediumReferenceData_ToUtc",
                schema: "demos_ref",
                table: "creative_medium",
                column: "ToUtc");

            migrationBuilder.CreateIndex(
                name: "UX_CreativeMediumReferenceData_EnumValue",
                schema: "demos_ref",
                table: "creative_medium",
                column: "EnumValue",
                unique: true,
                filter: "[EnumValue] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_Access_Archived",
                schema: "demos_contributions",
                table: "discovery",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_contributions",
                table: "discovery",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_Access_HomeContextFK_Level_Title",
                schema: "demos_contributions",
                table: "discovery",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_Access_Walk_CreatedOnUtc",
                schema: "demos_contributions",
                table: "discovery",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_Access_Walk_Title",
                schema: "demos_contributions",
                table: "discovery",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_discovery_ClassificationLevelFK",
                schema: "demos_contributions",
                table: "discovery",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_discovery_Id",
                schema: "demos_contributions",
                table: "discovery",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_discovery_RecordState",
                schema: "demos_contributions",
                table: "discovery",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_Discovery_ReputationProfileId",
                schema: "demos_contributions",
                table: "discovery",
                column: "ReputationProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_example_a_ClassificationLevelFK",
                schema: "demos_examples",
                table: "example_a",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_example_a_Id",
                schema: "demos_examples",
                table: "example_a",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_example_a_RecordState",
                schema: "demos_examples",
                table: "example_a",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_Access_Archived",
                schema: "demos_examples",
                table: "example_a",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_examples",
                table: "example_a",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_Access_HomeContextFK_Level_Title",
                schema: "demos_examples",
                table: "example_a",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_Access_Walk_CreatedOnUtc",
                schema: "demos_examples",
                table: "example_a",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_Access_Walk_Title",
                schema: "demos_examples",
                table: "example_a",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_FromUtc",
                schema: "demos_examples",
                table: "example_a",
                column: "FromUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_ToUtc",
                schema: "demos_examples",
                table: "example_a",
                column: "ToUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleA_WorkspaceFK",
                schema: "demos_examples",
                table: "example_a",
                column: "WorkspaceFK");

            migrationBuilder.CreateIndex(
                name: "IX_example_b_ClassificationLevelFK",
                schema: "demos_examples",
                table: "example_b",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_example_b_example_a_id",
                schema: "demos_examples",
                table: "example_b",
                column: "ExampleAId");

            migrationBuilder.CreateIndex(
                name: "IX_example_b_Id",
                schema: "demos_examples",
                table: "example_b",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_example_b_RecordState",
                schema: "demos_examples",
                table: "example_b",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_Access_Archived",
                schema: "demos_examples",
                table: "example_b",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_examples",
                table: "example_b",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_Access_Walk_CreatedOnUtc",
                schema: "demos_examples",
                table: "example_b",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_FromUtc",
                schema: "demos_examples",
                table: "example_b",
                column: "FromUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_Name",
                schema: "demos_examples",
                table: "example_b",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_ToUtc",
                schema: "demos_examples",
                table: "example_b",
                column: "ToUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ExampleB_WorkspaceFK",
                schema: "demos_examples",
                table: "example_b",
                column: "WorkspaceFK");

            migrationBuilder.CreateIndex(
                name: "IX_influence_Id",
                schema: "demos_relationships",
                table: "influence",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Influence_InfluencedProfileId",
                schema: "demos_relationships",
                table: "influence",
                column: "InfluencedProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Influence_InfluencerProfileId",
                schema: "demos_relationships",
                table: "influence",
                column: "InfluencerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Influence_InfluenceStrengthId",
                schema: "demos_relationships",
                table: "influence",
                column: "InfluenceStrengthId");

            migrationBuilder.CreateIndex(
                name: "IX_Influence_InfluenceTypeId",
                schema: "demos_relationships",
                table: "influence",
                column: "InfluenceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_influence_RecordState",
                schema: "demos_relationships",
                table: "influence",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_influence_strength_Id",
                schema: "demos_ref",
                table: "influence_strength",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_influence_strength_RecordState",
                schema: "demos_ref",
                table: "influence_strength",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceStrengthReferenceData_Enabled",
                schema: "demos_ref",
                table: "influence_strength",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceStrengthReferenceData_FromUtc",
                schema: "demos_ref",
                table: "influence_strength",
                column: "FromUtc");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceStrengthReferenceData_Key",
                schema: "demos_ref",
                table: "influence_strength",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceStrengthReferenceData_MediaContentFK",
                schema: "demos_ref",
                table: "influence_strength",
                column: "MediaContentFK");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceStrengthReferenceData_ToUtc",
                schema: "demos_ref",
                table: "influence_strength",
                column: "ToUtc");

            migrationBuilder.CreateIndex(
                name: "UX_InfluenceStrengthReferenceData_EnumValue",
                schema: "demos_ref",
                table: "influence_strength",
                column: "EnumValue",
                unique: true,
                filter: "[EnumValue] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_influence_type_Id",
                schema: "demos_ref",
                table: "influence_type",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_influence_type_RecordState",
                schema: "demos_ref",
                table: "influence_type",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceTypeReferenceData_Enabled",
                schema: "demos_ref",
                table: "influence_type",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceTypeReferenceData_FromUtc",
                schema: "demos_ref",
                table: "influence_type",
                column: "FromUtc");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceTypeReferenceData_Key",
                schema: "demos_ref",
                table: "influence_type",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceTypeReferenceData_MediaContentFK",
                schema: "demos_ref",
                table: "influence_type",
                column: "MediaContentFK");

            migrationBuilder.CreateIndex(
                name: "IX_InfluenceTypeReferenceData_ToUtc",
                schema: "demos_ref",
                table: "influence_type",
                column: "ToUtc");

            migrationBuilder.CreateIndex(
                name: "UX_InfluenceTypeReferenceData_EnumValue",
                schema: "demos_ref",
                table: "influence_type",
                column: "EnumValue",
                unique: true,
                filter: "[EnumValue] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DemosOperationRelationship_SourceExampleAId",
                schema: "demos_relationships",
                table: "operation_relationship",
                column: "SourceExampleAId");

            migrationBuilder.CreateIndex(
                name: "IX_DemosOperationRelationship_TargetExampleAId",
                schema: "demos_relationships",
                table: "operation_relationship",
                column: "TargetExampleAId");

            migrationBuilder.CreateIndex(
                name: "IX_DemosOperationRelationship_WorkspaceFK",
                schema: "demos_relationships",
                table: "operation_relationship",
                column: "WorkspaceFK");

            migrationBuilder.CreateIndex(
                name: "IX_operation_relationship_Id",
                schema: "demos_relationships",
                table: "operation_relationship",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_operation_relationship_RecordState",
                schema: "demos_relationships",
                table: "operation_relationship",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_RecordShare_Audience_Type_Reach_CreatedOnUtc",
                schema: "demos",
                table: "RecordShares",
                columns: new[] { "AudiencePrincipalFK", "RecordTypeKey", "ReachFK", "CreatedOnUtc", "RecordId" },
                descending: new[] { false, false, false, true, false },
                filter: "[IsOpen] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RecordShare_Audience_Type_Reach_Title",
                schema: "demos",
                table: "RecordShares",
                columns: new[] { "AudiencePrincipalFK", "RecordTypeKey", "ReachFK", "Title", "RecordId" },
                filter: "[IsOpen] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RecordShare_Record_Grant",
                schema: "demos",
                table: "RecordShares",
                columns: new[] { "RecordId", "GrantFK" });

            migrationBuilder.CreateIndex(
                name: "IX_registered_pupils_ClassificationLevelFK",
                schema: "demos_examples",
                table: "registered_pupils",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_registered_pupils_Id",
                schema: "demos_examples",
                table: "registered_pupils",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_registered_pupils_RecordState",
                schema: "demos_examples",
                table: "registered_pupils",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_Access_Archived",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_Access_HomeContextFK_Level_Title",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_Access_Walk_CreatedOnUtc",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_Access_Walk_Title",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_HomeContextFK_RegisterAttributeFK_ClassificationLevelFK_Title",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "HomeContextFK", "RegisterAttributeFK", "ClassificationLevelFK", "Title" });

            migrationBuilder.CreateIndex(
                name: "IX_RegisteredPupil_NationalNumber_DateOfBirth",
                schema: "demos_examples",
                table: "registered_pupils",
                columns: new[] { "NationalNumber", "DateOfBirth" });

            migrationBuilder.CreateIndex(
                name: "IX_reputation_profile_ClassificationLevelFK",
                schema: "demos_reputations",
                table: "reputation_profile",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_reputation_profile_Id",
                schema: "demos_reputations",
                table: "reputation_profile",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reputation_profile_RecordState",
                schema: "demos_reputations",
                table: "reputation_profile",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_Access_Archived",
                schema: "demos_reputations",
                table: "reputation_profile",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_reputations",
                table: "reputation_profile",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_Access_HomeContextFK_Level_Title",
                schema: "demos_reputations",
                table: "reputation_profile",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_Access_Walk_CreatedOnUtc",
                schema: "demos_reputations",
                table: "reputation_profile",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_Access_Walk_Title",
                schema: "demos_reputations",
                table: "reputation_profile",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfile_MediaContentFK",
                schema: "demos_reputations",
                table: "reputation_profile",
                column: "MediaContentFK");

            migrationBuilder.CreateIndex(
                name: "IX_reputation_profile_tag_Id",
                schema: "demos_reputations",
                table: "reputation_profile_tag",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reputation_profile_tag_RecordState",
                schema: "demos_reputations",
                table: "reputation_profile_tag",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfileTag_ReputationTagFK",
                schema: "demos_reputations",
                table: "reputation_profile_tag",
                column: "ReputationTagFK");

            migrationBuilder.CreateIndex(
                name: "UX_ReputationProfileTag_ReputationProfileFK_ReputationTagFK",
                schema: "demos_reputations",
                table: "reputation_profile_tag",
                columns: new[] { "ReputationProfileFK", "ReputationTagFK" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reputation_tag_ClassificationLevelFK",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "ClassificationLevelFK");

            migrationBuilder.CreateIndex(
                name: "IX_reputation_tag_Id",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reputation_tag_RecordState",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Access_Archived",
                schema: "demos_reputations",
                table: "reputation_tag",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 5");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Access_HomeContextFK_Level_CreatedOnUtc",
                schema: "demos_reputations",
                table: "reputation_tag",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "CreatedOnUtc", "Id" },
                descending: new[] { false, false, true, false },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Access_HomeContextFK_Level_Title",
                schema: "demos_reputations",
                table: "reputation_tag",
                columns: new[] { "HomeContextFK", "ClassificationLevelFK", "Title", "Id" },
                filter: "[RecordState] = 4");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Access_Walk_CreatedOnUtc",
                schema: "demos_reputations",
                table: "reputation_tag",
                columns: new[] { "CreatedOnUtc", "Id" },
                descending: new[] { true, false },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Access_Walk_Title",
                schema: "demos_reputations",
                table: "reputation_tag",
                columns: new[] { "Title", "Id" },
                filter: "[RecordState] = 4")
                .Annotation("SqlServer:Include", new[] { "HomeContextFK", "ClassificationLevelFK" });

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Enabled",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_Key",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTag_ParentFK",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "ParentFK");

            migrationBuilder.CreateIndex(
                name: "UX_ReputationTag_Path",
                schema: "demos_reputations",
                table: "reputation_tag",
                column: "Path",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contribution",
                schema: "demos_contributions")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "contributionHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "creation",
                schema: "demos_contributions")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creationHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "creative_medium",
                schema: "demos_ref")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "creative_mediumHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "discovery",
                schema: "demos_contributions")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "discoveryHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_contributions")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "example_a",
                schema: "demos_examples")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "example_aHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "example_b",
                schema: "demos_examples")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "example_bHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "influence",
                schema: "demos_relationships")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influenceHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_relationships")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "influence_strength",
                schema: "demos_ref")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influence_strengthHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "influence_type",
                schema: "demos_ref")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "influence_typeHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_ref")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "operation_relationship",
                schema: "demos_relationships")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "operation_relationshipHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_relationships")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "RecordShares",
                schema: "demos");

            migrationBuilder.DropTable(
                name: "registered_pupils",
                schema: "demos_examples")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "registered_pupilsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_examples")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "reputation_profile_tag",
                schema: "demos_reputations")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_profile_tagHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "reputation_profile",
                schema: "demos_reputations")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_profileHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "reputation_tag",
                schema: "demos_reputations")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "reputation_tagHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "demos_reputations")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");
        }
    }
}
