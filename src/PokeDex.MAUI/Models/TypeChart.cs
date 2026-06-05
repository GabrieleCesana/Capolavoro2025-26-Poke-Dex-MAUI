namespace PokeDex.MAUI.Models;

public static class TypeChart
{
    private static readonly Dictionary<string, string[]> DoubleDamageFrom = new()
    {
        ["normal"] = ["fighting"],
        ["fire"] = ["water", "ground", "rock"],
        ["water"] = ["electric", "grass"],
        ["electric"] = ["ground"],
        ["grass"] = ["flying", "poison", "bug", "fire", "ice"],
        ["ice"] = ["fighting", "rock", "steel", "fire"],
        ["fighting"] = ["flying", "psychic", "fairy"],
        ["poison"] = ["ground", "psychic"],
        ["ground"] = ["water", "grass", "ice"],
        ["flying"] = ["electric", "ice", "rock"],
        ["psychic"] = ["bug", "ghost", "dark"],
        ["bug"] = ["flying", "rock", "fire"],
        ["rock"] = ["water", "grass", "fighting", "ground", "steel"],
        ["ghost"] = ["ghost", "dark"],
        ["dragon"] = ["ice", "dragon", "fairy"],
        ["dark"] = ["fighting", "bug", "fairy"],
        ["steel"] = ["fighting", "ground", "fire"],
        ["fairy"] = ["poison", "steel"]
    };

    private static readonly Dictionary<string, string[]> HalfDamageFrom = new()
    {
        ["normal"] = [],
        ["fire"] = ["fire", "grass", "ice", "bug", "steel", "fairy"],
        ["water"] = ["fire", "water", "ice", "steel"],
        ["electric"] = ["electric", "flying", "steel"],
        ["grass"] = ["water", "electric", "grass", "ground"],
        ["ice"] = ["ice"],
        ["fighting"] = ["bug", "rock", "dark"],
        ["poison"] = ["grass", "fighting", "poison", "bug", "fairy"],
        ["ground"] = ["poison", "rock"],
        ["flying"] = ["grass", "fighting", "bug"],
        ["psychic"] = ["fighting", "psychic"],
        ["bug"] = ["grass", "fighting", "ground"],
        ["rock"] = ["normal", "flying", "poison", "fire"],
        ["ghost"] = ["poison", "bug"],
        ["dragon"] = ["fire", "water", "electric", "grass"],
        ["dark"] = ["ghost", "dark"],
        ["steel"] = ["normal", "flying", "rock", "bug", "steel", "grass", "psychic", "ice", "dragon", "fairy"],
        ["fairy"] = ["fighting", "bug", "dark"]
    };

    private static readonly Dictionary<string, string[]> NoDamageFrom = new()
    {
        ["normal"] = ["ghost"],
        ["electric"] = [],
        ["fighting"] = [],
        ["poison"] = [],
        ["ground"] = ["electric"],
        ["flying"] = ["ground"],
        ["psychic"] = [],
        ["bug"] = [],
        ["rock"] = [],
        ["ghost"] = ["normal", "fighting"],
        ["dragon"] = [],
        ["dark"] = ["psychic"],
        ["steel"] = ["poison"],
        ["fairy"] = ["dragon"],
        ["fire"] = [],
        ["water"] = [],
        ["grass"] = [],
        ["ice"] = []
    };

    public static readonly string[] AllTypes =
    [
        "normal", "fire", "water", "electric", "grass", "ice",
        "fighting", "poison", "ground", "flying", "psychic", "bug",
        "rock", "ghost", "dragon", "dark", "steel", "fairy"
    ];

    public static (List<string> Weaknesses, List<string> Resistances) GetEffectiveness(List<string> defendingTypes)
    {
        var weaknesses = new HashSet<string>();
        var resistances = new HashSet<string>();

        foreach (var atkType in AllTypes)
        {
            double multiplier = 1.0;
            foreach (var defType in defendingTypes)
            {
                if (NoDamageFrom.TryGetValue(defType, out var noDmg) && noDmg.Contains(atkType))
                    multiplier *= 0.0;
                else if (DoubleDamageFrom.TryGetValue(defType, out var dblDmg) && dblDmg.Contains(atkType))
                    multiplier *= 2.0;
                else if (HalfDamageFrom.TryGetValue(defType, out var halfDmg) && halfDmg.Contains(atkType))
                    multiplier *= 0.5;
            }

            if (multiplier > 1.0) weaknesses.Add(atkType);
            else if (multiplier < 1.0 && multiplier >= 0) resistances.Add(atkType);
        }

        return (
            weaknesses.OrderBy(t => t).ToList(),
            resistances.OrderBy(t => t).ToList()
        );
    }
}
