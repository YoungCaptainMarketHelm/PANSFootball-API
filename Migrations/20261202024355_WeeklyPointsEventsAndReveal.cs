using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PANSFootball.API.Migrations;

/// <inheritdoc />
public partial class _20261202024355_WeeklyPointsEventsAndReveal : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "WeeklyPoints",
            table: "Players",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "AppSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RevealStage = table.Column<string>(type: "text", nullable: false),
                WeekStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GameEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                EventDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Rules = table.Column<string>(type: "text", nullable: false),
                QualifiedTeams = table.Column<string>(type: "text", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GameEvents", x => x.Id);
            });

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 947, DateTimeKind.Utc).AddTicks(9103));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 962, DateTimeKind.Utc).AddTicks(5306));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 962, DateTimeKind.Utc).AddTicks(5458));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 962, DateTimeKind.Utc).AddTicks(5472));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 962, DateTimeKind.Utc).AddTicks(5486));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 2, 43, 39, 962, DateTimeKind.Utc).AddTicks(5499));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AppSettings");

        migrationBuilder.DropTable(
            name: "GameEvents");

        migrationBuilder.DropColumn(
            name: "WeeklyPoints",
            table: "Players");

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 126, DateTimeKind.Utc).AddTicks(4405));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 134, DateTimeKind.Utc).AddTicks(5867));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 134, DateTimeKind.Utc).AddTicks(6013));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 134, DateTimeKind.Utc).AddTicks(6029));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 134, DateTimeKind.Utc).AddTicks(6047));

        migrationBuilder.UpdateData(
            table: "StatDefinitions",
            keyColumn: "Id",
            keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
            column: "CreatedAt",
            value: new DateTime(2026, 12, 2, 1, 36, 43, 134, DateTimeKind.Utc).AddTicks(6061));
    }
}
