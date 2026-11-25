using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Config",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MaxTicketLevel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Config", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "cf7e016a-4b19-476b-89e5-3a772826e6b9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "b2865328-8e31-44e5-b433-41f1d25d8b5e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "c4dd2d75-2f83-4a8b-9b8e-90af8b66c5c7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "036e52e4-37e1-4771-8fcf-525395806585");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "e3c6d0f1-7915-486d-93b7-ce463c62d6bf");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5ae82b2b-f960-4c06-ac44-60375f86f162", "AQAAAAIAAYagAAAAEOKpeOhe/eBPOy2WKmxtcvdloD0XA72Kjl4Cgw+ydPn3ylzIlLQp2EQVDTO7S64vWg==", "659395f2-279e-4c79-aa56-89d9771f9ca8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a19e22e1-bf91-4741-ba13-6db4e15d860e", "AQAAAAIAAYagAAAAEEiUdaus13kYrPbPhp3Go8XaMkgk9lYilv7/0p28iS1D+78ezqHTCy869e7/2zscTg==", "39815c55-fec5-42df-b5c8-8bc663c22dcb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "137a34ea-c4b0-44df-b75b-73e765c827b5", "AQAAAAIAAYagAAAAEASLe6haNiI48NgS26NvjB/tkcOHzZwjIS7mAO++v2IkkREX200/ayelvinozf4I4A==", "7568d704-80b0-456e-91e0-cd55ecfaafd6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "33b05e05-9b30-49f0-ba75-a074f9267858", "AQAAAAIAAYagAAAAEIIDB6xn+VPRyYK2kwt9gRIMNgLjh6lmY9Vz0qsKbc8+/c9n8emo+X/OZv1xe2dLWg==", "53d4b28e-8d69-4b1c-b444-96345eec24ac" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7770fc3f-de6f-470a-9bd5-a8c3b99f9b38", "AQAAAAIAAYagAAAAEFzGDy1KrY02tcUetJ+TZffB3baDguSI5gdKEB1wAdkbJF60dsYhbelCNH01r6GOpg==", "1d7857a5-aad4-47aa-8c9a-0ef6b8b90108" });

            migrationBuilder.InsertData(
                table: "Config",
                columns: new[] { "Id", "MaxTicketLevel" },
                values: new object[] { 1, 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Config");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "37a35d49-1067-418e-9292-14314be127d2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "6d95dc68-5db3-43dd-bf4a-58a53d458e68");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "2267ef82-65a4-4b1a-8513-9869acc0ced7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "a0952b8b-7920-4b0d-8ab6-da029261f948");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "8400a903-f98d-4673-8330-4d107d10b5fd");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "25c11b51-c6b3-4ed5-93c4-1ed345430c16", "AQAAAAIAAYagAAAAEPjrRRDT95OT2Gs3PxDu8RFLzaaddFuFhEEJikYdirBj/xUcTeb9gJ4HN1MAzFNeBA==", "926eaf88-142e-45b0-8cf0-666e61096313" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "af5810b0-7586-4acf-b622-75b8e4389d76", "AQAAAAIAAYagAAAAEDkM00JdX7gppOqag1G5l/46riVHXQ8E1ZEeiYhfXCRQSzuiiXOL4qGvucqU0n22qw==", "fae3311f-a28a-4270-a2ba-7cf32eed7edd" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6ac9c817-b95c-4f9d-badf-d8a0b8ff3508", "AQAAAAIAAYagAAAAED9Nn/VL/gpCjw+6456R135GQA7LR66xgKTXOaItGWTZmGCv+CstS7jw1u49bA4HZQ==", "2d6c97a2-b58b-452c-88f7-26d3aa879eb7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "cc2ac831-34ea-4255-b8fc-255bb99044da", "AQAAAAIAAYagAAAAEFD6VvrI2h2gN1OSP8Hsj80DgIY74yN2P4nL9FQtVLx7Fb9CbGeGnULuiEVABjxkkA==", "b36cc92e-a1c9-466a-9af2-bd43034f36e4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d7abcef3-2e15-494e-a1c0-f5b823d9cdc2", "AQAAAAIAAYagAAAAEAV4wF/VkJx+EmuMK+HIAc3Tk8/KftNg0ghaUiafCMFIk2ByvD6MhdwsOA6eV5+5yQ==", "5ce91a6e-d5e7-4501-87e5-3f954fc1025b" });
        }
    }
}
