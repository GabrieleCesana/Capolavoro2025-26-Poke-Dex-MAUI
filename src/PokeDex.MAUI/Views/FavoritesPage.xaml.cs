using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class FavoritesPage : ContentPage
{
    private readonly FavoritesViewModel viewModel;

    public FavoritesPage(FavoritesViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.LoadCommand.Execute(null);
    }
}
