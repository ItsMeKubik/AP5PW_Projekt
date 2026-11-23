using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_1014_MoreCarouselSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "598932f3-0a2b-4f4e-90cc-ffff5230fed6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7feec1f6-5f47-4448-880e-ec3962f32120");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "7506fe3b-4809-4cf1-b1f3-ead4e0f11d87");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFo2eeDfwRkxVP+7L3KyT6vQTvNAyNdMMhmRnrkNop48KjzMte/VVGLod6Lxgpr/hA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOHSj9wyfsayvNsYhZ3R78eQK6UBJDU4dD+shIr3sxOCVjvGvUE1mec+8PPPfiF1Dw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBbk+zcT9XuBOE3CmqLmqomKYvolWCyaD2wW8g1VVlw++Bn8C2YjMLB44tnmHoawrQ==");

            migrationBuilder.InsertData(
                table: "Carousels",
                columns: new[] { "Id", "AnimalId", "ImageAlt", "ImageSrc", "Title" },
                values: new object[,]
                {
                    { 5, 5, "Labrador Arnold", "/images/animals/c63646a21a1d41eea26ec8f879991e10.jpg", "Arnold" },
                    { 6, 6, "Kuře Josef", "/images/animals/4f1d3fbf7a1b498885dcfdd76d9bbaba.jpg", "Josef" },
                    { 7, 7, "Mainská mývalí kočka Sněženka", "/images/animals/f7fca0eccecd4b13a85a2011c3de0aa9.png", "Sněženka" },
                    { 8, 8, "Tukan Přemysl", "/images/animals/Utulek.Web/wwwroot/images/animals/1f3d0bad8abc4aa08354a71614492d33.jpeg", "Přemysl" },
                    { 9, 9, "Pes Blesk", "/images/animals/Utulek.Web/wwwroot/images/animals/12b782ff3b034f5f8ee22ffe87dcd845.jpg", "Blesk" },
                    { 10, 10, "Fenka německého ovčáka Cita", "/images/animals/d2f358ee081340caabd528f470ba32dd.jpg", "Cita" },
                    { 11, 11, "Svatohubertská fenka Snuffles", "/images/animals/5882a63b48b7443eba0fe4d20e7a7deb.jpeg", "Snuffles" },
                    { 12, 12, "Křečka Daisy", "/images/animals/438a9a5c649b4fc8926122143b2ff818.jpeg", "Daisy" },
                    { 13, 13, "Křeček Bedřich", "/images/animals/d6bcb979082447619cf622d5d9617cf5.jpeg", "Bedřich" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a92827cc-363b-421d-8624-98b2ad6b5a91");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ebe4163c-2e9e-43e3-9c19-2f635abf338a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "b5721665-fb22-4e08-8ace-fd00e5005d4b");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFR9jBtZX8lVF3zuayPz4pGzWevA4A8ERXoFNhMi1DWu0G8hYAmgp5pddngkJshUCQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDPYjZrNuDyBXmXUDuilJjtnNERANyCA3RjOx+wbdqqZ07SAvzO+mT7zLwGdOfVVVg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOtSz3XwKwSOaCW4rXDJH7daouTRar6CCW9T4Qq1NW+Lx33MKTXtVcsueFD8UABlhg==");
        }
    }
}
