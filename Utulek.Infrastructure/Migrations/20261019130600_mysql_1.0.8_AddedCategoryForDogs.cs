using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_108_AddedCategoryForDogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AnimalCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "AnimalType",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AnimalCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "AnimalType",
                value: 2);

            migrationBuilder.InsertData(
                table: "AnimalCategories",
                columns: new[] { "Id", "AnimalType", "Breed" },
                values: new object[] { 4, 3, null });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b941bc1c-fc6c-45ec-895c-772c026129c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f254ecbf-de38-4e83-ad94-b6fc4da7edd2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "252fd2bd-19b4-4992-9a0e-050a666c081b");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEC7ZYYjf6UCSHQh4JWme8QlLGjaUwU1W+lsTsOIKB1YlIA8Tf99o98vEITTrbqDA+A==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEqlHetawGcKEkXgK5mgcpXGsi49kzx0RaWpqIh0if5bEbVCEey7cQGNt67QqwNXyw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AnimalCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "AnimalCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "AnimalType",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AnimalCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "AnimalType",
                value: 3);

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
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHpEMsCpmluK7bW9FnQYAS+iq91mFgFdh9fiamQQX/QN2FFwqmWyqmEe9Z8sRzmQXA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELUrIdhYvIbeT/i/PVi1ZPRFbacbKjoxkOxG7O/L6ds2LiMFwyaMUPo3R78dMrSpmQ==");
        }
    }
}
