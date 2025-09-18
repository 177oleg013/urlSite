using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backendForUrlSite.Migrations
{
    /// <inheritdoc />
    public partial class AllowDuplicateOriginalUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShortUrls_OriginalUrl",
                table: "ShortUrls");

            migrationBuilder.CreateIndex(
                name: "IX_ShortUrls_OriginalUrl",
                table: "ShortUrls",
                column: "OriginalUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShortUrls_OriginalUrl",
                table: "ShortUrls");

            migrationBuilder.CreateIndex(
                name: "IX_ShortUrls_OriginalUrl",
                table: "ShortUrls",
                column: "OriginalUrl",
                unique: true);
        }
    }
}
