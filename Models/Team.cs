using System.ComponentModel.DataAnnotations;

namespace PokeDexApp.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Ligação ao utilizador (Identity)
        public string UserId { get; set; } = string.Empty;

        // Relação com Pokémon
        public ICollection<TeamPokemon> TeamPokemons { get; set; } = new List<TeamPokemon>();
    }
}