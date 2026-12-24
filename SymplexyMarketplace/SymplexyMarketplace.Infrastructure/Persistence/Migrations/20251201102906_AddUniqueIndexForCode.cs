using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SymplexyMarketplace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexForCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SearchFunctions_Code",
                table: "SearchFunctions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SearchCategories_Code",
                table: "SearchCategories",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SearchFunctions_Code",
                table: "SearchFunctions");

            migrationBuilder.DropIndex(
                name: "IX_SearchCategories_Code",
                table: "SearchCategories");
        }
    }
}
