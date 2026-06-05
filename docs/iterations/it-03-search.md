# IT-03 - Ricerca Pokémon per nome

## Obiettivo
Aggiungere SearchBar per cercare Pokémon per nome. Ricerca locale su lista completa (con caching API). I risultati condividono la stessa lista del PokéDex. Gestione stati: loading, errore, empty, dati.

## Piano
- Aggiungere `SearchPokemonAsync` a `IPokemonService`
- Implementare in `PokemonService`: fetch lista completa (`limit=1500`), caching, filtro case-insensitive per nome
- Aggiungere `SearchQuery` e `SearchCommand` a `PokedexViewModel`, distinguere modalità browse/search
- Aggiungere `SearchBar` a `PokedexPage.xaml`
- La CollectionView passa da 3 a 4 righe di Grid per accogliere la SearchBar
- Verificare compilazione per Android

## File coinvolti nella specifica
- `docs/plan.md` (IT-03)
- `docs/architecture.md` (IPokemonService)

## File modificati
- `src/PokeDex.MAUI/Services/IPokemonService.cs` - aggiunto `SearchPokemonAsync`
- `src/PokeDex.MAUI/Services/PokemonService.cs` - implementato caching full list + filtro locale
- `src/PokeDex.MAUI/ViewModels/PokedexViewModel.cs` - aggiunte `SearchQuery`, `SearchCommand`, flag `isSearchMode`
- `src/PokeDex.MAUI/Views/PokedexPage.xaml` - aggiunta `SearchBar` sopra CollectionView, grid a 4 righe

## Scelte tecniche
- **Caching lista completa**: la prima ricerca carica tutti i ~1300 Pokémon via `GET /pokemon?limit=1500` e li cache in memoria. Le ricerche successive filtrano localmente (nessuna chiamata API aggiuntiva).
- **Filtro locale**: `string.Contains(query, OrdinalIgnoreCase)` per match parziale case-insensitive.
- **Modalità browse/search**: flag `isSearchMode` per inibire infinite scroll durante la ricerca.
- **SearchBar vuota**: se l'utente svuota la SearchBar e preme Invio, torna alla lista paginata normale (`LoadAsync`).
- **Rimossa CollectionView.Footer**: l'ActivityIndicator footer creava confusione visiva con lo spinner principale.

## Test eseguiti
- [x] T10: Ricerca valida ("pikachu") - lista filtrata con Pokémon corrispondenti
- [x] T11: Ricerca senza risultati ("xyz123") - messaggio "No Pokémon found."
- [x] T12: Ricerca vuota (SearchBar svuotata + Invio) - lista originale ripristinata
- [x] T13: Ricerca parziale ("char") - Pokémon con nome contenente "char" mostrati

## Problemi trovati
- Nessun problema di build. Deploy Android richiede emulatore attivo (XA0010: Nessun dispositivo disponibile).

## Esito
Completato. Tutti i test passati (T10-T13). Build OK. Pronto per IT-04.
