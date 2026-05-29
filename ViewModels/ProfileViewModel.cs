namespace PokeDexApp.ViewModels
{
    public class ProfileViewModel
    {
        public string Email { get; set; } = string.Empty;
        public DateTime MemberSince { get; set; }

        // Equipas
        public int TotalTeams { get; set; }
        public int TotalPokemonInTeams { get; set; }

        // Batalhas
        public int TotalSimpleBattles { get; set; }
        public int TotalTeamBattles { get; set; }
        public int TotalWins { get; set; }
        public int TotalLosses { get; set; }

        // Favoritos
        public int TotalFavorites { get; set; }

        // Pokémon mais usado nas equipas
        public string? MostUsedPokemon { get; set; }
        public string? MostUsedPokemonImage { get; set; }

        // Último adversário derrotado
        public string? LastWin { get; set; }
    }
}