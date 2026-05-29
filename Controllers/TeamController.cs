using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokeDexApp.Services;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    [Authorize]
    public class TeamController : Controller
    {
        private readonly TeamService _teamService;
        private readonly PokemonService _pokemonService;

        public TeamController(TeamService teamService, PokemonService pokemonService)
        {
            _teamService = teamService;
            _pokemonService = pokemonService;
        }

        // Lista de equipas do utilizador
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var teams = await _teamService.GetUserTeamsAsync(userId);
            return View(teams);
        }

        // Detalhe de uma equipa
        public async Task<IActionResult> Detail(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var team = await _teamService.GetTeamAsync(id, userId);
            if (team == null) return NotFound();
            return View(team);
        }

        // Formulário de criar equipa
        public IActionResult Create()
        {
            return View();
        }

        // Submeter nova equipa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "O nome da equipa é obrigatório.");
                return View();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var team = await _teamService.CreateTeamAsync(name, description, userId);
            TempData["Success"] = "Equipa criada com sucesso!";
            return RedirectToAction("Detail", new { id = team.Id });
        }

        // Remover Pokémon da equipa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePokemon(int teamPokemonId, int teamId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _teamService.RemovePokemonFromTeamAsync(teamPokemonId, userId);
            TempData["Success"] = "Pokémon removido da equipa.";
            return RedirectToAction("Detail", new { id = teamId });
        }

        // Apagar equipa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _teamService.DeleteTeamAsync(id, userId);
            TempData["Success"] = "Equipa apagada.";
            return RedirectToAction("Index");
        }

        // Formulário de edição
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var team = await _teamService.GetTeamAsync(id, userId);
            if (team == null) return NotFound();
            return View(team);
        }

        // Submeter edição
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "O nome é obrigatório.");
                return View();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var success = await _teamService.EditTeamAsync(id, name, description, userId);

            if (!success) return NotFound();

            TempData["Success"] = "Equipa atualizada!";
            return RedirectToAction("Detail", new { id });
        }
    }
}