using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class TicketRelated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TicketRelateds",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    TicketLinkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketRelateds", x => new { x.TicketId, x.TicketLinkId });
                    table.CheckConstraint("CK_TicketRelated_NoSelf", "TicketId <> TicketLinkId");
                    table.ForeignKey(
                        name: "FK_TicketRelateds_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TicketRelateds_Tickets_TicketLinkId",
                        column: x => x.TicketLinkId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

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

            migrationBuilder.InsertData(
                table: "TicketRelateds",
                columns: new[] { "TicketId", "TicketLinkId" },
                values: new object[] { 1, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_TicketRelateds_TicketLinkId",
                table: "TicketRelateds",
                column: "TicketLinkId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketRelateds");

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
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3e5565fe-8bfe-4266-812e-df75af57f62d", "AQAAAAIAAYagAAAAENNgCEdgKsEuRz9tCq7HnMuDMKqZkdwToKsJaoPfvMkQkXmFDW0lDzJRYeNJqv/emQ==", "914ef827-27bd-4c4b-b909-a145f514e46a" });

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

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "4709a800-9af9-4232-9f15-b3ad957b18e6", "AQAAAAIAAYagAAAAECHbRzhvwVsuvshYCB+5r/AinL7IwLRYEw6wKEln0ACOnHPtQ9OfmDw8/lyCWZie3g==", "2233f994-4f41-478d-9b1a-c59d0c0ad885" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "76e57395-d8d4-4b98-a595-8f847533b1c9", "AQAAAAIAAYagAAAAEDgHDawM3IpYf2Un7FZWIurm45QDJg0g9IXP6UKtk/vZGFEMb0MCHgLSCtiBPR+dVg==", "c846fd22-8874-4c78-8b50-87fa764dc19f" });
        }
    }
}
