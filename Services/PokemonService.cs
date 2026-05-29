using Newtonsoft.Json;
using PokeDexApp.Data;
using PokeDexApp.Models;
using Microsoft.EntityFrameworkCore;

namespace PokeDexApp.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationDbContext _context;

        public PokemonService(IHttpClientFactory httpClientFactory, ApplicationDbContext context)
        {
            _httpClient = httpClientFactory.CreateClient("PokeAPI");
            _context = context;
        }

        // Vai buscar um Pokémon à API pelo nome ou id
        public async Task<Pokemon?> GetFromApiAsync(string nameOrId)
        {
            var response = await _httpClient.GetAsync($"pokemon/{nameOrId.ToLower()}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            dynamic? data = JsonConvert.DeserializeObject(json);
            if (data == null) return null;

            var pokemon = new Pokemon
            {
                PokeApiId = (int)data.id,
                Name = (string)data.name,
                ImageUrl = (string)data.sprites.other["official-artwork"].front_default,
                Hp = (int)data.stats[0].base_stat,
                Attack = (int)data.stats[1].base_stat,
                Defense = (int)data.stats[2].base_stat,
                SpecialAttack = (int)data.stats[3].base_stat,
                SpecialDefense = (int)data.stats[4].base_stat,
                Speed = (int)data.stats[5].base_stat,
                Type1 = (string)data.types[0].type.name,
                Type2 = data.types.Count > 1 ? (string)data.types[1].type.name : null
            };

            return pokemon;
        }

        // Guarda ou devolve da BD (cache local)
        public async Task<Pokemon?> GetOrSaveAsync(string nameOrId)
        {
            if (string.IsNullOrWhiteSpace(nameOrId)) return null;

            // Guarda em variáveis locais antes de usar no LINQ
            string nameLower = nameOrId.ToLower().Trim();
            bool isNumber = int.TryParse(nameLower, out int pokeApiId);

            Pokemon? existing;

            if (isNumber)
            {
                existing = await _context.Pokemons
                    .FirstOrDefaultAsync(p => p.PokeApiId == pokeApiId);
            }
            else
            {
                existing = await _context.Pokemons
                    .FirstOrDefaultAsync(p => p.Name == nameLower);
            }

            if (existing != null) return existing;

            // Vai buscar à API
            var pokemon = await GetFromApiAsync(nameLower);
            if (pokemon == null) return null;

            _context.Pokemons.Add(pokemon);
            await _context.SaveChangesAsync();

            return pokemon;
        }

        // Lista de Pokémon com paginação
        public async Task<List<Pokemon>> GetPokemonListAsync(int offset = 0, int limit = 20)
        {
            var response = await _httpClient.GetAsync($"pokemon?offset={offset}&limit={limit}");
            if (!response.IsSuccessStatusCode) return new List<Pokemon>();

            var json = await response.Content.ReadAsStringAsync();
            dynamic? data = JsonConvert.DeserializeObject(json);
            if (data == null) return new List<Pokemon>();

            var pokemons = new List<Pokemon>();

            foreach (var item in data.results)
            {
                string name = (string)item.name;
                var pokemon = await GetOrSaveAsync(name);
                if (pokemon != null) pokemons.Add(pokemon);
            }

            return pokemons;
        }
    }
}