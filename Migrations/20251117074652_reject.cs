using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace College_Voting_Portal.Migrations
{
    /// <inheritdoc />
    public partial class reject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "Candidates",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$RcZ1yI4z6mGu4NhMEQaYh.R2sGv.0JRQL4K0f9ozYHmroE69Hxt2u");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "Candidates");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$7gPlFT1oamGmfPau7IeTVuuKwU/zzyD007EI2csNDbfB24KED1N3S");
        }
    }
}
