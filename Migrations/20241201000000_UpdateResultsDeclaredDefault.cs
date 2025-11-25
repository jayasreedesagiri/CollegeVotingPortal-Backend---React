using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace College_Voting_Portal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateResultsDeclaredDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update existing elections to have ResultsDeclared = false
            migrationBuilder.Sql("UPDATE Elections SET ResultsDeclared = 0 WHERE ResultsDeclared IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No rollback needed
        }
    }
}