using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlindSpend.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UniqueCategoryRulePattern : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CategoryRules_Pattern",
                table: "CategoryRules",
                column: "Pattern",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CategoryRules_Pattern",
                table: "CategoryRules");
        }
    }
}
