using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_1062_FixMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "cebf598b-87ed-4a2a-9aa5-0687e04929bc");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "de5c1800-b315-4c10-b680-9fd3610ba8df");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "381b82d2-6053-4c70-941d-84e1a22f8d08");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "bdd2ce9a-ee3f-4785-9d07-105a1cd4f8cf", "AQAAAAIAAYagAAAAEDHWSTTwKyDExIyAFQ1Awu6mSC8noLiI6EXZoOVXBeJ5d5UIFWcUO480LgQ4/7Mw/Q==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "9facaa08-6b31-4137-8946-f9a9fd3911c9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "731b43f6-6b28-45f7-a6d6-a8f7d5f77f01");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "be4fdc63-1135-4f7f-8e15-a85f28b808b6");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "8ba6b26d-ba9f-4892-a0cc-2ffbc5a9d86f", "AQAAAAIAAYagAAAAEOoUV+n9/UYykTqpvm1yeMA4EVoVCh3ikq6m7Kzll1J+wS7QGlXVhU0Dv06s50Mwyg==" });
        }
    }
}
