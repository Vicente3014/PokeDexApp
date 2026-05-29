using Microsoft.AspNetCore.Mvc;
using PokeDexApp.Services;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    public class BattleController : Controller
    {
        private readonly BattleService _battleService;

        public BattleController(BattleService battleService)
        {
            _battleService = battleService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Simulate(string attacker, string defender)
        {
            if (string.IsNullOrWhiteSpace(attacker) || string.IsNullOrWhiteSpace(defender))
            {
                ModelState.AddModelError("", "Introduz os dois Pokémon.");
                return View("Index");
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _battleService.SimulateBattleAsync(
                    attacker.Trim().ToLower(),
                    defender.Trim().ToLower(),
                    userId);

                return View("Result", result);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index");
            }
        }
    }
}