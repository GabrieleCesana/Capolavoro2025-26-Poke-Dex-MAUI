 # Piano di lavoro

## Titolo del progetto

PokéDex MAUI

## Obiettivo del piano

Trasformare la specifica in un progetto sviluppabile attraverso 18 iterazioni incrementali, ciascuna
con obiettivo verificabile, file coinvolti e risultato atteso. Ogni iterazione corrisponde a un
feature branch Git (`feature/it-XX-nome-corto`) e segue il workflow Man-in-the-Loop.

## Architettura prevista

- Pattern: MVVM con CommunityToolkit.Mvvm
- Navigazione: Shell (TabBar con PokéDex e Favorites, route per Detail)
- Services: separati per API REST (PokeAPI) e storage locale (SQLite)
- Models/DTO: separati dai Services
- Persistenza: SQLite per preferiti, Preferences per impostazioni
- UI: XAML con compiled bindings (`x:DataType`)

## Struttura delle cartelle

```
src/PokeDex.MAUI/
├── PokeDex.MAUI.csproj
├── App.xaml / App.xaml.cs
├── AppShell.xaml / AppShell.xaml.cs
├── MauiProgram.cs
├── Models/
│   ├── PokemonDto.cs
│   ├── PokemonDetailDto.cs
│   ├── PokemonMoveDto.cs
│   ├── PokemonSpeciesDto.cs
│   └── FavoritePokemon.cs
├── Services/
│   ├── IPokemonService.cs
│   ├── PokemonService.cs
│   ├── IDatabaseService.cs
│   ├── DatabaseService.cs
│   ├── IThemeService.cs
│   └── ThemeService.cs
├── ViewModels/
│   ├── PokedexViewModel.cs
│   ├── DetailViewModel.cs
│   ├── FavoritesViewModel.cs
│   ├── TeamViewModel.cs
│   └── AppShellViewModel.cs
├── Views/
│   ├── PokedexPage.xaml / .xaml.cs
│   ├── DetailPage.xaml / .xaml.cs
│   ├── FavoritesPage.xaml / .xaml.cs
│   └── TeamPage.xaml / .xaml.cs
├── Converters/
│   └── TypeColorConverter.cs
└── Resources/
    ├── Fonts/
    ├── Images/
    ├── Styles/
    └── Raw/
```

## Dipendenze previste

| Dipendenza | Motivo | Obbligatoria |
|---|---|---|
| CommunityToolkit.Mvvm | MVVM: ObservableProperty, RelayCommand | Obbligatoria |
| sqlite-net-pcl | Persistenza preferiti con SQLite | Obbligatoria |
| System.Text.Json | Deserializzazione risposte PokeAPI | Obbligatoria (built-in) |

## Iterazioni

---

### IT-01 - Bootstrap progetto MAUI e Shell di base

**Branch**: `feature/it-01-bootstrap`

- **Obiettivo**: Creare il progetto .NET MAUI, configurare Shell con TabBar, aggiungere pagine placeholder e dependency injection minima.
- **File coinvolti**:
  - `PokeDex.MAUI.csproj` (creazione progetto)
  - `App.xaml`, `App.xaml.cs`
  - `AppShell.xaml`, `AppShell.xaml.cs`
  - `MauiProgram.cs`
  - `Views/PokedexPage.xaml`, `Views/DetailPage.xaml`, `Views/FavoritesPage.xaml`
  - `ViewModels/PokedexViewModel.cs`, `ViewModels/DetailViewModel.cs`, `ViewModels/FavoritesViewModel.cs` (placeholder)
- **Risultato atteso**: L'app compila e si avvia su emulatore Android, mostra due tab (PokéDex e Favorites) con pagine placeholder. La route `detail` è registrata.
- **Fuori scope**: Chiamate API, dati reali, persistenza.

---

### IT-02 - Lista Pokémon con paginazione

**Branch**: `feature/it-02-pokedex-list`

- **Obiettivo**: Integrare PokeAPI per caricare la lista Pokémon con paginazione e infinite scroll.
- **File coinvolti**:
  - `Models/PokemonDto.cs` (DTO per lista Pokémon)
  - `Services/IPokemonService.cs`
  - `Services/PokemonService.cs` (implementazione HttpClient)
  - `ViewModels/PokedexViewModel.cs` (logica paginazione, IsBusy, ErrorMessage)
  - `Views/PokedexPage.xaml` (CollectionView, ActivityIndicator, error label)
  - `MauiProgram.cs` (registrazione DI)
- **Risultato atteso**: La pagina PokéDex carica i primi 20 Pokémon e carica altri 20 allo scroll verso il fondo. Sprite e nome visibili. Stati loading, errore e vuoto gestiti.
- **Fuori scope**: Ricerca testuale, dettaglio Pokémon, preferiti.

---

### IT-03 - Ricerca Pokémon per nome

**Branch**: `feature/it-03-search`

