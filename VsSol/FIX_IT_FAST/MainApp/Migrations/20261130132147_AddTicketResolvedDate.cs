using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketResolvedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAt",
                table: "Tickets",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "e5cf38e4-588f-428a-b5a1-47dd4679ba35");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "3f0bcbcc-83a3-4314-9d51-be5f0416bd95");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "4b838a77-3bf3-4e64-b3e2-3e8cf755f32b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "c3d689c4-5ded-41e7-8d63-107293b99e31");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "3c4cad75-b5bc-4a33-97a4-9c7f9c7fc862");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "72a058bc-2fd3-4e7d-8bcd-bdac3814455f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "7045f76d-638d-4457-818e-f1f0e4b1cd2a");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "890396fa-0ede-4758-81a2-5688b9e621ed", "AQAAAAIAAYagAAAAEMUc58Lj3+nukdFVfj83kmqGltYh0MFxh7roZBm/2nY5gg3hqg33wq954BFbZ2jANA==", "0fc31390-f72c-46e4-be0d-8c7ffb878b80" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9175aade-6f2f-4912-9b30-f3b04758ca44", "AQAAAAIAAYagAAAAEAJSSuvFiLfL0lBQlF1MvZ7pLdG7WsLyEe7j7MT3Q5HGk/C6hI/tJ6LqN38kgaXKDA==", "7ddce747-be53-4ad9-968e-f36c3012bef1" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "02eb7ffd-88ef-4b89-8e83-4b4b842e8a3d", "AQAAAAIAAYagAAAAEHMcPQ6ieKototkW/jo2oIUpl96Z/dOaQb2wXvG1AiiUo17CB1NYsoX9VEnarJZuJw==", "bcc0401c-3465-4c10-938e-0cfcc2a26305" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "298e08f6-b893-4141-bb5c-a89fdadbb48f", "AQAAAAIAAYagAAAAEIXAuHaeK53J/ksDnrkNxv79pVVw/tYJoxrtCOGHgnEYoTng2NFg9nrm+kjTBLa0GA==", "81a9d928-4f1d-4f14-809a-1081048babf7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0bd72195-cf5f-44f3-bfa7-751b9bd7c918", "AQAAAAIAAYagAAAAEIc9TsC8/uT9tXqJcW8Oy1cQ3nHbhZ23RXkQa3c3w9LzW2DCWcEwqXXx7jtbHcG3Ew==", "744cff69-18ff-4268-a7e8-177640fe3dae" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f9f7152d-ffde-4b3b-a069-c2b7a68c84e8", "AQAAAAIAAYagAAAAEKuwbopEIz796v+wjJDtfIa0u3VfWHwBKPWcSBmAeEpJJ4KNU52Dk5VBOZyr7cPhvg==", "8c71dbdc-d4b2-463f-acc7-eef85126a872" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "eee89482-a0aa-4a2e-98c5-5155500860d1", "AQAAAAIAAYagAAAAENNiNWhoy/9jeV8VzU2skt44CFv0/J7E6S0Y1FsMseaTqVhJr4tX5Ku4NLqQ7niwfA==", "7f3ae439-f9a5-4075-8fcb-a7b19f822401" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "078d1826-68d6-4cfd-a11c-317ec33671e9", "AQAAAAIAAYagAAAAEOUgq7WMDD2SpsGqLb4M4L7oBBrqpJu/0cqD77yfYV8EP7FZaBrJlkrFuU2XejBxWQ==", "608a2e15-e242-4050-b628-d2497053a766" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f5f2bd0b-b586-4cbd-86d0-a93427b4fbe5", "AQAAAAIAAYagAAAAEHZ7Ql0OvzJxbZwTFBtvjeKrRy3Z1VCHlewypWWctzcSEsPL5IybYBm3KmAiN0r34g==", "11d9bbe4-09fa-4244-8a2a-5f982aac2609" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "da64acd6-7660-42a6-9fdf-91ebfd70d867", "AQAAAAIAAYagAAAAEEin4LlLXt817ULiCqO8qgEpKm2YVoDOM1UkPs5I6vVlymJbDVwpeb0JJdn7QM87Pw==", "893d2e14-a0d8-4ae3-9ac7-3983b49e0137" });

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 1,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 4,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 11,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 14,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19,
                column: "ResolvedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20,
                column: "ResolvedAt",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResolvedAt",
                table: "Tickets");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "ff16cc30-1cf4-4785-a0b9-b17643b96cf9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "d72fb685-b030-46a8-9f70-e7346ba0d189");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "4e52d095-9c7c-4a67-8405-0cac22473f25");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "0820ccd6-1181-4d65-a7fb-7a42369cf9e6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "6ea349c1-66b2-450b-9ed5-b75d141540d6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "ad4e7a99-61c4-4381-82cb-d9cdc2a017a5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "33f1c906-6354-4570-a5d3-5b95ff85aa5c");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1e698531-07a2-4c6f-95e3-05da72d96742", "AQAAAAIAAYagAAAAEEy3LiNSMEiBpgoIGxbzIS/OpEU8RRpKsvzbB7Trxnma0lJRblAuGPvZiGSVEyJEAA==", "dc4300df-eba1-428a-9308-a2966175a8ac" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f6bec772-a6e9-450e-a0d1-00b9023245ef", "AQAAAAIAAYagAAAAEHsjh/blcB4HNebQfvutaxLK0ZeZeoQsNAufIc+G0ixxDmmEMN8MCnuw1ApUt5g9+w==", "8f021c83-67a5-4ead-a3f3-4ccbe466b158" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "92db5cac-b62c-4348-ba9e-7bbdb78f27e4", "AQAAAAIAAYagAAAAEAooMkp5Ct7sXMEaI3wtBJ/qJhUp1sXykV5CKSqZRAymvCtVGiTR273zJHOC6+NfQw==", "f2be70f3-59a3-4640-92e5-a9286d0e56d7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "556d6850-786a-416a-b8a4-bf1d26ae5c05", "AQAAAAIAAYagAAAAENJ5j/5fzVPtLtUtmzqah/MbKm1OoH2uQnsY6V1YpimsLKSUnfTaPz32hi+EZt303Q==", "d3d46276-83f4-4f6e-bc71-4f75e52df45b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a774909b-5c6a-4d83-ad26-cb1feeb0a3fd", "AQAAAAIAAYagAAAAEMvr/u4SwJ3FSrddP8EK0ea5ARuzHyHk2Gi0CnHO3xa3lJWtfT+1FFdGrUNMA3ZxOw==", "ee835d2f-a213-435f-a738-1e0995429d8a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "883ae11d-7be3-4fd2-9dbf-e917f88df05d", "AQAAAAIAAYagAAAAELfxIR7Lb+ziDYKAI6fAXT3nxyOwt3vSggQ4pTHD3Z2G53iugNc0sCp/p93d/Qr7gA==", "e833c8c7-f275-4526-be5a-555c0b86a4fc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "70909240-a51b-45b6-bf50-cd714a8b3b66", "AQAAAAIAAYagAAAAEJj66FXKUOaC2R4WXDXRR/rTQ/E1LsSAYmG/LV7T9EXXoF5rNgJ9xpks05fyqNXQBw==", "a0533c0f-df94-49c6-ad1f-b45ec212eaca" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6e68dcfe-d0f8-4f5c-93e1-3ff9be73dff1", "AQAAAAIAAYagAAAAEEYtZ5mIgkyqD4CzBPNrWiocgKo/KZ12HIKxQT0RvDPtHm3QYk02cwpubJn9B23+Xw==", "c3772547-fd01-49ec-88ba-a7dfaa82636b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d4de1f30-f273-41dd-b088-17233d653dcc", "AQAAAAIAAYagAAAAEJMzWtOrv76csyJMFN4rL/auWhmZI0mrbdt5NXhwJK0AMmBv+k44PZjcldt5xOxUMw==", "41e825c5-942f-4246-8c3c-716408c72a84" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "36eca7e0-6cb0-4155-adba-3c35a414507e", "AQAAAAIAAYagAAAAEPzY/+K/ZzEI+4nQp2EM6HOmG0G8GMeMNGHfi4bt7mapTxmqymjASJYm/yjYyqkbDA==", "2ac4a5c1-a057-420d-b22b-c26069c1910c" });
        }
    }
}
