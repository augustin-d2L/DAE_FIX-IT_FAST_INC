using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPriorityTicketUrgency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 1,
                column: "Priority",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 3,
                column: "Priority",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 4,
                column: "Priority",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "833ebf8e-94a6-40db-8a85-823d7c07432d", "AQAAAAIAAYagAAAAEBlcwG4oV8QkH6hh6blcm0EzUNKuuq0k3oAZ1C1fygqtSd85WubI7ejiIH/fSbjHiQ==", "3a2e464e-34b7-43ad-baac-9a624ce3c91f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a92dbe03-8dc0-4200-9792-938b8ffde6f4", "AQAAAAIAAYagAAAAEJch3Vf6FU5ZLuBUuLTKh4V8aI+XcdiotEUw3Ts/usINhw74a8gBg9hyPD7M0PJG5A==", "d702d4d2-0ac7-40ce-85af-558acadcf6c2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d326898f-c7d2-452a-85ad-26684b2178ff", "AQAAAAIAAYagAAAAEAwK0Ji2kE6aZAh91YVtD2adpKmARBRv6wOkyFD+8Oi4Fl1Rtu4W8//l7utDNeuDsg==", "c059973a-84a2-45b7-a74b-15b2a0b685aa" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "32bec787-8520-4527-9666-83d406d84daa", "AQAAAAIAAYagAAAAEG0+4xYmxaT8s0nZh05tohuvbfXtDlgrM1oQt25aXP3M+K4PJ15fgb7xzszUuYKIJw==", "049d241a-9781-4d62-bbe9-4b0dd1023eae" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8b7fd8e9-a9c6-467b-bc08-b61d472dd117", "AQAAAAIAAYagAAAAEAmGu+zx1mpDyIFeqPkjekB2PL3/ac2vxmn8YQu3uXaIubOSfzwUJXU7y3MSss0y4A==", "104b85e6-7dd8-4a0a-96f5-29df97d3e765" });

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 1,
                column: "Priority",
                value: 0);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 0);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 3,
                column: "Priority",
                value: 0);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 4,
                column: "Priority",
                value: 0);
        }
    }
}
