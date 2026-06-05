using System.Text.Json.Serialization;

namespace PokeDex.MAUI.Models;

public class PokemonDetailApiResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("sprites")]
    public PokeApiSprites Sprites { get; set; } = new();

    [JsonPropertyName("types")]
    public List<PokeApiTypeSlot> Types { get; set; } = new();

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("stats")]
    public List<PokeApiStatSlot> Stats { get; set; } = new();

    [JsonPropertyName("moves")]
    public List<PokeApiMoveSlot> Moves { get; set; } = new();

    [JsonPropertyName("abilities")]
    public List<PokeApiAbilitySlot> Abilities { get; set; } = new();
}

public class PokeApiAbilitySlot
{
    [JsonPropertyName("ability")]
    public PokeApiNamedUrl Ability { get; set; } = new();

    [JsonPropertyName("is_hidden")]
    public bool IsHidden { get; set; }
}

public class PokeApiMoveSlot
{
    [JsonPropertyName("move")]
    public PokeApiMoveRef Move { get; set; } = new();
}

public class PokeApiMoveRef
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public class PokeApiSprites
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }

    [JsonPropertyName("front_shiny")]
    public string? FrontShiny { get; set; }

    [JsonPropertyName("other")]
    public PokeApiOtherSprites? Other { get; set; }

    public string BestSpriteUrl => Other?.OfficialArtwork?.FrontDefault
        ?? FrontDefault
        ?? string.Empty;

    public string? BestShinySpriteUrl => Other?.OfficialArtwork?.FrontShiny
        ?? FrontShiny;
}

public class PokeApiOtherSprites
{
    [JsonPropertyName("official-artwork")]
    public PokeApiOfficialArtwork? OfficialArtwork { get; set; }
}

public class PokeApiOfficialArtwork
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }

    [JsonPropertyName("front_shiny")]
    public string? FrontShiny { get; set; }
}

public class PokeApiTypeSlot
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }

    [JsonPropertyName("type")]
    public PokeApiType Type { get; set; } = new();
}

public class PokeApiType
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokeApiStatSlot
{
    [JsonPropertyName("base_stat")]
    public int BaseStat { get; set; }

    [JsonPropertyName("stat")]
    public PokeApiStat Stat { get; set; } = new();
}

public class PokeApiStat
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SpriteUrl { get; set; } = string.Empty;
    public string? ShinySpriteUrl { get; set; }
    public List<string> Types { get; set; } = new();
    public double WeightKg { get; set; }
    public double HeightM { get; set; }
    public List<StatDto> Stats { get; set; } = new();
    public List<int> MoveIds { get; set; } = new();
    public List<PokeApiAbilitySlot> AbilitySlots { get; set; } = new();
    public string Description { get; set; } = string.Empty;

    public static PokemonDetailDto FromApiResponse(PokemonDetailApiResponse api)
    {
        var stats = api.Stats.Select(s => new StatDto
        {
            Name = s.Stat.Name,
            BaseValue = s.BaseStat,
            AbbreviatedName = StatNameMapper.GetAbbreviatedName(s.Stat.Name)
        }).ToList();

        var types = api.Types
            .OrderBy(t => t.Slot)
            .Select(t => t.Type.Name)
            .ToList();

        return new PokemonDetailDto
        {
            Id = api.Id,
            Name = api.Name,
            SpriteUrl = api.Sprites.BestSpriteUrl,
            ShinySpriteUrl = api.Sprites.BestShinySpriteUrl,
            Types = types,
            WeightKg = api.Weight / 10.0,
            HeightM = api.Height / 10.0,
            Stats = stats,
            MoveIds = api.Moves
                .Select(m => ExtractIdFromUrl(m.Move.Url))
                .Where(id => id > 0)
                .Distinct()
                .Take(20)
                .ToList(),
            AbilitySlots = api.Abilities.ToList()
        };
    }

    private static int ExtractIdFromUrl(string url)
    {
        var trimmed = url.TrimEnd('/');
        var lastSlash = trimmed.LastIndexOf('/');
        var idSegment = trimmed.Substring(lastSlash + 1);
        return int.TryParse(idSegment, out var id) ? id : 0;
    }
}

public class StatDto
{
    public string Name { get; set; } = string.Empty;
    public int BaseValue { get; set; }
    public string AbbreviatedName { get; set; } = string.Empty;
}

internal static class StatNameMapper
{
    public static string GetAbbreviatedName(string statName) => statName switch
    {
        "hp" => "HP",
        "attack" => "ATK",
        "defense" => "DEF",
        "special-attack" => "SPA",
        "special-defense" => "SPD",
        "speed" => "SPE",
        _ => statName.ToUpperInvariant()
    };
}
