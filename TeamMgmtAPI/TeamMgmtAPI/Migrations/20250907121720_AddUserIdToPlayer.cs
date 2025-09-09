using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamMgmtAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToPlayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Players",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Players");
        }
    }
}
