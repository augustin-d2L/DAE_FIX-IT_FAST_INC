using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddticketUrgencyDelayTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DelayInHours",
                table: "TicketUrgencies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "5d271faf-9c17-4de2-adf4-f1c139fcd587");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "4758888b-08a4-46ba-a8fd-0b0a7fb7ec6b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "a34937d5-4495-43f2-aa30-1e16b5f6a4bb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "99acb236-a7ef-4bbb-96fd-1c0c8f3380f1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "6f928585-afc4-4e92-a0a0-944da6d44872");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "603bb5a1-9dc2-4a2a-95b8-1074ea6f4bdc");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "24e17ad0-6ff1-4a9f-9003-539d8b50533f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b9cd8e1c-7231-4d85-baab-8debee6b0601", "AQAAAAIAAYagAAAAEKrFtUYCA3axUT95TCGayqpNUEuSWbq+58u9axOkxjhFuSY2fPWlx48UzaPpiGddZg==", "5d9990bb-c7fc-434d-8f2a-65604f57a966" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b9b57329-4046-4759-8176-9ada2039a88a", "AQAAAAIAAYagAAAAEOMzNXRL97qdfIv/rbA+uFCkLupZ9LViZWr/br/x8+bUGQ/XAhMyyk2IGpdsJQ8dpQ==", "4d9d2dcd-aa38-4cdd-a472-bbde6a147651" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "46ccff02-d4ba-4d60-9478-1b2db7c53113", "AQAAAAIAAYagAAAAECyhbYVzCLMpQ6YShJIbYGFEx/bEuLW10OaeZQN04J6RyYtW45ER++4g0i908UTLmA==", "68c2d2c6-8c12-4541-8d8a-86cb0b9a8abd" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9c20ba3e-9831-4519-be4f-580b9fdc354e", "AQAAAAIAAYagAAAAEIksmDOYyCNfXwFj5zbz6sNZvn55Fs+YWutzmia4SKW3TjXUinnc53fMj97ojVBFjw==", "72c539b1-7fad-4297-b8aa-f46189e4844d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4884cce-53dd-4167-9bb9-77a43bd7e957", "AQAAAAIAAYagAAAAEM9eRjBZg4X7jlwyCVw94OAE4LjBO6ct5Gyu63JxOEUNVdWqJ8uGCe0t7oKyltF+mw==", "49abd007-9c74-4e84-8bf0-833f4f2fb5e9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "78ff8aa7-6ce1-4749-9758-a2e3ee7e2d31", "AQAAAAIAAYagAAAAEIfkNZCQ745kUxPKTm9+9lOQwoQPpUnSkKrTsONNaUNvGaIpRGMFWMdDnGEpLGm5rg==", "7130933c-125a-4a34-acac-94205ee31761" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "31da801d-51b2-4c37-b2b0-df96dbc2cf70", "AQAAAAIAAYagAAAAEHopB7yDJxEKPfQ5Mm3IERHSP65oCqzVZt3qgsL8qBw3IB7rMf7Sc/huZfYu7VH/YA==", "dae18c0c-bc91-4c46-837b-80ab0e3cbcba" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dcdad8dd-f173-4b19-b4a7-5ec94e3c3213", "AQAAAAIAAYagAAAAEHltA5vnBzLrD7cjnjIihfdTKjpuUpvEOV8+XZSw9i0/50g29uLh3PKMlglYhc4w4w==", "d25c57f6-6338-4a36-9340-28ddb121d047" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "25068e16-870e-4ea8-952e-1f38991f92fe", "AQAAAAIAAYagAAAAEI02uzIuBYkjp1AyYTHpJkpluZOyN4wWl3OLwhUxBo/4P9LxvOWdot9NMQxDlwBaGg==", "97c21478-96e6-44e5-83a8-4d863e5bdf9a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8f34f7e9-a306-44d2-a7fb-57ccf78cc955", "AQAAAAIAAYagAAAAEFxRv9pqYMvRZaKe4jlOl6wOKhSplog1P3u6nd71vZWMEhyTNBcJ+b8PkXm4Z4ggog==", "e14f1253-5f73-4e35-a068-c76ef997ef7f" });

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 1,
                column: "DelayInHours",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 2,
                column: "DelayInHours",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 3,
                column: "DelayInHours",
                value: 8);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 4,
                column: "DelayInHours",
                value: 48);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DelayInHours",
                table: "TicketUrgencies");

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
        }
    }
}
