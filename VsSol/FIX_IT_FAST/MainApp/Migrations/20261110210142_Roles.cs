using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class Roles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_AspNetUsers_UserId",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_Comment_Tickets_TicketId",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyDomain_Company_CompanyId",
                table: "CompanyDomain");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyDomain",
                table: "CompanyDomain");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Comment",
                table: "Comment");

            migrationBuilder.RenameTable(
                name: "CompanyDomain",
                newName: "CompanyDomains");

            migrationBuilder.RenameTable(
                name: "Comment",
                newName: "Comments");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDomain_Domain",
                table: "CompanyDomains",
                newName: "IX_CompanyDomains_Domain");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDomain_CompanyId",
                table: "CompanyDomains",
                newName: "IX_CompanyDomains_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Comment_UserId",
                table: "Comments",
                newName: "IX_Comments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Comment_TicketId",
                table: "Comments",
                newName: "IX_Comments_TicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyDomains",
                table: "CompanyDomains",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Comments",
                table: "Comments",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8ca4ae1f-eb76-4d91-a08e-55747e77d1cc", "AQAAAAIAAYagAAAAEBzTpTKpZ4lWiRpJYDCo3yYGM62TemUAqCkT5clJmn3biG3CSvoe2pihuuvv0rtF3A==", "f7bb8be5-0ed5-459a-8741-a6b96a17e29c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5cc556a4-3a8c-4acb-bab0-20cf2d8094ae", "AQAAAAIAAYagAAAAEBzTpTKpZ4lWiRpJYDCo3yYGM62TemUAqCkT5clJmn3biG3CSvoe2pihuuvv0rtF3A==", "0216d030-876d-4953-bea5-10dbdc8e80e3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bf09314d-cd6e-451c-a6e4-a1ffa6b1353b", "AQAAAAIAAYagAAAAEBzTpTKpZ4lWiRpJYDCo3yYGM62TemUAqCkT5clJmn3biG3CSvoe2pihuuvv0rtF3A==", "598bf7e9-93bc-4333-acd4-d3da4823e761" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b6815571-6927-4c6f-b204-6dd2106f065a", "AQAAAAIAAYagAAAAEBzTpTKpZ4lWiRpJYDCo3yYGM62TemUAqCkT5clJmn3biG3CSvoe2pihuuvv0rtF3A==", "ea1b048f-d5ac-4f04-838f-74b5f2f01a82" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7f6dbcda-25d3-472e-81e8-969e4c789be7", "AQAAAAIAAYagAAAAEBzTpTKpZ4lWiRpJYDCo3yYGM62TemUAqCkT5clJmn3biG3CSvoe2pihuuvv0rtF3A==", "13f81374-2181-4c89-97ce-24f9fdefad6d" });

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_AspNetUsers_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Tickets_TicketId",
                table: "Comments",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyDomains_Company_CompanyId",
                table: "CompanyDomains",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_AspNetUsers_UserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Tickets_TicketId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyDomains_Company_CompanyId",
                table: "CompanyDomains");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyDomains",
                table: "CompanyDomains");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Comments",
                table: "Comments");

            migrationBuilder.RenameTable(
                name: "CompanyDomains",
                newName: "CompanyDomain");

            migrationBuilder.RenameTable(
                name: "Comments",
                newName: "Comment");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDomains_Domain",
                table: "CompanyDomain",
                newName: "IX_CompanyDomain_Domain");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDomains_CompanyId",
                table: "CompanyDomain",
                newName: "IX_CompanyDomain_CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Comments_UserId",
                table: "Comment",
                newName: "IX_Comment_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Comments_TicketId",
                table: "Comment",
                newName: "IX_Comment_TicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyDomain",
                table: "CompanyDomain",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Comment",
                table: "Comment",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c286870c-2424-4c3a-a546-59b6b57c2465", "AQAAAAIAAYagAAAAENaXBRJycW+7VDtK2Mf6wG27BVB8lU3RGK63CFEqQjR92twt//1VEgYiQ47Z8vnQUw==", "0f9437f2-b8e0-4293-bac4-4c83431f690c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "211b2197-2c88-4922-9f72-b67b9a2f6c68", "AQAAAAIAAYagAAAAENaXBRJycW+7VDtK2Mf6wG27BVB8lU3RGK63CFEqQjR92twt//1VEgYiQ47Z8vnQUw==", "ded86415-fd5d-4bb9-aa7b-95b3f0941b2d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "64a521b1-dbc5-4200-8786-a9239ff6dfb4", "AQAAAAIAAYagAAAAENaXBRJycW+7VDtK2Mf6wG27BVB8lU3RGK63CFEqQjR92twt//1VEgYiQ47Z8vnQUw==", "45c45bf1-b452-4f59-a0bc-34edc21255e6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f725adc3-e31b-4ba0-bbcc-8df7c594b6ae", "AQAAAAIAAYagAAAAENaXBRJycW+7VDtK2Mf6wG27BVB8lU3RGK63CFEqQjR92twt//1VEgYiQ47Z8vnQUw==", "b7f5a765-699d-45ea-a818-9a3598457a23" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d8274b3b-5d47-44c7-bbab-0f697beea8b7", "AQAAAAIAAYagAAAAENaXBRJycW+7VDtK2Mf6wG27BVB8lU3RGK63CFEqQjR92twt//1VEgYiQ47Z8vnQUw==", "367f2e01-0af2-43ec-ae64-1aa754473a74" });

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_AspNetUsers_UserId",
                table: "Comment",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_Tickets_TicketId",
                table: "Comment",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyDomain_Company_CompanyId",
                table: "CompanyDomain",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
