using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_109_ChangedSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 3,
                column: "AnimalCategoryId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 4,
                column: "AnimalCategoryId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "31720fbb-988c-441c-a8a1-5e44cbb460e2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e3c67a81-913d-4573-97b9-e21a951ff4c3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "939c3228-bac9-489d-9833-99a9b5ef3148");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEArPLFBMc4pJAtn+18+I6pE8bg8JhpgzTZaYMXptC28d0Yw3kf0up64Hk/s38wT6nQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENACMrAPIIzbPzXhZakBkYd3emca3KMIhjPSY5v45pLxegp7eOp9gVSfDappGnCN0w==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 3,
                column: "AnimalCategoryId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 4,
                column: "AnimalCategoryId",
                value: 3);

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
    }
}
