using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PokeDex.MAUI.Models;

public partial class PokemonListItem : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SpriteUrl { get; set; } = string.Empty;

    [ObservableProperty]
    private List<string> types = new();

    public static PokemonListItem FromApiResult(PokeApiResult result)
    {
        var id = ExtractIdFromUrl(result.Url);
        return new PokemonListItem
        {
            Id = id,
            Name = result.Name,
            SpriteUrl = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png"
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

public class PokeApiResult
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public class PokeApiListResponse
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("results")]
    public List<PokeApiResult> Results { get; set; } = new();
}
