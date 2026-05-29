using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokeDexApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamBattleResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamBattleResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Team1Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Team2Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WinnerTeamName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BattleLog = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalTurns = table.Column<int>(type: "int", nullable: false),
                    BattledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamBattleResults", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamBattleResults");
        }
    }
}