- **Obiettivo**: Aggiungere SearchBar per filtrare i Pokémon per nome; eventualmente ricerca su API se il dato non è già in memoria. I risultati condividono la stessa lista del PokéDex.
- **File coinvolti**:
  - `Services/IPokemonService.cs` (aggiunta metodo SearchAsync)
  - `Services/PokemonService.cs` (integrazione endpoint ricerca)
  - `ViewModels/PokedexViewModel.cs` (proprietà SearchQuery, logica filtro/ricerca)
  - `Views/PokedexPage.xaml` (SearchBar sopra la CollectionView)
- **Risultato atteso**: Digitando un nome nella SearchBar e premendo Invio, la lista mostra i Pokémon corrispondenti. Lo stato empty ("Nessun Pokémon trovato") è gestito quando la ricerca non produce risultati.
- **Fuori scope**: Dettaglio Pokémon, preferiti.

---

### IT-04 - Dettaglio Pokémon e navigazione

**Branch**: `feature/it-04-detail`

- **Obiettivo**: Implementare la pagina di dettaglio con sprite, tipo/i, peso, altezza e statistiche base con ProgressBar. Navigazione tramite tap sulla lista.
- **File coinvolti**:
  - `Models/PokemonDetailDto.cs` (DTO per dettaglio)
  - `Services/IPokemonService.cs` (aggiunta GetDetailAsync)
  - `Services/PokemonService.cs` (integrazione endpoint dettaglio)
  - `ViewModels/DetailViewModel.cs` (caricamento dettaglio, proprietà bindate)
  - `Views/DetailPage.xaml` (ScrollView, Grid, Image, ProgressBar per stats)
  - `Views/PokedexPage.xaml` (tap gestito via comando, navigazione Shell)
  - `Models/PokemonSpeciesDto.cs` (eventuale DTO per descrizione)
- **Risultato atteso**: Cliccando un Pokémon nella lista si apre la pagina dettaglio con sprite, tipo (con colore), peso, altezza e 6 barre di progresso per le statistiche. Gestiti loading ed errore.
- **Fuori scope**: Preferiti, evoluzioni.

---

### IT-05 - Preferiti locali con persistenza SQLite

**Branch**: `feature/it-05-favorites`

- **Obiettivo**: Salvare e recuperare Pokémon preferiti in locale con SQLite. Visualizzare e gestire la lista preferiti.
- **File coinvolti**:
  - `Models/FavoritePokemon.cs` (entità SQLite)
  - `Services/IDatabaseService.cs`
  - `Services/DatabaseService.cs` (implementazione SQLite con sqlite-net-pcl)
  - `ViewModels/FavoritesViewModel.cs` (caricamento, rimozione preferiti)
  - `ViewModels/DetailViewModel.cs` (toggle preferito)
  - `Views/FavoritesPage.xaml` (CollectionView, SwipeView per rimozione)
  - `Views/DetailPage.xaml` (pulsante aggiungi/rimuovi preferito)
  - `MauiProgram.cs` (registrazione DatabaseService come singleton)
- **Risultato atteso**: Dalla pagina dettaglio si può aggiungere/rimuovere un Pokémon ai preferiti. La pagina Favorites mostra la lista dei preferiti salvati. I preferiti sopravvivono al riavvio dell'app. Swipe per rimuovere un elemento.
- **Fuori scope**: Team builder, evoluzioni.

---

### IT-06 - Hardening MVP e baseline di regressione

**Branch**: `feature/it-06-hardening`

- **Obiettivo**: Rifinitura stati UI, gestione errori, test manuali completi, correzione difetti e preparazione MVP.
- **File coinvolti**:
  - Tutti i ViewModel (verifica IsBusy, ErrorMessage, HasData, IsEmptyState)
  - Tutti i file XAML (placeholder immagini, retry button, messaggi errore)
  - `Models/PokemonDto.cs` (eventuali correzioni parsing)
  - `Services/PokemonService.cs` (timeout, retry base)
  - `Converters/TypeColorConverter.cs` (colori per tipo Pokémon)
- **Risultato atteso**: L'app gestisce correttamente rete assente, errori API, liste vuote. UI coerente su schermi diversi. Build Release Android funzionante. Matrice di test aggiornata con esiti.
- **Fuori scope**: Nuove funzionalità, refactoring ampi non pianificati, filtri, team builder, evoluzioni.

---

### IT-07 - Tema chiaro/scuro con persistenza

**Branch**: `feature/it-07-theme`

- **Obiettivo**: Implementare il toggle tema chiaro/scuro con persistenza dell'impostazione via `Preferences`. Applicare `AppThemeBinding` coerente su tutte le pagine esistenti (PokéDex, Dettaglio, Preferiti). Aggiungere un controllo utente per cambiare tema (pulsante nella Shell o nelle impostazioni).
- **File coinvolti**:
  - `App.xaml` / `App.xaml.cs` (applicazione tema dinamico via `UserAppTheme`)
  - `AppShell.xaml` (pulsante toggle tema nella Toolbar o Flyout)
  - `Views/PokedexPage.xaml` (verifica e uniforma `AppThemeBinding`)
  - `Views/DetailPage.xaml` (verifica e uniforma `AppThemeBinding`)
  - `Views/FavoritesPage.xaml` (verifica e uniforma `AppThemeBinding`)
  - `Resources/Styles/Colors.xaml` (definizione colori per tema chiaro e scuro)
  - `Resources/Styles/Styles.xaml` (stili Label, Border, Button coerenti)
  - `Services/IThemeService.cs` / `Services/ThemeService.cs` (gestione tema e persistenza)
  - `ViewModels/AppShellViewModel.cs` o similare (comando toggle tema)
  - `MauiProgram.cs` (registrazione ThemeService)
