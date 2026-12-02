using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlindSpend.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "ParentId" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000001"), "Salary", null },
                    { new Guid("0193a000-0000-7000-8000-000000000002"), "Transfers", null },
                    { new Guid("0193a000-0000-7000-8000-000000000003"), "Housing", null },
                    { new Guid("0193a000-0000-7000-8000-000000000004"), "Groceries", null },
                    { new Guid("0193a000-0000-7000-8000-000000000005"), "Restaurants", null },
                    { new Guid("0193a000-0000-7000-8000-000000000006"), "Transport", null },
                    { new Guid("0193a000-0000-7000-8000-000000000008"), "Subscriptions", null },
                    { new Guid("0193a000-0000-7000-8000-000000000009"), "Telecom", null },
                    { new Guid("0193a000-0000-7000-8000-00000000000a"), "Utilities", null },
                    { new Guid("0193a000-0000-7000-8000-00000000000b"), "Health", null },
                    { new Guid("0193a000-0000-7000-8000-00000000000c"), "Shopping", null },
                    { new Guid("0193a000-0000-7000-8000-000000000007"), "Fuel", new Guid("0193a000-0000-7000-8000-000000000006") }
                });

            migrationBuilder.InsertData(
                table: "MccMappings",
                columns: new[] { "Mcc", "CategoryId" },
                values: new object[,]
                {
                    { "4111", new Guid("0193a000-0000-7000-8000-000000000006") },
                    { "4112", new Guid("0193a000-0000-7000-8000-000000000006") },
                    { "4814", new Guid("0193a000-0000-7000-8000-000000000009") },
                    { "4899", new Guid("0193a000-0000-7000-8000-000000000008") },
                    { "4900", new Guid("0193a000-0000-7000-8000-00000000000a") },
                    { "5411", new Guid("0193a000-0000-7000-8000-000000000004") },
                    { "5462", new Guid("0193a000-0000-7000-8000-000000000004") },
                    { "5812", new Guid("0193a000-0000-7000-8000-000000000005") },
                    { "5814", new Guid("0193a000-0000-7000-8000-000000000005") },
                    { "5912", new Guid("0193a000-0000-7000-8000-00000000000b") },
                    { "5541", new Guid("0193a000-0000-7000-8000-000000000007") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-00000000000c"));

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "4111");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "4112");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "4814");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "4899");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "4900");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5411");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5462");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5541");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5812");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5814");

            migrationBuilder.DeleteData(
                table: "MccMappings",
                keyColumn: "Mcc",
                keyValue: "5912");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-00000000000a"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-00000000000b"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000006"));
        }
    }
}
