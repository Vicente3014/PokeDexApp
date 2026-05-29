using Newtonsoft.Json;
using PokeDexApp.Data;
using PokeDexApp.Models;
using PokeDexApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PokeDexApp.Services
{
    public class TeamBattleService
    {
        private readonly ApplicationDbContext _context;
        private readonly PokemonService _pokemonService;
        private readonly Random _random = new();

        public TeamBattleService(ApplicationDbContext context, PokemonService pokemonService)
        {
            _context = context;
            _pokemonService = pokemonService;
        }

        // Converte um Pokémon do Model para o estado de batalha
        private BattlePokemonState ToBattleState(Pokemon p) => new()
        {
            PokeApiId = p.PokeApiId,
            Name = p.Name,
            ImageUrl = p.ImageUrl,
            MaxHp = p.Hp,
            CurrentHp = p.Hp,
            Attack = p.Attack,
            Defense = p.Defense,
            Speed = p.Speed
        };

        // Gera uma equipa aleatória com 6 Pokémon da BD
        public async Task<BattleTeamState> GenerateRandomTeamAsync()
        {
            var allPokemons = await _context.Pokemons.ToListAsync();

            // Se não há Pokémon suficientes na BD, vai buscar à API
            if (allPokemons.Count < 6)
            {
                for (int i = 1; i <= 20; i++)
                    await _pokemonService.GetOrSaveAsync(i.ToString());
                allPokemons = await _context.Pokemons.ToListAsync();
            }

            var selected = allPokemons
                .OrderBy(_ => _random.Next())
                .Take(6)
                .Select(ToBattleState)
                .ToList();

            return new BattleTeamState
            {
                TeamName = "Equipa Aleatória 🎲",
                Pokemons = selected
            };
        }

        // Carrega uma equipa guardada
        public async Task<BattleTeamState?> LoadTeamAsync(int teamId, string userId)
        {
            var team = await _context.Teams
                .Include(t => t.TeamPokemons)
                    .ThenInclude(tp => tp.Pokemon)
                .FirstOrDefaultAsync(t => t.Id == teamId && t.UserId == userId);

            if (team == null || !team.TeamPokemons.Any()) return null;

            return new BattleTeamState
            {
                TeamName = team.Name,
                Pokemons = team.TeamPokemons
                    .OrderBy(tp => tp.Slot)
                    .Select(tp => ToBattleState(tp.Pokemon))
                    .ToList()
            };
        }

        // Simula a batalha completa e devolve todos os turnos
        public async Task<(List<BattleTurn> Turns, string WinnerName, int BattleId)> SimulateAsync(
            BattleTeamState team1,
            BattleTeamState team2,
            string? userId = null)
        {
            var turns = new List<BattleTurn>();
            int turnNumber = 1;

            while (!team1.IsDefeated && !team2.IsDefeated)
            {
                var active1 = team1.Active!;
                var active2 = team2.Active!;

                var turn = new BattleTurn
                {
                    TurnNumber = turnNumber,
                    Team1ActiveName = active1.Name,
                    Team2ActiveName = active2.Name,
                    Team1ActiveImage = active1.ImageUrl,
                    Team2ActiveImage = active2.ImageUrl,
                };

                var log = new List<string>();

                // Quem ataca primeiro neste turno
                bool team1First = active1.Speed >= active2.Speed;
                var first = team1First ? active1 : active2;
                var second = team1First ? active2 : active1;
                var firstTeam = team1First ? team1 : team2;
                var secondTeam = team1First ? team2 : team1;

                // Primeiro ataque
                int dmg1 = CalculateDamage(first.Attack, second.Defense);
                second.CurrentHp -= dmg1;
                log.Add($"💥 {first.Name} ataca {second.Name} — {dmg1} dano!");

                if (second.IsFainted)
                {
                    log.Add($"💀 {second.Name} foi derrotado!");
                    turn.FaintedPokemon = second.Name;

                    // Avança para o próximo Pokémon
                    secondTeam.ActiveIndex++;
                    if (!secondTeam.IsDefeated)
                    {
                        turn.NextPokemon = secondTeam.Active!.Name;
                        log.Add($"➡️ {secondTeam.TeamName} envia {secondTeam.Active.Name}!");
                    }
                }
                else
                {
                    // Segundo ataque (só se não desmaiou)
                    int dmg2 = CalculateDamage(second.Attack, first.Defense);
                    first.CurrentHp -= dmg2;
                    log.Add($"💥 {second.Name} ataca {first.Name} — {dmg2} dano!");

                    if (first.IsFainted)
                    {
                        log.Add($"💀 {first.Name} foi derrotado!");
                        turn.FaintedPokemon = first.Name;

                        firstTeam.ActiveIndex++;
                        if (!firstTeam.IsDefeated)
                        {
                            turn.NextPokemon = firstTeam.Active!.Name;
                            log.Add($"➡️ {firstTeam.TeamName} envia {firstTeam.Active.Name}!");
                        }
                    }
                }

                // Snapshot do estado após o turno
                turn.Team1HpPercent = team1.Active?.HpPercent ?? 0;
                turn.Team2HpPercent = team2.Active?.HpPercent ?? 0;
                turn.Team1AliveCount = team1.AlivePokemonCount;
                turn.Team2AliveCount = team2.AlivePokemonCount;
                turn.Team1ActiveImage = team1.Active?.ImageUrl ?? turn.Team1ActiveImage;
                turn.Team2ActiveImage = team2.Active?.ImageUrl ?? turn.Team2ActiveImage;
                turn.Team1ActiveName = team1.Active?.Name ?? "—";
                turn.Team2ActiveName = team2.Active?.Name ?? "—";

                if (team1.IsDefeated || team2.IsDefeated)
                {
                    turn.WinnerTeam = team1.IsDefeated ? team2.TeamName : team1.TeamName;
                    log.Add($"\n🏆 {turn.WinnerTeam} venceu a batalha!");
                }

                turn.Log = string.Join("\n", log);
                turns.Add(turn);
                turnNumber++;
            }

            string winner = team1.IsDefeated ? team2.TeamName : team1.TeamName;

            // Guarda na BD
            var result = new TeamBattleResult
            {
                Team1Name = team1.TeamName,
                Team2Name = team2.TeamName,
                WinnerTeamName = winner,
                BattleLog = JsonConvert.SerializeObject(turns),
                TotalTurns = turns.Count,
                BattledAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.TeamBattleResults.Add(result);
            await _context.SaveChangesAsync();

            return (turns, winner, result.Id);
        }

        private int CalculateDamage(int attack, int defense)
        {
            double baseDmg = (2.0 * 50 / 5 + 2) * attack / Math.Max(defense, 1) / 50 + 2;
            double modifier = 0.85 + _random.NextDouble() * 0.15;
            return (int)Math.Max(1, baseDmg * modifier);
        }
    }
}