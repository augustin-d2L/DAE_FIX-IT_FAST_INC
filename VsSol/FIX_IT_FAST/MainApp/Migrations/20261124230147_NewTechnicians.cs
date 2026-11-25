using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class NewTechnicians : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "0c297f08-ceda-40c5-8676-606abaf5c1cb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "d4ad4b53-9e54-4e92-86b6-018603b4764c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "7aaf0b88-4d91-451c-8702-d2d5802a0528");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "a34b2da1-58de-41c8-afff-39d4f7e234d8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "9cbd8f72-a751-45a7-afd4-f984ec554661");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "0baeff7d-8cae-463f-85b9-f79af901fd89");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "73619f0e-91a9-41e2-b214-a7e690d2e060");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "366c0449-1dd1-4500-a497-b7bdd2cc0168", "AQAAAAIAAYagAAAAEC7xBpxbIDYeWLG2xrHu2y4CRU5yg09RkD55LchnlxZXormW9tFXJU8LTD9t/iJRDQ==", "9b16e936-8f5e-4cad-8d2a-d6d19ecd55ab" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d6264010-32ee-47f6-9d63-b5955f3eb69a", "AQAAAAIAAYagAAAAEOSbvHffngsjuIl7MsDdYmMbCUOmbkfoGrYZWuksTqerc2MvEBIrNe/51ryy37DAjA==", "10908a5c-64a6-48f3-9b70-82ec2afbfbaa" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6d3b433c-5ff9-440d-9d9f-7168b093fad8", "AQAAAAIAAYagAAAAEKzLR8XeO0+cgbaNSh0pmsQOW3UAp9txBpeoYEPHm0/587hA4+ept20K8Zx6pJMIlg==", "2d31d88d-f28b-4968-a74f-8d6f35cf48ce" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "158dda2a-4496-4af6-b5ee-d975606843ac", "AQAAAAIAAYagAAAAEP+HKbFQEiVpk7VhwjE1XhPXcZoEk/n8k/nlApcv8QMv5opckjecdFzrooVFUj07Ew==", "7342a423-8aef-476c-8c1a-43fd0f2dc9d0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "008b61f1-0429-49b2-820e-f34c204b90be", "AQAAAAIAAYagAAAAENxjudA4xHShUnzNjxT9Fglim2/k54nSuWhnopVxzPKLMl+PMiYNH+cAVK8evjGEpQ==", "7fe85b7b-0858-4043-8bf1-ab2b749e0fb9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b18c11fb-a69d-4e96-9c61-efe266a270fe", "AQAAAAIAAYagAAAAEG1pVFvVCOh9XB1vFvtHdSYSpLLHIGrMHRbt7U+WwJQkfO63DItFzBqFrkHwDdN9hw==", "e43bede5-f5eb-4a5f-9567-829184b9b7d8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d70a38f4-ec5a-4b2a-a6c6-d008b90ab5e7", "AQAAAAIAAYagAAAAEKKCPKRStbg2OaH39fbUnRiiv8WVD4F2h7NYx7Mlsf/oRGxK4FK4WiujFlKQ9hszjA==", "9b5c3912-7da2-4d1f-8123-1e2efd9fe986" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "10", 0, "3e5565fe-8bfe-4266-812e-df75af57f62d", "33@fix.it", true, false, false, null, "33@FIX.IT", "33", "AQAAAAIAAYagAAAAENNgCEdgKsEuRz9tCq7HnMuDMKqZkdwToKsJaoPfvMkQkXmFDW0lDzJRYeNJqv/emQ==", null, false, "4", "914ef827-27bd-4c4b-b909-a145f514e46a", false, "33" },
                    { "8", 0, "4709a800-9af9-4232-9f15-b3ad957b18e6", "11@fix.it", true, false, false, null, "11@FIX.IT", "11", "AQAAAAIAAYagAAAAECHbRzhvwVsuvshYCB+5r/AinL7IwLRYEw6wKEln0ACOnHPtQ9OfmDw8/lyCWZie3g==", null, false, "2", "2233f994-4f41-478d-9b1a-c59d0c0ad885", false, "11" },
                    { "9", 0, "76e57395-d8d4-4b98-a595-8f847533b1c9", "22@fix.it", true, false, false, null, "22@FIX.IT", "22", "AQAAAAIAAYagAAAAEDgHDawM3IpYf2Un7FZWIurm45QDJg0g9IXP6UKtk/vZGFEMb0MCHgLSCtiBPR+dVg==", null, false, "3", "c846fd22-8874-4c78-8b50-87fa764dc19f", false, "22" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "9cb71fea-6886-4ff6-86c0-14efc0138f2f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "95e2d1c6-06db-4559-a9db-99909b807e28");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "60b906e8-8138-4a1f-b33c-915dc7ac69ef");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "21378534-6abc-439d-a979-9249967cbc0b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "0898cc8e-9a4c-4602-8167-543b893ecb02");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "b79872e9-dcb7-4f27-adf7-8d7967f28cb4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "1cd083b3-dc1f-4e4d-91bc-6c5e9e6bdf47");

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
    }
}
