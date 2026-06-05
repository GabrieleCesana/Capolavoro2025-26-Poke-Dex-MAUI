using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PokeDex.MAUI.Models;

public class PokeApiSpeciesResponse
{
    [JsonPropertyName("evolution_chain")]
    public PokeApiNamedUrl EvolutionChain { get; set; } = new();

    [JsonPropertyName("flavor_text_entries")]
    public List<PokeApiFlavorTextEntry> FlavorTextEntries { get; set; } = new();

    [JsonPropertyName("varieties")]
    public List<PokeApiVariety> Varieties { get; set; } = new();
}

public class PokeApiVariety
{
    [JsonPropertyName("pokemon")]
    public PokeApiNamedUrl Pokemon { get; set; } = new();

    [JsonPropertyName("is_default")]
    public bool IsDefault { get; set; }
}

public class PokeApiFlavorTextEntry
{
    [JsonPropertyName("flavor_text")]
    public string FlavorText { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public PokeApiLanguage Language { get; set; } = new();
}

public class PokeApiEvolutionChainResponse
{
    [JsonPropertyName("chain")]
    public PokeApiChainLink Chain { get; set; } = new();
}

public class PokeApiChainLink
{
    [JsonPropertyName("species")]
    public PokeApiNamedUrl Species { get; set; } = new();

    [JsonPropertyName("evolves_to")]
    public List<PokeApiChainLink> EvolvesTo { get; set; } = new();
}

public class PokeApiNamedUrl
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public partial class EvolutionStageDto : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SpriteUrl { get; set; } = string.Empty;
    public string ShinySpriteUrl { get; set; } = string.Empty;

    [ObservableProperty]
    private string displaySpriteUrl = string.Empty;

    public bool IsMega { get; set; }

    public static EvolutionStageDto FromSpecies(PokeApiNamedUrl species)
    {
        var id = ExtractIdFromUrl(species.Url);
        var spriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png";
        var shinySpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/shiny/{id}.png";
        return new EvolutionStageDto
        {
            Id = id,
            Name = species.Name,
            SpriteUrl = spriteUrl,
            ShinySpriteUrl = shinySpriteUrl,
            DisplaySpriteUrl = spriteUrl
        };
    }

    public static int ExtractIdFromUrl(string url)
    {
        var trimmed = url.TrimEnd('/');
        var lastSlash = trimmed.LastIndexOf('/');
        var idSegment = trimmed.Substring(lastSlash + 1);
        return int.TryParse(idSegment, out var id) ? id : 0;
    }
}
