using System.ComponentModel.DataAnnotations;

namespace PokeDexApp.Models
{
    public class TeamBattleResult
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Team1Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Team2Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string WinnerTeamName { get; set; } = string.Empty;

        // JSON com o log completo de todos os turnos
        public string BattleLog { get; set; } = string.Empty;

        public int TotalTurns { get; set; }

        public DateTime BattledAt { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }
    }
}