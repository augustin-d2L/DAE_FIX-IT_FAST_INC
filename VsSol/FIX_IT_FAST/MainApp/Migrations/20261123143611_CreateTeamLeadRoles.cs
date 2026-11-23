using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateTeamLeadRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                columns: new[] { "ConcurrencyStamp", "Level", "Name", "NormalizedName" },
                values: new object[] { "4477671c-144b-4060-869e-792ba47b527a", 1, "Team Lead N1", "TEAM_LEAD_N1" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Level", "Name", "NormalizedName", "Permissions" },
                values: new object[,]
                {
                    { "6", "af7b281c-1c00-42ef-a499-5d32621e85af", 2, "Team Lead N2", "TEAM_LEAD_N2", 50L },
                    { "7", "c2db982c-56b7-45ee-b44e-3bf2e96835d9", 3, "Team Lead N3", "TEAM_LEAD_N3", 50L }
                });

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
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp", "UserName" },
                values: new object[] { "faa70dc4-71e0-4646-a098-5abe9d960439", "t1@fix.it", "T1@FIX.IT", "T1", "AQAAAAIAAYagAAAAEB7f03Asxh97hPwlctN5OhwONJtuXP5tG5UXwbI1tBGw6ap6+qEl8/cwV8WG1VISrQ==", "38e2413c-0f5f-4e48-a5c3-49c1c97a4aa5", "t1" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "6", 0, "3605be07-43b3-4a70-9844-4a289c68348f", "t2@fix.it", true, false, false, null, "T2@FIX.IT", "T2", "AQAAAAIAAYagAAAAEAM5Er5gj65d7smfDMNVM7kxhUzaFez5ryOIJUBsd4K2PfMODSXMna67VWIvvGrt+A==", null, false, "6", "602c6ed3-35c9-4d6f-b385-f5ca87bfa70d", false, "t2" },
                    { "7", 0, "9074255b-3da8-4451-bfee-873f4287c2df", "t3@fix.it", true, false, false, null, "T3@FIX.IT", "T3", "AQAAAAIAAYagAAAAEBl+zsdsTJ1BVH1MzesfiNsFWK/6DUWlUOZiJbmFcoahBrO6QlPYinPiX/IBQgg4yg==", null, false, "7", "210f11f9-5b95-4b5e-b4a2-3288cd4c7f2d", false, "t3" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "d93d450c-119c-4a98-a44d-95a9cab14394");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "c6490a80-5207-4da2-8c58-e19cae29c233");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "8c75e83d-bf43-4a7c-a806-5f8939576e7e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "b4f0d371-fec3-4580-b632-fb21830e9468");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "Level", "Name", "NormalizedName" },
                values: new object[] { "86bc6529-cd6f-4940-8635-bd7f40eff390", null, "Team Lead", "TEAM_LEAD" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "06ed717a-ab0a-4889-9c20-397536960397", "AQAAAAIAAYagAAAAEFMyY5ZZOlVBZ8JKD8XJReKI0lE3Y+eHpEggG6p3Hqv/kNly3CVF0rj5QQWyo5yuBw==", "28ea77c7-d877-47ea-8b4c-0d592675d4bf" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "70ad5108-12aa-470a-98bf-355685dc825e", "AQAAAAIAAYagAAAAEB4sWcCvEYn4WjyeTZT5YNZ18m2RoHPPSoCwhsDioJ3iE8RduHFhC9DfEeS2xh65Cg==", "253ba5e8-25fa-4d76-8cc5-8ab94c48c912" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1eb4a4ce-f080-4523-add4-26932d567c69", "AQAAAAIAAYagAAAAEBLP4kpJWZ6bKirzNboJ7nN9rD4buKgUKt3JF/bFfFv0fA/TmORXghCH/Z5XeJsjaA==", "9a37a184-bc8a-4394-8f33-1e0844e2e5b0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6f1c1435-7af2-4322-9dc9-6e4b4a1aebae", "AQAAAAIAAYagAAAAEO4INuP+ZC3uQa29SMPJ/wEnH+giZB27gCh/8q5FI/YIQ+X1XL73tihwVpoEWk7lCg==", "ef2b13d2-ee1c-4bf8-b39b-ba566258ae33" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp", "UserName" },
                values: new object[] { "a692e79b-a29e-4249-aeae-8ea02fa33b36", "t@fix.it", "T@FIX.IT", "T", "AQAAAAIAAYagAAAAEB9dTB4FS7paDkvTdELBD1WrkK8I17nlzf0JKhGplC7bHx7qyR2p0qWe5lQ+9rU5SA==", "7e05e0f0-bc79-4240-9e66-37e30b5a8550", "t" });
        }
    }
}
