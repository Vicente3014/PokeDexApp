using System.ComponentModel.DataAnnotations;

namespace PokeDexApp.Models
{
    public class BattleResult
    {
        public int Id { get; set; }

        public int AttackerPokeApiId { get; set; }

        [StringLength(100)]
        public string AttackerName { get; set; } = string.Empty;

        public int DefenderPokeApiId { get; set; }

        [StringLength(100)]
        public string DefenderName { get; set; } = string.Empty;

        [StringLength(100)]
        public string WinnerName { get; set; } = string.Empty;

        public string BattleLog { get; set; } = string.Empty;

        public DateTime BattledAt { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }
    }
}