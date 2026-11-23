using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateTicketReferee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "d93d450c-119c-4a98-a44d-95a9cab14394");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "c6490a80-5207-4da2-8c58-e19cae29c233", 165L });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "8c75e83d-bf43-4a7c-a806-5f8939576e7e", 172L });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "b4f0d371-fec3-4580-b632-fb21830e9468", 172L });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "86bc6529-cd6f-4940-8635-bd7f40eff390");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "06ed717a-ab0a-4889-9c20-397536960397", "AQAAAAIAAYagAAAAEFMyY5ZZOlVBZ8JKD8XJReKI0lE3Y+eHpEggG6p3Hqv/kNly3CVF0rj5QQWyo5yuBw==", "28ea77c7-d877-47ea-8b4c-0d592675d4bf" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "70ad5108-12aa-470a-98bf-355685dc825e", "AQAAAAIAAYagAAAAEB4sWcCvEYn4WjyeTZT5YNZ18m2RoHPPSoCwhsDioJ3iE8RduHFhC9DfEeS2xh65Cg==", "253ba5e8-25fa-4d76-8cc5-8ab94c48c912" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1eb4a4ce-f080-4523-add4-26932d567c69", "AQAAAAIAAYagAAAAEBLP4kpJWZ6bKirzNboJ7nN9rD4buKgUKt3JF/bFfFv0fA/TmORXghCH/Z5XeJsjaA==", "9a37a184-bc8a-4394-8f33-1e0844e2e5b0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6f1c1435-7af2-4322-9dc9-6e4b4a1aebae", "AQAAAAIAAYagAAAAEO4INuP+ZC3uQa29SMPJ/wEnH+giZB27gCh/8q5FI/YIQ+X1XL73tihwVpoEWk7lCg==", "ef2b13d2-ee1c-4bf8-b39b-ba566258ae33" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a692e79b-a29e-4249-aeae-8ea02fa33b36", "AQAAAAIAAYagAAAAEB9dTB4FS7paDkvTdELBD1WrkK8I17nlzf0JKhGplC7bHx7qyR2p0qWe5lQ+9rU5SA==", "7e05e0f0-bc79-4240-9e66-37e30b5a8550" });

            migrationBuilder.InsertData(
                table: "TicketReferees",
                columns: new[] { "Id", "LevelOneUserId", "LevelThreeUserId", "LevelTwoUserId", "ReferredAt", "TicketId" },
                values: new object[,]
                {
                    { 1, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 7, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 8, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 9, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 10, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 11, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 12, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 13, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 14, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 15, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 16, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 17, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 18, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 19, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 19 },
                    { 20, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20 }
                });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "TicketStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "TicketStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedById",
                value: "2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 20);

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
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "b2865328-8e31-44e5-b433-41f1d25d8b5e", 133L });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "c4dd2d75-2f83-4a8b-9b8e-90af8b66c5c7", 140L });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "Permissions" },
                values: new object[] { "036e52e4-37e1-4771-8fcf-525395806585", 140L });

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

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "TicketStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "TicketStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedById",
                value: null);
        }
    }
}
