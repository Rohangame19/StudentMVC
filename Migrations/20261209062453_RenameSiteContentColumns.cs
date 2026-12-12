using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudendMVC.Migrations
{
    /// <inheritdoc />
    public partial class RenameSiteContentColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "key",
                table: "SiteContents",
                newName: "Key");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "SiteContents",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Key",
                table: "SiteContents",
                newName: "key");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "SiteContents",
                newName: "id");
        }
    }
}
