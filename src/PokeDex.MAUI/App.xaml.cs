using PokeDex.MAUI.Views;

namespace PokeDex.MAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new LoadingPage());
    }
}
