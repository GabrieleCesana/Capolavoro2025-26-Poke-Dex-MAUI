using PokeDex.MAUI.ViewModels;

namespace PokeDex.MAUI.Views;

public partial class QuizPage : ContentPage
{
    private readonly QuizViewModel viewModel;
    private bool initialLoadTriggered;

    public QuizPage(QuizViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;

        PokemonImage.Loaded += OnImageLoaded;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnImageLoaded(object? sender, EventArgs e)
    {
        if (!viewModel.IsRevealed)
        {
            ApplySilhouette(true);
        }
    }

    private async void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuizViewModel.IsRevealed))
        {
            if (viewModel.IsRevealed)
            {
                ApplySilhouette(false);
                await PokemonImage.FadeTo(1.0, 500);
            }
            else
            {
                ApplySilhouette(true);
            }
        }
    }

    private void ApplySilhouette(bool enabled)
    {
#if ANDROID
        if (PokemonImage.Handler?.PlatformView is Android.Widget.ImageView iv)
        {
            if (enabled)
            {
                var matrix = new Android.Graphics.ColorMatrix([
                    0f, 0f, 0f, 0f, 0f,
                    0f, 0f, 0f, 0f, 0f,
                    0f, 0f, 0f, 0f, 0f,
                    0f, 0f, 0f, 1f, 0f
                ]);
                iv.SetColorFilter(new Android.Graphics.ColorMatrixColorFilter(matrix));
            }
            else
            {
                iv.ClearColorFilter();
            }
        }
#endif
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
