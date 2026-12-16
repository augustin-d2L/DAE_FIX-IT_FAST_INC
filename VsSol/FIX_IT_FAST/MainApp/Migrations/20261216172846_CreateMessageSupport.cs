using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateMessageSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MessageSupports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Object = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Message = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FromUserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsRead = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageSupports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageSupports_AspNetUsers_FromUserId",
                        column: x => x.FromUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "MessageSupports",
                columns: new[] { "Id", "CreatedAt", "FromUserId", "IsRead", "Message", "Object" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 16, 12, 28, 44, 808, DateTimeKind.Local).AddTicks(9412), "2", false, "Bienvenue sur le support technique de FIX IT FAST.", "Bienvenue" },
                    { 2, new DateTime(2026, 12, 16, 12, 28, 44, 809, DateTimeKind.Local).AddTicks(682), "2", true, "Veuillez fournir des informations détaillées sur votre problème.", "Problème" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MessageSupports_FromUserId",
                table: "MessageSupports",
                column: "FromUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MessageSupports");
        }
    }
}
