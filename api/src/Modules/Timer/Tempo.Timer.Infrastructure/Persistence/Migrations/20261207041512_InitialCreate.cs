using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tempo.Timer.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207041512_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Database-wide, so made by the first module's first migration.
        // Platform creates id-tempo-api but grants it no role (ADR-0003).
        // Local and test databases have no such user.
        migrationBuilder.Sql("""
            IF DATABASE_PRINCIPAL_ID(N'id-tempo-api') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datareader ADD MEMBER [id-tempo-api]');
                EXEC (N'ALTER ROLE db_datawriter ADD MEMBER [id-tempo-api]');
            END
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF DATABASE_PRINCIPAL_ID(N'id-tempo-api') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datawriter DROP MEMBER [id-tempo-api]');
                EXEC (N'ALTER ROLE db_datareader DROP MEMBER [id-tempo-api]');
            END
            """);
    }
}
