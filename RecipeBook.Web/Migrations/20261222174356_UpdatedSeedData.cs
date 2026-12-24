using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeBook.Web.Migrations;

/// <inheritdoc />
public partial class _20261222174356_UpdatedSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 3,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 4,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 5,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 6,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 7,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 8,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 3,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 4,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 5,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 6,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 7,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.UpdateData(
            table: "Recipes",
            keyColumn: "Id",
            keyValue: 8,
            column: "CreatedAt",
            value: new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }
}
