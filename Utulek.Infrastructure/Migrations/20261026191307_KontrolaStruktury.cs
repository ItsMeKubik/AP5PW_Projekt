using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class KontrolaStruktury : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "0759ae5b-3e81-4d96-82a8-47c2f6e621cb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "61bbd4d1-58b6-45c6-a45f-33afd506ff53");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "21fbfb4f-bb11-4c27-a7fc-7a5a565b4937");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOlOYszxnC3kTIKAacfzG/Zyzl6rJnl86HSJ/o9El9R8sQUmPUAjrmAsL4oxUcmkTQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFAvkRQWZN6LAb4HJ9GDzJtXfTM7zS/8xANrir2Yl8XaAP0x5KEA8ICihyEO53Hhqw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