- **Risultato atteso**: L'utente può cambiare tema (chiaro ↔ scuro) tramite un pulsante nella barra superiore. L'impostazione persiste al riavvio dell'app tramite `Preferences`. Tutte le pagine esistenti rispondono correttamente al cambio tema: sfondo, testo, bordi e colori dei tipi rimangono leggibili in entrambi i temi.
- **Fuori scope**: Tema personalizzato per tipo Pokémon (oltre a chiaro/scuro), animazioni di transizione tema, scelta multipla di palette colore.

---

### IT-08 - Mosse Pokémon con dettaglio tipo, PP, potenza e descrizione

**Branch**: `feature/it-08-moves`

- **Obiettivo**: Aggiungere nella pagina dettaglio una sezione espandibile che mostra le mosse imparabili del Pokémon. Ogni mossa include nome, tipo (con colore), PP, potenza e descrizione dell'effetto. I dati delle mosse vengono caricati dall'endpoint PokeAPI `/move/{id}` solo quando l'utente espande la sezione (lazy loading).
- **File coinvolti**:
  - `Models/PokemonMoveDto.cs` (DTO per mossa: nome, tipo, PP, potenza, descrizione)
  - `Models/PokemonDetailDto.cs` (estendere con `List<PokemonMoveDto>` o ID mosse)
  - `Services/IPokemonService.cs` (aggiunta `GetMoveDetailAsync`, eventuale caching)
  - `Services/PokemonService.cs` (integrazione endpoint `/move/{id}`)
  - `ViewModels/DetailViewModel.cs` (nuovo comando `LoadMovesCommand`, flag `IsMovesExpanded`, lista `Moves`)
  - `Converters/MoveTypeColorConverter.cs` o riuso di `TypeColorConverter` per il tipo mossa
  - `Views/DetailPage.xaml` (sezione espandibile con `VerticalStackLayout` collassabile, CollectionView per le mosse, badge tipo, PP, potenza, descrizione)
- **Risultato atteso**: Nella pagina dettaglio, sotto le statistiche, appare una sezione "Moves" con un pulsante o tap per espandere. Quando espansa, una lista di mosse viene caricata e mostrata con: nome della mossa, badge del tipo colorato, PP, potenza (o "—" se assente), descrizione dell'effetto. La sezione è collassabile. Gestiti stati loading ed errore per il caricamento mosse.
- **Fuori scope**: Filtro mosse per metodo di apprendimento (level-up, TM, ecc.), ordinamento mosse, dettaglio completo della mossa in pagina separata, animazioni di espansione.

---

### IT-09 - Versione shiny del Pokémon con toggle al tocco

**Branch**: `feature/it-09-shiny`

