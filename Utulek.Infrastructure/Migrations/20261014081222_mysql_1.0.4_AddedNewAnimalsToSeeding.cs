using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_104_AddedNewAnimalsToSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Animal",
                columns: new[] { "Id", "Age", "Description", "Gender", "Name", "State", "Type" },
                values: new object[,]
                {
                    { 3, 5, "Umí mluvit", 0, "Karel", 3, 2 },
                    { 4, 4, "Spí 20 hodin denně", 1, "Božena", 0, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
