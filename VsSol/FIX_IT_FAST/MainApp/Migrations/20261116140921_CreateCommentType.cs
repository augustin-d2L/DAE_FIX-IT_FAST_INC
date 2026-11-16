using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateCommentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommentTypeId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CommentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Color = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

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

            migrationBuilder.InsertData(
                table: "CommentTypes",
                columns: new[] { "Id", "Color", "Name" },
                values: new object[,]
                {
                    { 1, "#00FF00", "Action" },
                    { 2, "#666666", "Note" }
                });

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CommentTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CommentTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CommentTypeId",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_CommentTypeId",
                table: "Comments",
                column: "CommentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_CommentTypes_CommentTypeId",
                table: "Comments",
                column: "CommentTypeId",
                principalTable: "CommentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_CommentTypes_CommentTypeId",
                table: "Comments");

            migrationBuilder.DropTable(
                name: "CommentTypes");

            migrationBuilder.DropIndex(
                name: "IX_Comments_CommentTypeId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "CommentTypeId",
                table: "Comments");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a23220b9-596d-4624-868d-e307c328782b", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "acf1d92e-041a-4ff8-9dac-1be77f8e53e5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2c0bae6b-1e22-4149-944a-25a223089ee8", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "0fe17ea5-d9e0-43a5-97d2-bc39739aed48" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fcd366ee-9ede-4c8e-92d1-a147aa96f20f", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "1370c3fd-dab6-48d3-a544-aee48800b3ba" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c5d5ba59-78ee-449b-ab8b-7ad9717f383c", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "c267e54f-2c73-42be-9cc2-554463ae86bb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d6f68ffa-1ef2-4c2b-a7c8-1361bb0341bd", "AQAAAAIAAYagAAAAEKR5M1k5QIoXUezTYI1h37xiAYJWBSP1LhGyKvbgF1I4JkcRHekJXulv570EcU52VA==", "04d81702-13ac-48d9-9ae9-6146ad2c4848" });
        }
    }
}
