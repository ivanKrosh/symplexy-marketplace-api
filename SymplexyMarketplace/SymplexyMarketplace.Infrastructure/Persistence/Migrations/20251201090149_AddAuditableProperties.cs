using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SymplexyMarketplace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditableProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "SearchCategories");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SearchFunctions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ParentCode",
                table: "SearchCategories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SearchCategories",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Platforms",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SearchFunctions");

            migrationBuilder.DropColumn(
                name: "ParentCode",
                table: "SearchCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SearchCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Platforms");

            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "SearchCategories",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
