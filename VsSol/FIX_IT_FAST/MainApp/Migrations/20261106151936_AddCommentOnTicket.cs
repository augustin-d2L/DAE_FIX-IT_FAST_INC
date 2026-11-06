using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentOnTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Client",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleId1",
                table: "AspNetUsers",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetRoles",
                type: "varchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<long>(
                name: "Permissions",
                table: "AspNetRoles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Content = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PostedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsUseful = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comment_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Discriminator", "Name", "NormalizedName", "Permissions" },
                values: new object[,]
                {
                    { "1", null, "Role", null, "ADMIN", 9223372036854775807L },
                    { "2", null, "Role", null, "N1", 133L },
                    { "3", null, "Role", null, "N2", 140L },
                    { "4", null, "Role", null, "N3", 140L },
                    { "5", null, "Role", null, "TEAM_LEAD", 50L }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "RoleId", "RoleId1", "SecurityStamp" },
                values: new object[] { "3378dfa9-b955-4a1b-af36-6bfcd2637d29", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", null, null, "a33c5770-ad52-4ecb-8066-226472baa4d5" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "RoleId1", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "2", 0, "7d904ae1-9694-4ee8-9215-ccfa73d62c05", "lucie.bergeron@fix.it", true, false, false, null, "LUCIE.BERGERON@FIX.IT", "LBERGERON", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", null, false, null, null, "2a96cbe1-9679-4fd1-85a1-4116084ae4dd", false, "lbergeron" },
                    { "3", 0, "80fd5fd8-cafc-459b-8efa-dde6f2355030", "marc.carrier@fix.it", true, false, false, null, "MARC.CARRIER@FIX.IT", "MCARRIER", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", null, false, null, null, "b41071f1-f947-45e8-9f35-459ec8449460", false, "mcarrier" },
                    { "4", 0, "3576eb42-32f4-4963-8f52-8731dee93827", "nadia.desjardins@fix.it", true, false, false, null, "NADIA.DESJARDINS@FIX.IT", "NDESJARDINS", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", null, false, null, null, "ba23caed-d531-41ac-97f9-dc8756b14266", false, "ndesjardins" },
                    { "5", 0, "08531b46-4150-4a03-a152-63f5d0ce1b88", "pascal.tremblay@fix.it", true, false, false, null, "PASCAL.TREMBLAY@FIX.IT", "PTREMBLAY", "AQAAAAIAAYagAAAAEAeMC0J08WCbIlnV8BiCtGpqVT4pSdIcaz3Q28oBMdIIh9J3jSQEDMmEMwIz1Dxjhw==", null, false, null, null, "02618fcf-fc65-4513-930d-89e3aeb3610d", false, "ptremblay" }
                });

            migrationBuilder.UpdateData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Name" },
                values: new object[] { "client.test@example.com", "Client Test" });

            migrationBuilder.InsertData(
                table: "Company",
                columns: new[] { "Id", "Address", "Name" },
                values: new object[,]
                {
                    { 2, "412 rue Racine Est, Chicoutimi, QC G7H 1S8", "Boulangerie Le Fournil inc." },
                    { 3, "1250 boulevard Talbot, Saguenay, QC G7H 4B6", "Clinique Dentaire Bouchard" },
                    { 4, "800 boulevard René-Lévesque Ouest, Montréal, QC H3B 1X9", "Groupe Immobilier Laurentide" },
                    { 5, "95 rue des Forges, Sherbrooke, QC J1H 2C4", "Transport Boréal ltée" },
                    { 6, "233 rue Saint-Joseph, Québec, QC G1K 3A9", "Cabinet Comptable Morin & Associés" },
                    { 7, "57 rue Lafontaine, Gatineau, QC J8P 3N5", "Quincaillerie Rivière-du-Loup" }
                });

            migrationBuilder.InsertData(
                table: "District",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Réseau" },
                    { 2, "Logiciel" },
                    { 3, "Matériel" },
                    { 4, "Sécurité" },
                    { 5, "Utilisateur" }
                });

            migrationBuilder.InsertData(
                table: "Client",
                columns: new[] { "Id", "CompanyId", "Email", "Name" },
                values: new object[,]
                {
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
                table: "CompanyDomain",
                columns: new[] { "Id", "CompanyId", "Domain" },
                values: new object[,]
                {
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
                columns: new[] { "Id", "ClientId", "CreatedAt", "Description", "DistrictId", "IsEdited", "Level", "TicketStatusId", "TicketUrgencyId", "Title", "UpdatedAt", "UserId", "UserId1" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 11, 2, 13, 0, 0, 0, DateTimeKind.Utc), "L'imprimante HP du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.", 1, false, 1, 1, 3, "Imprimante réseau hors ligne", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, 3, new DateTime(2026, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), "Le POS gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11h et 13h. Les clients font la file.", 1, false, 2, 1, 1, "Système de caisse figé pendant le rush", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 3, 5, new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc), "Message « identifiants invalides » pour toute la réception depuis la mise à jour de lundi. Le mot de passe a pourtant été réinitialisé deux fois.", 1, false, 2, 2, 1, "Impossible de se connecter au logiciel de dossiers patients", new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), 2, null },
                    { 4, 4, new DateTime(2026, 10, 30, 15, 0, 0, 0, DateTimeKind.Utc), "On a engagé une nouvelle hygiéniste dentaire, il nous faudrait une adresse @cliniquebouchard.com pour elle avant lundi prochain.", 1, false, 1, 1, 4, "Demande d'une nouvelle adresse courriel", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 5, 6, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), "Le capteur fonctionne mais les images n'arrivent plus dans le dossier du patient. Erreur « timeout » après environ 30 secondes.", 1, false, 2, 1, 3, "Radiographie numérique ne s'envoie plus au serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 6, 7, new DateTime(2026, 10, 29, 15, 0, 0, 0, DateTimeKind.Utc), "Les courtiers en télétravail se font déconnecter du VPN régulièrement, ils perdent l'accès au CRM. Ça touche environ 8 personnes.", 3, false, 3, 2, 3, "VPN qui coupe aux 10 minutes", new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc), null, null },
                    { 7, 8, new DateTime(2026, 10, 27, 15, 0, 0, 0, DateTimeKind.Utc), "Le poste de la réceptionniste reste bloqué sur l'écran de mise à jour depuis 2 heures. Je n'ose pas l'éteindre.", 2, false, 1, 2, 2, "Mise à jour Windows bloquée à 35 %", new DateTime(2026, 10, 28, 15, 0, 0, 0, DateTimeKind.Utc), null, null },
                    { 8, 9, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Utc), "Trois employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. Un d'eux a cliqué mais n'a rien entré.", 3, false, 3, 1, 1, "Courriels frauduleux reçus (hameçonnage)", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 9, 10, new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Certains fichiers partagés sur le serveur ne se synchronisent pas correctement entre les différents postes. Les utilisateurs signalent des versions obsolètes.", 2, false, 2, 1, 2, "Problème de synchronisation des fichiers sur le serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 10, 11, new DateTime(2026, 11, 3, 11, 0, 0, 0, DateTimeKind.Utc), "Les utilisateurs de l'application mobile ne peuvent pas se connecter depuis la dernière mise à jour. Ils reçoivent un message d'erreur indiquant que le serveur est introuvable.", 2, false, 1, 1, 1, "Problème de connexion à l'application mobile", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 11, 12, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), "Le site web de l'entreprise est très lent à charger et certains utilisateurs signalent des erreurs 500. Le problème semble affecter tous les navigateurs.", 2, false, 2, 1, 2, "Problème de performance du site web", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 12, 13, new DateTime(2026, 11, 3, 13, 0, 0, 0, DateTimeKind.Utc), "Le système de sauvegarde automatique ne fonctionne pas correctement. Les dernières sauvegardes datent de plus d'une semaine et certains fichiers sont manquants.", 2, false, 3, 1, 3, "Problème de sauvegarde des données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 13, 14, new DateTime(2026, 11, 3, 14, 0, 0, 0, DateTimeKind.Utc), "Certains postes ne peuvent pas accéder à Internet et d'autres ont des problèmes de connexion intermittente. Le problème semble affecter plusieurs sous-réseaux.", 1, false, 2, 1, 2, "Problème de configuration du réseau", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 14, 2, new DateTime(2026, 11, 3, 15, 0, 0, 0, DateTimeKind.Utc), "Une application métier critique ne fonctionne plus après la dernière mise à jour du système d'exploitation. Les utilisateurs signalent des plantages fréquents.", 2, false, 1, 1, 1, "Problème de compatibilité logicielle", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 15, 3, new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), "Une vulnérabilité critique a été détectée dans le système. Il est urgent de mettre à jour les logiciels et de vérifier les journaux d'accès.", 4, false, 3, 1, 1, "Problème de sécurité du système", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 16, 4, new DateTime(2026, 11, 3, 17, 0, 0, 0, DateTimeKind.Utc), "Le serveur principal ne répond plus aux requêtes. Les services hébergés sur ce serveur sont indisponibles.", 1, false, 3, 1, 1, "Problème de configuration du serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 17, 5, new DateTime(2026, 11, 3, 18, 0, 0, 0, DateTimeKind.Utc), "Le firmware des équipements réseau n'a pas été mis à jour depuis plusieurs mois. Il est nécessaire de planifier une mise à jour pour corriger des bugs connus.", 1, false, 2, 1, 2, "Problème de mise à jour du firmware", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 18, 6, new DateTime(2026, 11, 3, 19, 0, 0, 0, DateTimeKind.Utc), "Certains utilisateurs n'ont pas accès à certaines fonctionnalités de l'application. Il est nécessaire de vérifier et de corriger les permissions.", 2, false, 1, 1, 3, "Problème de configuration des permissions", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 19, 7, new DateTime(2026, 11, 3, 20, 0, 0, 0, DateTimeKind.Utc), "Les bases de données ne se synchronisent pas correctement entre les différents serveurs. Il est nécessaire de vérifier les logs et de corriger le problème.", 1, false, 2, 1, 2, "Problème de synchronisation des bases de données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 20, 8, new DateTime(2026, 11, 3, 21, 0, 0, 0, DateTimeKind.Utc), "Le système de sauvegarde n'est pas configuré correctement. Il est nécessaire de vérifier les paramètres et de corriger la configuration.", 2, false, 3, 1, 1, "Problème de configuration des sauvegardes", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "Content", "IsUseful", "PostedAt", "TicketId", "UserId" },
                values: new object[,]
                {
                    { 1, "Nous avons redémarré l'imprimante et vérifié les câbles réseau. Le problème persiste.", true, new DateTime(2026, 11, 2, 13, 30, 0, 0, DateTimeKind.Utc), 1, "2" },
                    { 2, "Nous avons contacté le fournisseur de l'imprimante pour obtenir de l'aide. Ils nous ont demandé de vérifier les paramètres réseau.", false, new DateTime(2026, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), 1, "1" },
                    { 3, "Le fournisseur a confirmé qu'il y a un problème avec le serveur d'impression. Ils travaillent à le résoudre.", false, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Utc), 1, "1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId1",
                table: "AspNetUsers",
                column: "RoleId1");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_TicketId",
                table: "Comment",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserId",
                table: "Comment",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId1",
                table: "AspNetUsers",
                column: "RoleId1",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId1",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_RoleId1",
                table: "AspNetUsers");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5");

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CompanyDomain",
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
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5");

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
                table: "District",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "District",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "District",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "District",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "District",
                keyColumn: "Id",
                keyValue: 5);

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

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RoleId1",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Permissions",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f6c536e1-f26d-41f7-bfdd-a50bec199c02", "AQAAAAIAAYagAAAAEFFi9AWdKbYJPV/oMR2yGz+8TU9fcuHRGSxzzu0M0trSI2jMhnUgFJGM+cmfXb2vpA==", "8dcceba4-3717-40c2-bb4a-4c57c8580558" });

            migrationBuilder.UpdateData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Test Client");
        }
    }
}
