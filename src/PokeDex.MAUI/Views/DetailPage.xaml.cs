using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class DetailPage : ContentPage
{
    private readonly DetailViewModel viewModel;

    public DetailPage(DetailViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.RefreshStatusAsync();
    }
}
