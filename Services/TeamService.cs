using Microsoft.EntityFrameworkCore;
using PokeDexApp.Data;
using PokeDexApp.Models;

namespace PokeDexApp.Services
{
    public class TeamService
    {
        private readonly ApplicationDbContext _context;

        public TeamService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Todas as equipas do utilizador
        public async Task<List<Team>> GetUserTeamsAsync(string userId)
        {
            return await _context.Teams
                .Include(t => t.TeamPokemons)
                    .ThenInclude(tp => tp.Pokemon)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        // Detalhes de uma equipa
        public async Task<Team?> GetTeamAsync(int id, string userId)
        {
            return await _context.Teams
                .Include(t => t.TeamPokemons)
                    .ThenInclude(tp => tp.Pokemon)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        // Criar equipa
        public async Task<Team> CreateTeamAsync(string name, string description, string userId)
        {
            var team = new Team
            {
                Name = name,
                Description = description,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            return team;
        }

        // Adicionar Pokémon à equipa
        public async Task<bool> AddPokemonToTeamAsync(int teamId, int pokemonId, string userId)
        {
            var team = await _context.Teams
                .Include(t => t.TeamPokemons)
                .FirstOrDefaultAsync(t => t.Id == teamId && t.UserId == userId);

            if (team == null) return false;
            if (team.TeamPokemons.Count >= 6) return false;

            int nextSlot = team.TeamPokemons.Any()
                ? team.TeamPokemons.Max(tp => tp.Slot) + 1
                : 1;

            var teamPokemon = new TeamPokemon
            {
                TeamId = teamId,
                PokemonId = pokemonId,
                Slot = nextSlot
            };

            _context.TeamPokemons.Add(teamPokemon);
            await _context.SaveChangesAsync();
            return true;
        }

        // Remover Pokémon da equipa
        public async Task<bool> RemovePokemonFromTeamAsync(int teamPokemonId, string userId)
        {
            var tp = await _context.TeamPokemons
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == teamPokemonId && t.Team.UserId == userId);

            if (tp == null) return false;

            _context.TeamPokemons.Remove(tp);
            await _context.SaveChangesAsync();
            return true;
        }

        // Apagar equipa
        public async Task<bool> DeleteTeamAsync(int id, string userId)
        {
            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (team == null) return false;

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            return true;
        }

        // Editar equipa
        public async Task<bool> EditTeamAsync(int id, string name, string description, string userId)
        {
            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (team == null) return false;

            team.Name = name;
            team.Description = description;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}