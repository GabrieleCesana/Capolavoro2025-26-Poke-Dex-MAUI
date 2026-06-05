using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class TrainerProfileViewModel : ObservableObject
{
    private const string NameKey = "trainer_name";
    private const string PokemonNameKey = "trainer_pokemon";
    private const string InstallDateKey = "install_date";
    private const string BestStreakKey = "best_streak";

    private readonly IPokemonService pokemonService;

    [ObservableProperty]
    private string trainerName = string.Empty;

    [ObservableProperty]
    private string pokemonName = string.Empty;

    [ObservableProperty]
    private string profileSpriteUrl = string.Empty;

    [ObservableProperty]
    private string installDate = string.Empty;

    [ObservableProperty]
    private int bestStreak;

    public ObservableCollection<string> Suggestions { get; } = new();
    private IReadOnlyList<PokemonListItem>? allPokemon;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public TrainerProfileViewModel(IPokemonService pokemonService)
    {
        this.pokemonService = pokemonService;
        LoadProfile();
    }

    private void LoadProfile()
    {
        TrainerName = Preferences.Get(NameKey, string.Empty);
        PokemonName = Preferences.Get(PokemonNameKey, string.Empty);

        if (!Preferences.ContainsKey(InstallDateKey))
        {
            Preferences.Set(InstallDateKey, DateTime.Now.ToString("dd/MM/yyyy"));
        }

        InstallDate = Preferences.Get(InstallDateKey, string.Empty);
        BestStreak = Preferences.Get(BestStreakKey, 0);

        if (!string.IsNullOrWhiteSpace(PokemonName))
        {
            _ = FetchProfileSpriteAsync(PokemonName);
        }
    }

    partial void OnTrainerNameChanged(string value)
    {
        Preferences.Set(NameKey, value);
    }

    partial void OnPokemonNameChanged(string value)
    {
        Preferences.Set(PokemonNameKey, value);
        UpdateSuggestions(value);

        if (!string.IsNullOrWhiteSpace(value))
        {
            _ = FetchProfileSpriteAsync(value);
        }
    }

    private async void UpdateSuggestions(string input)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length < 2)
        {
            Suggestions.Clear();
            return;
        }

        if (allPokemon is null)
        {
            try
            {
                allPokemon = await pokemonService.SearchPokemonAsync(string.Empty);
            }
            catch
            {
                return;
            }
        }

        var matches = allPokemon
            .Where(p => p.Name.StartsWith(input, StringComparison.OrdinalIgnoreCase))
            .Take(6)
            .Select(p => p.Name)
            .ToList();

        Suggestions.Clear();
        foreach (var name in matches)
        {
            Suggestions.Add(name);
        }
    }

    [RelayCommand]
    private void SelectSuggestion(string name)
    {
        PokemonName = name;
        Suggestions.Clear();
    }

    [RelayCommand]
    private async Task SetPokemonAsync()
    {
        if (string.IsNullOrWhiteSpace(PokemonName))
        {
            return;
        }

        await FetchProfileSpriteAsync(PokemonName);
    }

    private async Task FetchProfileSpriteAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ProfileSpriteUrl = string.Empty;
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var results = await pokemonService.SearchPokemonAsync(name.Trim());

            if (results.Count == 0)
            {
                ErrorMessage = "Pokémon not found.";
                ProfileSpriteUrl = string.Empty;
                return;
            }

            var match = results.FirstOrDefault(p =>
                string.Equals(p.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? results[0];

            var detail = await pokemonService.GetPokemonDetailAsync(match.Id);
            ProfileSpriteUrl = detail.SpriteUrl;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
        }
        catch (Exception)
        {
            ErrorMessage = "Error loading Pokémon.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
