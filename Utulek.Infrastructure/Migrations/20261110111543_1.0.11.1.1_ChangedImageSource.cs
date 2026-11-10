using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _101111_ChangedImageSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "3973a19d-c9e5-4b0a-8b18-611f04c59062");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e0446c0d-ec7f-456a-a251-f66b22eb1052");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "ab1c4901-4952-49b0-bdac-9003bf65bdb0");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELrDBlUaBmEU2Vo9L39R/76Ai8hDyCVq9WOFE7PbKx0Z5cJZyx0kW3jCoWu99SAiGQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKrWP0NG0mlgmt9n4vza2fesKkTKm/6jmnPfE8Wak6wK/UmWihfzOpetyMAYD/dUFg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHu9APjHbdn2oL0kvV0ONGwTKN4lcCFlhzay+2xMR8gfg7E+DyP+ZXOtOUSN+9m2GQ==");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageSrc",
                value: "/images/animals/minda.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageSrc",
                value: "/images/animals/vilicek.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageSrc",
                value: "/images/animals/karel.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageSrc",
                value: "/images/animals/bozena.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "73804391-c4b6-44c1-8089-9067494fb647");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "bdb38372-2fd7-449a-86d5-16338507a883");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "7ab48322-f3f4-4c9c-92f0-fd1578450b12");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEN2+SYz9xb0FxGvSybc3PuQMIt57qYxD8ffmDuCHia6Fl12m92Ke4XdhjTT1S9uiQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBhiZK3cz6RpKHQXiYWsFuNO6Ax5qmfgdJ3jdKBBY5QbNNa43Ek5X/DzAvA2FOHHEA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPsgANxgJwx1ZWAWW8WO9/SawNmXFb08MeRBAa2gkyURvyaJ4AcnjSpUr71xUer8Fg==");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageSrc",
                value: "/images/minda.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageSrc",
                value: "/images/vilicek.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageSrc",
                value: "/images/karel.jpg");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageSrc",
                value: "/images/bozena.jpeg");
        }
    }
}
