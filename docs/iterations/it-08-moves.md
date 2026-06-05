# IT-08 - Mosse Pokémon con dettaglio tipo, PP, potenza e descrizione

## Obiettivo
Aggiungere nella pagina dettaglio una sezione espandibile "Moves" che mostra le mosse imparabili del Pokémon. Ogni mossa include nome, tipo (con colore), PP, potenza e descrizione dell'effetto in inglese. Caricamento lazy: le mosse vengono recuperate da PokeAPI solo quando l'utente espande la sezione.

## Piano
- Creare `Models/PokemonMoveDto.cs` con DTO per risposta API (`PokeApiMoveDetailResponse`) e modello ViewModel (`PokemonMoveDto`)
- Estendere `PokemonDetailDto.cs` con `moves` e `MoveIds` (IDs mossse, max 20, estratti dagli URL)
- Aggiungere `GetMoveDetailsAsync` a `IPokemonService` e `PokemonService` (fetch parallelo per performance)
- Aggiungere stato mosse a `DetailViewModel`: `IsMovesExpanded`, `IsMovesLoading`, `Moves` collection, `ToggleMovesCommand`, `LoadMovesCommand`
- Aggiungere sezione "Moves" a `DetailPage.xaml`: header con conteggio, pulsante Show/Hide, lista mosse con badge tipo, PP, Power, descrizione
- Verificare build

## File creati
- `src/PokeDex.MAUI/Models/PokemonMoveDto.cs`

## File modificati
| File | Modifica |
|---|---|
| `Models/PokemonDetailDto.cs` | + `PokeApiMoveSlot`, `PokeApiMoveRef`, campo `moves` in API response, `MoveIds` in DTO, `ExtractIdFromUrl` |
| `Services/IPokemonService.cs` | + `GetMoveDetailsAsync(IReadOnlyList<int> moveIds)` |
| `Services/PokemonService.cs` | + `GetMoveDetailsAsync` con `Task.WhenAll`, `FetchMoveAsync` individuale |
| `ViewModels/DetailViewModel.cs` | + `IsMovesExpanded`, `IsMovesLoading`, `Moves` ObsCollection, `ToggleMovesCommand`, `LoadMovesCommand` |
| `Views/DetailPage.xaml` | + sezione "Moves": header + count, pulsante toggle, spinner loading, BindableLayout mosse con badge tipo/PP/Power/desc |

## Scelte tecniche
- **Lazy loading**: `PokemonDetailDto.MoveIds` contiene fino a 20 ID mossse. Il service non chiama `/move/{id}` finché l'utente non preme "Show Moves".
- **Fetch parallelo**: `GetMoveDetailsAsync` usa `Task.WhenAll` per caricare tutte le mosse in parallelo (20 richieste contemporanee).
- **Estrazione ID**: `ExtractIdFromUrl` estrae l'ID numerico dall'URL PokeAPI (`/move/13/` → 13).
- **Descrizione EN**: `EffectEntries.FirstOrDefault(lang == "en")` con pulizia newline.
- **Power assente**: "—" (em dash) per mosse status senza potenza.
- **BindableLayout**: usato al posto di CollectionView per la lista mosse (non serve selezione/scroll complesso).

## Test eseguiti
- [x] T42: Sezione collassata di default
- [x] T43: Espansione e caricamento mosse
- [x] T44: Tipo mossa con colore
- [x] T45: Potenza assente (mossa status) → "—"
- [x] T46: Descrizione in inglese
- [x] T47: Collasso sezione
- [x] T48: Lazy loading (nessuna chiamata API senza espansione)
- [x] T49: Molte mosse (es. Mew, 20+)

## Problemi trovati
- **XAML corrotto da edit incrementali**: la modifica parziale ha causato tag non chiusi. Fix: riscritto interamente `DetailPage.xaml`.

## Esito
Completato. Tutti i test passati (T42-T49). Build OK. Pronto per IT-09.
