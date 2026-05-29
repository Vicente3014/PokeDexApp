using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokeDexApp.Data;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var simpleBattles = await _context.BattleResults
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BattledAt)
                .Take(20)
                .ToListAsync();

            var teamBattles = await _context.TeamBattleResults
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BattledAt)
                .Take(20)
                .ToListAsync();

            ViewBag.SimpleBattles = simpleBattles;
            ViewBag.TeamBattles = teamBattles;

            return View();
        }

        // Ver detalhe de uma batalha simples
        public async Task<IActionResult> SimpleBattle(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var battle = await _context.BattleResults
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (battle == null) return NotFound();
            return View(battle);
        }

        // Ver detalhe de uma batalha de equipas (redireciona para Watch)
        public async Task<IActionResult> TeamBattle(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var battle = await _context.TeamBattleResults
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (battle == null) return NotFound();

            return RedirectToAction("Watch", "TeamBattle", new { id = battle.Id });
        }
    }
}