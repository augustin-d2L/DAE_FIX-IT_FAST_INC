using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class seed20putaindannees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "10");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9");

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CompanyDomains",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 1, "2" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 1, "5" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 2, "2" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 3, "3" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 3, "4" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 4, "4" });

            migrationBuilder.DeleteData(
                table: "DistrictUser",
                keyColumns: new[] { "DistrictsId", "UsersId" },
                keyValues: new object[] { 5, "3" });

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TicketReferees",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TicketRelateds",
                keyColumns: new[] { "TicketId", "TicketLinkId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5");

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4");

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Company",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "ConcurrencyStamp",
                value: "role-1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "ConcurrencyStamp",
                value: "role-2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "ConcurrencyStamp",
                value: "role-3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "ConcurrencyStamp",
                value: "role-4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "ConcurrencyStamp",
                value: "role-5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "ConcurrencyStamp",
                value: "role-6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "ConcurrencyStamp",
                value: "role-7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8",
                column: "ConcurrencyStamp",
                value: "role-8");

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 1,
                column: "DelayInHours",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 2,
                column: "DelayInHours",
                value: 24);

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Élevé");

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 4,
                column: "DelayInHours",
                value: 72);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8",
                column: "ConcurrencyStamp",
                value: "e44734b5-ef4e-4ed0-a67a-402b60601131");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "1", 0, "2d770468-732e-4f82-93eb-058fe2ca4643", "adminfixit@fix.it", true, true, false, null, "ADMINFIXIT@FIX.IT", "ADMIN", "AQAAAAIAAYagAAAAEGmaRZUnGscUsyplw0O2cIJECkYBTI2sD0Kcysbzhq1XHEvF8Hb8hgnX4JWMF8t3/w==", null, false, "1", "15164363-ea34-4962-9fb2-48bbc8cb1162", false, "Admin" },
                    { "10", 0, "57107370-6cdb-4515-ab86-74cc73f2916f", "33@fix.it", true, false, false, null, "33@FIX.IT", "33", "AQAAAAIAAYagAAAAEGmlCBMBPllwdm/vFlxtpJZg9nfIV4Y7+TYEo2bbVpf5jCkvxw4SZYMzGrEpmS4Ldg==", null, false, "4", "e187d1d4-15c9-4197-868b-7a1c0ec8e02b", false, "33" },
                    { "11", 0, "00e6348f-48b6-48ea-9115-7aed97ffc311", "display@fix.it", true, false, false, null, "DISPLAY@FIX.IT", "DISPLAY", "AQAAAAIAAYagAAAAEI1yzLAbsVHC6USfZD+Vd/POZI8ZvgB7KcR03IdzSfINZAMvs+BwSCVvXrm31JhZSw==", null, false, "8", "8ce235a9-5d9a-4355-a28e-8a6e4d7fe7d5", false, "display" },
                    { "2", 0, "b30b6af4-dc16-46d7-bf0e-3359075ee0b8", "1@fix.it", true, false, false, null, "1@FIX.IT", "1", "AQAAAAIAAYagAAAAEKGSkON524Ns5+Y8kNmr0ykuUhEkv0hASDZRvWuGBhp4oqLtnVnPs01ZM1z3Q75OnA==", null, false, "2", "7311c77f-aed1-4cc6-949a-2560bc1bf046", false, "1" },
                    { "3", 0, "440df18c-2171-4716-b8fb-70f4a9fb7737", "2@fix.it", true, false, false, null, "2@FIX.IT", "2", "AQAAAAIAAYagAAAAEOZUO/CA6dcz4w03rrH6RavbFr+paUe0edDogaLxaifqndPsns31HRT3P/L2v9iYPQ==", null, false, "3", "fe27a71d-7e37-4203-97db-8a6f80a6129b", false, "2" },
                    { "4", 0, "d95539fc-25ce-44d0-b31f-36ad9f7eed57", "3@fix.it", true, false, false, null, "3@FIX.IT", "3", "AQAAAAIAAYagAAAAELqUu1qsvSvhlvnf+9/OXNI4FMFBryBLOSRyolwg8ZNUOTMnVGL6R9fDNmz6vPpsSg==", null, false, "4", "265e9f54-cdf9-436e-b51e-21a63eb1229e", false, "3" },
                    { "5", 0, "54b81959-a386-4825-9e9c-b7e232b6038d", "t1@fix.it", true, false, false, null, "T1@FIX.IT", "T1", "AQAAAAIAAYagAAAAENv2TELqG0JP8Fl1iD4vsrzgkJ8Cy+j48irNjeK/bCuqhX1niIrn++E2jz232KOUTA==", null, false, "5", "818917ee-32c2-440f-ad04-a166eaadb126", false, "t1" },
                    { "6", 0, "19ca5133-954e-41f2-8769-63740e554211", "t2@fix.it", true, false, false, null, "T2@FIX.IT", "T2", "AQAAAAIAAYagAAAAELqZFWMnJJbIsojGlJDoiU5QbSoz8G2PZSyrV2o9aSQewKU6uYnAJroYiUv4TmPzvQ==", null, false, "6", "0a7ef32f-b4c6-414f-ac4c-f4172916c284", false, "t2" },
                    { "7", 0, "f2a6e95b-1eb3-4aa5-ac62-e3ddd865a3f4", "t3@fix.it", true, false, false, null, "T3@FIX.IT", "T3", "AQAAAAIAAYagAAAAED9iXvaOq1GddNDfz8zdgSOdcZ29L5YBnM5YA9crUOViLO665MMIJ6v/Z/b/d99uhQ==", null, false, "7", "b7f0d2d6-5097-43d2-95e9-6a970fd7f2bc", false, "t3" },
                    { "8", 0, "a60447d6-e906-45b3-9672-e73efc1dfea1", "11@fix.it", true, false, false, null, "11@FIX.IT", "11", "AQAAAAIAAYagAAAAEIB2Fxun5juogd26Wd71rKeseL802Y4gOrlbiG25uAnW9cScEbYv6lSwepd/mlBdaQ==", null, false, "2", "af053051-3868-4318-8648-cae6ea73ead3", false, "11" },
                    { "9", 0, "f30c8a8d-4650-42d2-bca6-6edf025ba686", "22@fix.it", true, false, false, null, "22@FIX.IT", "22", "AQAAAAIAAYagAAAAEBHni2gzQOUCJ1VpXa96xmC4b3NgOFQWZdznJvcThZlcVfyotbUsto5eo01InTe6vA==", null, false, "3", "d0ff3ede-e3fc-48cd-8864-32c3f81b33da", false, "22" }
                });

            migrationBuilder.InsertData(
                table: "Company",
                columns: new[] { "Id", "Address", "Name" },
                values: new object[,]
                {
                    { 1, "123 rue de test", "Entreprise test" },
                    { 2, "412 rue Racine Est, Chicoutimi, QC G7H 1S8", "Boulangerie Le Fournil inc." },
                    { 3, "1250 boulevard Talbot, Saguenay, QC G7H 4B6", "Clinique Dentaire Bouchard" },
                    { 4, "800 boulevard René-Lévesque Ouest, Montréal, QC H3B 1X9", "Groupe Immobilier Laurentide" },
                    { 5, "95 rue des Forges, Sherbrooke, QC J1H 2C4", "Transport Boréal ltée" },
                    { 6, "233 rue Saint-Joseph, Québec, QC G1K 3A9", "Cabinet Comptable Morin & Associés" },
                    { 7, "57 rue Lafontaine, Gatineau, QC J8P 3N5", "Quincaillerie Rivière-du-Loup" }
                });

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
                column: "Name",
                value: "Eleve");

            migrationBuilder.UpdateData(
                table: "TicketUrgencies",
                keyColumn: "Id",
                keyValue: 4,
                column: "DelayInHours",
                value: 48);

            migrationBuilder.InsertData(
                table: "Client",
                columns: new[] { "Id", "CompanyId", "Email", "Name" },
                values: new object[,]
                {
                    { 1, 1, "client.test@example.com", "Client Test" },
                    { 2, 2, "thomas.thomas@example.com", "Thomas Thomas" },
                    { 3, 2, "marie-eve.tremblay@example.com", "Marie-Ève Tremblay" },
                    { 4, 2, "jean-philippe.gagnon@example.com", "Jean-Philippe Gagnon" },
                    { 5, 3, "sylvain.bouchard@example.com", "Dr Sylvain Bouchard" },
                    { 6, 3, "isabelle.lavoie@example.com", "Isabelle Lavoie" },
                    { 7, 3, "kevin.simard@example.com", "Kevin Simard" },
                    { 8, 4, "philippe.roy@example.com", "Philippe Roy" },
                    { 9, 4, "sophie.cloutier@example.com", "Sophie Cloutier" },
                    { 10, 5, "nathalie.fortin@example.com", "Nathalie Fortin" },
                    { 11, 5, "eric.belanger@example.com", "Éric Bélanger" },
                    { 12, 6, "caroline.morin@example.com", "Caroline Morin" },
                    { 13, 6, "alexandre.cote@example.com", "Alexandre Côté" },
                    { 14, 7, "rejean.ouellet@example.com", "Réjean Ouellet" }
                });

            migrationBuilder.InsertData(
                table: "CompanyDomains",
                columns: new[] { "Id", "CompanyId", "Domain" },
                values: new object[,]
                {
                    { 1, 1, "test.test" },
                    { 2, 2, "fournil.ca" },
                    { 3, 3, "cliniquebouchard.com" },
                    { 4, 4, "laurentide-immo.ca" },
                    { 5, 4, "gilaurentide.com" },
                    { 6, 5, "transportboreal.qc.ca" },
                    { 7, 6, "morincpa.ca" },
                    { 8, 7, "quincaillerierdl.ca" }
                });

            migrationBuilder.InsertData(
                table: "DistrictUser",
                columns: new[] { "DistrictsId", "UsersId" },
                values: new object[,]
                {
                    { 1, "2" },
                    { 1, "5" },
                    { 2, "2" },
                    { 3, "3" },
                    { 3, "4" },
                    { 4, "4" },
                    { 5, "3" }
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "AssignedToId", "ClientId", "CreatedAt", "CreatedById", "Description", "DistrictId", "DistrictId1", "IsEdited", "Level", "ResolvedAt", "TicketStatus", "TicketUrgencyId", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "2", 2, new DateTime(2026, 11, 2, 13, 0, 0, 0, DateTimeKind.Utc), "2", "L'imprimante HP du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.", 1, null, false, 1, null, 1, 3, "Imprimante réseau hors ligne", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, 3, new DateTime(2026, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), "1", "Le POS gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11h et 13h. Les clients font la file.", 1, null, false, 2, null, 1, 1, "Système de caisse figé pendant le rush", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, 5, new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Message « identifiants invalides » pour toute la réception depuis la mise à jour de lundi. Le mot de passe a pourtant été réinitialisé deux fois.", 1, null, false, 2, null, 2, 1, "Impossible de se connecter au logiciel de dossiers patients", new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "2", 4, new DateTime(2026, 10, 30, 15, 0, 0, 0, DateTimeKind.Utc), "2", "On a engagé une nouvelle hygiéniste dentaire, il nous faudrait une adresse @cliniquebouchard.com pour elle avant lundi prochain.", 1, null, false, 1, null, 1, 4, "Demande d'une nouvelle adresse courriel", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, null, 6, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Le capteur fonctionne mais les images n'arrivent plus dans le dossier du patient. Erreur « timeout » après environ 30 secondes.", 1, null, false, 2, null, 1, 3, "Radiographie numérique ne s'envoie plus au serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "4", 7, new DateTime(2026, 10, 29, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Les courtiers en télétravail se font déconnecter du VPN régulièrement, ils perdent l'accès au CRM. Ça touche environ 8 personnes.", 3, null, false, 3, null, 1, 3, "VPN qui coupe aux 10 minutes", new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "2", 8, new DateTime(2026, 10, 27, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Le poste de la réceptionniste reste bloqué sur l'écran de mise à jour depuis 2 heures. Je n'ose pas l'éteindre.", 2, null, false, 1, null, 1, 2, "Mise à jour Windows bloquée à 35 %", new DateTime(2026, 10, 28, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "4", 9, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Utc), "2", "Trois employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. Un d'eux a cliqué mais n'a rien entré.", 3, null, false, 3, null, 1, 1, "Courriels frauduleux reçus (hameçonnage)", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "3", 10, new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc), "2", "Certains fichiers partagés sur le serveur ne se synchronisent pas correctement entre les différents postes. Les utilisateurs signalent des versions obsolètes.", 2, null, false, 2, null, 1, 2, "Problème de synchronisation des fichiers sur le serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "2", 11, new DateTime(2026, 11, 3, 11, 0, 0, 0, DateTimeKind.Utc), "2", "Les utilisateurs de l'application mobile ne peuvent pas se connecter depuis la dernière mise à jour. Ils reçoivent un message d'erreur indiquant que le serveur est introuvable.", 2, null, false, 1, null, 1, 1, "Problème de connexion à l'application mobile", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "3", 12, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), "2", "Le site web de l'entreprise est très lent à charger et certains utilisateurs signalent des erreurs 500. Le problème semble affecter tous les navigateurs.", 2, null, false, 2, null, 1, 2, "Problème de performance du site web", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "4", 13, new DateTime(2026, 11, 3, 13, 0, 0, 0, DateTimeKind.Utc), "2", "Le système de sauvegarde automatique ne fonctionne pas correctement. Les dernières sauvegardes datent de plus d'une semaine et certains fichiers sont manquants.", 2, null, false, 3, null, 1, 3, "Problème de sauvegarde des données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "3", 14, new DateTime(2026, 11, 3, 14, 0, 0, 0, DateTimeKind.Utc), "2", "Certains postes ne peuvent pas accéder à Internet et d'autres ont des problèmes de connexion intermittente. Le problème semble affecter plusieurs sous-réseaux.", 1, null, false, 2, null, 1, 2, "Problème de configuration du réseau", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "2", 2, new DateTime(2026, 11, 3, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Une application métier critique ne fonctionne plus après la dernière mise à jour du système d'exploitation. Les utilisateurs signalent des plantages fréquents.", 2, null, false, 1, null, 1, 1, "Problème de compatibilité logicielle", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "4", 3, new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), "2", "Une vulnérabilité critique a été détectée dans le système. Il est urgent de mettre à jour les logiciels et de vérifier les journaux d'accès.", 4, null, false, 3, null, 1, 1, "Problème de sécurité du système", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "4", 4, new DateTime(2026, 11, 3, 17, 0, 0, 0, DateTimeKind.Utc), "2", "Le serveur principal ne répond plus aux requêtes. Les services hébergés sur ce serveur sont indisponibles.", 1, null, false, 3, null, 1, 1, "Problème de configuration du serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "3", 5, new DateTime(2026, 11, 3, 18, 0, 0, 0, DateTimeKind.Utc), "2", "Le firmware des équipements réseau n'a pas été mis à jour depuis plusieurs mois. Il est nécessaire de planifier une mise à jour pour corriger des bugs connus.", 1, null, false, 2, null, 1, 2, "Problème de mise à jour du firmware", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "2", 6, new DateTime(2026, 11, 3, 19, 0, 0, 0, DateTimeKind.Utc), "2", "Certains utilisateurs n'ont pas accès à certaines fonctionnalités de l'application. Il est nécessaire de vérifier et de corriger les permissions.", 2, null, false, 1, null, 1, 3, "Problème de configuration des permissions", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "3", 7, new DateTime(2026, 11, 3, 20, 0, 0, 0, DateTimeKind.Utc), "2", "Les bases de données ne se synchronisent pas correctement entre les différents serveurs. Il est nécessaire de vérifier les logs et de corriger le problème.", 1, null, false, 2, null, 1, 2, "Problème de synchronisation des bases de données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "4", 8, new DateTime(2026, 11, 3, 21, 0, 0, 0, DateTimeKind.Utc), "2", "Le système de sauvegarde n'est pas configuré correctement. Il est nécessaire de vérifier les paramètres et de corriger la configuration.", 2, null, false, 3, null, 1, 1, "Problème de configuration des sauvegardes", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "CommentTypeId", "Content", "IsUseful", "PostedAt", "TicketId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Nous avons redémarré l'imprimante et vérifié les câbles réseau. Le problème persiste.", true, new DateTime(2026, 11, 2, 13, 30, 0, 0, DateTimeKind.Utc), 1, "2" },
                    { 2, 1, "Nous avons contacté le fournisseur de l'imprimante pour obtenir de l'aide. Ils nous ont demandé de vérifier les paramètres réseau.", false, new DateTime(2026, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), 1, "1" },
                    { 3, 1, "Le fournisseur a confirmé qu'il y a un problème avec le serveur d'impression. Ils travaillent à le résoudre.", false, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Utc), 1, "1" }
                });

            migrationBuilder.InsertData(
                table: "TicketReferees",
                columns: new[] { "Id", "LevelOneUserId", "LevelThreeUserId", "LevelTwoUserId", "ReferredAt", "TicketId" },
                values: new object[,]
                {
                    { 1, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 7, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 8, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 9, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 10, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 11, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 12, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 13, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 14, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 15, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 16, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 17, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 18, "2", null, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 19, "2", null, "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 19 },
                    { 20, "2", "4", "3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20 }
                });

            migrationBuilder.InsertData(
                table: "TicketRelateds",
                columns: new[] { "TicketId", "TicketLinkId" },
                values: new object[] { 1, 2 });
        }
    }
}
