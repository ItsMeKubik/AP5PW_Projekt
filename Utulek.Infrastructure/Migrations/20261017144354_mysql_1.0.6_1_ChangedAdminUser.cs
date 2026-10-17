using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_106_1_ChangedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8ba6b26d-ba9f-4892-a0cc-2ffbc5a9d86f", "AQAAAAIAAYagAAAAEOoUV+n9/UYykTqpvm1yeMA4EVoVCh3ikq6m7Kzll1J+wS7QGlXVhU0Dv06s50Mwyg==", "341490b8-450f-4b06-a887-1d8f89ea343a" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d1ea59fe-c474-4111-a1ad-66821be3ff61");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e55c2426-756b-41a0-9236-c5df30d7de50");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "12d60ec2-47ac-4f84-8382-eb1923934e2d");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2400e535-4d1a-4cc1-80af-ee755a93cfcc", "AQAAAAIAAYagAAAAEExpwgzzUSczZZ1+t1qFR3JPhK1CWI8vCIvoc5ikZblZP6OMM9duIhz8y49ZXL1RlQ==", "64695068-73ab-4a71-8782-1549db63aaba" });
        }
    }
}
