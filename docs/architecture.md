# Architettura del progetto

## Obiettivo

Descrivere l'organizzazione tecnica dell'applicazione PokéDex MAUI, i pattern adottati
e il flusso dei dati tra i componenti.

## Pattern architetturale

L'applicazione segue il pattern **MVVM** (Model-View-ViewModel) con separazione netta tra:
- **View** (XAML): layout, visual tree, data binding con `x:DataType` compilato.
- **ViewModel**: stato della UI, comandi, logica di presentazione; usa CommunityToolkit.Mvvm.
- **Model/Service**: dati (DTO da API, entità SQLite) e servizi (API REST, persistenza).

## Componenti principali

| Componente | Responsabilità |
|---|---|
| **Views/** | Pagine XAML, layout, visual tree, data binding dichiarativo |
| **ViewModels/** | Stato della UI, comandi, logica di presentazione, chiamate a servizi |
| **Services/** | Chiamate HTTP a PokeAPI, persistenza SQLite |
| **Models/** | DTO per deserializzazione JSON, entità per SQLite |
| **Converters/** | Converter per trasformazioni visive nel binding (es. colore per tipo) |

## Navigazione

La navigazione è gestita tramite **.NET MAUI Shell**.

Struttura Shell:
```
TabBar
├── Tab: PokéDex → PokedexPage (con SearchBar integrata)
└── Tab: Favorites → FavoritesPage
Route: detail → DetailPage (riceve PokemonId o PokemonName)
```

- Le tab mantengono stato indipendente (non vengono ricaricate al cambio tab).
- La route `detail` è registrata in `AppShell.xaml.cs` con `Routing.RegisterRoute`.
- Il parametro di navigazione è passato tramite query string o `IQueryAttributable`.

## Flusso dati tipico

```
Utente → View (XAML) → ViewModel (comando) → Service → PokeAPI → JSON → DTO → ViewModel → Binding → View
```

```
sequenceDiagram
    participant U as Utente
    participant V as View (XAML)
    participant VM as ViewModel
    participant S as PokemonService
    participant API as PokeAPI

    U->>V: Scroll / Tap / Ricerca
    V->>VM: Comando (LoadMoreCommand / SelectPokemonCommand)
    VM->>VM: IsBusy = true
    VM->>S: GetPokemonListAsync(offset, limit)
    S->>API: GET /pokemon?offset=0&limit=20
    API-->>S: JSON response
    S-->>VM: List<PokemonDto>
    VM->>VM: Items = risultati, IsBusy = false
    VM-->>V: PropertyChanged
    V-->>U: UI aggiornata
```

## Gestione stato UI

Ogni ViewModel che carica dati remoti espone:

| Proprietà | Tipo | Scopo |
|---|---|---|
| `IsBusy` | bool | Caricamento in corso (ActivityIndicator visibile) |
| `ErrorMessage` | string | Messaggio errore (vuoto se nessun errore) |
| `HasData` | bool | Ci sono dati da mostrare nella lista |
| `IsEmptyState` | bool | Ricerca completata ma senza risultati |

La View gestisce questi stati visivi:
- **Loading**: ActivityIndicator visibile, contenuto nascosto.
- **Errore**: messaggio di errore + pulsante "Riprova".
- **Empty**: messaggio "Nessun Pokémon trovato".
- **Dati caricati**: contenuto principale visibile.

## Gestione errori

- **HttpRequestException**: messaggio "Connessione assente. Verifica la rete."
- **TaskCanceledException** (timeout): messaggio "Richiesta scaduta. Riprova."
- **JsonException**: messaggio "Dati non validi ricevuti dal server."
- **Fallback**: in caso di errore, mostrare l'ultimo dato disponibile se presente.

## Persistenza locale

| Dato | Tecnologia | Struttura |
|---|---|---|
| Preferiti | SQLite (sqlite-net-pcl) | Tabella `FavoritePokemon` con id, pokemonId, name, spriteUrl, primaryType, dateAdded |
| Impostazioni | Preferences | Coppie chiave-valore (es. ultima query di ricerca) |

## API REST - PokeAPI

Base URL: `https://pokeapi.co/api/v2/`

| Endpoint | Scopo | Response |
|---|---|---|
| `GET /pokemon?limit=20&offset=0` | Lista paginata Pokémon | `{ results: [{ name, url }], next, previous, count }` |
| `GET /pokemon/{id or name}` | Dettaglio Pokémon | `{ id, name, sprites, types, stats, weight, height, abilities }` |
| `GET /pokemon-species/{id}` | Info specie (eventuale) | `{ flavor_text_entries, evolution_chain }` |

## Mapping DTO

### PokemonDto (risultato lista)
```csharp
public class PokemonDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string SpriteUrl { get; set; }
    public string PrimaryType { get; set; }
}
```

### PokemonDetailDto (pagina dettaglio)
```csharp
public class PokemonDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string SpriteUrl { get; set; }
    public List<string> Types { get; set; }
    public double Weight { get; set; }
    public double Height { get; set; }
    public List<StatDto> Stats { get; set; }
    public List<string> Abilities { get; set; }
}
```

### StatDto
```csharp
public class StatDto
{
    public string Name { get; set; }  // hp, attack, defense, special-attack, special-defense, speed
    public int BaseValue { get; set; }
}
```

## Dependency Injection

Registrazioni in `MauiProgram.cs`:

```csharp
// HttpClient
builder.Services.AddSingleton<HttpClient>();

// Services
builder.Services.AddSingleton<IPokemonService, PokemonService>();
builder.Services.AddSingleton<IDatabaseService, DatabaseService>();

// ViewModels
builder.Services.AddTransient<PokedexViewModel>();
builder.Services.AddTransient<DetailViewModel>();
builder.Services.AddTransient<FavoritesViewModel>();

// Pages
builder.Services.AddTransient<PokedexPage>();
builder.Services.AddTransient<DetailPage>();
builder.Services.AddTransient<FavoritesPage>();
```

## Sicurezza

- PokeAPI non richiede API key: nessuna chiave da proteggere.
- I dati locali (preferiti) non contengono informazioni sensibili.
- Gli input dell'utente nella SearchBar sono validati (escape caratteri, lunghezza massima).

## Estendibilità

L'architettura MVVM con servizi separati consente di:
- Aggiungere nuove pagine (es. Team builder) senza toccare le esistenti.
- Sostituire PokemonService con un mock per test.
- Aggiungere caching immagini senza modificare i ViewModel.
- Aggiungere endpoint evoluzioni/team in futuro.
- Cambiare tecnologia di persistenza senza toccare i ViewModel.
