using PokeDex.MAUI.Models;

namespace PokeDex.MAUI.Services;

public interface IPokemonService
{
    Task<PaginationResult> GetPokemonListAsync(int offset = 0, int limit = 20, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PokemonListItem>> SearchPokemonAsync(string query, CancellationToken cancellationToken = default);
    Task<PokemonDetailDto> GetPokemonDetailAsync(int id, CancellationToken cancellationToken = default);
    Task<List<PokemonMoveDto>> GetMoveDetailsAsync(IReadOnlyList<int> moveIds, CancellationToken cancellationToken = default);
    Task<List<EvolutionStageDto>> GetEvolutionStagesAsync(int pokemonId, CancellationToken cancellationToken = default);
    Task<string?> GetPokemonDescriptionAsync(int pokemonId, CancellationToken cancellationToken = default);
    Task<TypeEffectivenessDto> GetTypeEffectivenessAsync(List<string> types, CancellationToken cancellationToken = default);
    Task<List<AbilityDto>> GetAbilityDetailsAsync(IReadOnlyList<PokeApiAbilitySlot> slots, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PokemonListItem>> GetPokemonByTypeAsync(string type, CancellationToken cancellationToken = default);
}

public class PaginationResult
{
    public IReadOnlyList<PokemonListItem> Items { get; }
    public bool HasMorePages { get; }

    public PaginationResult(IReadOnlyList<PokemonListItem> items, bool hasMorePages)
    {
        Items = items;
        HasMorePages = hasMorePages;
    }
}
