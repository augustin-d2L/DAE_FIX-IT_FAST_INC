using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AssignTicketAndCreatedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Tickets",
                newName: "CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_UserId",
                table: "Tickets",
                newName: "IX_Tickets_CreatedById");

            migrationBuilder.AddColumn<string>(
                name: "AssignedToId",
                table: "Tickets",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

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

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 1,
                column: "AssignedToId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { null, "1" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { null, "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 4,
                column: "AssignedToId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "AssignedToId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10,
                column: "AssignedToId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 14,
                column: "AssignedToId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "2", null });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "3", "2" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AssignedToId", "CreatedById" },
                values: new object[] { "4", "2" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AssignedToId",
                table: "Tickets",
                column: "AssignedToId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_AssignedToId",
                table: "Tickets",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                table: "Tickets",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_AssignedToId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_AssignedToId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "AssignedToId",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "Tickets",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_CreatedById",
                table: "Tickets",
                newName: "IX_Tickets_UserId");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2e9fc894-14c7-442a-8128-65fba0f0417e", "AQAAAAIAAYagAAAAEHL4dutPy+SFvXG0RIHlv4mKQblJfHmrPHNPCvNZBdYd7PcsCxPqC0ug1d3ePT2iPw==", "7e61cd89-b789-44c2-9c0c-a906a47d4661" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "805ce00d-398e-45b6-95a5-5ca24944dd5b", "AQAAAAIAAYagAAAAEHL4dutPy+SFvXG0RIHlv4mKQblJfHmrPHNPCvNZBdYd7PcsCxPqC0ug1d3ePT2iPw==", "8eb8e3f3-f5cd-4e36-90d1-8620092868b1" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a4f4fe78-7a92-4490-961f-44e32a40739d", "AQAAAAIAAYagAAAAEHL4dutPy+SFvXG0RIHlv4mKQblJfHmrPHNPCvNZBdYd7PcsCxPqC0ug1d3ePT2iPw==", "14761ffe-2c7f-41fe-a723-db554d8c3485" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9ffea1bb-86e5-4a55-8374-bc68467f033f", "AQAAAAIAAYagAAAAEHL4dutPy+SFvXG0RIHlv4mKQblJfHmrPHNPCvNZBdYd7PcsCxPqC0ug1d3ePT2iPw==", "a3abb5d1-c3cb-41b5-9f2e-abbbad86fee7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b9ce5f6b-fde5-4b8f-b769-453ba6c2464f", "AQAAAAIAAYagAAAAEHL4dutPy+SFvXG0RIHlv4mKQblJfHmrPHNPCvNZBdYd7PcsCxPqC0ug1d3ePT2iPw==", "f60ad343-4f89-4c2b-9c04-34fdee31a169" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3,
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
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8,
                column: "UserId",
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "UserId",
                value: "3");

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
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                column: "UserId",
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                column: "UserId",
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19,
                column: "UserId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20,
                column: "UserId",
                value: "4");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_UserId",
                table: "Tickets",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
