// ViewModels/PokemonViewModel.cs
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using list_pokemons.Interfaces;
using list_pokemons.Models;

namespace list_pokemons.ViewModels
{
    public class PokemonViewModel : INotifyPropertyChanged
    {
        private readonly IPokemonService _pokemonService;

        public ObservableCollection<Pokemon> Pokemons { get; } = new();

        public PokemonViewModel(IPokemonService pokemonService)
        {
            _pokemonService = pokemonService;
            LoadPokemons();
        }

        private async void LoadPokemons()
        {
            var pokemons = await _pokemonService.GetPokemonsAsync();

            Pokemons.Clear();
            foreach (var pokemon in pokemons)
            {
                Pokemons.Add(pokemon);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}