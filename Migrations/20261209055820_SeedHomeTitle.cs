using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudendMVC.Migrations
{
    /// <inheritdoc />
    public partial class SeedHomeTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SiteContents",
                columns: new[] { "id", "Value", "key" },
                values: new object[] { 1, "Welcome to student MVC", "HomeTitle" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SiteContents",
                keyColumn: "id",
                keyValue: 1);
        }
    }
}
