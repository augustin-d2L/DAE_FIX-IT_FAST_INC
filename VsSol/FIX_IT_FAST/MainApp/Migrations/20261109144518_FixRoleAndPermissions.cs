using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class FixRoleAndPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId1",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_RoleId1",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RoleId1",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "RoleId",
                table: "AspNetUsers",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "Name",
                value: "admin");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "Name",
                value: "n1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "Name",
                value: "n2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "Name",
                value: "n3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "Name",
                value: "Team Lead");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "SecurityStamp" },
                values: new object[] { "8c085fb7-6f7d-4337-a65f-a60d0bf9ce3c", "AQAAAAIAAYagAAAAEITdRZT5QacffQX/3OIRJrOpiNVPXpi2Wq7sbe2ISa4MKqF33BsHayvsekRM0MY2Ew==", null, "4f479d20-b6c2-4110-b7b7-e827ca85f0e3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "SecurityStamp" },
                values: new object[] { "017295a3-0e45-4cee-8ce0-ac07258d7387", "AQAAAAIAAYagAAAAEITdRZT5QacffQX/3OIRJrOpiNVPXpi2Wq7sbe2ISa4MKqF33BsHayvsekRM0MY2Ew==", null, "4b3141bb-919b-4d77-9881-9377f774ca62" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "SecurityStamp" },
                values: new object[] { "2784abb9-6e66-4421-869e-4808e5de531b", "AQAAAAIAAYagAAAAEITdRZT5QacffQX/3OIRJrOpiNVPXpi2Wq7sbe2ISa4MKqF33BsHayvsekRM0MY2Ew==", null, "d3f2a83e-c2cf-462e-82df-19708c23724e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "SecurityStamp" },
                values: new object[] { "d42351e0-86f2-465c-9eb4-cbc950954c6c", "AQAAAAIAAYagAAAAEITdRZT5QacffQX/3OIRJrOpiNVPXpi2Wq7sbe2ISa4MKqF33BsHayvsekRM0MY2Ew==", null, "abbb340d-2b75-4bc8-8dc0-88f2e67c6c1e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "SecurityStamp" },
                values: new object[] { "2490930a-c86e-457d-a1e0-051c0107f391", "AQAAAAIAAYagAAAAEITdRZT5QacffQX/3OIRJrOpiNVPXpi2Wq7sbe2ISa4MKqF33BsHayvsekRM0MY2Ew==", null, "b24e2fcf-b140-49ac-ab9e-97b1d153afde" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId",
                table: "AspNetUsers",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RoleId1",
                table: "AspNetUsers",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "Name",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "Name",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "Name",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "Name",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "Name",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "8747af9d-17bf-4d22-8efd-115732300056", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", null, null, "545513b5-1463-4c35-bb93-2c6828d88743" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "443211ba-5308-4b84-b830-b351fa00f79d", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", null, null, "c7174534-b381-46f6-a0d4-403ca592a3ec" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "b43d19e0-e0a8-4f7b-bb28-c1184bf7229e", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", null, null, "cb103517-844d-4715-be27-f491c017e821" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "ea81b75d-87f6-4365-81c0-b890d40f41a9", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", null, null, "4365d669-1511-4940-b47f-a981bcc4605c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "39dd713c-63d6-42cb-91d2-b62f57404167", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", null, null, "50511dcc-f8d2-4867-a125-621d29a97947" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId1",
                table: "AspNetUsers",
                column: "RoleId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId1",
                table: "AspNetUsers",
                column: "RoleId1",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }
    }
}
