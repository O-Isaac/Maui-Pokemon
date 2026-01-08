using System.Text.Json.Serialization;

namespace list_pokemons.Models
{
    public class Pokemon
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; } = "Sin nombre";

        [JsonPropertyName("url")]
        public required string Url { get; set; } = "Sin url";

        public string ImageUrl { get; set; } = string.Empty;
    }
}