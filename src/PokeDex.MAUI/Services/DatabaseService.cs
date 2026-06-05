using PokeDex.MAUI.Models;
using SQLite;
using System.Linq;

namespace PokeDex.MAUI.Services;

public class DatabaseService : IDatabaseService
{
    private const string DatabaseName = "pokedex.db3";
    private readonly string databasePath;
    private SQLiteAsyncConnection? database;

    public DatabaseService()
    {
        databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseName);
    }

    public async Task InitializeAsync()
    {
        if (database is not null)
        {
            await database.CreateTableAsync<TeamMember>();
            return;
        }

        database = new SQLiteAsyncConnection(databasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await database.CreateTableAsync<FavoritePokemon>();
        await database.CreateTableAsync<TeamMember>();
    }

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (database is null)
        {
            await InitializeAsync();
        }

        return database!;
    }

    public async Task<List<FavoritePokemon>> GetFavoritesAsync()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<FavoritePokemon>()
            .OrderByDescending(f => f.DateAdded)
            .ToListAsync();
    }

    public async Task<bool> IsFavoriteAsync(int pokemonId)
    {
        var db = await GetDatabaseAsync();
        var count = await db.Table<FavoritePokemon>()
            .Where(f => f.PokemonId == pokemonId)
            .CountAsync();

        return count > 0;
    }

    public async Task AddFavoriteAsync(FavoritePokemon favorite)
    {
        var db = await GetDatabaseAsync();
        await db.InsertOrReplaceAsync(favorite);
    }

    public async Task RemoveFavoriteAsync(int pokemonId)
    {
        var db = await GetDatabaseAsync();
        var favorite = await db.Table<FavoritePokemon>()
            .Where(f => f.PokemonId == pokemonId)
            .FirstOrDefaultAsync();

        if (favorite is not null)
        {
            await db.DeleteAsync(favorite);
        }
    }

    public async Task<List<TeamMember>> GetTeamAsync()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<TeamMember>()
            .OrderBy(t => t.Slot)
            .ToListAsync();
    }

    public async Task<bool> IsInTeamAsync(int pokemonId)
    {
        var db = await GetDatabaseAsync();
        var count = await db.Table<TeamMember>()
            .Where(t => t.PokemonId == pokemonId)
            .CountAsync();

        return count > 0;
    }

    public async Task AddToTeamAsync(TeamMember member)
    {
        var db = await GetDatabaseAsync();
        await db.InsertOrReplaceAsync(member);
    }

    public async Task RemoveFromTeamAsync(int slot)
    {
        var db = await GetDatabaseAsync();
        var member = await db.Table<TeamMember>()
            .Where(t => t.Slot == slot)
            .FirstOrDefaultAsync();

        if (member is not null)
        {
            await db.DeleteAsync(member);
        }
    }

    public async Task<int> GetNextFreeSlotAsync()
    {
        var db = await GetDatabaseAsync();
        var members = await db.Table<TeamMember>().ToListAsync();
        var occupied = members.Select(t => t.Slot).ToList();

        for (var slot = 1; slot <= 6; slot++)
        {
            if (!occupied.Contains(slot))
            {
                return slot;
            }
        }

        return -1;
    }
}
