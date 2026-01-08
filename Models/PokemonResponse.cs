using System.Text.Json.Serialization;

namespace list_pokemons.Models
{
    public class PokemonResponse
    {
        [JsonPropertyName("results")]
        public List<Pokemon> Results { get; set; } = [];
    }

}