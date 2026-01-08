using System.Text.Json;
using list_pokemons.Interfaces;
using list_pokemons.Models;

namespace list_pokemons.Services
{
    public class PokemonService : IPokemonService
    {

        private readonly HttpClient _httpClient;

        public PokemonService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://pokeapi.co/api/v2/")
            };
        }


        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            var response = await _httpClient.GetAsync("pokemon?limit=20");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var pokemonResponse = JsonSerializer.Deserialize<PokemonResponse>(content);

            return pokemonResponse?.Results ?? [];
        }
    }
}