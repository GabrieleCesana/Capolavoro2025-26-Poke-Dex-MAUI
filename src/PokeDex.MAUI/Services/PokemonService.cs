using System.Text.Json;
using PokeDex.MAUI.Models;

namespace PokeDex.MAUI.Services;

public class PokemonService : IPokemonService
{
    private const string BaseUrl = "https://pokeapi.co/api/v2/pokemon";
    private const int FullListLimit = 1500;
    private const int MaxConcurrentFetches = 6;
    private readonly HttpClient httpClient;

    private List<PokemonListItem>? cachedFullList;
    private readonly Dictionary<int, List<string>> typeCache = new();
    private readonly Dictionary<string, List<PokemonListItem>> typeFilterCache = new();
    private bool isInitialTypeLoadDone;

    public PokemonService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<PaginationResult> GetPokemonListAsync(
        int offset = 0,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        var url = $"{BaseUrl}?offset={offset}&limit={limit}";

        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<PokeApiListResponse>(json)
            ?? throw new JsonException("Received null response from PokeAPI.");

        var items = new List<PokemonListItem>(apiResponse.Results.Count);
        foreach (var result in apiResponse.Results)
        {
            items.Add(PokemonListItem.FromApiResult(result));
        }

        var hasMorePages = !string.IsNullOrWhiteSpace(apiResponse.Next);

        _ = EnrichWithTypesAsync(items);

        return new PaginationResult(items, hasMorePages);
    }

    private async Task EnrichWithTypesAsync(List<PokemonListItem> items)
    {
        var toFetch = new List<PokemonListItem>();

        foreach (var item in items)
        {
            lock (typeCache)
            {
                if (typeCache.TryGetValue(item.Id, out var cachedTypes))
                {
                    item.Types = cachedTypes;
                    continue;
                }
            }
            toFetch.Add(item);
        }

        if (toFetch.Count == 0)
        {
            return;
        }

        try
        {
            for (var i = 0; i < toFetch.Count; i += MaxConcurrentFetches)
            {
                var batch = toFetch.Skip(i).Take(MaxConcurrentFetches).ToList();
                var tasks = batch.Select(FetchTypesAsync);
                var results = await Task.WhenAll(tasks);

                lock (typeCache)
                {
                    for (var j = 0; j < batch.Count; j++)
                    {
                        if (results[j] is not null)
                        {
                            typeCache[batch[j].Id] = results[j];
                            batch[j].Types = results[j];
                        }
                    }
                }
            }
        }
        catch
        {
        }
    }

    private async Task<List<string>?> FetchTypesAsync(PokemonListItem item)
    {
        try
        {
            var url = $"{BaseUrl}/{item.Id}";
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var detail = JsonSerializer.Deserialize<PokemonDetailApiResponse>(json);
            if (detail?.Types.Count > 0)
            {
                return detail.Types.OrderBy(t => t.Slot).Select(t => t.Type.Name).ToList();
            }
        }
        catch
        {
        }
        return null;
    }

    public async Task<IReadOnlyList<PokemonListItem>> SearchPokemonAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        if (cachedFullList is null)
        {
            await LoadFullListAsync(cancellationToken);
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            return cachedFullList ?? [];
        }

        var normalizedQuery = query.Replace("-", " ");
        var words = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var results = cachedFullList?
            .Where(p =>
            {
                var normalizedName = p.Name.Replace("-", " ");
                return words.All(w => normalizedName.Contains(w, StringComparison.OrdinalIgnoreCase));
            })
            .ToList();

