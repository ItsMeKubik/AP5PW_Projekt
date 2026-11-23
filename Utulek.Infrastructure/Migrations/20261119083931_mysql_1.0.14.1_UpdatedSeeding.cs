using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_10141_UpdatedSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "37549759-84e2-4abd-9154-f2eeecb74b29");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7d1d10bf-b383-4c3c-b5b0-81dffa7b04de");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "df8ced2c-621f-43b0-8b9c-2b58e4585e4f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECB5JDzAVW/i2gR4c+NJjAWMBz9B7io3Ro3qPX5djHz9wZtsajP3Lfw+JHKdlKlOxg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOp+jI8EK8O0sqAG3UR40E2w4TgDAfKa+TBMHW37QHympYhYh05gq4rJct6yX4LfAw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF5Gt/ff3+M3EjqqqZ8GJiK9/vE5O/Jzsf1PQuDNZOnTVT2huIUe3W4t08/VDIuaeA==");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageSrc",
                value: "/images/animals/1f3d0bad8abc4aa08354a71614492d33.jpeg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageSrc",
                value: "/images/animals/12b782ff3b034f5f8ee22ffe87dcd845.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageSrc",
                value: "/images/animals/Utulek.Web/wwwroot/images/animals/1f3d0bad8abc4aa08354a71614492d33.jpeg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageSrc",
                value: "/images/animals/Utulek.Web/wwwroot/images/animals/12b782ff3b034f5f8ee22ffe87dcd845.jpg");
        }
    }
}
