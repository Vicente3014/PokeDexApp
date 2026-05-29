using Microsoft.AspNetCore.Mvc;
using PokeDexApp.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokemonService _pokemonService;
        private readonly TeamService _teamService;
        private readonly FavoriteService _favoriteService;

        public PokemonController(PokemonService pokemonService, TeamService teamService, FavoriteService favoriteService)
        {
            _pokemonService = pokemonService;
            _teamService = teamService;
            _favoriteService = favoriteService;
        }

        // Lista principal com paginação
        public async Task<IActionResult> Index(int page = 1)
        {
            int limit = 20;
            int totalPokemons = 1025; // total atual na PokéAPI
            int totalPages = (int)Math.Ceiling((double)totalPokemons / limit);

            // Garante que a página está dentro dos limites
            page = Math.Max(1, Math.Min(page, totalPages));

            int offset = (page - 1) * limit;
            var pokemons = await _pokemonService.GetPokemonListAsync(offset, limit);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(pokemons);
        }

        // Detalhe de um Pokémon
        public async Task<IActionResult> Detail(string nameOrId)
        {
            var pokemon = await _pokemonService.GetOrSaveAsync(nameOrId);
            if (pokemon == null) return NotFound();

            // Garante que o pokemon tem ID válido na BD
            if (pokemon.Id == 0)
            {
                await Task.Delay(100);
                pokemon = await _pokemonService.GetOrSaveAsync(nameOrId);
            }

            if (User.Identity!.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var teams = await _teamService.GetUserTeamsAsync(userId);
                ViewBag.Teams = teams;
                ViewBag.IsFavorite = pokemon.Id > 0
                    ? await _favoriteService.IsFavoriteAsync(userId, pokemon.Id)
                    : false;
            }

            return View(pokemon);
        }

        // Pesquisa
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction("Index");

            var pokemon = await _pokemonService.GetOrSaveAsync(query.Trim().ToLower());

            if (pokemon == null)
            {
                ViewBag.Error = $"Pokémon \"{query}\" não encontrado.";
                return View("SearchResult", null);
            }

            return View("SearchResult", pokemon);
        }

        // Adicionar à equipa (requer login)
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddToTeam(int pokemonId, int teamId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var success = await _teamService.AddPokemonToTeamAsync(teamId, pokemonId, userId);

            if (!success)
                TempData["Error"] = "Não foi possível adicionar. A equipa pode já ter 6 Pokémon.";
            else
                TempData["Success"] = "Pokémon adicionado à equipa!";

            return RedirectToAction("Detail", new { nameOrId = pokemonId.ToString() });
        }
    }
}