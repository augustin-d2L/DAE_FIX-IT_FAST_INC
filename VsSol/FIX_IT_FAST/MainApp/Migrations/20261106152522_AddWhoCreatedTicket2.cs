using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddWhoCreatedTicket2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                column: "UserId",
                value: "2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "85c6ce5c-ccc6-49ec-85c6-69fc8615049b", "AQAAAAIAAYagAAAAEGNva2fO2M0fq61ruzhtyqhZuPzhfU9tK2I2JagvSWNABI64Sv8l+ILfEHLmD9Y39w==", "254b078c-f565-4686-8944-b70e9febb862" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f548ffba-9ece-4027-814a-0b0d4b85ed0d", "AQAAAAIAAYagAAAAEGNva2fO2M0fq61ruzhtyqhZuPzhfU9tK2I2JagvSWNABI64Sv8l+ILfEHLmD9Y39w==", "a7c59f45-9f53-4589-9aa8-98e0e556b7bc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a1c40c8c-798b-4852-888a-863e929ea846", "AQAAAAIAAYagAAAAEGNva2fO2M0fq61ruzhtyqhZuPzhfU9tK2I2JagvSWNABI64Sv8l+ILfEHLmD9Y39w==", "e4d7dca6-327a-49fa-ba12-256863515e1a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "565d8e3f-bce1-4e63-96c3-93bfa3bfe84a", "AQAAAAIAAYagAAAAEGNva2fO2M0fq61ruzhtyqhZuPzhfU9tK2I2JagvSWNABI64Sv8l+ILfEHLmD9Y39w==", "17855e2e-cdcc-4e28-89f7-d6e7cf01feb9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "09a402da-0c54-42e4-ad7d-8efc54714f3f", "AQAAAAIAAYagAAAAEGNva2fO2M0fq61ruzhtyqhZuPzhfU9tK2I2JagvSWNABI64Sv8l+ILfEHLmD9Y39w==", "5ca63f2f-db78-4502-ba57-4479da7829b0" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "UserId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                column: "UserId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                column: "UserId",
                value: null);
        }
    }
}
