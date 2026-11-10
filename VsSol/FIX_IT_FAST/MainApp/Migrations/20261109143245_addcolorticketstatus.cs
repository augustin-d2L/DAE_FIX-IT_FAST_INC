using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class addcolorticketstatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "TicketStatuses",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "AspNetRoles",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "Level",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "Level",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "Level",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "Level",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "Level",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8747af9d-17bf-4d22-8efd-115732300056", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", "545513b5-1463-4c35-bb93-2c6828d88743" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "443211ba-5308-4b84-b830-b351fa00f79d", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", "c7174534-b381-46f6-a0d4-403ca592a3ec" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b43d19e0-e0a8-4f7b-bb28-c1184bf7229e", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", "cb103517-844d-4715-be27-f491c017e821" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ea81b75d-87f6-4365-81c0-b890d40f41a9", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", "4365d669-1511-4940-b47f-a981bcc4605c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "39dd713c-63d6-42cb-91d2-b62f57404167", "AQAAAAIAAYagAAAAEHJMArcCkTKWIbFYw4GW60ROLEXkllXdb2LBWFeQLUN16t3GlInKe1CBMsNPq7g8Gg==", "50511dcc-f8d2-4867-a125-621d29a97947" });

            migrationBuilder.UpdateData(
                table: "TicketStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Color",
                value: "Green");

            migrationBuilder.UpdateData(
                table: "TicketStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Color",
                value: "Yellow");

            migrationBuilder.UpdateData(
                table: "TicketStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Color",
                value: "Blue");

            migrationBuilder.UpdateData(
                table: "TicketStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "Color",
                value: "Red");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Color",
                table: "TicketStatuses");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "58e96723-62ea-4f95-8a20-348b92d3ed23", "AQAAAAIAAYagAAAAEPQ37XRefQIFx942eYrCcnjihdGDCTN3rVB6+0pA15V/jnBGKz4WUSi8/KQnGq1t0A==", "a7d2dd42-ffb8-4a51-bae8-97b838a43b18" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7fe145b3-d7c1-455f-8aa3-daa1a0c8ebc6", "AQAAAAIAAYagAAAAEPQ37XRefQIFx942eYrCcnjihdGDCTN3rVB6+0pA15V/jnBGKz4WUSi8/KQnGq1t0A==", "b0848201-5275-45eb-8291-50ebfd8a5fde" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fe059ab6-1d3c-4f35-a2c6-458cae390e47", "AQAAAAIAAYagAAAAEPQ37XRefQIFx942eYrCcnjihdGDCTN3rVB6+0pA15V/jnBGKz4WUSi8/KQnGq1t0A==", "97b1b00d-83a6-4886-a19a-e69a0f082c2a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2e819c0c-c8a6-4348-82c9-cfe739dbe4d7", "AQAAAAIAAYagAAAAEPQ37XRefQIFx942eYrCcnjihdGDCTN3rVB6+0pA15V/jnBGKz4WUSi8/KQnGq1t0A==", "871ae857-9a49-4e9f-b0e9-5a2cb66fedd7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7fb24891-c61b-4c69-ac12-c508370ebe72", "AQAAAAIAAYagAAAAEPQ37XRefQIFx942eYrCcnjihdGDCTN3rVB6+0pA15V/jnBGKz4WUSi8/KQnGq1t0A==", "6efbdb3b-e0c6-49aa-a779-e8c28b9447f6" });
        }
    }
}
