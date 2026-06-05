using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class QuizViewModel : ObservableObject
{
    private const int MaxAttempts = 3;
    private const string BestStreakKey = "best_streak";
    private readonly IPokemonService pokemonService;
    private readonly Random random = new();

    private IReadOnlyList<PokemonListItem>? cachedList;
    private List<PokemonListItem>? quizList;
    private PokemonDetailDto? nextPokemon;

    [ObservableProperty]
    private PokemonDetailDto? currentPokemon;

    [ObservableProperty]
    private string silhouetteSprite = string.Empty;

    [ObservableProperty]
    private string guessText = string.Empty;

    [ObservableProperty]
    private int streak;

    partial void OnStreakChanged(int value)
    {
        var best = Preferences.Get(BestStreakKey, 0);
        if (value > best)
        {
            Preferences.Set(BestStreakKey, value);
        }
    }

    [ObservableProperty]
    private int attemptsLeft = MaxAttempts;

    [ObservableProperty]
    private bool isRevealed;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public QuizViewModel(IPokemonService pokemonService)
    {
        this.pokemonService = pokemonService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (cachedList is null)
            {
                cachedList = await pokemonService.SearchPokemonAsync(string.Empty);
            }

            if (quizList is null)
            {
                quizList = FilterQuizList(cachedList);
            }

            await LoadRandomPokemonAsync();
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
        }
        catch (Exception)
        {
            ErrorMessage = "Something went wrong.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadRandomPokemonAsync()
    {
        if (quizList is null || quizList.Count == 0)
        {
            return;
        }

        if (nextPokemon is not null)
        {
            CurrentPokemon = nextPokemon;
            nextPokemon = null;
        }
        else
        {
            var item = quizList[random.Next(quizList.Count)];
            CurrentPokemon = await pokemonService.GetPokemonDetailAsync(item.Id);
        }

        SilhouetteSprite = CurrentPokemon?.SpriteUrl ?? string.Empty;
        IsRevealed = false;
        GuessText = string.Empty;
        AttemptsLeft = MaxAttempts;

        _ = PrefetchNextAsync();
    }

    private async Task PrefetchNextAsync()
    {
        try
        {
            if (quizList is null || quizList.Count == 0)
            {
                return;
            }

            var item = quizList[random.Next(quizList.Count)];
            nextPokemon = await pokemonService.GetPokemonDetailAsync(item.Id);
        }
        catch
        {
        }
    }

    private static List<PokemonListItem> FilterQuizList(IReadOnlyList<PokemonListItem> all)
    {
        var keepSuffixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "alola", "galar", "hisui", "paldea"
        };

        return all.Where(p =>
        {
            if (!p.Name.Contains('-'))
            {
                return true;
            }

            if (p.Name.Contains("mega", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return keepSuffixes.Contains(
                p.Name.Split('-')[^1]);
        }).ToList();
    }

    [RelayCommand]
    private async Task GuessAsync()
    {
        if (IsRevealed || CurrentPokemon is null || string.IsNullOrWhiteSpace(GuessText))
        {
            return;
        }

        if (string.Equals(GuessText.Trim(), CurrentPokemon.Name, StringComparison.OrdinalIgnoreCase))
        {
            IsRevealed = true;
            Streak++;
        }
        else
        {
            AttemptsLeft--;

            if (AttemptsLeft <= 0)
            {
                IsRevealed = true;
                Streak = 0;
            }
        }

        if (IsRevealed)
        {
            await Task.Delay(1800);
            await LoadRandomPokemonAsync();
        }
    }

    [RelayCommand]
    private async Task NextPokemonAsync()
    {
        await LoadRandomPokemonAsync();
    }

    [RelayCommand]
    private async Task SkipAsync()
    {
        Streak = 0;
        await LoadRandomPokemonAsync();
    }
}
