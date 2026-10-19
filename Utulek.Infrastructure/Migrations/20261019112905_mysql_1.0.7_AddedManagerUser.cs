using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_107_AddedManagerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e99de7b6-94c2-4a9a-ae77-0c4ee7efc8ad");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5a02471d-f197-47a9-8f4f-88470823cbf6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "fbab819c-e5de-4148-a07b-17d0de446f72");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "NormalizedUserName", "PasswordHash" },
                values: new object[] { "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d", "ADMIN", "AQAAAAIAAYagAAAAEHpEMsCpmluK7bW9FnQYAS+iq91mFgFdh9fiamQQX/QN2FFwqmWyqmEe9Z8sRzmQXA==" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "BirthDate", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { 2, 0, null, "b2c3d4e5-f6a7-8b9c-0d1e-2f3a4b5c6d7e", "manager@utulek.cz", true, "Manager", "Manager", false, null, "MANAGER@UTULEK.CZ", "MANAGER", "AQAAAAIAAYagAAAAELUrIdhYvIbeT/i/PVi1ZPRFbacbKjoxkOxG7O/L6ds2LiMFwyaMUPo3R78dMrSpmQ==", null, false, "f84d96c2-12a4-4c83-8a8b-fa3942bc1290", false, "manager" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 2, 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2);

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
                columns: new[] { "ConcurrencyStamp", "NormalizedUserName", "PasswordHash" },
                values: new object[] { "bdd2ce9a-ee3f-4785-9d07-105a1cd4f8cf", "ADMIN@", "AQAAAAIAAYagAAAAEDHWSTTwKyDExIyAFQ1Awu6mSC8noLiI6EXZoOVXBeJ5d5UIFWcUO480LgQ4/7Mw/Q==" });
        }
    }
}
