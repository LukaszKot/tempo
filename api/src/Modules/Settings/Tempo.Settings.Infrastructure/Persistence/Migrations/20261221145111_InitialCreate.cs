using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tempo.Settings.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221145111_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "settings");

        migrationBuilder.CreateTable(
            name: "AccountSettings",
            schema: "settings",
            columns: table => new
            {
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SessionMinutes = table.Column<int>(type: "int", nullable: false),
                ShortBreakMinutes = table.Column<int>(type: "int", nullable: false),
                LongBreakMinutes = table.Column<int>(type: "int", nullable: false),
                CycleLength = table.Column<int>(type: "int", nullable: false),
                AutoStartBreaks = table.Column<bool>(type: "bit", nullable: false),
                AutoStartSessions = table.Column<bool>(type: "bit", nullable: false),
                TimerSync = table.Column<bool>(type: "bit", nullable: false),
                ProgressiveCycle = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountSettings", x => x.AccountId);
            });

        migrationBuilder.CreateTable(
            name: "InboxMessages",
            schema: "settings",
            columns: table => new
            {
                MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Handler = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                ProcessedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InboxMessages", x => new { x.MessageId, x.Handler });
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccountSettings",
            schema: "settings");

        migrationBuilder.DropTable(
            name: "InboxMessages",
            schema: "settings");
    }
}
