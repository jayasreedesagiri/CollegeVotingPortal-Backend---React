using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace College_Voting_Portal.Migrations
{
    /// <inheritdoc />
    public partial class AddIsRejectedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$FRXS3q6egr..PuOf5DGuSO4yMYrCRg.ieqFotbBZ9BxUqQ8gybRke");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$RcZ1yI4z6mGu4NhMEQaYh.R2sGv.0JRQL4K0f9ozYHmroE69Hxt2u");
        }
    }
}
