using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class reseedusertickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 1,
                column: "UserId",
                value: "2");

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
                keyValue: 4,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "UserId",
                value: "4");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "UserId",
                value: "2");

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
                keyValue: 10,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                column: "UserId",
                value: "4");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10,
                column: "UserId",
                value: "1");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                column: "UserId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                column: "UserId",
                value: "2");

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
        }
    }
}
