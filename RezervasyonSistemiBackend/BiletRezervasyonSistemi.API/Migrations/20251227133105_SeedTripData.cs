using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BiletRezervasyonSistemi.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedTripData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "CreatedDate", "Firma", "Fiyat", "KalkisSehri", "KalkisZamani", "KoltukSayisi", "OtobusTipi", "VarisSehri" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3177), "Kamil Koç", 450m, "İstanbul", new DateTime(2025, 11, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 2, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3180), "Metro Turizm", 380m, "İzmir", new DateTime(2025, 11, 5, 14, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Bursa" },
                    { 3, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3182), "Pamukkale Turizm", 520m, "Ankara", new DateTime(2025, 11, 5, 22, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Antalya" },
                    { 4, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3184), "Lüks Artvin", 580m, "Trabzon", new DateTime(2025, 11, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 5, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3186), "Nilüfer Turizm", 320m, "Bursa", new DateTime(2025, 11, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İzmir" },
                    { 6, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3188), "Varan Turizm", 480m, "İstanbul", new DateTime(2025, 11, 5, 16, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Konya" },
                    { 7, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3190), "Alpar Turizm", 420m, "Ankara", new DateTime(2025, 11, 5, 12, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İzmir" },
                    { 8, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3192), "Ben Turizm", 550m, "Adana", new DateTime(2025, 11, 5, 18, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 9, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3194), "Özkaymak Turizm", 380m, "Samsun", new DateTime(2025, 11, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Ankara" },
                    { 10, new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3228), "Kamil Koç", 450m, "Antalya", new DateTime(2025, 11, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İzmir" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
