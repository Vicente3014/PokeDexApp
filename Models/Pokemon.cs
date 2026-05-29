using System.ComponentModel.DataAnnotations;

namespace PokeDexApp.Models
{
    public class Pokemon
    {
        public int Id { get; set; }

        [Required]
        public int PokeApiId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string Type1 { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Type2 { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public int Hp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }

        // Relação com equipas
        public ICollection<TeamPokemon> TeamPokemons { get; set; } = new List<TeamPokemon>();
    }
}