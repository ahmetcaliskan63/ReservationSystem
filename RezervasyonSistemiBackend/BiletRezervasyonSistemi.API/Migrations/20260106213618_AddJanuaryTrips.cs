using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BiletRezervasyonSistemi.API.Migrations
{
    /// <inheritdoc />
    public partial class AddJanuaryTrips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4219));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4222));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4225));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4228));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4232));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4235));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4238));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4241));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4245));

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "CreatedDate", "Firma", "Fiyat", "KalkisSehri", "KalkisZamani", "KoltukSayisi", "OtobusTipi", "VarisSehri" },
                values: new object[,]
                {
                    { 11, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4248), "Kamil Koç", 450m, "İstanbul", new DateTime(2026, 1, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 12, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4251), "Metro Turizm", 420m, "İstanbul", new DateTime(2026, 1, 7, 9, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İzmir" },
                    { 13, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4254), "Pamukkale Turizm", 520m, "Ankara", new DateTime(2026, 1, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Antalya" },
                    { 14, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4257), "Varan Turizm", 280m, "İstanbul", new DateTime(2026, 1, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Bursa" },
                    { 15, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4261), "Lüks Artvin", 410m, "İzmir", new DateTime(2026, 1, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 16, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4264), "Nilüfer Turizm", 480m, "Bursa", new DateTime(2026, 1, 7, 15, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Antalya" },
                    { 17, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4267), "Alpar Turizm", 450m, "Ankara", new DateTime(2026, 1, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 18, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4270), "Ben Turizm", 380m, "Adana", new DateTime(2026, 1, 7, 19, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Ankara" },
                    { 19, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4273), "Özkaymak Turizm", 580m, "Trabzon", new DateTime(2026, 1, 7, 20, 30, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 20, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4276), "Metro Turizm", 550m, "Antalya", new DateTime(2026, 1, 7, 22, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 21, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4279), "Kamil Koç", 450m, "İstanbul", new DateTime(2026, 1, 8, 7, 30, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 22, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4283), "Pamukkale Turizm", 420m, "İzmir", new DateTime(2026, 1, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İstanbul" },
                    { 23, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4286), "Varan Turizm", 420m, "Ankara", new DateTime(2026, 1, 8, 10, 30, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İzmir" },
                    { 24, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4289), "Metro Turizm", 280m, "Bursa", new DateTime(2026, 1, 8, 12, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İstanbul" },
                    { 25, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4292), "Lüks Artvin", 550m, "İstanbul", new DateTime(2026, 1, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Antalya" },
                    { 26, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4296), "Nilüfer Turizm", 380m, "Samsun", new DateTime(2026, 1, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Ankara" },
                    { 27, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4299), "Alpar Turizm", 480m, "Konya", new DateTime(2026, 1, 8, 18, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 28, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4302), "Ben Turizm", 520m, "Ankara", new DateTime(2026, 1, 8, 19, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Antalya" },
                    { 29, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4305), "Özkaymak Turizm", 320m, "İzmir", new DateTime(2026, 1, 8, 21, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Bursa" },
                    { 30, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4308), "Kamil Koç", 550m, "Adana", new DateTime(2026, 1, 8, 23, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 31, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4311), "Metro Turizm", 450m, "İstanbul", new DateTime(2026, 1, 9, 8, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Ankara" },
                    { 32, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4314), "Pamukkale Turizm", 420m, "İstanbul", new DateTime(2026, 1, 9, 9, 30, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İzmir" },
                    { 33, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4317), "Varan Turizm", 350m, "Ankara", new DateTime(2026, 1, 9, 11, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Bursa" },
                    { 34, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4321), "Kamil Koç", 480m, "İzmir", new DateTime(2026, 1, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Antalya" },
                    { 35, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4324), "Lüks Artvin", 350m, "Bursa", new DateTime(2026, 1, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Ankara" },
                    { 36, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4327), "Nilüfer Turizm", 550m, "Antalya", new DateTime(2026, 1, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 37, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4330), "Alpar Turizm", 580m, "İstanbul", new DateTime(2026, 1, 9, 19, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Trabzon" },
                    { 38, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4333), "Ben Turizm", 450m, "Ankara", new DateTime(2026, 1, 9, 20, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İstanbul" },
                    { 39, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4336), "Özkaymak Turizm", 380m, "Konya", new DateTime(2026, 1, 9, 22, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 40, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4339), "Metro Turizm", 520m, "Samsun", new DateTime(2026, 1, 9, 23, 30, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İstanbul" },
                    { 41, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4343), "Kamil Koç", 420m, "İstanbul", new DateTime(2026, 1, 10, 7, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "İzmir" },
                    { 42, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4346), "Pamukkale Turizm", 450m, "Ankara", new DateTime(2026, 1, 10, 8, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İstanbul" },
                    { 43, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4349), "Varan Turizm", 410m, "İzmir", new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 44, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4352), "Metro Turizm", 480m, "Bursa", new DateTime(2026, 1, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Antalya" },
                    { 45, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4355), "Lüks Artvin", 520m, "Antalya", new DateTime(2026, 1, 10, 14, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 46, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4394), "Nilüfer Turizm", 280m, "İstanbul", new DateTime(2026, 1, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "Bursa" },
                    { 47, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4398), "Alpar Turizm", 550m, "Trabzon", new DateTime(2026, 1, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" },
                    { 48, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4401), "Ben Turizm", 550m, "İstanbul", new DateTime(2026, 1, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Antalya" },
                    { 49, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4404), "Özkaymak Turizm", 420m, "Ankara", new DateTime(2026, 1, 10, 21, 30, 0, 0, DateTimeKind.Unspecified), 40, "2+2", "İzmir" },
                    { 50, new DateTime(2026, 1, 7, 0, 36, 17, 675, DateTimeKind.Local).AddTicks(4407), "Kamil Koç", 380m, "Adana", new DateTime(2026, 1, 10, 23, 0, 0, 0, DateTimeKind.Unspecified), 36, "2+1", "Ankara" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3177));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3180));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3182));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3184));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3186));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3188));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3190));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3192));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3194));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 27, 16, 31, 5, 83, DateTimeKind.Local).AddTicks(3228));
        }
    }
}
