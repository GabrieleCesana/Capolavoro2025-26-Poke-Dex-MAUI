using System.Text.Json.Serialization;

namespace PokeDex.MAUI.Models;

public class PokeApiAbilityDetailResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("effect_entries")]
    public List<PokeApiEffectEntry> EffectEntries { get; set; } = new();
}

public class AbilityDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsHidden { get; set; }

    public static AbilityDto FromApiResponse(PokeApiAbilityDetailResponse api, bool isHidden)
    {
        var description = api.EffectEntries
            .FirstOrDefault(e => string.Equals(e.Language.Name, "en", StringComparison.OrdinalIgnoreCase))
            ?.Effect
            ?.Replace('\n', ' ')
            .Replace('\f', ' ')
            ?? string.Empty;

        return new AbilityDto
        {
            Name = api.Name,
            Description = description,
            IsHidden = isHidden
        };
    }
}
