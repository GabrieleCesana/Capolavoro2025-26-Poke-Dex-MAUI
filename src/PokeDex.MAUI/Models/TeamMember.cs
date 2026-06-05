using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace PokeDex.MAUI.Models;

[Table("TeamMember")]
public class TeamMember
{
    [PrimaryKey]
    public int Slot { get; set; }

    public int PokemonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SpriteUrl { get; set; } = string.Empty;
    public string PrimaryType { get; set; } = string.Empty;
    public string Types { get; set; } = string.Empty;
}

public partial class TeamSlot : ObservableObject
{
    public int Slot { get; set; }
    public int PokemonId { get; set; }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string spriteUrl = string.Empty;

    [ObservableProperty]
    private string primaryType = string.Empty;

    [ObservableProperty]
    private bool isOccupied;

    [ObservableProperty]
    private bool isEmpty = true;

    [ObservableProperty]
    private List<string> types = new();
}
