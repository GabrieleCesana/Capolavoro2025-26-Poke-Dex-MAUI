using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class FavoritesViewModel : ObservableObject
{
    private readonly IDatabaseService databaseService;

    public ObservableCollection<FavoritePokemonListItem> Favorites { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasData;

    [ObservableProperty]
    private bool isEmptyState;

    public FavoritesViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            await databaseService.InitializeAsync();
            var favorites = await databaseService.GetFavoritesAsync();

            Favorites.Clear();
            foreach (var fav in favorites)
            {
                Favorites.Add(FavoritePokemonListItem.FromEntity(fav));
            }

            HasData = Favorites.Count > 0;
            IsEmptyState = Favorites.Count == 0;
        }
        catch (Exception)
        {
            HasData = false;
            IsEmptyState = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RemoveFavoriteAsync(FavoritePokemonListItem item)
    {
        if (item is null)
        {
            return;
        }

        await databaseService.RemoveFavoriteAsync(item.PokemonId);
        Favorites.Remove(item);

        HasData = Favorites.Count > 0;
        IsEmptyState = Favorites.Count == 0;
    }

    [RelayCommand]
    private async Task OpenDetailAsync(FavoritePokemonListItem item)
    {
        if (item is null)
        {
            return;
        }

        await Shell.Current.GoToAsync($"detail?pokemonId={item.PokemonId}");
    }
}

public partial class FavoritePokemonListItem : ObservableObject
{
    public int PokemonId { get; set; }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string spriteUrl = string.Empty;

    public string PrimaryType { get; set; } = string.Empty;

    public static FavoritePokemonListItem FromEntity(FavoritePokemon entity)
    {
        return new FavoritePokemonListItem
        {
            PokemonId = entity.PokemonId,
            Name = entity.Name,
            SpriteUrl = entity.SpriteUrl,
            PrimaryType = entity.PrimaryType
        };
    }
}
