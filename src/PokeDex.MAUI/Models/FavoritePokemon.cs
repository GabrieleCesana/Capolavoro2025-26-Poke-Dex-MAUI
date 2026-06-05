using SQLite;

namespace PokeDex.MAUI.Models;

[Table("FavoritePokemon")]
public class FavoritePokemon
{
    [PrimaryKey]
    public int PokemonId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string SpriteUrl { get; set; } = string.Empty;
    public string PrimaryType { get; set; } = string.Empty;
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}
