using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class PokedexPage : ContentPage
{
    private readonly PokedexViewModel viewModel;
    private bool initialLoadTriggered;

    public PokedexPage(PokedexViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!initialLoadTriggered)
        {
            initialLoadTriggered = true;
            viewModel.LoadCommand.Execute(null);
        }
    }
}
