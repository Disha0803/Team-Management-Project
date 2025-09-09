using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamMgmtAPI.Migrations
{
    /// <inheritdoc />
    public partial class PlayerJoinRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Teams",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "MaximumBudget",
                table: "Teams",
                newName: "maximumBudget");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Teams",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Teams",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "Players",
                newName: "teamId");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Players",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "Players",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "BiddingPrice",
                table: "Players",
                newName: "biddingPrice");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "Players",
                newName: "age");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Players",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Players_TeamId",
                table: "Players",
                newName: "IX_Players_teamId");

            migrationBuilder.AddColumn<int>(
                name: "gameId",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "mode",
                table: "Teams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "scheduledAt",
                table: "Teams",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "gameId",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "Players",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    gameId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    coachId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.gameId);
                });

            migrationBuilder.CreateTable(
                name: "PlayerJoinRequests",
                columns: table => new
                {
                    RequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerJoinRequests", x => x.RequestId);
                    table.ForeignKey(
                        name: "FK_PlayerJoinRequests_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "gameId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerJoinRequests_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerJoinRequests_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Teams_gameId",
                table: "Teams",
                column: "gameId");

            migrationBuilder.CreateIndex(
                name: "IX_Players_gameId",
                table: "Players",
                column: "gameId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerJoinRequests_GameId",
                table: "PlayerJoinRequests",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerJoinRequests_PlayerId",
                table: "PlayerJoinRequests",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerJoinRequests_TeamId",
                table: "PlayerJoinRequests",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Games_gameId",
                table: "Players",
                column: "gameId",
                principalTable: "Games",
                principalColumn: "gameId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Teams_teamId",
                table: "Players",
                column: "teamId",
                principalTable: "Teams",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Games_gameId",
                table: "Teams",
                column: "gameId",
                principalTable: "Games",
                principalColumn: "gameId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Games_gameId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Teams_teamId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Games_gameId",
                table: "Teams");

            migrationBuilder.DropTable(
                name: "PlayerJoinRequests");

            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Teams_gameId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Players_gameId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "gameId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "mode",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "scheduledAt",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "gameId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "status",
                table: "Players");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Teams",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "maximumBudget",
                table: "Teams",
                newName: "MaximumBudget");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Teams",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Teams",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "teamId",
                table: "Players",
                newName: "TeamId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Players",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "Players",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "biddingPrice",
                table: "Players",
                newName: "BiddingPrice");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "Players",
                newName: "Age");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Players",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Players_teamId",
                table: "Players",
                newName: "IX_Players_TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
