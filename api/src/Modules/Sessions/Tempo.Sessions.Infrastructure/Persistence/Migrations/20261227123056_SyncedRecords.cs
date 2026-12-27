using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tempo.Sessions.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227123056_SyncedRecords : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            schema: "sessions",
            table: "Tags",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "PresetAutoStartBreaks",
            schema: "sessions",
            table: "Tags",
            type: "bit",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "PresetAutoStartSessions",
            schema: "sessions",
            table: "Tags",
            type: "bit",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PresetCycleLength",
            schema: "sessions",
            table: "Tags",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PresetLongBreakMinutes",
            schema: "sessions",
            table: "Tags",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PresetSessionMinutes",
            schema: "sessions",
            table: "Tags",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PresetShortBreakMinutes",
            schema: "sessions",
            table: "Tags",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "UpdatedAt",
            schema: "sessions",
            table: "Tags",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);

        migrationBuilder.AddColumn<byte[]>(
            name: "Version",
            schema: "sessions",
            table: "Tags",
            type: "rowversion",
            rowVersion: true,
            nullable: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsDeleted",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetAutoStartBreaks",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetAutoStartSessions",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetCycleLength",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetLongBreakMinutes",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetSessionMinutes",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "PresetShortBreakMinutes",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            schema: "sessions",
            table: "Tags");

        migrationBuilder.DropColumn(
            name: "Version",
            schema: "sessions",
            table: "Tags");
    }
}
