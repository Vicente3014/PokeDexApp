using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PokeDexApp.Data;
using PokeDexApp.Services;
using PokeDexApp.ViewModels;
using Newtonsoft.Json;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    [Authorize]
    public class TeamBattleController : Controller
    {
        private readonly TeamBattleService _teamBattleService;
        private readonly TeamService _teamService;
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public TeamBattleController(
            TeamBattleService teamBattleService,
            TeamService teamService,
            ApplicationDbContext context,
            IMemoryCache cache)
        {
            _teamBattleService = teamBattleService;
            _teamService = teamService;
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var teams = await _teamService.GetUserTeamsAsync(userId);
            var vm = new TeamBattleViewModel { UserTeams = teams };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int? team1Id, int? team2Id, bool vsRandom = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (team1Id == null)
            {
                TempData["Error"] = "Escolhe a tua equipa.";
                return RedirectToAction("Index");
            }

            var team1 = await _teamBattleService.LoadTeamAsync(team1Id.Value, userId);
            if (team1 == null)
            {
                TempData["Error"] = "Equipa inválida ou sem Pokémon.";
                return RedirectToAction("Index");
            }

            var team2 = vsRandom
                ? await _teamBattleService.GenerateRandomTeamAsync()
                : team2Id.HasValue
                    ? await _teamBattleService.LoadTeamAsync(team2Id.Value, userId)
                    : null;

            if (team2 == null)
            {
                TempData["Error"] = "Escolhe a equipa adversária.";
                return RedirectToAction("Index");
            }

            var (turns, winner, battleId) = await _teamBattleService.SimulateAsync(team1, team2, userId);

            // Guarda os turnos em memória no servidor (não em cookies)
            _cache.Set($"battle_{battleId}", turns, TimeSpan.FromMinutes(30));

            return RedirectToAction("Watch", new { id = battleId });
        }

        public async Task<IActionResult> Watch(int id)
        {
            // Tenta primeiro a cache em memória
            if (!_cache.TryGetValue($"battle_{id}", out List<BattleTurn>? turns))
            {
                // Se não está na cache, vai buscar à BD
                var result = await _context.TeamBattleResults.FindAsync(id);
                if (result == null) return NotFound();
                turns = JsonConvert.DeserializeObject<List<BattleTurn>>(result.BattleLog)!;
            }

            var battleResult = await _context.TeamBattleResults.FindAsync(id);
            if (battleResult == null) return NotFound();

            ViewBag.Team1Name = battleResult.Team1Name;
            ViewBag.Team2Name = battleResult.Team2Name;
            ViewBag.WinnerTeam = battleResult.WinnerTeamName;

            return View(turns);
        }
    }
}