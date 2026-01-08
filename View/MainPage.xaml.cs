using list_pokemons.ViewModels;

namespace list_pokemons;

public partial class MainPage : ContentPage
{
	public MainPage(PokemonViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
