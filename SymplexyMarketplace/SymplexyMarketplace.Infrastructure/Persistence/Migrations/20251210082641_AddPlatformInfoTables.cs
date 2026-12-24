using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SymplexyMarketplace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPlatformInfoTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Rating",
                table: "Platforms",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Platforms",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PlatformAlternatives",
                columns: table => new
                {
                    PlatformId = table.Column<int>(type: "integer", nullable: false),
                    AlternativeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformAlternatives", x => new { x.PlatformId, x.AlternativeId });
                    table.ForeignKey(
                        name: "FK_PlatformAlternatives_Platforms_AlternativeId",
                        column: x => x.AlternativeId,
                        principalTable: "Platforms",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PlatformAlternatives_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatformCustomerTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Purpose = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    PlatformId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformCustomerTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformCustomerTypes_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatformFunctions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    PlatformId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformFunctions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformFunctions_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatformTariffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Price = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    PlatformId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformTariffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformTariffs_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatformTradeoffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsBenefit = table.Column<bool>(type: "boolean", nullable: false),
                    PlatformId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformTradeoffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformTradeoffs_Platforms_PlatformId",
                        column: x => x.PlatformId,
                        principalTable: "Platforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlatformAlternatives_AlternativeId",
                table: "PlatformAlternatives",
                column: "AlternativeId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatformCustomerTypes_PlatformId",
                table: "PlatformCustomerTypes",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatformFunctions_PlatformId",
                table: "PlatformFunctions",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatformTariffs_PlatformId",
                table: "PlatformTariffs",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatformTradeoffs_PlatformId",
                table: "PlatformTradeoffs",
                column: "PlatformId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlatformAlternatives");

            migrationBuilder.DropTable(
                name: "PlatformCustomerTypes");

            migrationBuilder.DropTable(
                name: "PlatformFunctions");

            migrationBuilder.DropTable(
                name: "PlatformTariffs");

            migrationBuilder.DropTable(
                name: "PlatformTradeoffs");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Platforms");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Platforms");
        }
    }
}
