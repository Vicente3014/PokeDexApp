using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokeDexApp.Data;
using PokeDexApp.Services;
using System.Security.Claims;

namespace PokeDexApp.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly FavoriteService _favoriteService;
        private readonly ApplicationDbContext _context;

        public FavoriteController(
            FavoriteService favoriteService,
            ApplicationDbContext context)
        {
            _favoriteService = favoriteService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int pokemonId, string returnUrl = "/")
        {
            if (pokemonId <= 0)
            {
                TempData["Error"] = $"PokemonId inválido: {pokemonId}";
                return RedirectToAction("Index", "Pokemon");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            try
            {
                await _favoriteService.ToggleFavoriteAsync(userId, pokemonId);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Pokemon");
            }

            // Redireciona de volta para o detalhe do Pokémon
            var pokemon = await _context.Pokemons.FindAsync(pokemonId);
            if (pokemon == null)
                return RedirectToAction("Index", "Pokemon");

            return RedirectToAction("Detail", "Pokemon",
                new { nameOrId = pokemon.PokeApiId.ToString() });
        }
    }
}