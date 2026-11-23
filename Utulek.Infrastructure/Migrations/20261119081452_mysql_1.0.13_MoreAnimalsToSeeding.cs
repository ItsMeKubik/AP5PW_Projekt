using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_1013_MoreAnimalsToSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Mladý kocourek se zrzavo-bílým zbarvením a přátelskou povahou. Vilíček je velmi kontaktní a důvěřivý kocourek, který miluje a aktivně vyhledává společnost lidí. Trpí paradontózou a příspěvky nám proto velmi pomohou k mírnění této nemoci.");

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Bílá kočička s výraznou povahou. Minda před mazlením preferuje škrábání za oušky, když spí ve svém královském pelíšku. Nemá ráda špatné počasí a když jí něco vadí, je odhodlaná se prát, dokud nebude po jejím.");

            migrationBuilder.InsertData(
                table: "Animal",
                columns: new[] { "Id", "Age", "AnimalCategoryId", "Description", "Gender", "Name", "NumberOfAdoptees", "State" },
                values: new object[,]
                {
                    { 5, 10, 2, "Arnold je labradorský retrívr, který nenávidí lidský kontakt a i přes jeho věk má velmi výraznou a komplexní povahu. Rád plave a při jeho adopci budete dostávat týdenní videa jeho koupání.", 0, "Arnold", 0, 0 },
                    { 6, 0, 3, "Kuře", 0, "Josef", 0, 0 },
                    { 7, 5, 1, "Čistokrevná mainská mývalí kočka s temperamentní a bojovnou povahou. Se psy se nesnáší a často s nimi vyvolává konflikty, proto ji držíme v prostorech bez psích společníků.", 1, "Sněženka", 0, 0 },
                    { 8, 17, 3, "Zvědavý, ale trochu plachý papoušek, který potřebuje čas na získání důvěry. Nemá rád prudké pohyby ani hlasité zvuky.", 0, "Přemysl", 0, 0 },
                    { 9, 7, 2, "Energický a hravý pes, který miluje dlouhé procházky, společný běh s páníčkem a aportování. S ostatními psy vychází dobře, ale občas bývá příliš divoký.", 0, "Blesk", 0, 0 },
                    { 10, 16, 2, "Opustila nás fenka, na kterou nikdy nezapomeneme. Věrně střežila náš útulek a vždy nás upozornila na každého, kdo se přiblížil. Přestože neměla příliš ráda fyzický kontakt, svými činy nám každý den dokazovala její lásku k lidem.", 1, "Cita", 0, 3 },
                    { 11, 2, 2, "Snuffles je mladá fenka plemene svatohubertského psa s přátelskou a zvídavou povahou. Miluje dlouhé procházky, při kterých může objevovat nové pachy. Je velmi společenská, ale občas trochu tvrdohlavá, zvlášť když zachytí zajímavou stopu.", 1, "Snuffles", 0, 0 },
                    { 12, 3, 4, "Daisy byla statečná křečka, která se ani po amputaci zadní nožky nevzdala své chuti do života. Navzdory svému handicapu si užívala každý den a dožila se krásných tří let.", 1, "Daisy", 0, 3 },
                    { 13, 3, 4, "Béďa byl náš malý společník, který se dožil úctyhodných tří let. I přes svou drobnou velikost po sobě zanechal velkou stopu v našich srdcích.", 0, "Bedřich", 0, 3 }
                });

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

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 2,
                column: "Title",
                value: "Vilíček");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Distinguished gentleman");

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "The Devil himself");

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
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECjePg/oIpENvttt6tXd5rkhhr8UH60RASCI+1KJvCBp8tFv37gm4QRLFvrnYsxVmA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEichouyG/VE6fmPZET9/TkfA5+6VAT1IRWJcW2wRdQL+vclcQF4S8dOAVPeZTIfXw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMdrhmMLpOY5Yf3ETxeDv6EJ2pHPWChry4NMo5aCQY7yEOX4hgAS5MetSBeqOn5mXA==");

            migrationBuilder.UpdateData(
                table: "Carousels",
                keyColumn: "Id",
                keyValue: 2,
                column: "Title",
                value: "Vilíček UwU");
        }
    }
}
