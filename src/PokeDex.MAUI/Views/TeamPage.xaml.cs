using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class TeamPage : ContentPage
{
    private readonly TeamViewModel viewModel;

    public TeamPage(TeamViewModel viewModel)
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
