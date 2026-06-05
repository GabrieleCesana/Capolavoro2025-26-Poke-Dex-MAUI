using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class TrainerProfilePage : ContentPage
{
    public TrainerProfilePage(TrainerProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
