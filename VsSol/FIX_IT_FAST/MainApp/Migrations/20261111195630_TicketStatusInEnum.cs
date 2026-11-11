using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class TicketStatusInEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketStatuses_TicketStatusId",
                table: "Tickets");

            migrationBuilder.DropTable(
                name: "TicketStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_TicketStatusId",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "TicketStatusId",
                table: "Tickets",
                newName: "TicketStatus");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TicketStatus",
                table: "Tickets",
                newName: "TicketStatusId");

            migrationBuilder.CreateTable(
                name: "TicketStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Color = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketStatuses", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1f7c6a5c-984b-474f-9121-40f67dd353b4", "AQAAAAIAAYagAAAAEI0Dz/65LtdZE4R7lEsxcElPOfSgsmyHdTD3rrT9iUIYDgekDswhz+NI7ppqBntfiw==", "05ad6bf4-2877-4807-b540-4f0e58e1ff63" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f5de5c4e-a322-4f08-8b98-b7180d25b4dd", "AQAAAAIAAYagAAAAEI0Dz/65LtdZE4R7lEsxcElPOfSgsmyHdTD3rrT9iUIYDgekDswhz+NI7ppqBntfiw==", "e8389e40-e3ac-45ff-97a0-aa81a5fdb6ad" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d5d30b38-bcd4-4ec0-87f2-91a8982c7269", "AQAAAAIAAYagAAAAEI0Dz/65LtdZE4R7lEsxcElPOfSgsmyHdTD3rrT9iUIYDgekDswhz+NI7ppqBntfiw==", "dc9e5fc1-52b4-4b7f-a459-2549dce7f208" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "322d6444-deef-48b9-874b-39eb58effd50", "AQAAAAIAAYagAAAAEI0Dz/65LtdZE4R7lEsxcElPOfSgsmyHdTD3rrT9iUIYDgekDswhz+NI7ppqBntfiw==", "66a6d526-1521-4c5b-abb8-d1fc8fddc5b0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "78d70b41-547f-47db-9cbf-14f0868737bb", "AQAAAAIAAYagAAAAEI0Dz/65LtdZE4R7lEsxcElPOfSgsmyHdTD3rrT9iUIYDgekDswhz+NI7ppqBntfiw==", "43805a83-b797-4e57-bd87-67edbdd9033b" });

            migrationBuilder.InsertData(
                table: "TicketStatuses",
                columns: new[] { "Id", "Color", "Name" },
                values: new object[,]
                {
                    { 1, "Green", "Ouvert" },
                    { 2, "Yellow", "En attente" },
                    { 3, "Blue", "Resolu" },
                    { 4, "Red", "Ferme" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TicketStatusId",
                table: "Tickets",
                column: "TicketStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketStatuses_Name",
                table: "TicketStatuses",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketStatuses_TicketStatusId",
                table: "Tickets",
                column: "TicketStatusId",
                principalTable: "TicketStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
