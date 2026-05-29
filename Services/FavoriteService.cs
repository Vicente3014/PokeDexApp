using Microsoft.EntityFrameworkCore;
using PokeDexApp.Data;
using PokeDexApp.Models;

namespace PokeDexApp.Services
{
    public class FavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Favorite>> GetUserFavoritesAsync(string userId)
        {
            string uid = userId;
            return await _context.Favorites
                .Include(f => f.Pokemon)
                .Where(f => f.UserId == uid)
                .OrderByDescending(f => f.AddedAt)
                .ToListAsync();
        }

        public async Task<bool> IsFavoriteAsync(string userId, int pokemonId)
        {
            string uid = userId;
            int pid = pokemonId;
            return await _context.Favorites
                .AsNoTracking()
                .AnyAsync(f => f.UserId == uid && f.PokemonId == pid);
        }

        public async Task<bool> ToggleFavoriteAsync(string userId, int pokemonId)
        {
            string uid = userId;
            int pid = pokemonId;

            // Verifica se o Pokémon existe
            bool pokemonExists = await _context.Pokemons
                .AsNoTracking()
                .AnyAsync(p => p.Id == pid);

            if (!pokemonExists)
                throw new Exception($"Pokémon com Id={pid} não existe na BD.");

            // Verifica se já é favorito
            var existingId = await _context.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == uid && f.PokemonId == pid)
                .Select(f => f.Id)
                .FirstOrDefaultAsync();

            if (existingId != 0)
            {
                // Remove pelo ID direto
                await _context.Favorites
                    .Where(f => f.Id == existingId)
                    .ExecuteDeleteAsync();
                return false;
            }

            // Adiciona
            var favorite = new Favorite
            {
                UserId = uid,
                PokemonId = pid,
                AddedAt = DateTime.UtcNow
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}