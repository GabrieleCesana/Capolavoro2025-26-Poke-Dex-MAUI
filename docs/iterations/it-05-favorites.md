# IT-05 - Preferiti locali con persistenza SQLite

## Obiettivo
Salvare e recuperare Pokémon preferiti in locale con SQLite. Visualizzare e gestire la lista preferiti. Aggiungere/rimuovere preferito dalla pagina dettaglio.

## Piano
- Aggiungere `sqlite-net-pcl` NuGet
- Creare `Models/FavoritePokemon.cs` entità SQLite
- Creare `Services/IDatabaseService.cs` + `DatabaseService.cs` (init, CRUD)
- Riscrivere `FavoritesViewModel` con `LoadCommand`, `RemoveFavoriteCommand`, `OpenDetailCommand`, stati
- Riscrivere `FavoritesPage.xaml` con `CollectionView` + `SwipeView` per rimozione + tap per dettaglio
- Aggiungere `IsFavorite`, `ToggleFavoriteCommand` a `DetailViewModel`
- Aggiungere pulsante "Add/Remove Favorites" a `DetailPage.xaml`
- Creare `Converters/FavoriteButtonTextConverter.cs`
- Registrare `IDatabaseService` come singleton in `MauiProgram.cs`
- Aggiornare `FavoritesPage.xaml.cs` con `OnAppearing` load trigger

## File coinvolti nella specifica
- `docs/plan.md` (IT-05)
- `docs/architecture.md` (FavoritePokemon, IDatabaseService, DatabaseService)

## File cretati
- `src/PokeDex.MAUI/Models/FavoritePokemon.cs`
- `src/PokeDex.MAUI/Services/IDatabaseService.cs`
- `src/PokeDex.MAUI/Services/DatabaseService.cs`
- `src/PokeDex.MAUI/Converters/FavoriteButtonTextConverter.cs`

## File modificati
| File | Modifica |
|---|---|
| `PokeDex.MAUI.csproj` | + `sqlite-net-pcl` package |
| `ViewModels/FavoritesViewModel.cs` | riscritto: stati, Load, RemoveFavorite, OpenDetail + `FavoritePokemonListItem` |
| `Views/FavoritesPage.xaml` | riscritto: CollectionView, SwipeView, tap gesture |
| `Views/FavoritesPage.xaml.cs` | + OnAppearing load trigger |
| `ViewModels/DetailViewModel.cs` | + `IDatabaseService` DI, `IsFavorite`, `ToggleFavoriteCommand` |
| `Views/DetailPage.xaml` | + pulsante "Add/Remove Favorites" |
| `MauiProgram.cs` | + `builder.Services.AddSingleton<IDatabaseService, DatabaseService>()` |

## Scelte tecniche
- **SQLite**: database `pokedex.db3` in `FileSystem.AppDataDirectory`. Tabella `FavoritePokemon` con `PokemonId` come PrimaryKey (no auto-increment, l'ID Pokémon è univoco).
- **InsertOrReplace**: previene duplicati; se un Pokémon è già preferito e si tenta di aggiungerlo di nuovo, viene semplicemente aggiornato.
- **SwipeView.Delete**: swipe sinistra mostra pulsante rosso "Delete" che esegue `RemoveFavoriteCommand`.
- **Tap su preferito**: `TapGestureRecognizer` con `OpenDetailCommand` naviga a `detail?pokemonId={id}`.
- **Toggle favorite**: `DetailViewModel` controlla `IsFavorite` via `CheckFavoriteStatusAsync()` dopo il caricamento. Il pulsante mostra testo dinamico via `FavoriteButtonTextConverter`.
- **PrimaryType**: salvato dal primo tipo della risposta API (`Types.FirstOrDefault()`).

## Test eseguiti
- [x] T22: Aggiunta preferito - stella ☆ → ★
- [x] T23: Lista preferiti popolata - tab Favorites mostra Pokémon aggiunto
- [x] T24: Apertura dettaglio da preferiti - dettaglio si apre
- [x] T25: Persistenza dopo riavvio - preferito presente
- [x] T26: Rimozione con swipe - eliminato da lista e DB
- [x] T27: Rimozione da dettaglio - stella ★ → ☆, rimosso da DB
- [x] T28: Aggiunta duplicata - nessun duplicato

## Problems found
- **DeleteAsync non funzionante**: `.Where(...).DeleteAsync()` non supportato da sqlite-net-pcl. Fix: `FirstOrDefaultAsync` + `DeleteAsync(entity)`.
- **x:Reference per comandi SwipeView**: `RelativeSource AncestorType` non risolveva dentro SwipeView. Fix: `x:Name="page"` + `{Binding Source={x:Reference page}, Path=BindingContext.Command}`.
- **Lista non aggiornata dopo rimozione da DetailPage**: `OnAppearing` con flag caricava solo una volta. Fix: rimosso flag, ricarica sempre.

## Esito
Completato. Tutti i test passati (T22-T28). Build OK. Pronto per IT-06.
