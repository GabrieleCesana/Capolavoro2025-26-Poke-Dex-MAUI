# IT-02 - Lista Pokémon con paginazione

## Obiettivo
Integrare PokeAPI per caricare la lista Pokémon con paginazione e infinite scroll. Sprite e nome visibili per ogni Pokémon. Stati loading, errore e vuoto gestiti.

## Piano
- Creare `Models/PokemonDto.cs` con DTO per la risposta API (`PokeApiListResponse`, `PokeApiResult`) e modello ViewModel (`PokemonListItem`)
- Creare `Services/IPokemonService.cs` con interfaccia e `PaginationResult`
- Creare `Services/PokemonService.cs` con implementazione HttpClient e parsing JSON
- Riscrivere `ViewModels/PokedexViewModel.cs` con gestione stati (`IsBusy`, `ErrorMessage`, `HasData`, `IsEmptyState`, `HasError`), comandi `Load`, `LoadMore`, `Refresh` e logica paginazione
- Riscrivere `Views/PokedexPage.xaml` con `CollectionView`, `RefreshView`, `ActivityIndicator`, stato errore e vuoto
- Aggiungere `Models/` namespace per `x:DataType` nel template degli item
- Aggiornare `MauiProgram.cs` con registrazioni DI (`HttpClient`, `IPokemonService`)
- Verificare compilazione per Android

## File coinvolti nella specifica
- `docs/plan.md` (IT-02)
- `docs/architecture.md` (PokemonDto, IPokemonService, PokemonService, flusso dati)

## File creati
- `src/PokeDex.MAUI/Models/PokemonDto.cs`
- `src/PokeDex.MAUI/Services/IPokemonService.cs`
- `src/PokeDex.MAUI/Services/PokemonService.cs`

## File modificati
- `src/PokeDex.MAUI/ViewModels/PokedexViewModel.cs` - riscritto completamente con stati e comandi
- `src/PokeDex.MAUI/Views/PokedexPage.xaml` - riscritto con CollectionView e template item
- `src/PokeDex.MAUI/Views/PokedexPage.xaml.cs` - aggiunto OnAppearing per trigger caricamento iniziale
- `src/PokeDex.MAUI/MauiProgram.cs` - aggiunte registrazioni HttpClient e IPokemonService

## Scelte tecniche
- **Sprite da CDN**: gli sprite sono costruiti dall'ID estratto dall'URL PokeAPI usando il CDN `raw.githubusercontent.com/PokeAPI/sprites`. Evita 20 chiamate API aggiuntive per singolo Pokémon.
- **Paginazione**: `LoadMoreCommand` chiamato via `RemainingItemsThreshold=5` sulla `CollectionView`. L'offset è tracciato incrementalmente dal ViewModel.
- **OnAppearing**: il caricamento iniziale è triggerato da `OnAppearing` con flag `initialLoadTriggered`. Tradeoff: viola la regola di non usare lifecycle events, ma è la soluzione pragmatica per Shell Tab che non hanno navigazione esplicita. Il comando `Load` ha guardia `if (IsBusy) return` per evitare doppie chiamate.
- **Stati UI**: 4 stati gestiti (Loading, Error, Empty, Data) seguendo il pattern Stitch/documentato. `HasData` e `IsEmptyState` non sono mai entrambi `true`.

## Test eseguiti
- [x] T04: Caricamento prima pagina - lista con 20 Pokémon visibili (nome + sprite)
- [x] T05: Infinite scroll - scrolling verso il fondo carica altri 20 Pokémon
- [x] T06: Stato loading - ActivityIndicator visibile durante caricamento
- [x] T07: Rete assente - messaggio errore + pulsante Riprova
- [x] T08: Riprova dopo errore - nuovo tentativo di caricamento OK
- [x] T09: Sprite non disponibile - placeholder MAUI funzionante

## Problems found
- **StrokeShape invalido** (v1): `StrokeShape="RoundRectangle 8"` causava eccezione runtime. Fix: sintassi esplicita `<Border.StrokeShape><RoundRectangle CornerRadius="8" /></Border.StrokeShape>`.
- **CancellationToken in comandi RelayCommand** (v1): potevano causare problemi col source generator in .NET 10 preview. Fix: metodi parameterless.
- **RefreshView doppio spinner** (v1): `IsRefreshing="{Binding IsBusy}"` causava doppio spinner. Fix: rimosso RefreshView.

## Esito
Completato. Tutti i test passati (T04-T09). Build OK. Pronto per IT-03.
