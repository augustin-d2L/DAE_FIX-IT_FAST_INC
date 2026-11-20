using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MainApp.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Permissions = table.Column<long>(type: "bigint", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CommentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Color = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Company",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "District",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_District", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TicketUrgencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketUrgencies", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsAdmin = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CompanyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Client_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CompanyDomains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CompanyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyDomains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyDomains_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DistrictUser",
                columns: table => new
                {
                    DistrictsId = table.Column<int>(type: "int", nullable: false),
                    UsersId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictUser", x => new { x.DistrictsId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_DistrictUser_AspNetUsers_UsersId",
                        column: x => x.UsersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DistrictUser_District_DistrictsId",
                        column: x => x.DistrictsId,
                        principalTable: "District",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    IsEdited = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    TicketStatus = table.Column<int>(type: "int", nullable: false),
                    TicketUrgencyId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    AssignedToId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedById = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DistrictId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Tickets_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_District_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "District",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_District_DistrictId1",
                        column: x => x.DistrictId1,
                        principalTable: "District",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_TicketUrgencies_TicketUrgencyId",
                        column: x => x.TicketUrgencyId,
                        principalTable: "TicketUrgencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Content = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PostedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsUseful = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CommentTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_CommentTypes_CommentTypeId",
                        column: x => x.CommentTypeId,
                        principalTable: "CommentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TicketReferees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    LevelOneUserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LevelTwoUserId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LevelThreeUserId = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferredAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketReferees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelOneUserId",
                        column: x => x.LevelOneUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelThreeUserId",
                        column: x => x.LevelThreeUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_AspNetUsers_LevelTwoUserId",
                        column: x => x.LevelTwoUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketReferees_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Level", "Name", "NormalizedName", "Permissions" },
                values: new object[,]
                {
                    { "1", null, null, "admin", "ADMIN", 9223372036854775807L },
                    { "2", null, 1, "n1", "N1", 133L },
                    { "3", null, 2, "n2", "N2", 140L },
                    { "4", null, 3, "n3", "N3", 140L },
                    { "5", null, null, "Team Lead", "TEAM_LEAD", 50L }
                });

            migrationBuilder.InsertData(
                table: "CommentTypes",
                columns: new[] { "Id", "Color", "Name" },
                values: new object[,]
                {
                    { 1, "#00FF00", "Action" },
                    { 2, "#666666", "Note" }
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
                table: "TicketUrgencies",
                columns: new[] { "Id", "Name", "Priority" },
                values: new object[,]
                {
                    { 1, "Urgent", 0 },
                    { 2, "Moyen", 0 },
                    { 3, "Eleve", 0 },
                    { 4, "Faible", 0 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "1", 0, "833ebf8e-94a6-40db-8a85-823d7c07432d", "adminfixit@fix.it", true, true, false, null, "ADMINFIXIT@FIX.IT", "ADMIN", "AQAAAAIAAYagAAAAEBlcwG4oV8QkH6hh6blcm0EzUNKuuq0k3oAZ1C1fygqtSd85WubI7ejiIH/fSbjHiQ==", null, false, "1", "3a2e464e-34b7-43ad-baac-9a624ce3c91f", false, "Admin" },
                    { "2", 0, "a92dbe03-8dc0-4200-9792-938b8ffde6f4", "1@fix.it", true, false, false, null, "1@FIX.IT", "1", "AQAAAAIAAYagAAAAEJch3Vf6FU5ZLuBUuLTKh4V8aI+XcdiotEUw3Ts/usINhw74a8gBg9hyPD7M0PJG5A==", null, false, "2", "d702d4d2-0ac7-40ce-85af-558acadcf6c2", false, "1" },
                    { "3", 0, "d326898f-c7d2-452a-85ad-26684b2178ff", "2@fix.it", true, false, false, null, "2@FIX.IT", "2", "AQAAAAIAAYagAAAAEAwK0Ji2kE6aZAh91YVtD2adpKmARBRv6wOkyFD+8Oi4Fl1Rtu4W8//l7utDNeuDsg==", null, false, "3", "c059973a-84a2-45b7-a74b-15b2a0b685aa", false, "2" },
                    { "4", 0, "32bec787-8520-4527-9666-83d406d84daa", "3@fix.it", true, false, false, null, "3@FIX.IT", "3", "AQAAAAIAAYagAAAAEG0+4xYmxaT8s0nZh05tohuvbfXtDlgrM1oQt25aXP3M+K4PJ15fgb7xzszUuYKIJw==", null, false, "4", "049d241a-9781-4d62-bbe9-4b0dd1023eae", false, "3" },
                    { "5", 0, "8b7fd8e9-a9c6-467b-bc08-b61d472dd117", "t@fix.it", true, false, false, null, "T@FIX.IT", "T", "AQAAAAIAAYagAAAAEAmGu+zx1mpDyIFeqPkjekB2PL3/ac2vxmn8YQu3uXaIubOSfzwUJXU7y3MSss0y4A==", null, false, "5", "104b85e6-7dd8-4a0a-96f5-29df97d3e765", false, "t" }
                });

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
                columns: new[] { "Id", "AssignedToId", "ClientId", "CreatedAt", "CreatedById", "Description", "DistrictId", "DistrictId1", "IsEdited", "Level", "TicketStatus", "TicketUrgencyId", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "2", 2, new DateTime(2026, 11, 2, 13, 0, 0, 0, DateTimeKind.Utc), "2", "L'imprimante HP du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.", 1, null, false, 1, 1, 3, "Imprimante réseau hors ligne", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, 3, new DateTime(2026, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), "1", "Le POS gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11h et 13h. Les clients font la file.", 1, null, false, 2, 1, 1, "Système de caisse figé pendant le rush", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, 5, new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Message « identifiants invalides » pour toute la réception depuis la mise à jour de lundi. Le mot de passe a pourtant été réinitialisé deux fois.", 1, null, false, 2, 2, 1, "Impossible de se connecter au logiciel de dossiers patients", new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "2", 4, new DateTime(2026, 10, 30, 15, 0, 0, 0, DateTimeKind.Utc), "2", "On a engagé une nouvelle hygiéniste dentaire, il nous faudrait une adresse @cliniquebouchard.com pour elle avant lundi prochain.", 1, null, false, 1, 1, 4, "Demande d'une nouvelle adresse courriel", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, null, 6, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Le capteur fonctionne mais les images n'arrivent plus dans le dossier du patient. Erreur « timeout » après environ 30 secondes.", 1, null, false, 2, 1, 3, "Radiographie numérique ne s'envoie plus au serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "4", 7, new DateTime(2026, 10, 29, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Les courtiers en télétravail se font déconnecter du VPN régulièrement, ils perdent l'accès au CRM. Ça touche environ 8 personnes.", 3, null, false, 3, 2, 3, "VPN qui coupe aux 10 minutes", new DateTime(2026, 10, 31, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "2", 8, new DateTime(2026, 10, 27, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Le poste de la réceptionniste reste bloqué sur l'écran de mise à jour depuis 2 heures. Je n'ose pas l'éteindre.", 2, null, false, 1, 2, 2, "Mise à jour Windows bloquée à 35 %", new DateTime(2026, 10, 28, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "4", 9, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Utc), "2", "Trois employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. Un d'eux a cliqué mais n'a rien entré.", 3, null, false, 3, 1, 1, "Courriels frauduleux reçus (hameçonnage)", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "3", 10, new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc), "2", "Certains fichiers partagés sur le serveur ne se synchronisent pas correctement entre les différents postes. Les utilisateurs signalent des versions obsolètes.", 2, null, false, 2, 1, 2, "Problème de synchronisation des fichiers sur le serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "2", 11, new DateTime(2026, 11, 3, 11, 0, 0, 0, DateTimeKind.Utc), "2", "Les utilisateurs de l'application mobile ne peuvent pas se connecter depuis la dernière mise à jour. Ils reçoivent un message d'erreur indiquant que le serveur est introuvable.", 2, null, false, 1, 1, 1, "Problème de connexion à l'application mobile", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "3", 12, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), "2", "Le site web de l'entreprise est très lent à charger et certains utilisateurs signalent des erreurs 500. Le problème semble affecter tous les navigateurs.", 2, null, false, 2, 1, 2, "Problème de performance du site web", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "4", 13, new DateTime(2026, 11, 3, 13, 0, 0, 0, DateTimeKind.Utc), "2", "Le système de sauvegarde automatique ne fonctionne pas correctement. Les dernières sauvegardes datent de plus d'une semaine et certains fichiers sont manquants.", 2, null, false, 3, 1, 3, "Problème de sauvegarde des données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "3", 14, new DateTime(2026, 11, 3, 14, 0, 0, 0, DateTimeKind.Utc), "2", "Certains postes ne peuvent pas accéder à Internet et d'autres ont des problèmes de connexion intermittente. Le problème semble affecter plusieurs sous-réseaux.", 1, null, false, 2, 1, 2, "Problème de configuration du réseau", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "2", 2, new DateTime(2026, 11, 3, 15, 0, 0, 0, DateTimeKind.Utc), "2", "Une application métier critique ne fonctionne plus après la dernière mise à jour du système d'exploitation. Les utilisateurs signalent des plantages fréquents.", 2, null, false, 1, 1, 1, "Problème de compatibilité logicielle", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "4", 3, new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), "2", "Une vulnérabilité critique a été détectée dans le système. Il est urgent de mettre à jour les logiciels et de vérifier les journaux d'accès.", 4, null, false, 3, 1, 1, "Problème de sécurité du système", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "4", 4, new DateTime(2026, 11, 3, 17, 0, 0, 0, DateTimeKind.Utc), "2", "Le serveur principal ne répond plus aux requêtes. Les services hébergés sur ce serveur sont indisponibles.", 1, null, false, 3, 1, 1, "Problème de configuration du serveur", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "3", 5, new DateTime(2026, 11, 3, 18, 0, 0, 0, DateTimeKind.Utc), "2", "Le firmware des équipements réseau n'a pas été mis à jour depuis plusieurs mois. Il est nécessaire de planifier une mise à jour pour corriger des bugs connus.", 1, null, false, 2, 1, 2, "Problème de mise à jour du firmware", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "2", 6, new DateTime(2026, 11, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, "Certains utilisateurs n'ont pas accès à certaines fonctionnalités de l'application. Il est nécessaire de vérifier et de corriger les permissions.", 2, null, false, 1, 1, 3, "Problème de configuration des permissions", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "3", 7, new DateTime(2026, 11, 3, 20, 0, 0, 0, DateTimeKind.Utc), "2", "Les bases de données ne se synchronisent pas correctement entre les différents serveurs. Il est nécessaire de vérifier les logs et de corriger le problème.", 1, null, false, 2, 1, 2, "Problème de synchronisation des bases de données", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "4", 8, new DateTime(2026, 11, 3, 21, 0, 0, 0, DateTimeKind.Utc), "2", "Le système de sauvegarde n'est pas configuré correctement. Il est nécessaire de vérifier les paramètres et de corriger la configuration.", 2, null, false, 3, 1, 1, "Problème de configuration des sauvegardes", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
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

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_Level",
                table: "AspNetRoles",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Client_CompanyId",
                table: "Client",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Email",
                table: "Client",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_CommentTypeId",
                table: "Comments",
                column: "CommentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TicketId",
                table: "Comments",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Company_Name",
                table: "Company",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyDomains_CompanyId",
                table: "CompanyDomains",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyDomains_Domain",
                table: "CompanyDomains",
                column: "Domain",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_District_Name",
                table: "District",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DistrictUser_UsersId",
                table: "DistrictUser",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelOneUserId",
                table: "TicketReferees",
                column: "LevelOneUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelThreeUserId",
                table: "TicketReferees",
                column: "LevelThreeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_LevelTwoUserId",
                table: "TicketReferees",
                column: "LevelTwoUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketReferees_TicketId",
                table: "TicketReferees",
                column: "TicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AssignedToId",
                table: "Tickets",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ClientId",
                table: "Tickets",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CreatedById",
                table: "Tickets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_DistrictId_Level",
                table: "Tickets",
                columns: new[] { "DistrictId", "Level" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_DistrictId1",
                table: "Tickets",
                column: "DistrictId1");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TicketUrgencyId",
                table: "Tickets",
                column: "TicketUrgencyId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketUrgencies_Name",
                table: "TicketUrgencies",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "CompanyDomains");

            migrationBuilder.DropTable(
                name: "DistrictUser");

            migrationBuilder.DropTable(
                name: "TicketReferees");

            migrationBuilder.DropTable(
                name: "CommentTypes");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "District");

            migrationBuilder.DropTable(
                name: "TicketUrgencies");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Company");
        }
    }
}
