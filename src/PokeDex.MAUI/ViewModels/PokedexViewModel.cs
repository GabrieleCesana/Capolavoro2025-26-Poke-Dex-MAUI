using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class PokedexViewModel : ObservableObject
{
    private const int PageSize = 20;
    private readonly IPokemonService pokemonService;

    private int currentOffset;
    private bool hasMorePages = true;
    private bool isSearchMode;

    private static readonly string[] AllTypes =
    [
        "normal", "fire", "water", "electric", "grass", "ice",
        "fighting", "poison", "ground", "flying", "psychic", "bug",
        "rock", "ghost", "dragon", "dark", "steel", "fairy"
    ];

    public ObservableCollection<PokemonListItem> Pokemon { get; } = new();

    public string[] Types { get; } = AllTypes;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    [ObservableProperty]
    private bool hasData;

    [ObservableProperty]
    private bool isEmptyState;

    [ObservableProperty]
    private string searchQuery = string.Empty;

    partial void OnSearchQueryChanged(string value)
    {
        if (isSearchMode && string.IsNullOrWhiteSpace(value))
        {
            _ = LoadAsync();
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public PokedexViewModel(IPokemonService pokemonService)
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

        isSearchMode = false;
        SelectedTypeFilter = string.Empty;
        IsBusy = true;
        ErrorMessage = null;
        currentOffset = 0;
        hasMorePages = true;

        try
        {
            var result = await pokemonService.GetPokemonListAsync(
                offset: 0,
                limit: PageSize);

            Pokemon.Clear();
            foreach (var item in result.Items)
            {
                Pokemon.Add(item);
            }

            currentOffset = Pokemon.Count;
            hasMorePages = result.HasMorePages;

            HasData = Pokemon.Count > 0;
            IsEmptyState = Pokemon.Count == 0;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed data from the service.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
            HasData = false;
            IsEmptyState = false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        if (IsBusy || !hasMorePages || isSearchMode)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await pokemonService.GetPokemonListAsync(
                offset: currentOffset,
                limit: PageSize);

            foreach (var item in result.Items)
            {
                Pokemon.Add(item);
            }

            currentOffset = Pokemon.Count;
            hasMorePages = result.HasMorePages;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to load more Pokémon.";
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed data from the service.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [ObservableProperty]
    private bool isRefreshing;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if (!string.IsNullOrWhiteSpace(SelectedTypeFilter))
        {
            IsRefreshing = false;
            return;
        }

        IsRefreshing = true;
        await LoadAsync();
        IsRefreshing = false;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsTypeFilterActive))]
    private string selectedTypeFilter = string.Empty;

    public bool IsTypeFilterActive => !string.IsNullOrWhiteSpace(SelectedTypeFilter);

    [RelayCommand]
    private async Task FilterByTypeAsync(string type)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(type))
        {
            return;
        }

        if (type == SelectedTypeFilter)
        {
            SelectedTypeFilter = string.Empty;
            await LoadAsync();
            return;
        }

        SelectedTypeFilter = type;
        isSearchMode = true;
        SearchQuery = string.Empty;

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            var results = await pokemonService.GetPokemonByTypeAsync(type);

            Pokemon.Clear();
            foreach (var item in results)
            {
                Pokemon.Add(item);
            }

            HasData = Pokemon.Count > 0;
            IsEmptyState = Pokemon.Count == 0;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed data from the service.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
            HasData = false;
            IsEmptyState = false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [ObservableProperty]
    private PokemonListItem? selectedPokemon;

    partial void OnSelectedPokemonChanged(PokemonListItem? value)
    {
        if (value is null)
        {
            return;
        }

        var id = value.Id;
        SelectedPokemon = null;

        Shell.Current.GoToAsync($"detail?pokemonId={id}");
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            await LoadAsync();
            return;
        }

        isSearchMode = true;
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (int.TryParse(SearchQuery.Trim(), out var id))
            {
                await SearchByIdAsync(id);
            }
            else
            {
                await SearchByNameAsync(SearchQuery);
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed data from the service.";
            HasData = false;
            IsEmptyState = false;
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The request timed out.";
            HasData = false;
            IsEmptyState = false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchByIdAsync(int id)
    {
        if (id <= 0)
        {
            ErrorMessage = "Invalid Pokédex number.";
            Pokemon.Clear();
            HasData = false;
            IsEmptyState = false;
            return;
        }

        var all = await pokemonService.SearchPokemonAsync(string.Empty);

        if (id > all.Count)
        {
            ErrorMessage = $"Pokémon number {id} not found (max #{all.Count}).";
            Pokemon.Clear();
            HasData = false;
            IsEmptyState = false;
            return;
        }

        var match = all.FirstOrDefault(p => p.Id == id);
        Pokemon.Clear();
        if (match is not null)
        {
            Pokemon.Add(match);
        }

        HasData = Pokemon.Count > 0;
        IsEmptyState = Pokemon.Count == 0;
    }

    private async Task SearchByNameAsync(string query)
    {
        var results = await pokemonService.SearchPokemonAsync(query);

        Pokemon.Clear();
        foreach (var item in results)
        {
            Pokemon.Add(item);
        }

        HasData = Pokemon.Count > 0;
        IsEmptyState = Pokemon.Count == 0;
    }
}
