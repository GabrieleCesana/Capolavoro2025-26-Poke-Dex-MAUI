using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Models;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class TeamViewModel : ObservableObject
{
    private readonly IDatabaseService databaseService;
    private readonly IPokemonService pokemonService;

    public ObservableCollection<TeamSlot> Slots { get; } = new();
    public ObservableCollection<string> TeamWeaknesses { get; } = new();
    public ObservableCollection<string> TeamStrengths { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasTeam;

    [ObservableProperty]
    private bool isWeakExpanded = true;

    [ObservableProperty]
    private bool isStrengthExpanded = true;

    public TeamViewModel(IDatabaseService databaseService, IPokemonService pokemonService)
    {
        this.databaseService = databaseService;
        this.pokemonService = pokemonService;

        for (var i = 1; i <= 6; i++)
        {
            Slots.Add(new TeamSlot { Slot = i });
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            await databaseService.InitializeAsync();
            var members = await databaseService.GetTeamAsync();

            foreach (var slot in Slots)
            {
                slot.IsOccupied = false;
                slot.IsEmpty = true;
                slot.Name = string.Empty;
                slot.SpriteUrl = string.Empty;
                slot.PrimaryType = string.Empty;
            }

            foreach (var member in members)
            {
                var slot = Slots.FirstOrDefault(s => s.Slot == member.Slot);
                if (slot is not null)
                {
                    slot.PokemonId = member.PokemonId;
                    slot.Name = member.Name;
                    slot.SpriteUrl = member.SpriteUrl;
                    slot.PrimaryType = member.PrimaryType;

                    if (!string.IsNullOrWhiteSpace(member.Types))
                    {
                        slot.Types = member.Types.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
                    }
                    else if (!string.IsNullOrWhiteSpace(member.PrimaryType))
                    {
                        slot.Types = [member.PrimaryType];
                        _ = FetchAndUpdateTypesAsync(member.Slot, slot);
                    }

                    slot.IsOccupied = true;
                    slot.IsEmpty = false;
                }
            }

            HasTeam = members.Count > 0;
            LoadTeamEffectiveness(members);
        }
        catch (Exception)
        {
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task FetchAndUpdateTypesAsync(int slotNumber, TeamSlot slot)
    {
        try
        {
            var detail = await pokemonService.GetPokemonDetailAsync(slot.PokemonId);
            if (detail?.Types.Count > 0)
            {
                var allTypes = string.Join(",", detail.Types);
                slot.Types = detail.Types;
                slot.PrimaryType = detail.Types[0];

                var member = new TeamMember
                {
                    Slot = slotNumber,
                    PokemonId = slot.PokemonId,
                    Name = slot.Name,
                    SpriteUrl = slot.SpriteUrl,
                    PrimaryType = detail.Types[0],
                    Types = allTypes
                };
                await databaseService.AddToTeamAsync(member);
            }
        }
        catch
        {
        }
    }

    private void LoadTeamEffectiveness(List<TeamMember> members)
    {
        TeamWeaknesses.Clear();
        TeamStrengths.Clear();

        var knownTypes = new List<string>();
        foreach (var member in members)
        {
            if (!string.IsNullOrWhiteSpace(member.PrimaryType))
            {
                knownTypes.Add(member.PrimaryType);
            }
        }

        if (knownTypes.Count == 0)
        {
            return;
        }

        var allWeaknessCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var allResistanceCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var type in knownTypes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var (weaknesses, resistances) = TypeChart.GetEffectiveness([type]);
            foreach (var w in weaknesses)
            {
                allWeaknessCounts.TryGetValue(w, out var c);
                allWeaknessCounts[w] = c + 1;
            }
            foreach (var r in resistances)
            {
                allResistanceCounts.TryGetValue(r, out var c);
                allResistanceCounts[r] = c + 1;
            }
        }

        foreach (var atkType in TypeChart.AllTypes)
        {
            var weakCount = allWeaknessCounts.GetValueOrDefault(atkType, 0);
            var resistCount = allResistanceCounts.GetValueOrDefault(atkType, 0);

            if (weakCount >= 1 && resistCount == 0) TeamWeaknesses.Add(atkType);
            else if (resistCount >= 1 && weakCount == 0) TeamStrengths.Add(atkType);
        }
    }

    [RelayCommand]
    private void ToggleWeak()
    {
        IsWeakExpanded = !IsWeakExpanded;
    }

    [RelayCommand]
    private void ToggleStrength()
    {
        IsStrengthExpanded = !IsStrengthExpanded;
    }

    [RelayCommand]
    private async Task RemoveFromTeamAsync(TeamSlot slot)
    {
        if (slot is null || !slot.IsOccupied)
        {
            return;
        }

        await databaseService.RemoveFromTeamAsync(slot.Slot);

        slot.IsOccupied = false;
        slot.IsEmpty = true;
        slot.Name = string.Empty;
        slot.SpriteUrl = string.Empty;
        slot.PrimaryType = string.Empty;

        HasTeam = Slots.Any(s => s.IsOccupied);
    }

    [RelayCommand]
    private async Task OpenDetailAsync(TeamSlot slot)
    {
        if (slot is null || !slot.IsOccupied)
        {
            return;
        }

        await Shell.Current.GoToAsync($"detail?pokemonId={slot.PokemonId}");
    }
}
