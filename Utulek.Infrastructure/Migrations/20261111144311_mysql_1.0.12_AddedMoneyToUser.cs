using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_1012_AddedMoneyToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Money",
                table: "AspNetUsers",
                type: "double",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "9543a70b-402a-4fd6-832c-1070dfd4d2c0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5e613112-e7af-4b09-bf07-66eae046e68c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "23ffeb23-42c6-4ccf-8d1f-4295d1e4cba6");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Money", "PasswordHash" },
                values: new object[] { 5000.0, "AQAAAAIAAYagAAAAECjePg/oIpENvttt6tXd5rkhhr8UH60RASCI+1KJvCBp8tFv37gm4QRLFvrnYsxVmA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Money", "PasswordHash" },
                values: new object[] { 5000.0, "AQAAAAIAAYagAAAAEEichouyG/VE6fmPZET9/TkfA5+6VAT1IRWJcW2wRdQL+vclcQF4S8dOAVPeZTIfXw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Money", "PasswordHash" },
                values: new object[] { 5000.0, "AQAAAAIAAYagAAAAEMdrhmMLpOY5Yf3ETxeDv6EJ2pHPWChry4NMo5aCQY7yEOX4hgAS5MetSBeqOn5mXA==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Money",
                table: "AspNetUsers");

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
        }
    }
}
