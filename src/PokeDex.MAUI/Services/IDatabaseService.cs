using PokeDex.MAUI.Models;

namespace PokeDex.MAUI.Services;

public interface IDatabaseService
{
    Task InitializeAsync();
    Task<List<FavoritePokemon>> GetFavoritesAsync();
    Task<bool> IsFavoriteAsync(int pokemonId);
    Task AddFavoriteAsync(FavoritePokemon favorite);
    Task RemoveFavoriteAsync(int pokemonId);
    Task<List<TeamMember>> GetTeamAsync();
    Task<bool> IsInTeamAsync(int pokemonId);
    Task AddToTeamAsync(TeamMember member);
    Task RemoveFromTeamAsync(int slot);
    Task<int> GetNextFreeSlotAsync();
}
