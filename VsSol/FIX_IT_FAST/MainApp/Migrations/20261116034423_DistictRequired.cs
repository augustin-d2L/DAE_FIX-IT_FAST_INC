using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class DistictRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_District_DistrictId",
                table: "Tickets");

            migrationBuilder.AlterColumn<int>(
                name: "DistrictId",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a23220b9-596d-4624-868d-e307c328782b", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "acf1d92e-041a-4ff8-9dac-1be77f8e53e5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2c0bae6b-1e22-4149-944a-25a223089ee8", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "0fe17ea5-d9e0-43a5-97d2-bc39739aed48" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fcd366ee-9ede-4c8e-92d1-a147aa96f20f", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "1370c3fd-dab6-48d3-a544-aee48800b3ba" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c5d5ba59-78ee-449b-ab8b-7ad9717f383c", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "c267e54f-2c73-42be-9cc2-554463ae86bb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d6f68ffa-1ef2-4c2b-a7c8-1361bb0341bd", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "04d81702-13ac-48d9-9ae9-6146ad2c4848" });

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_District_DistrictId",
                table: "Tickets",
                column: "DistrictId",
                principalTable: "District",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_District_DistrictId",
                table: "Tickets");

            migrationBuilder.AlterColumn<int>(
                name: "DistrictId",
                table: "Tickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7d9bb1bf-dab8-4212-a60e-02257bbc8323", "AQAAAAIAAYagAAAAEMS87r4zinIxm55UAJiRRaEHbhdexRF8nuRF+hY/JsUvPq+FaVdPxAPE4T3kxWdgLg==", "a7e8677d-a31f-4a05-a88f-814fd16f5d68" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5ef78c6a-a6f1-40a4-8fdf-d8b373a61267", "AQAAAAIAAYagAAAAEMS87r4zinIxm55UAJiRRaEHbhdexRF8nuRF+hY/JsUvPq+FaVdPxAPE4T3kxWdgLg==", "fbdb79b2-7e4f-4898-b44f-aae47dad16c6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "62b22902-bc49-4731-80e3-b34b8b48ed55", "AQAAAAIAAYagAAAAEMS87r4zinIxm55UAJiRRaEHbhdexRF8nuRF+hY/JsUvPq+FaVdPxAPE4T3kxWdgLg==", "3340bda5-05aa-4dc8-80a6-87b6254fa369" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e985fc58-92b5-4917-bced-977935aae6cc", "AQAAAAIAAYagAAAAEMS87r4zinIxm55UAJiRRaEHbhdexRF8nuRF+hY/JsUvPq+FaVdPxAPE4T3kxWdgLg==", "edbf8f21-1735-4d85-a782-3c86548c1ea4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fbd7041d-d5bd-4d6d-9f47-ec39c30d0517", "AQAAAAIAAYagAAAAEMS87r4zinIxm55UAJiRRaEHbhdexRF8nuRF+hY/JsUvPq+FaVdPxAPE4T3kxWdgLg==", "f6ed39e6-c0a1-4023-b307-eeae7774890b" });

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_District_DistrictId",
                table: "Tickets",
                column: "DistrictId",
                principalTable: "District",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
