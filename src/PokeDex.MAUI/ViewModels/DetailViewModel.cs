using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Converters;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;
using PokeDex.MAUI.Views;

namespace PokeDex.MAUI.ViewModels;

public partial class DetailViewModel : ObservableObject, IQueryAttributable
{
    private const int MaxMoves = 20;
    private readonly IPokemonService pokemonService;
    private readonly IDatabaseService databaseService;

    private int pokemonId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplaySpriteUrl))]
    private PokemonDetailDto? pokemon;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    [ObservableProperty]
    private bool hasData;

    [ObservableProperty]
    private bool isFavorite;

    [ObservableProperty]
    private bool isInTeam;

    [ObservableProperty]
    private bool isMovesExpanded;

    [ObservableProperty]
    private bool isMovesLoading;

    [ObservableProperty]
    private bool isAbilitiesExpanded;

    [ObservableProperty]
    private bool isAbilitiesLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplaySpriteUrl))]
    private bool isShiny;

    public string DisplaySpriteUrl =>
        IsShiny && !string.IsNullOrWhiteSpace(Pokemon?.ShinySpriteUrl)
            ? Pokemon.ShinySpriteUrl
            : Pokemon?.SpriteUrl ?? string.Empty;

    public ObservableCollection<PokemonMoveDto> Moves { get; } = new();
    public ObservableCollection<AbilityDto> Abilities { get; } = new();

    public StatRadarDrawable StatRadar { get; } = new();

    public ObservableCollection<EvolutionStageDto> Evolutions { get; } = new();

    public ObservableCollection<string> Weaknesses { get; } = new();
    public ObservableCollection<string> Resistances { get; } = new();

    public bool HasEvolutions => Evolutions.Count > 0;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public DetailViewModel(IPokemonService pokemonService, IDatabaseService databaseService)
    {
        this.pokemonService = pokemonService;
        this.databaseService = databaseService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("pokemonId", out var value) && int.TryParse(value?.ToString(), out var id))
        {
            pokemonId = id;
            LoadCommand.Execute(null);
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy || pokemonId <= 0)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        HasData = false;

        try
        {
            var detail = await pokemonService.GetPokemonDetailAsync(pokemonId);

            Pokemon = detail;
            HasData = true;
            IsMovesExpanded = false;
            Moves.Clear();
            Abilities.Clear();
            Evolutions.Clear();

            UpdateStatRadar();

            await CheckFavoriteStatusAsync();

            _ = CheckTeamStatusAsync();

            _ = LoadEvolutionsAsync();
            _ = LoadDescriptionAsync();
            _ = LoadTypeEffectivenessAsync();
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to reach the server.";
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

    [RelayCommand]
    private void ToggleMoves()
    {
        IsMovesExpanded = !IsMovesExpanded;

        if (IsMovesExpanded && Moves.Count == 0 && Pokemon?.MoveIds.Count > 0)
        {
            LoadMovesCommand.Execute(null);
        }
    }

    [RelayCommand]
    private void ToggleShiny()
    {
        if (string.IsNullOrWhiteSpace(Pokemon?.ShinySpriteUrl))
        {
            return;
        }

        IsShiny = !IsShiny;
        OnPropertyChanged(nameof(DisplaySpriteUrl));

        foreach (var evo in Evolutions)
        {
            evo.DisplaySpriteUrl = IsShiny ? evo.ShinySpriteUrl : evo.SpriteUrl;
        }
    }

    [RelayCommand]
    private void ToggleAbilities()
    {
        IsAbilitiesExpanded = !IsAbilitiesExpanded;

        if (IsAbilitiesExpanded && Abilities.Count == 0 && Pokemon?.AbilitySlots.Count > 0)
        {
            LoadAbilitiesCommand.Execute(null);
        }
    }

    [RelayCommand]
    private async Task LoadAbilitiesAsync()
    {
        if (IsAbilitiesLoading || Pokemon is null || Pokemon.AbilitySlots.Count == 0)
        {
            return;
        }

        IsAbilitiesLoading = true;

        try
        {
            var abilities = await pokemonService.GetAbilityDetailsAsync(Pokemon.AbilitySlots);

            Abilities.Clear();
            foreach (var ability in abilities)
            {
                Abilities.Add(ability);
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to load abilities.";
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed ability data.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Ability request timed out.";
        }
        finally
        {
            IsAbilitiesLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoadMovesAsync()
    {
        if (IsMovesLoading || Pokemon is null || Pokemon.MoveIds.Count == 0)
        {
            return;
        }

        IsMovesLoading = true;

        try
        {
            var moveIds = Pokemon.MoveIds.Take(MaxMoves).ToList();
            var moves = await pokemonService.GetMoveDetailsAsync(moveIds);

            Moves.Clear();
            foreach (var move in moves.OrderBy(m => m.Name))
            {
                Moves.Add(move);
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Unable to load moves.";
        }
        catch (JsonException)
        {
            ErrorMessage = "Received malformed move data.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Move request timed out.";
        }
        finally
        {
            IsMovesLoading = false;
        }
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        try
        {
            if (IsFavorite)
            {
                await databaseService.RemoveFavoriteAsync(Pokemon.Id);
                IsFavorite = false;
            }
            else
            {
                var primaryType = Pokemon.Types.FirstOrDefault() ?? "unknown";
                var favorite = new FavoritePokemon
                {
                    PokemonId = Pokemon.Id,
                    Name = Pokemon.Name,
                    SpriteUrl = Pokemon.SpriteUrl,
                    PrimaryType = primaryType,
                    DateAdded = DateTime.UtcNow
                };
                await databaseService.AddFavoriteAsync(favorite);
                IsFavorite = true;
            }
        }
        catch (Exception)
        {
            ErrorMessage = "Unable to update favorites.";
        }
    }

    [RelayCommand]
    private async Task ToggleTeamAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        try
        {
            if (IsInTeam)
            {
                var members = await databaseService.GetTeamAsync();
                var member = members.FirstOrDefault(m => m.PokemonId == Pokemon.Id);
                if (member is not null)
                {
                    await databaseService.RemoveFromTeamAsync(member.Slot);
                }

                IsInTeam = false;
            }
            else
            {
                var nextSlot = await databaseService.GetNextFreeSlotAsync();
                if (nextSlot < 0)
                {
                    return;
                }

                var primaryType = Pokemon.Types.FirstOrDefault() ?? "unknown";
                var member = new TeamMember
                {
                    Slot = nextSlot,
                    PokemonId = Pokemon.Id,
                    Name = Pokemon.Name,
                    SpriteUrl = Pokemon.SpriteUrl,
                    PrimaryType = primaryType
                };
                await databaseService.AddToTeamAsync(member);
                IsInTeam = true;
            }
        }
        catch (Exception)
        {
            ErrorMessage = "Unable to update team.";
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private async Task LoadEvolutionsAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        try
        {
            var stages = await pokemonService.GetEvolutionStagesAsync(Pokemon.Id);

            Evolutions.Clear();
            foreach (var stage in stages)
            {
                Evolutions.Add(stage);
            }

            OnPropertyChanged(nameof(HasEvolutions));
        }
        catch
        {
        }
    }

    private async Task LoadDescriptionAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        try
        {
            var description = await pokemonService.GetPokemonDescriptionAsync(Pokemon.Id);
            if (!string.IsNullOrWhiteSpace(description))
            {
                Pokemon.Description = description;
                OnPropertyChanged(nameof(Pokemon));
            }
        }
        catch
        {
        }
    }

    private async Task LoadTypeEffectivenessAsync()
    {
        if (Pokemon is null || Pokemon.Types.Count == 0)
        {
            return;
        }

        try
        {
            var result = await pokemonService.GetTypeEffectivenessAsync(Pokemon.Types);

            Weaknesses.Clear();
            foreach (var w in result.Weaknesses)
            {
                Weaknesses.Add(w);
            }

            Resistances.Clear();
            foreach (var r in result.Resistances)
            {
                Resistances.Add(r);
            }
        }
        catch
        {
        }
    }

    private async Task CheckFavoriteStatusAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        await databaseService.InitializeAsync();
        IsFavorite = await databaseService.IsFavoriteAsync(Pokemon.Id);
    }

    private async Task CheckTeamStatusAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        await databaseService.InitializeAsync();
        IsInTeam = await databaseService.IsInTeamAsync(Pokemon.Id);
    }

    public async Task RefreshStatusAsync()
    {
        if (Pokemon is null)
        {
            return;
        }

        await databaseService.InitializeAsync();
        IsFavorite = await databaseService.IsFavoriteAsync(Pokemon.Id);
        IsInTeam = await databaseService.IsInTeamAsync(Pokemon.Id);
    }

    private void UpdateStatRadar()
    {
        if (Pokemon is null)
        {
            return;
        }

        var converter = new TypeColorConverter();
        var primaryType = Pokemon.Types.FirstOrDefault() ?? "normal";
        var color = (Color)converter.Convert(primaryType, typeof(Color), null!, System.Globalization.CultureInfo.InvariantCulture);

        StatRadar.Stats = Pokemon.Stats;
        StatRadar.FillColor = color;
    }
}
