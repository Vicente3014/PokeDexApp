using PokeDexApp.Models;

namespace PokeDexApp.ViewModels
{
    // Estado de um Pokémon durante a batalha
    public class BattlePokemonState
    {
        public int PokeApiId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }
        public bool IsFainted => CurrentHp <= 0;
        public int HpPercent => (int)Math.Round((double)CurrentHp / MaxHp * 100);
    }

    // Estado completo de uma equipa durante a batalha
    public class BattleTeamState
    {
        public string TeamName { get; set; } = string.Empty;
        public List<BattlePokemonState> Pokemons { get; set; } = new();
        public int ActiveIndex { get; set; } = 0;
        public BattlePokemonState? Active =>
            ActiveIndex < Pokemons.Count ? Pokemons[ActiveIndex] : null;
        public bool IsDefeated => Pokemons.All(p => p.IsFainted);
        public int AlivePokemonCount => Pokemons.Count(p => !p.IsFainted);
    }

    // Um turno da batalha
    public class BattleTurn
    {
        public int TurnNumber { get; set; }
        public string AttackerName { get; set; } = string.Empty;
        public string DefenderName { get; set; } = string.Empty;
        public int Damage { get; set; }
        public int AttackerHpAfter { get; set; }
        public int DefenderHpAfter { get; set; }
        public int AttackerHpPercent { get; set; }
        public int DefenderHpPercent { get; set; }
        public string? FaintedPokemon { get; set; }
        public string? NextPokemon { get; set; }
        public string? WinnerTeam { get; set; }
        public string Log { get; set; } = string.Empty;
        public string Team1ActiveName { get; set; } = string.Empty;
        public string Team2ActiveName { get; set; } = string.Empty;
        public int Team1HpPercent { get; set; }
        public int Team2HpPercent { get; set; }
        public int Team1AliveCount { get; set; }
        public int Team2AliveCount { get; set; }
        public string Team1ActiveImage { get; set; } = string.Empty;
        public string Team2ActiveImage { get; set; } = string.Empty;
    }

    // ViewModel principal passado para a View
    public class TeamBattleViewModel
    {
        public List<Team> UserTeams { get; set; } = new();
        public int? SelectedTeam1Id { get; set; }
        public int? SelectedTeam2Id { get; set; }
        public bool VsRandom { get; set; }
    }
}
