using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddWhoCreatedTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId1",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_UserId1",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "Tickets");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Tickets",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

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
                keyValue: 1,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 4,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "UserId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 11,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 14,
                column: "UserId",
                value: "2");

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

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20,
                column: "UserId",
                value: "4");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UserId",
                table: "Tickets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId",
                table: "Tickets",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_UserId",
                table: "Tickets");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Tickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "Tickets",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3378dfa9-b955-4a1b-af36-6bfcd2637d29", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", "a33c5770-ad52-4ecb-8066-226472baa4d5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7d904ae1-9694-4ee8-9215-ccfa73d62c05", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", "2a96cbe1-9679-4fd1-85a1-4116084ae4dd" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "80fd5fd8-cafc-459b-8efa-dde6f2355030", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", "b41071f1-f947-45e8-9f35-459ec8449460" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3576eb42-32f4-4963-8f52-8731dee93827", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", "ba23caed-d531-41ac-97f9-dc8756b14266" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "08531b46-4150-4a03-a152-63f5d0ce1b88", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", "02618fcf-fc65-4513-930d-89e3aeb3610d" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 3, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "UserId", "UserId1" },
                values: new object[] { 3, null });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UserId1",
                table: "Tickets",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId1",
                table: "Tickets",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
