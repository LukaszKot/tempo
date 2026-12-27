using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tempo.Settings.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227123055_SyncedRecords : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Appearance",
            schema: "settings",
            table: "AccountSettings",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "System");

        migrationBuilder.AddColumn<string>(
            name: "BreakCompleteSound",
            schema: "settings",
            table: "AccountSettings",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Chime");

        migrationBuilder.AddColumn<int>(
            name: "BreakCompleteVolume",
            schema: "settings",
            table: "AccountSettings",
            type: "int",
            nullable: false,
            defaultValue: 70);

        migrationBuilder.AddColumn<string>(
            name: "SessionCompleteSound",
            schema: "settings",
            table: "AccountSettings",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Bell");

        migrationBuilder.AddColumn<int>(
            name: "SessionCompleteVolume",
            schema: "settings",
            table: "AccountSettings",
            type: "int",
            nullable: false,
            defaultValue: 70);

        migrationBuilder.AddColumn<long>(
            name: "UpdatedAt",
            schema: "settings",
            table: "AccountSettings",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);

        migrationBuilder.AddColumn<byte[]>(
            name: "Version",
            schema: "settings",
            table: "AccountSettings",
            type: "rowversion",
            rowVersion: true,
            nullable: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Appearance",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "BreakCompleteSound",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "BreakCompleteVolume",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "SessionCompleteSound",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "SessionCompleteVolume",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            schema: "settings",
            table: "AccountSettings");

        migrationBuilder.DropColumn(
            name: "Version",
            schema: "settings",
            table: "AccountSettings");
    }
}
