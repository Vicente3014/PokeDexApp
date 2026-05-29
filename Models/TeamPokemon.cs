namespace PokeDexApp.Models
{
    public class TeamPokemon
    {
        public int Id { get; set; }

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public int PokemonId { get; set; }
        public Pokemon Pokemon { get; set; } = null!;

        // Posição na equipa (1 a 6)
        public int Slot { get; set; }
    }
}