- **Obiettivo**: Aggiungere la possibilità di visualizzare la versione shiny (cromatica) del Pokémon toccando l'immagine nella pagina dettaglio. Quando attiva, l'immagine passa allo sprite shiny in HD e accanto al nome appaiono delle stelline (✨) che indicano lo stato shiny. Il toggle è reversibile con un altro tocco.
- **File coinvolti**:
  - `Models/PokemonDetailDto.cs` (estendere `PokeApiSprites` con `front_shiny` e `front_shiny` artwork HD)
  - `ViewModels/DetailViewModel.cs` (nuova proprietà `IsShiny`, comando `ToggleShinyCommand`, binding sprite dinamico)
  - `Views/DetailPage.xaml` (tap sull'immagine per toggle shiny, stelline ✨ condizionali accanto al nome, binding `SpriteUrl` adattivo)
- **Risultato atteso**: Nella pagina dettaglio, toccando l'immagine del Pokémon questa passa dallo sprite normale a quello shiny HD. Accanto al nome compare "✨" per indicare lo stato shiny. Toccando di nuovo, si torna allo sprite normale. Il toggle è istantaneo (non richiede chiamate API aggiuntive — le URL shiny sono già presenti nella risposta del dettaglio).
- **Fuori scope**: Persistenza della preferenza shiny (shiny solo per la sessione corrente), shiny nella lista principale, shiny nelle evoluzioni, animazioni di transizione sprite.

---

### IT-10 - Grafico radar (prisma) delle statistiche base

**Branch**: `feature/it-10-stat-chart`

- **Obiettivo**: Aggiungere sotto la sezione "Base Stats" un grafico a radar (prisma esagonale) che rappresenta visivamente le 6 statistiche del Pokémon. Ogni vertice del prisma corrisponde a una statistica con il nome in forma contratta (HP, ATK, DEF, SPA, SPD, SPE). L'area interna del prisma è proporzionale ai valori delle statistiche (normalizzati su scala 0-255). Il grafico si adatta dinamicamente ai valori di ogni Pokémon.
- **File coinvolti**:
  - `Views/StatRadarDrawable.cs` (implementazione `IDrawable` con `Microsoft.Maui.Graphics` per disegnare il prisma: griglia esagonale di sfondo, etichette contratte, area piena proporzionale, colore del primo tipo del Pokémon)
  - `Views/DetailPage.xaml` (aggiunta `GraphicsView` sotto la lista stats, bindata a `StatRadarDrawable`; altezza fissa ~250px)
  - `ViewModels/DetailViewModel.cs` (esposizione della lista `StatDto` al drawable o creazione del drawable nel ViewModel, passaggio valori stats)
  - `Models/StatDto.cs` (eventuale estensione con nome contratto: `AbbreviatedName`)
- **Risultato atteso**: Nella pagina dettaglio, sotto le barre delle statistiche, appare un prisma esagonale con 6 vertici etichettati (HP, ATK, DEF, SPA, SPD, SPE). L'area colorata si espande verso i vertici in proporzione ai valori reali del Pokémon. La griglia di riferimento mostra i livelli 50, 100, 150, 200, 255. Il colore del prisma corrisponde al primo tipo del Pokémon (es. Fuoco = arancione, Acqua = blu). Il grafico è statico (nessuna animazione) e si ridisegna automaticamente quando cambiano i dati del Pokémon.
- **Fuori scope**: Animazioni di disegno del prisma, interattività (tooltip sui vertici), prisma comparativo tra due Pokémon, grafico in altre pagine (es. lista).

---

### IT-11 - Abilità (passive) del Pokémon

**Branch**: `feature/it-11-abilities`

- **Obiettivo**: Aggiungere sopra la sezione "Moves" una sezione espandibile "Abilities" che mostra le abilità passive del Pokémon. Ogni abilità include nome, descrizione dell'effetto in inglese e indicatore se è un'abilità nascosta (Hidden Ability). I dati delle abilità sono già presenti nella risposta del dettaglio Pokémon; la descrizione viene caricata on-demand dall'endpoint `/ability/{name}` quando l'utente espande la sezione (lazy loading).
- **File coinvolti**:
  - `Models/PokemonDetailDto.cs` (estendere `PokemonDetailApiResponse` con `abilities`, aggiungere `AbilitySlots` a `PokemonDetailDto`)
  - `Models/AbilityDto.cs` (DTO per risposta API abilità e modello ViewModel: nome, descrizione EN, `IsHidden`)
  - `Services/IPokemonService.cs` (aggiunta `GetAbilityDetailsAsync`)
  - `Services/PokemonService.cs` (integrazione endpoint `/ability/{name}`, fetch parallelo)
  - `ViewModels/DetailViewModel.cs` (nuovo comando `ToggleAbilitiesCommand`, flag `IsAbilitiesExpanded`, lista `Abilities`, `IsAbilitiesLoading`)
  - `Views/DetailPage.xaml` (sezione espandibile "Abilities" sopra "Moves": header, pulsante toggle, spinner loading, BindableLayout con nome, descrizione, badge "Hidden" se nascosta)
- **Risultato atteso**: Nella pagina dettaglio, sopra la sezione "Moves", appare una sezione "Abilities" collassata di default. Espandendola, le abilità del Pokémon vengono caricate (se non già in cache) e mostrate con: nome dell'abilità formattato, descrizione dell'effetto in inglese, badge "Hidden" in arancione se l'abilità è nascosta. La sezione è collassabile. Gestiti stati loading ed errore per il caricamento abilità.
- **Fuori scope**: Descrizioni in altre lingue, dettaglio completo abilità in pagina separata, Pokémon con abilità che variano per generazione.

---

### IT-12 - Team Builder (squadra Pokémon)

**Branch**: `feature/it-12-team-builder`

- **Obiettivo**: Aggiungere un terzo tab "Team" nella Shell che permette di creare e gestire una squadra fino a 6 Pokémon. Ogni slot mostra lo sprite HD e il tipo del Pokémon. Dalla pagina dettaglio, un pulsante sotto la stellina dei preferiti permette di aggiungere/rimuovere il Pokémon dal team. I dati della squadra sono persistenti via SQLite.
- **File coinvolti**:
  - `Models/TeamMember.cs` (entità SQLite: `Slot` 1-6, `PokemonId`, `Name`, `SpriteUrl`, `PrimaryType`)
  - `Services/IDatabaseService.cs` (aggiunta metodi: `GetTeamAsync`, `AddToTeamAsync`, `RemoveFromTeamAsync`, `IsInTeamAsync`)
  - `Services/DatabaseService.cs` (implementazione tabella `TeamMember`, CRUD)
  - `ViewModels/TeamViewModel.cs` (nuovo ViewModel con lista 6 slot, `LoadCommand`, `RemoveFromTeamCommand`, `OpenDetailCommand`, gestione stati)
  - `Views/TeamPage.xaml` (nuova pagina: Grid 2x3 o 3x2 con card per ogni slot, sprite HD, tipo colorato, pulsante rimuovi; slot vuoti mostrano placeholder "Empty Slot")
  - `ViewModels/DetailViewModel.cs` (nuova proprietà `IsInTeam`, comando `ToggleTeamCommand`, pulsante sotto stella)
  - `Views/DetailPage.xaml` (pulsante "Add to Team" / "Remove from Team" sotto la stellina preferiti)
  - `AppShell.xaml` / `AppShell.xaml.cs` (nuovo terzo tab "Team" con icona)
  - `MauiProgram.cs` (registrazione `TeamViewModel`, `TeamPage`)
  - `Resources/Images/icon_team.svg` (icona per tab Team)
- **Risultato atteso**: Nella barra inferiore appare un terzo tab "Team". La pagina Team mostra fino a 6 slot: se occupati mostrano sprite HD e tipo del Pokémon con un pulsante per rimuoverlo; se vuoti mostrano "Empty Slot" placeholder. Dalla pagina dettaglio, toccando "Add to Team" sotto la stellina preferiti, il Pokémon viene aggiunto al primo slot libero (1-6). Se il team è pieno (6 Pokémon), il pulsante è disabilitato o mostra un messaggio. Se il Pokémon è già nel team, il pulsante mostra "Remove from Team". I dati persistono al riavvio tramite SQLite.
- **Fuori scope**: Riordinamento dei membri del team (drag & drop), team multipli, condivisione del team, strategie o analisi di squadra.

---

### IT-13 - Ricerca Pokémon per numero del Pokédex

**Branch**: `feature/it-13-search-by-number`

- **Obiettivo**: Estendere la SearchBar del PokéDex per supportare la ricerca per numero del Pokédex, oltre alla già presente ricerca per nome. Digitando un numero e premendo Invio, il Pokémon corrispondente viene cercato tra i risultati in memoria. Se il numero supera il massimo disponibile (es. > 1302), viene mostrato un messaggio di errore appropriato. La ricerca numerica è locale (nessuna chiamata API aggiuntiva).
- **File coinvolti**:
  - `ViewModels/PokedexViewModel.cs` (modifica `SearchAsync`: rilevamento input numerico, lookup per ID nella lista cache, gestione errore "numero fuori range")
  - `Services/PokemonService.cs` (eventuale esposizione del conteggio totale Pokémon `TotalCount` dalla lista cache)
  - `Views/PokedexPage.xaml` (nessuna modifica strutturale; eventuale label per messaggio di errore numerico già coperta dallo stato errore esistente)
- **Risultato atteso**: Digitando un numero di Pokédex valido (es. "25") nella SearchBar e premendo Invio, la lista mostra solo quel Pokémon (Pikachu). Digitando un numero fuori range (es. "9999"), appare un messaggio di errore come "Pokémon number not found". Digitando "0" o negativi viene gestito come ricerca non valida. La ricerca per nome continua a funzionare normalmente.
- **Fuori scope**: Range di numeri (es. "1-10"), ricerca per tipo o altri parametri, filtro per generazione.

---

### IT-14 - Impostazioni e guida alla navigazione

**Branch**: `feature/it-14-settings`

- **Obiettivo**: Aggiungere una pagina di impostazioni accessibile tramite un'icona a forma di ingranaggio (⚙) nella toolbar in alto a destra. La pagina contiene: (1) il toggle tema chiaro/scuro (spostato dalla toolbar principale), (2) una guida testuale che spiega come navigare l'app: uso della SearchBar (nome e numero), visualizzazione dettaglio Pokémon, come attivare la versione shiny (toccando lo sprite), sezioni espandibili (Abilities, Moves), gestione preferiti, Team Builder, e il significato del prisma delle statistiche e delle efficacie di tipo.
- **File coinvolti**:
  - `Views/SettingsPage.xaml` / `.xaml.cs` (nuova pagina con ScrollView: sezione tema, sezione guida con titoli e paragrafi formattati)
  - `ViewModels/SettingsViewModel.cs` (nuovo ViewModel: proprietà `IsDarkMode`, comando `ToggleThemeCommand` che usa `IThemeService`)
  - `AppShell.xaml` / `AppShell.xaml.cs` (sostituire il `ToolbarItem` toggle tema con un'icona ingranaggio ⚙ che naviga a `SettingsPage`; registrare route `settings`)
  - `MauiProgram.cs` (registrazione `SettingsViewModel`, `SettingsPage`)
  - `Services/IThemeService.cs` / `ThemeService.cs` (invariati, già esistenti)
- **Risultato atteso**: Toccando l'icona ⚙ in alto a destra si apre la pagina Impostazioni. In alto, lo switch tema chiaro/scuro con label "Dark Mode". Sotto, una guida suddivisa in sezioni: "Search", "Pokémon Detail", "Shiny Pokémon", "Abilities & Moves", "Favorites", "Team Builder", "Stats & Types". Ogni sezione contiene 1-3 frasi esplicative in italiano. La guida è statica (testo hardcoded, non dipendente dallo stato dell'app).
- **Fuori scope**: Personalizzazione avanzata (font, lingua), cronologia, impostazioni account, esportazione dati.

---

### IT-15 - Profilo Allenatore Pokémon

**Branch**: `feature/it-15-trainer-profile`

- **Obiettivo**: Aggiungere nella pagina Impostazioni un pulsante "Trainer Profile" che apre una pagina dedicata al profilo dell'allenatore. L'utente può inserire il proprio nome allenatore, scegliere un'immagine profilo tra una selezione di volti degli allenatori delle serie Pokémon (Red, Blue, Ash, Misty, Brock, ecc.), e visualizzare la data di installazione dell'app ("Allenatore dal: gg/mm/aaaa"). I dati del profilo sono persistenti tramite `Preferences`.
- **File coinvolti**:
  - `Views/SettingsPage.xaml` (aggiunta pulsante "Trainer Profile" in fondo, sopra la guida)
  - `ViewModels/SettingsViewModel.cs` (comando `OpenProfileCommand` che naviga a `profile`)
  - `Views/TrainerProfilePage.xaml` / `.xaml.cs` (nuova pagina: form nome allenatore, selezione immagine profilo da griglia di volti trainer, label "Allenatore dal:" con data)
  - `ViewModels/TrainerProfileViewModel.cs` (nuovo ViewModel: `TrainerName`, `SelectedAvatarIndex`, lista `AvatarImages`, `InstallDate`, comandi `SaveProfileCommand`, `SelectAvatarCommand`, stati loading)
  - `AppShell.xaml.cs` (registrazione route `profile` per `TrainerProfilePage`)
  - `MauiProgram.cs` (registrazione `TrainerProfileViewModel`, `TrainerProfilePage`)
  - `Resources/Images/` (immagini PNG/SVG dei volti trainer: Red, Blue, Leaf, Ash, Misty, Brock, ecc. — circa 8-12 avatar)
- **Risultato atteso**: Nelle impostazioni, sotto lo switch tema, appare il pulsante "Trainer Profile". Toccandolo si apre la pagina profilo con: campo di testo per il nome, una griglia orizzontale di avatar trainer (immagini circolari), l'avatar selezionato evidenziato con un bordo colorato. In basso, la scritta "Allenatore dal: [data installazione app]". I dati (nome e avatar scelto) sono salvati automaticamente in `Preferences` e ripristinati all'apertura successiva. La data di installazione è calcolata una volta e mai modificabile.
- **Fuori scope**: Caricamento foto dalla galleria, modifica data installazione, statistiche allenatore, badge/achievements, condivisione profilo.

---

### IT-16 - Who's That Pokémon? (Mini-game silhouette)

**Branch**: `feature/it-16-guessing-game`

- **Obiettivo**: Aggiungere un quarto tab "Quiz" con un mini-game: indovinare il Pokémon mostrato in silhouette (immagine scurita). L'utente ha 3 tentativi per indovinare il nome. Se indovina, lo streak aumenta e viene mostrato un nuovo Pokémon. Se sbaglia 3 volte, la silhouette viene rivelata. Il pulsante "Skip" permette di passare al prossimo Pokémon senza penalità.
- **File coinvolti**:
  - `ViewModels/QuizViewModel.cs` (nuovo ViewModel: `CurrentPokemon`, `SilhouetteSprite`, `GuessText`, `Streak`, `AttemptsLeft`, `IsRevealed`, comandi `GuessCommand`, `SkipCommand`, `NewPokemonCommand`, gestione stati)
  - `Views/QuizPage.xaml` / `.xaml.cs` (nuova pagina: silhouette con Image + BoxView nero sovrapposto a opacità 0.88, Entry per il guess, label streak e tentativi, pulsante Skip, rivelazione con animazione `FadeTo`)
  - `AppShell.xaml` / `AppShell.xaml.cs` (nuovo quarto tab "Quiz" con icona `icon_quiz`)
  - `Resources/Images/icon_quiz.svg` (icona punto interrogativo per il tab)
  - `Services/IPokemonService.cs` (aggiunta metodo `GetRandomPokemonIdAsync` per ottenere un ID Pokémon casuale dal range disponibile)
  - `Services/PokemonService.cs` (implementazione random ID)
  - `MauiProgram.cs` (registrazione `QuizViewModel`, `QuizPage`)
- **Risultato atteso**: Toccando il tab "Quiz" si apre il mini-game. Un Pokémon casuale viene mostrato in silhouette (immagine visibile ma scurita da un overlay nero semitrasparente). L'utente digita il nome e preme Invio per indovinare. Se il nome è corretto (case-insensitive), lo streak aumenta di 1, la silhouette si dissolve con animazione `FadeTo(0)` e dopo un attimo appare un nuovo Pokémon. Se sbaglia, i tentativi scendono (3 → 2 → 1 → reveal). Dopo 3 errori, la silhouette si dissolve automaticamente rivelando il Pokémon e lo streak si azzera. Il pulsante "Skip" passa al prossimo Pokémon senza modificare lo streak. Lo stato (streak) è visibile in alto.
- **Fuori scope**: Classifica/highscore, timer, difficoltà variabile, generazioni filtrabili, persistenza dello streak, animazioni elaborate, suoni.

---

### IT-17 - Connessione Stitch MCP Proxy per UI design

**Branch**: `feature/it-17-stitch-proxy`

- **Obiettivo**: Configurare e connettere il proxy MCP di Stitch a questo progetto. Il proxy locale (Node.js) permette a opencode di comunicare con `stitch.googleapis.com/mcp` risolvendo il bug dei `$ref` cross-referenziati. Una volta attivo, Stitch potrà sincronizzare e applicare l'interfaccia grafica preparata su Stitch al progetto MAUI.
- **File coinvolti**:
  - `docs/stitch-proxy/stitch-proxy.mjs` (proxy Node.js già presente nel repository)
  - `docs/stitch-proxy/stitch-proxy-guide.md` (guida di installazione e utilizzo già presente)
  - `~/.config/opencode/stitch-proxy/` (cartella di installazione del proxy su macchina locale, da creare se non esiste)
  - `~/.config/opencode/opencode.json` (configurazione opencode con URL `http://127.0.0.1:9020/mcp` e API key di Stitch)
- **Risultato atteso**: Il proxy MCP di Stitch è installato e in esecuzione. opencode può comunicare con Stitch tramite il proxy locale. I comandi Stitch (`create_project`, `generate_screen_from_text`, ecc.) sono disponibili e funzionanti. L'interfaccia grafica preparata su Stitch può essere generata e importata nel progetto MAUI.
- **Fuori scope**: Modifiche al codice sorgente dell'app, creazione di nuove funzionalità, deployment su store, modifiche al proxy stesso.

---

### IT-18 - Implementazione interfaccia grafica tramite Stitch

**Branch**: `feature/it-18-stitch-ui`

- **Obiettivo**: Utilizzare Stitch per sincronizzare l'interfaccia grafica preparata (screens e design system) con il progetto MAUI. Tramite i comandi MCP di Stitch, generare o aggiornare le pagine XAML e i relativi ViewModel per allinearli al design definito su Stitch. Applicare il design system (colori, tipografia, forme) all'intero progetto.
- **File coinvolti**:
  - `src/PokeDex.MAUI/Resources/Styles/Colors.xaml` (aggiornamento colori dal design system Stitch)
  - `src/PokeDex.MAUI/Resources/Styles/Styles.xaml` (aggiornamento stili da Stitch)
  - `src/PokeDex.MAUI/Views/PokedexPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/DetailPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/FavoritesPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/TeamPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/QuizPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/SettingsPage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/TrainerProfilePage.xaml` (possibile aggiornamento layout da Stitch)
  - `src/PokeDex.MAUI/Views/AppShell.xaml` (eventuale aggiornamento navigazione/tab)
- **Risultato atteso**: L'interfaccia grafica del progetto rispecchia il design preparato su Stitch. I colori, la tipografia, le card, i pulsanti e i layout delle pagine principali sono coerenti con il design system Stitch. Il codice XAML aggiornato è funzionante e compila senza errori.
- **Fuori scope**: Aggiunta di nuove funzionalità non presenti nel design Stitch, refactoring di ViewModel/Services per motivi puramente estetici, test di navigazione (già coperti da iterazioni precedenti).

---

## Rischi tecnici

| Rischio | Probabilità | Impatto | Mitigazione |
|---|---|---|---|
| PokeAPI non disponibile | Bassa | Alto | Dati mock locali per sviluppo |
| JSON di risposta più complesso del previsto | Media | Medio | Parsing difensivo, test con Postman |
| Performance CollectionView con molte immagini | Media | Medio | Caching immagini, lazy loading |
| Gestione colori tipo Pokémon | Bassa | Basso | Converter statico con mappa tipi-colori |
| Contrasto tema scuro con colori tipo | Media | Medio | Testare ogni tipo su sfondo scuro; regolare palette se necessario |
| Caricamento lento per molte mosse (50+ per Pokémon) | Medio | Medio | Lazy loading solo alla prima espansione; caching delle mosse già caricate; limite mosse mostrate (es. prime 20) |
| Sprite shiny non disponibile per alcuni Pokémon | Media | Basso | Fallback silenzioso: se lo sprite shiny è null, il toggle non ha effetto visivo e non mostra stelline |
| Rendering lento del prisma su device deboli | Media | Basso | `GraphicsView` ridisegna solo su cambio dati; dimensione contenuta (250px); nessuna animazione |
| Descrizione abilità molto lunga (effetti complessi) | Bassa | Basso | Troncamento a 3 righe con `MaxLines=3` e `LineBreakMode="TailTruncation"` |
| Team pieno (6 Pokémon) e tentativo di aggiunta | Media | Basso | Pulsante disabilitato con messaggio "Team is full"; prima di aggiungere verificare se ci sono slot liberi |
| Ricerca per numero con input non numerico (es. "abc123") | Bassa | Basso | `int.TryParse` per distinguere nome da numero; fallback a ricerca per nome se il parsing fallisce |
| Testo guida troppo lungo su schermi piccoli | Bassa | Basso | `ScrollView` con padding adeguato; frasi concise (max 3 per sezione) |
| Immagini avatar mancanti o non caricate | Bassa | Medio | Usare risorse locali (non remote); fallback a placeholder grigio se l'immagine non è disponibile |
| Silhouette non distinguibile per Pokémon con forme complesse | Media | Basso | Opacità BoxView regolabile; test con vari Pokémon (forme tonde, spigolose, sottili) |
| Fetch casuale lento (2 chiamate API per ogni Pokémon) | Media | Basso | Usare lista cache per ID casuale; pre-caricare il prossimo Pokémon in background |
| Proxy Node.js già in esecuzione su porta 9020 | Bassa | Basso | Script start-opencode rileva il conflitto e non avvia un secondo proxy; kill manuale se necessario |
| Errore `can't resolve reference` ancora presente | Bassa | Alto | Il proxy rimuove i `$ref` dalla risposta; se il bug persiste, aprire issue su opencode |
| Tempi stretti | Alta | Alto | Prioritizzare MVP su funzionalità opzionali |

## Strategia di testing

- Test manuale su feature singole dopo ogni iterazione.
- Casi limite documentati nella matrice di test.
- Smoke test manuale Android a fine MVP.
- Per IT-07: test su entrambi i temi (chiaro/scuro) su ogni pagina, verifica persistenza dopo riavvio, test su emulatore con tema di sistema diverso.
- Per IT-08: test su Pokémon con poche mosse (es. Magikarp) e con molte mosse (es. Mew); verifica lazy loading (nessuna chiamata API finché la sezione non viene espansa); verifica descrizione in inglese; test collasso/espansione multipla.
- Per IT-09: test shiny su Pokémon con sprite shiny disponibile (es. Charizard nero) e su Pokémon senza sprite shiny (es. alcuni leggendari); verifica che le stelline ✨ compaiano/scompaiano correttamente; test toggle multiplo (shiny/normale/shiny); verifica che lo sprite HD shiny sia visibile e proporzionato.
- Per IT-10: test prisma su Pokémon con stats bilanciate (es. Mew, tutte 100), stats sbilanciate (es. Shuckle: DEF 230, ATK 10), e stats massime (es. Pokémon con 255 in una statistica); verifica che i nomi contratti (HP, ATK, DEF, SPA, SPD, SPE) siano leggibili; test tema scuro (griglia ed etichette leggibili su sfondo scuro); verifica colore prisma coerente col primo tipo.
- Per IT-11: test su Pokémon con abilità normale (es. Blastoise: Torrent), abilità nascosta (es. Venusaur: Chlorophyll con badge Hidden), e nessuna abilità extra; verifica lazy loading (nessuna chiamata `/ability/` senza espansione); test descrizione in inglese; test collasso/espansione multipla.
- Per IT-12: test aggiunta Pokémon al team da dettaglio; verifica che il pulsante cambi stato (Add/Remove); test team pieno (6 Pokémon) con messaggio "Team is full"; test rimozione dal tab Team e sincronizzazione con pulsante dettaglio; test persistenza team dopo riavvio; test navigazione tra i 3 tab; test slot vuoti con placeholder "Empty Slot".
- Per IT-13: test ricerca per numero valido (es. "1" → Bulbasaur, "25" → Pikachu); test ricerca per numero fuori range (es. "9999" → errore); test input non numerico misto (es. "abc123" → ricerca per nome); test "0" o negativo → errore; verifica che la ricerca per nome continui a funzionare normalmente.
- Per IT-14: test apertura impostazioni da icona ⚙; test toggle tema da impostazioni (verifica che funzioni come prima); test scroll guida completa; test che la guida sia leggibile in entrambi i temi; test navigazione back da impostazioni alle pagine precedenti.
- Per IT-15: test apertura profilo da impostazioni; test inserimento nome allenatore e salvataggio; test selezione avatar (tap su un volto, bordo evidenziato); test persistenza nome e avatar dopo riavvio; test che la data installazione sia corretta e non modificabile; test back da profilo a impostazioni.
- Per IT-16: test silhouette visibile (immagine Pokémon scurita da overlay nero); test guess corretta (nome case-insensitive, streak incrementa); test guess errata (tentativi decrementati); test 3 tentativi esauriti (reveal automatico, streak azzerato); test pulsante Skip (nuovo Pokémon, streak invariato); test che la silhouette si dissolva con animazione FadeTo; test navigazione tra tab Quiz e altri tab.
- Per IT-17: test installazione proxy (copia file in `~/.config/opencode/stitch-proxy/`); test avvio proxy (`node stitch-proxy.mjs` risponde su `127.0.0.1:9020`); test connessione opencode a Stitch tramite proxy (comando `create_project` o `generate_screen_from_text` disponibile e funzionante); test generazione di un screen di prova e verifica che i file MAUI vengano creati correttamente.
- Per IT-18: test generazione/aggiornamento di ogni screen tramite Stitch; verifica che i file XAML generati compilino senza errori; test visivo su emulatore per verificare che il layout corrisponda al design Stitch; verifica che il design system (colori, font, forme) sia applicato correttamente su tutte le pagine; test di regressione su funzionalità esistenti dopo le modifiche XAML.
- Eventuali test automatici su logica non-UI (service, parsing DTO) in IT-06.

## Definition of Done

Una iterazione si considera conclusa quando:
- Il codice compila senza errori.
- La feature è testata su emulatore o device Android.
- Il log di iterazione (`docs/iterations/it-XX-nome-corto.md`) è compilato.
- `docs/test-matrix.md` è aggiornato con i test eseguiti.
- Il codice è stato revisionato (letto e compreso).
- Il feature branch è mergiato in `develop`.
