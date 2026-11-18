using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketReferee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Comments",
                type: "varchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(4000)",
                oldMaxLength: 4000)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TicketReferees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    LevelOneUserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LevelTwoUserId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LevelThreeUserId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferredAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketReferees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelOneUserId",
                        column: x => x.LevelOneUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelThreeUserId",
                        column: x => x.LevelThreeUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelTwoUserId",
                        column: x => x.LevelTwoUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "475173da-6364-448b-a83d-b8551f169305", "AQAAAAIAAYagAAAAEISWyVovF4eU/Gt0GA4u7bK9eeLugfqKmrzCoLa3CWzJQNMaiWYuGMVvp1jERUDe5w==", "4d0bc733-8687-452f-9b26-6e0ddc211d0d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "88170341-33b7-4729-9a16-4bf3c990bf47", "AQAAAAIAAYagAAAAEISWyVovF4eU/Gt0GA4u7bK9eeLugfqKmrzCoLa3CWzJQNMaiWYuGMVvp1jERUDe5w==", "c4f43e32-aa38-4b5d-85d1-d8367b27d72d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1f4fa3c4-7322-4c3e-9eec-55f14604b413", "AQAAAAIAAYagAAAAEISWyVovF4eU/Gt0GA4u7bK9eeLugfqKmrzCoLa3CWzJQNMaiWYuGMVvp1jERUDe5w==", "bae58870-fe04-44fa-bf09-ebb7b0409c17" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "998d60f2-72fc-46a1-8a2e-b13216f11ce8", "AQAAAAIAAYagAAAAEISWyVovF4eU/Gt0GA4u7bK9eeLugfqKmrzCoLa3CWzJQNMaiWYuGMVvp1jERUDe5w==", "d07e07b7-ef1d-4bfd-b4e4-73518e58e278" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2fa45043-3f04-4f0a-b6c6-0cb5e5c5b5b4", "AQAAAAIAAYagAAAAEISWyVovF4eU/Gt0GA4u7bK9eeLugfqKmrzCoLa3CWzJQNMaiWYuGMVvp1jERUDe5w==", "8b94edad-833b-49cb-9253-bd6816624c20" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                column: "AssignedToId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelOneUserId",
                table: "TicketReferees",
                column: "LevelOneUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelThreeUserId",
                table: "TicketReferees",
                column: "LevelThreeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelTwoUserId",
                table: "TicketReferees",
                column: "LevelTwoUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_TicketId",
                table: "TicketReferees",
                column: "TicketId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketReferees");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Comments",
                type: "varchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(250)",
                oldMaxLength: 250)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2ddd1bb8-781d-472e-a2ce-b757b0e08ffa", "AQAAAAIAAYagAAAAEP25Z8cuMg66QB4kKi1Lc0QNpVpAk1HQdC5NcuDXvZ5R75FvzvoNIDcGbkpZnZpdeA==", "64292454-999a-4032-b49d-04ebe4f2cbaa" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "82ed86ab-620b-44e1-89ec-289246d0f123", "AQAAAAIAAYagAAAAEP25Z8cuMg66QB4kKi1Lc0QNpVpAk1HQdC5NcuDXvZ5R75FvzvoNIDcGbkpZnZpdeA==", "022e4fd4-757b-476c-b4bc-0e1661266d97" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d5758d4a-c881-4931-a725-855ea44a8ab0", "AQAAAAIAAYagAAAAEP25Z8cuMg66QB4kKi1Lc0QNpVpAk1HQdC5NcuDXvZ5R75FvzvoNIDcGbkpZnZpdeA==", "b364f492-a124-4460-9481-65d229801476" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2627fcc6-cddb-4c6a-904f-1faef0663609", "AQAAAAIAAYagAAAAEP25Z8cuMg66QB4kKi1Lc0QNpVpAk1HQdC5NcuDXvZ5R75FvzvoNIDcGbkpZnZpdeA==", "40ef06a6-8a2f-446f-aa33-6c2df9062074" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "debc7512-469f-461d-a223-6075e63c6511", "AQAAAAIAAYagAAAAEP25Z8cuMg66QB4kKi1Lc0QNpVpAk1HQdC5NcuDXvZ5R75FvzvoNIDcGbkpZnZpdeA==", "47c67888-3881-4163-b72f-4ed9a741b8d4" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                column: "AssignedToId",
                value: "3");
        }
    }
}
