using PokeDexApp.Data;
using PokeDexApp.Models;

namespace PokeDexApp.Services
{
    public class BattleService
    {
        private readonly ApplicationDbContext _context;
        private readonly PokemonService _pokemonService;
        private readonly Random _random = new();

        public BattleService(ApplicationDbContext context, PokemonService pokemonService)
        {
            _context = context;
            _pokemonService = pokemonService;
        }

        public async Task<BattleResult> SimulateBattleAsync(string attackerNameOrId,string defenderNameOrId,string? userId = null)
        {
            var attacker = await _pokemonService.GetOrSaveAsync(attackerNameOrId);
            var defender = await _pokemonService.GetOrSaveAsync(defenderNameOrId);

            if (attacker == null || defender == null)
                throw new Exception("Um ou ambos os Pokémon não foram encontrados.");

            var log = new List<string>();
            int attackerHp = attacker.Hp;
            int defenderHp = defender.Hp;
            int turn = 1;

            log.Add($"⚔️ Batalha: {attacker.Name.ToUpper()} vs {defender.Name.ToUpper()}!");
            log.Add($"❤️ {attacker.Name}: {attackerHp} HP | {defender.Name}: {defenderHp} HP");
            log.Add("---");

            // Quem ataca primeiro (baseado na velocidade)
            bool attackerFirst = attacker.Speed >= defender.Speed;
            log.Add($"🏃 {(attackerFirst ? attacker.Name : defender.Name)} ataca primeiro!");

            while (attackerHp > 0 && defenderHp > 0 && turn <= 20)
            {
                log.Add($"\n🔄 Turno {turn}");

                if (attackerFirst)
                {
                    int dmg = CalculateDamage(attacker.Attack, defender.Defense);
                    defenderHp -= dmg;
                    log.Add($"💥 {attacker.Name} ataca {defender.Name} — {dmg} dano! ({Math.Max(0, defenderHp)} HP restantes)");

                    if (defenderHp <= 0) break;

                    dmg = CalculateDamage(defender.Attack, attacker.Defense);
                    attackerHp -= dmg;
                    log.Add($"💥 {defender.Name} ataca {attacker.Name} — {dmg} dano! ({Math.Max(0, attackerHp)} HP restantes)");
                }
                else
                {
                    int dmg = CalculateDamage(defender.Attack, attacker.Defense);
                    attackerHp -= dmg;
                    log.Add($"💥 {defender.Name} ataca {attacker.Name} — {dmg} dano! ({Math.Max(0, attackerHp)} HP restantes)");

                    if (attackerHp <= 0) break;

                    dmg = CalculateDamage(attacker.Attack, defender.Defense);
                    defenderHp -= dmg;
                    log.Add($"💥 {attacker.Name} ataca {defender.Name} — {dmg} dano! ({Math.Max(0, defenderHp)} HP restantes)");
                }

                turn++;
            }

            // Determinar vencedor
            string winnerName;
            if (attackerHp <= 0 && defenderHp <= 0)
                winnerName = "Empate";
            else if (defenderHp <= 0)
                winnerName = attacker.Name;
            else if (attackerHp <= 0)
                winnerName = defender.Name;
            else
                winnerName = attacker.Hp > defender.Hp ? attacker.Name : defender.Name;

            log.Add($"\n🏆 Vencedor: {winnerName.ToUpper()}!");

            var result = new BattleResult
            {
                AttackerPokeApiId = attacker.PokeApiId,
                AttackerName = attacker.Name,
                DefenderPokeApiId = defender.PokeApiId,
                DefenderName = defender.Name,
                WinnerName = winnerName,
                BattleLog = string.Join("\n", log),
                BattledAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.BattleResults.Add(result);
            await _context.SaveChangesAsync();

            return result;
        }

        private int CalculateDamage(int attack, int defense)
        {
            // Fórmula simplificada baseada nos jogos reais
            double base_dmg = (2.0 * 50 / 5 + 2) * attack / Math.Max(defense, 1) / 50 + 2;
            double modifier = 0.85 + _random.NextDouble() * 0.15; // variação aleatória
            return (int)Math.Max(1, base_dmg * modifier);
        }
    }
}