using System.Text.Json.Serialization;

namespace PokeDex.MAUI.Models;

public class PokeApiMoveDetailResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public PokeApiType Type { get; set; } = new();

    [JsonPropertyName("power")]
    public int? Power { get; set; }

    [JsonPropertyName("pp")]
    public int Pp { get; set; }

    [JsonPropertyName("effect_entries")]
    public List<PokeApiEffectEntry> EffectEntries { get; set; } = new();
}

public class PokeApiEffectEntry
{
    [JsonPropertyName("effect")]
    public string Effect { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public PokeApiLanguage Language { get; set; } = new();
}

public class PokeApiLanguage
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonMoveDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Pp { get; set; }
    public int? Power { get; set; }
    public string Description { get; set; } = string.Empty;

    public string PowerDisplay => Power.HasValue ? Power.Value.ToString() : "\u2014";
    public string PpDisplay => Pp > 0 ? Pp.ToString() : "\u2014";

    public static PokemonMoveDto FromApiResponse(PokeApiMoveDetailResponse api)
    {
        var description = api.EffectEntries
            .FirstOrDefault(e => string.Equals(e.Language.Name, "en", StringComparison.OrdinalIgnoreCase))
            ?.Effect
            ?.Replace('\n', ' ')
            .Replace('\f', ' ')
            ?? string.Empty;

        return new PokemonMoveDto
        {
            Name = api.Name,
            Type = api.Type.Name,
            Pp = api.Pp,
            Power = api.Power,
            Description = description
        };
    }
}
