# IT-04 - Dettaglio Pokémon e navigazione

## Obiettivo
Implementare la pagina di dettaglio con sprite, tipo/i (con colore), peso, altezza e statistiche base (ProgressBar). Navigazione tramite tap sulla lista.

## Piano
- Creare `Models/PokemonDetailDto.cs` con DTO gerarchico per la risposta API dettaglio
- Aggiungere `GetPokemonDetailAsync(int id)` a `IPokemonService` e `PokemonService`
- Riscrivere `DetailViewModel` con `IQueryAttributable`, gestione stati, LoadCommand, GoBackCommand
- Riscrivere `DetailPage.xaml` con ScrollView, Image, tipi colorati (FlexLayout), peso/altezza (Grid 2 colonne), stats (ProgressBar via CollectionView)
- Creare `Converters/TypeColorConverter.cs` (18 tipi → colore esadecimale)
- Creare `Converters/StatProgressConverter.cs` (BaseValue/255 → double)
- Aggiungere navigazione tap: `SelectionMode="Single"` + `SelectedPokemon` property + `partial void OnSelectedPokemonChanged`
- Verificare compilazione

## File cretati
- `src/PokeDex.MAUI/Models/PokemonDetailDto.cs`
- `src/PokeDex.MAUI/Converters/TypeColorConverter.cs`
- `src/PokeDex.MAUI/Converters/StatProgressConverter.cs`

## File modificati
| File | Modifica |
|---|---|
| `Services/IPokemonService.cs` | + `GetPokemonDetailAsync(int id)` |
| `Services/PokemonService.cs` | + implementazione endpoint `/pokemon/{id}` |
| `ViewModels/DetailViewModel.cs` | riscritto: `IQueryAttributable`, `IsBusy`, `HasError`, `HasData`, `LoadCommand` |
| `Views/DetailPage.xaml` | riscritto: ScrollView, sprite artwork, Badge tipi, peso/altezza, stats barre |
| `ViewModels/PokedexViewModel.cs` | + `SelectedPokemon`, `partial void OnSelectedPokemonChanged` → Shell navigation |
| `Views/PokedexPage.xaml` | `SelectionMode="Single"`, `SelectedItem="{Binding SelectedPokemon}"` |

## Scelte tecniche
- **Sprite artwork**: priorità `official-artwork.front_default` > `front_default` via proprietà `BestSpriteUrl`
- **Navigazione**: `Shell.Current.GoToAsync("detail?pokemonId={id}")`. Il `DetailViewModel` riceve il parametro via `IQueryAttributable.ApplyQueryAttributes`.
- **Tipi colorati**: `TypeColorConverter` mappa 18 tipi Pokémon ai colori ufficiali. `FlexLayout` + `BindableLayout` per badge.
- **Stats ProgressBar**: valore normalizzato `/255` (max base stat). `StatProgressConverter` converte `int` → `double 0.0-1.0`.
- **Peso/Altezza**: convertiti da ettogrammi/decimetri a kg/metri (`/10.0`).

## Test eseguiti
- [x] T14: Apertura dettaglio da lista - pagina dettaglio si apre
- [x] T15: Dati dettaglio completi (Pikachu) - sprite, tipo Electric, peso, altezza, 6 stats visibili
- [x] T16: Statistiche con ProgressBar - 6 ProgressBar proporzionali (max 255)
- [x] T17: Tipo con colore - tipo Fuoco → rosso/arancione
- [x] T18: Tasto back da dettaglio - torna alla lista, scroll conservato
- [x] T19: Dettaglio con rete assente - messaggio errore + pulsante Retry
- [x] T20: Stato loading dettaglio - ActivityIndicator visibile
- [x] T21: Sprite dettaglio non disponibile - placeholder

## Problemi trovati
- Nessun problema riscontrato.

## Esito
Completato. Tutti i test passati (T14-T21). Build OK. Pronto per IT-05.
