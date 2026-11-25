using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldIsTechInRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsTechnician",
                table: "AspNetRoles",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "9cb71fea-6886-4ff6-86c0-14efc0138f2f", false });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "95e2d1c6-06db-4559-a9db-99909b807e28", true });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "60b906e8-8138-4a1f-b33c-915dc7ac69ef", true });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "21378534-6abc-439d-a979-9249967cbc0b", true });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "0898cc8e-9a4c-4602-8167-543b893ecb02", false });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "b79872e9-dcb7-4f27-adf7-8d7967f28cb4", false });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "IsTechnician" },
                values: new object[] { "1cd083b3-dc1f-4e4d-91bc-6c5e9e6bdf47", false });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "19c33086-2aba-41c4-aa42-0b9767392265", "AQAAAAIAAYagAAAAEFUeMnGTvr3tvRkp4EUQySBwUy6MF8pteolO+qzR/lqHblRrT9qWlDMFW8DIVS7YEg==", "2853fab1-deea-4a55-b0ae-48cdebd9c632" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "29870542-10fb-4558-895a-e24652c4ce94", "AQAAAAIAAYagAAAAEN//1oIZ2WASUtXd3eIokYDiHXvGnFkUfZ5Y2t2fgdHXiwGmR7e84yyJEto9129yJg==", "6a8dca8e-1b7d-4733-88d9-d5b7f997f1a8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1588972f-8a23-4ad3-a0d9-b431ee71c762", "AQAAAAIAAYagAAAAEEZui3nHI7knEX1T9KN4DPnNFpAJpXfYbwCXyyXrHvwVVG7ICelaJQElq1eWrwmRhg==", "70e0cbea-a335-462b-8931-3aea6e0cb55f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "fbd2c0eb-9a0d-4d61-92cc-4c0d3f0cb093", "AQAAAAIAAYagAAAAEMrKj0FuRqRoAvsiiaxT1V+NKMuCACCkKRqcXfBETW7a3cm+1bfL59t90sxxxntR6Q==", "54d74a20-e8f7-4f99-8899-7bee1308d8aa" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "db98560b-ac36-4977-b5a9-93f3c68d57d8", "AQAAAAIAAYagAAAAEKadLeCCOdgxBB/sAexJ0vp7+BpRDNCGYLEGbIWuSluPL/kOVpRLq0p9tj6xBVQ/0w==", "b8c1c36c-af9a-4026-8d20-3215ef945694" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9ba44850-17f1-4787-91c0-5c6ee23d4e25", "AQAAAAIAAYagAAAAEG0XneDzzK2o8+WSNKOKa0f/EgPZa8rvqxreNTYpogLnm54ZzQrquPP9fgdTIjZoHw==", "bad70b53-ae25-4a1c-b17d-820cb07d13ea" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e1f37387-f8bf-4cb4-8471-80b8529e5614", "AQAAAAIAAYagAAAAEP0zkEHURWiJhCQjCm5dOSOwu7NJcrJTmqRLBvtyLagsDIuCoHF/tE5D4ghzsLYDuQ==", "dd917c4b-ab85-4fb8-acd6-e2812af3b885" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsTechnician",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "2ca005f0-48f1-40e3-9bf6-10513daa2b9c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "10508d01-2c5b-419e-a1cc-a5005bb48789");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "6f278528-5d57-4398-b608-07ebce0ddb2d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "3dfb3311-71f8-42c4-946c-7216eaadad2a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "4477671c-144b-4060-869e-792ba47b527a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "af7b281c-1c00-42ef-a499-5d32621e85af");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "c2db982c-56b7-45ee-b44e-3bf2e96835d9");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "984ac6f3-c465-4597-910e-0cd078e34c6e", "AQAAAAIAAYagAAAAECO0yUK4NRH/xDunO2pO/xWl4vMp63zDhcawpa1wpuMAyI4eGubWlgVEcomiKKI/Yw==", "c3af08e4-a971-457b-92db-6469976eb8c5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1af6db94-008d-4f4a-b184-4de6a688c67b", "AQAAAAIAAYagAAAAEJnsSRDUq0NqtLiLS2perR9zTGa1643yFjodgh33rouuJTZVKhpb+xJK87VaBLeFhw==", "1ecaeac1-f524-43c6-b816-de6f2d4a7306" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3b209d93-0643-489d-9196-5a9535347974", "AQAAAAIAAYagAAAAEOGNnpuAFXyiSaWW1LS1iY+qkQ8vLDZUDZcPJy50+we1Buf2o/DxsN5eysCW590JRw==", "585b4f7d-82a6-48df-8679-4ea868ccb244" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2080b856-9b9d-4082-af76-a146f24745f2", "AQAAAAIAAYagAAAAEEUUOnIyOK0yBubkGPeIAS1tfIMSX45rwm0sdyMWu7PWte3MvLCJjNfFXAAYCY9anw==", "d1209fea-3013-47c7-9a81-8df83ac6d0a8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "faa70dc4-71e0-4646-a098-5abe9d960439", "AQAAAAIAAYagAAAAEB7f03Asxh97hPwlctN5OhwONJtuXP5tG5UXwbI1tBGw6ap6+qEl8/cwV8WG1VISrQ==", "38e2413c-0f5f-4e48-a5c3-49c1c97a4aa5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3605be07-43b3-4a70-9844-4a289c68348f", "AQAAAAIAAYagAAAAEAM5Er5gj65d7smfDMNVM7kxhUzaFez5ryOIJUBsd4K2PfMODSXMna67VWIvvGrt+A==", "602c6ed3-35c9-4d6f-b385-f5ca87bfa70d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9074255b-3da8-4451-bfee-873f4287c2df", "AQAAAAIAAYagAAAAEBl+zsdsTJ1BVH1MzesfiNsFWK/6DUWlUOZiJbmFcoahBrO6QlPYinPiX/IBQgg4yg==", "210f11f9-5b95-4b5e-b4a2-3288cd4c7f2d" });
        }
    }
}
