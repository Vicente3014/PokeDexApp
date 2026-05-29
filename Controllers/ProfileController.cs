using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokeDexApp.Data;
using PokeDexApp.ViewModels;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var user = await _userManager.FindByIdAsync(userId);

            // Equipas
            var teams = await _context.Teams
                .Include(t => t.TeamPokemons)
                    .ThenInclude(tp => tp.Pokemon)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            // Batalhas simples
            var simpleBattles = await _context.BattleResults
                .Where(b => b.UserId == userId)
                .ToListAsync();

            // Batalhas de equipas
            var teamBattles = await _context.TeamBattleResults
                .Where(b => b.UserId == userId)
                .ToListAsync();

            // Favoritos
            var totalFavorites = await _context.Favorites
                .CountAsync(f => f.UserId == userId);

            // Pokémon mais usado nas equipas
            var mostUsed = teams
                .SelectMany(t => t.TeamPokemons)
                .GroupBy(tp => tp.Pokemon)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            // Vitórias e derrotas em batalhas simples
            var simpleBattleWins = simpleBattles
                .Count(b => b.WinnerName == b.AttackerName);

            // Último adversário derrotado
            var lastWin = simpleBattles
                .Where(b => b.WinnerName == b.AttackerName)
                .OrderByDescending(b => b.BattledAt)
                .Select(b => b.DefenderName)
                .FirstOrDefault();

            var vm = new ProfileViewModel
            {
                Email = user?.Email ?? "—",
                MemberSince = user != null
                    ? DateTime.UtcNow.AddDays(-30) // aproximação
                    : DateTime.UtcNow,
                TotalTeams = teams.Count,
                TotalPokemonInTeams = teams.Sum(t => t.TeamPokemons.Count),
                TotalSimpleBattles = simpleBattles.Count,
                TotalTeamBattles = teamBattles.Count,
                TotalWins = simpleBattleWins,
                TotalLosses = simpleBattles.Count - simpleBattleWins,
                TotalFavorites = totalFavorites,
                MostUsedPokemon = mostUsed?.Name,
                MostUsedPokemonImage = mostUsed?.ImageUrl,
                LastWin = lastWin
            };

            return View(vm);
        }
    }
}