using list_pokemons.Models;

namespace list_pokemons.Interfaces
{
    public interface IPokemonService
    {
        Task<List<Pokemon>> GetPokemonsAsync();
    }

}