        return results ?? [];
    }

    public async Task<PokemonDetailDto> GetPokemonDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var url = $"{BaseUrl}/{id}";

        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<PokemonDetailApiResponse>(json)
            ?? throw new JsonException("Received null response from PokeAPI.");

        return PokemonDetailDto.FromApiResponse(apiResponse);
    }

    private async Task LoadFullListAsync(CancellationToken cancellationToken)
    {
        var url = $"{BaseUrl}?limit={FullListLimit}";

        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<PokeApiListResponse>(json)
            ?? throw new JsonException("Received null response from PokeAPI.");

        cachedFullList = new List<PokemonListItem>(apiResponse.Results.Count);
        foreach (var result in apiResponse.Results)
        {
            cachedFullList.Add(PokemonListItem.FromApiResult(result));
        }
    }

    public async Task<List<PokemonMoveDto>> GetMoveDetailsAsync(
        IReadOnlyList<int> moveIds,
        CancellationToken cancellationToken = default)
    {
        var tasks = moveIds.Select(id => FetchMoveAsync(id, cancellationToken));
        var results = await System.Threading.Tasks.Task.WhenAll(tasks);
        return results.Where(r => r is not null).ToList()!;
    }

    private async Task<PokemonMoveDto?> FetchMoveAsync(int moveId, CancellationToken cancellationToken)
    {
        try
        {
            var url = $"https://pokeapi.co/api/v2/move/{moveId}";
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var apiResponse = JsonSerializer.Deserialize<PokeApiMoveDetailResponse>(json)
                ?? throw new JsonException("Received null response from PokeAPI.");

            return PokemonMoveDto.FromApiResponse(apiResponse);
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<EvolutionStageDto>> GetEvolutionStagesAsync(
        int pokemonId,
        CancellationToken cancellationToken = default)
    {
        var speciesUrl = $"https://pokeapi.co/api/v2/pokemon-species/{pokemonId}";

        var speciesResponse = await httpClient.GetAsync(speciesUrl, cancellationToken);
        speciesResponse.EnsureSuccessStatusCode();

        var speciesJson = await speciesResponse.Content.ReadAsStringAsync(cancellationToken);
        var species = JsonSerializer.Deserialize<PokeApiSpeciesResponse>(speciesJson)
            ?? throw new JsonException("Received null species response.");

        var chainResponse = await httpClient.GetAsync(species.EvolutionChain.Url, cancellationToken);
        chainResponse.EnsureSuccessStatusCode();

        var chainJson = await chainResponse.Content.ReadAsStringAsync(cancellationToken);
        var chain = JsonSerializer.Deserialize<PokeApiEvolutionChainResponse>(chainJson)
            ?? throw new JsonException("Received null evolution chain response.");

        var stages = new List<EvolutionStageDto>();
        FlattenChain(chain.Chain, stages);

        await AppendMegaFormsAsync(stages, cancellationToken);

        return stages;
    }

    private async Task AppendMegaFormsAsync(List<EvolutionStageDto> stages, CancellationToken ct)
    {
        if (stages.Count == 0) return;

        var finalStage = stages[^1];
        var megaStages = new List<EvolutionStageDto>();

        try
        {
            var url = $"https://pokeapi.co/api/v2/pokemon-species/{finalStage.Id}";
            var response = await httpClient.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(ct);
            var species = JsonSerializer.Deserialize<PokeApiSpeciesResponse>(json);

            if (species?.Varieties is not null)
            {
                foreach (var variety in species.Varieties)
                {
                    if (variety.IsDefault) continue;
                    if (!variety.Pokemon.Name.Contains("mega", StringComparison.OrdinalIgnoreCase)) continue;

                    var varietyId = EvolutionStageDto.ExtractIdFromUrl(variety.Pokemon.Url);
                    megaStages.Add(new EvolutionStageDto
                    {
                        Id = varietyId,
                        Name = variety.Pokemon.Name.Replace("-", " "),
                        SpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{varietyId}.png",
                        ShinySpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/shiny/{varietyId}.png",
                        DisplaySpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{varietyId}.png",
                        IsMega = true
                    });
                }
            }
        }
        catch
        {
        }

        var insertIndex = stages.Count;
        stages.InsertRange(insertIndex, megaStages);
    }

    private static void FlattenChain(PokeApiChainLink link, List<EvolutionStageDto> stages)
    {
        stages.Add(EvolutionStageDto.FromSpecies(link.Species));

        foreach (var evolution in link.EvolvesTo)
        {
            FlattenChain(evolution, stages);
        }
    }

    public async Task<string?> GetPokemonDescriptionAsync(
        int pokemonId,
        CancellationToken cancellationToken = default)
    {
        var url = $"https://pokeapi.co/api/v2/pokemon-species/{pokemonId}";

        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var species = JsonSerializer.Deserialize<PokeApiSpeciesResponse>(json);

        return species?.FlavorTextEntries
            .FirstOrDefault(e => string.Equals(e.Language.Name, "en", StringComparison.OrdinalIgnoreCase))
            ?.FlavorText
            ?.Replace('\n', ' ')
            .Replace('\f', ' ');
    }

    public async Task<TypeEffectivenessDto> GetTypeEffectivenessAsync(
        List<string> types,
        CancellationToken cancellationToken = default)
    {
        var allRelations = new List<TypeRelations>();
        foreach (var type in types)
        {
            var relations = await FetchTypeRelationsAsync(type, cancellationToken);
            if (relations is not null)
            {
                allRelations.Add(relations);
            }
        }

        var weaknesses = new HashSet<string>();
        var resistances = new HashSet<string>();

        foreach (var atkType in TypeRelations.AllTypes)
        {
            double multiplier = 1.0;
            foreach (var rel in allRelations)
            {
                multiplier *= rel.GetMultiplier(atkType);
            }

            if (multiplier > 1.0)
            {
                weaknesses.Add(atkType);
            }
            else if (multiplier < 1.0 && multiplier >= 0)
            {
                resistances.Add(atkType);
            }
        }

        return new TypeEffectivenessDto
        {
            Weaknesses = weaknesses.OrderBy(t => t).ToList(),
            Resistances = resistances.OrderBy(t => t).ToList()
        };
    }

    private async Task<TypeRelations?> FetchTypeRelationsAsync(string typeName, CancellationToken cancellationToken)
    {
        try
        {
            var url = $"https://pokeapi.co/api/v2/type/{typeName}";
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<TypeRelations>(json);
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<AbilityDto>> GetAbilityDetailsAsync(
        IReadOnlyList<PokeApiAbilitySlot> slots,
        CancellationToken cancellationToken = default)
    {
        var tasks = slots.Select(s => FetchAbilityAsync(s, cancellationToken));
        var results = await System.Threading.Tasks.Task.WhenAll(tasks);
        return results.Where(r => r is not null).ToList()!;
    }

    private async Task<AbilityDto?> FetchAbilityAsync(PokeApiAbilitySlot slot, CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.GetAsync(slot.Ability.Url, cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var apiResponse = JsonSerializer.Deserialize<PokeApiAbilityDetailResponse>(json)
                ?? throw new JsonException("Received null ability response.");
            return AbilityDto.FromApiResponse(apiResponse, slot.IsHidden);
        }
        catch
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<PokemonListItem>> GetPokemonByTypeAsync(
        string type,
        CancellationToken cancellationToken = default)
    {
        if (typeFilterCache.TryGetValue(type, out var cached))
        {
            return cached;
        }

        var url = $"https://pokeapi.co/api/v2/type/{type}";
        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var apiResponse = JsonSerializer.Deserialize<TypePokemonResponse>(json)
            ?? throw new JsonException("Received null type response.");

        var items = new List<PokemonListItem>();
        foreach (var entry in apiResponse.Pokemon)
        {
            var id = PokemonListItem.ExtractIdFromUrl(entry.Pokemon.Url);
            items.Add(new PokemonListItem
            {
                Id = id,
                Name = entry.Pokemon.Name,
                SpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png"
            });
        }

        var ordered = items.OrderBy(p => p.Id).ToList();
        typeFilterCache[type] = ordered;
        return ordered;
    }
}

internal class TypePokemonResponse
{
    [System.Text.Json.Serialization.JsonPropertyName("pokemon")]
    public List<TypePokemonEntry> Pokemon { get; set; } = new();
}

internal class TypePokemonEntry
{
    [System.Text.Json.Serialization.JsonPropertyName("pokemon")]
    public PokeApiNamedUrl Pokemon { get; set; } = new();
}

internal class TypeRelations
{
    public static readonly string[] AllTypes =
    [
        "normal", "fire", "water", "electric", "grass", "ice",
        "fighting", "poison", "ground", "flying", "psychic", "bug",
        "rock", "ghost", "dragon", "dark", "steel", "fairy"
    ];

    [System.Text.Json.Serialization.JsonPropertyName("damage_relations")]
    public PokeApiTypeRelations DamageRelations { get; set; } = new();

    public double GetMultiplier(string attackingType)
    {
        if (DamageRelations.NoDamageFrom?.Any(t => t.Name == attackingType) == true) return 0.0;
        if (DamageRelations.HalfDamageFrom?.Any(t => t.Name == attackingType) == true) return 0.5;
        if (DamageRelations.DoubleDamageFrom?.Any(t => t.Name == attackingType) == true) return 2.0;
        return 1.0;
    }
}

internal class PokeApiTypeRelations
{
    [System.Text.Json.Serialization.JsonPropertyName("double_damage_from")]
    public List<PokeApiType> DoubleDamageFrom { get; set; } = new();

    [System.Text.Json.Serialization.JsonPropertyName("half_damage_from")]
    public List<PokeApiType> HalfDamageFrom { get; set; } = new();

    [System.Text.Json.Serialization.JsonPropertyName("no_damage_from")]
    public List<PokeApiType> NoDamageFrom { get; set; } = new();
}
