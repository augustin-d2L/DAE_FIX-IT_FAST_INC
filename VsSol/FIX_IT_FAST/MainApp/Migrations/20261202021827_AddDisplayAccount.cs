using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "8ab61ff6-4cd5-4961-a0f0-0762bd52592e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "44a9a46a-1ead-47bd-9c92-4887c0bc44b4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "7b6b63df-01d1-451c-ae71-abd9f588ec89");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "f2eadaab-2810-4b71-823a-53525434e5b7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "e1f798c0-01ae-4b16-a7c6-16f6acef8c1b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "4d73858d-4a02-458a-98c6-bf8b54cd3044");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "38656174-2ecd-4454-92bd-a348cb68b9e6");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsTechnician", "Level", "Name", "NormalizedName", "Permissions" },
                values: new object[] { "8", "e44734b5-ef4e-4ed0-a67a-402b60601131", false, null, "Display", "DISPLAY", 32768L });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2d770468-732e-4f82-93eb-058fe2ca4643", "AQAAAAIAAYagAAAAEGmaRZUnGscUsyplw0O2cIJECkYBTI2sD0Kcysbzhq1XHEvF8Hb8hgnX4JWMF8t3/w==", "15164363-ea34-4962-9fb2-48bbc8cb1162" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "57107370-6cdb-4515-ab86-74cc73f2916f", "AQAAAAIAAYagAAAAEGmlCBMBPllwdm/vFlxtpJZg9nfIV4Y7+TYEo2bbVpf5jCkvxw4SZYMzGrEpmS4Ldg==", "e187d1d4-15c9-4197-868b-7a1c0ec8e02b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b30b6af4-dc16-46d7-bf0e-3359075ee0b8", "AQAAAAIAAYagAAAAEKGSkON524Ns5+Y8kNmr0ykuUhEkv0hASDZRvWuGBhp4oqLtnVnPs01ZM1z3Q75OnA==", "7311c77f-aed1-4cc6-949a-2560bc1bf046" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "440df18c-2171-4716-b8fb-70f4a9fb7737", "AQAAAAIAAYagAAAAEOZUO/CA6dcz4w03rrH6RavbFr+paUe0edDogaLxaifqndPsns31HRT3P/L2v9iYPQ==", "fe27a71d-7e37-4203-97db-8a6f80a6129b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d95539fc-25ce-44d0-b31f-36ad9f7eed57", "AQAAAAIAAYagAAAAELqUu1qsvSvhlvnf+9/OXNI4FMFBryBLOSRyolwg8ZNUOTMnVGL6R9fDNmz6vPpsSg==", "265e9f54-cdf9-436e-b51e-21a63eb1229e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "54b81959-a386-4825-9e9c-b7e232b6038d", "AQAAAAIAAYagAAAAENv2TELqG0JP8Fl1iD4vsrzgkJ8Cy+j48irNjeK/bCuqhX1niIrn++E2jz232KOUTA==", "818917ee-32c2-440f-ad04-a166eaadb126" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "19ca5133-954e-41f2-8769-63740e554211", "AQAAAAIAAYagAAAAELqZFWMnJJbIsojGlJDoiU5QbSoz8G2PZSyrV2o9aSQewKU6uYnAJroYiUv4TmPzvQ==", "0a7ef32f-b4c6-414f-ac4c-f4172916c284" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f2a6e95b-1eb3-4aa5-ac62-e3ddd865a3f4", "AQAAAAIAAYagAAAAED9iXvaOq1GddNDfz8zdgSOdcZ29L5YBnM5YA9crUOViLO665MMIJ6v/Z/b/d99uhQ==", "b7f0d2d6-5097-43d2-95e9-6a970fd7f2bc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a60447d6-e906-45b3-9672-e73efc1dfea1", "AQAAAAIAAYagAAAAEIB2Fxun5juogd26Wd71rKeseL802Y4gOrlbiG25uAnW9cScEbYv6lSwepd/mlBdaQ==", "af053051-3868-4318-8648-cae6ea73ead3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f30c8a8d-4650-42d2-bca6-6edf025ba686", "AQAAAAIAAYagAAAAEBHni2gzQOUCJ1VpXa96xmC4b3NgOFQWZdznJvcThZlcVfyotbUsto5eo01InTe6vA==", "d0ff3ede-e3fc-48cd-8864-32c3f81b33da" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "11", 0, "00e6348f-48b6-48ea-9115-7aed97ffc311", "display@fix.it", true, false, false, null, "DISPLAY@FIX.IT", "DISPLAY", "AQAAAAIAAYagAAAAEI1yzLAbsVHC6USfZD+Vd/POZI8ZvgB7KcR03IdzSfINZAMvs+BwSCVvXrm31JhZSw==", null, false, "8", "8ce235a9-5d9a-4355-a28e-8a6e4d7fe7d5", false, "display" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "195cb433-8e2f-4138-9590-07aa86a715bb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "28405a79-ea98-4d44-b7d2-62e6c3fa6ce4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "e50bc0bf-4b60-4e55-abd6-1c13f16fa392");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "1f01f78a-fb33-4893-8018-ea597900e03d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "a19de9f0-11f0-43c9-816f-21fce60b9dcd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "9348296b-2efe-4586-8c51-1d24b54727e9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "545b5d45-f8a5-4c70-a6a6-6d1580236bce");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "56e500b5-5a1e-4850-9b0f-56c2f1afb253", "AQAAAAIAAYagAAAAEGcsZuHz8Hflv03ypOmg64hzyHeNTwWGQ/qrxr7tfnGnMGyMH3qwTiUaBb3Cu4Os3A==", "79229387-1e72-4225-b16b-a541e2dbafd5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8670b4ed-8a84-4cc7-ab69-63a05c9ce036", "AQAAAAIAAYagAAAAEGnwCnRllZyrXn5KMDaP+QtM3QiNOSBOq2Y0UqwIxUAkjaQ2ueoGpAaGykUK4qMKsA==", "11b3c509-7677-4ef2-9090-f58e8450b489" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d3c573b2-cbcd-4b93-81a6-1c55d9711375", "AQAAAAIAAYagAAAAEPsD2cdta/J5z3voxEDNTO+qEwS6G5SWM6yhb/q05jijCCrmJJRftXVYPT/mOMY0TQ==", "580ac450-9012-4dcb-8d8c-7fee90eb9808" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "52ddcfae-a6db-4bc1-9ece-1be7fe226dab", "AQAAAAIAAYagAAAAECm9vb5HCTsANOIhrcZIsLnmEMeA/5Y4W5H2KjGBgP8NDURaAjWBd6YeCIxNnrAfUA==", "f3c85cdc-90f6-4156-a8bf-bf012bd5df8d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8d25d530-60a3-440f-ad01-83a526314330", "AQAAAAIAAYagAAAAEE0GmqjZ00wJTHubSxBuuAE+Ql6ibZCJKhwvp/SCjl6/nfc8I2Ut6xLcXJRDAttzDA==", "c7973a98-f5f4-49a4-99c2-12002e6850ef" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1635af08-620e-457a-808b-db2ca0940360", "AQAAAAIAAYagAAAAEOQD6KXZfWxC/b6B3toj2+EiUWdcqinmi/EKEHQESdsIif8HwYnhIAbuduA91qBruA==", "02429e1f-7c36-4a86-b426-bb690519b14d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "46c075c1-c1e3-4ad0-9593-0653b46541a1", "AQAAAAIAAYagAAAAECIZlQQCjl1zeZsOusCN8vLWeU9Ev6ow1OHxgWrVFnKiS+hdvcXyu2TcVmWnmmB27w==", "0cc7403e-f5e4-4974-88f8-310ae8364c14" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ccb93602-6155-4c8d-9d96-99059c299752", "AQAAAAIAAYagAAAAELyX7zGUAH3M0hH/SmXaurMcxOWD4/lYbs4Mk2US48RTUaGb6wUnHT8rNc7r7jqxJg==", "1d57f7a9-a817-4e7c-ad32-fd2baede71e2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8068d7dd-dc0e-4b65-b9f2-70bca95a6986", "AQAAAAIAAYagAAAAEPdL2/YH/vXN5cr3/qqngUcrRI/DHFd6IJ/NUNoENBVhcHkWaCFH/XpmgmGt4Ldxmg==", "e942b4f7-d82f-4e59-aa20-5a1d4e67c179" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3d9a678e-81cd-45e9-93e1-ae05e1c95b84", "AQAAAAIAAYagAAAAEFOUSIcaeVyadA71EL1mTa7qzBmUlgbtt19okLiaCCEjI1wRIIvdMdTnbcORZrdesQ==", "3eca5258-1e1a-48ea-ac42-6fe8d8388ccf" });
        }
    }
}
