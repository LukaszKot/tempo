using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tempo.Sessions.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221145114_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "sessions");

        migrationBuilder.CreateTable(
            name: "InboxMessages",
            schema: "sessions",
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

        migrationBuilder.CreateTable(
            name: "Tags",
            schema: "sessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                Order = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tags", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Threads",
            schema: "sessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Position = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsArchived = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Threads", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Tags_AccountId",
            schema: "sessions",
            table: "Tags",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Threads_AccountId_Position",
            schema: "sessions",
            table: "Threads",
            columns: new[] { "AccountId", "Position" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InboxMessages",
            schema: "sessions");

        migrationBuilder.DropTable(
            name: "Tags",
            schema: "sessions");

        migrationBuilder.DropTable(
            name: "Threads",
            schema: "sessions");
    }
}
