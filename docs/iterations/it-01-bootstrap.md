# IT-01 - Bootstrap progetto MAUI e Shell di base

## Obiettivo
Creare il progetto .NET MAUI, configurare Shell con TabBar, aggiungere pagine placeholder e dependency injection minima.

## Piano
- Creare il progetto MAUI da template con `dotnet new maui`
- Aggiungere il pacchetto NuGet `CommunityToolkit.Mvvm`
- Creare la struttura di cartelle: `Views/`, `ViewModels/`, `Models/`, `Services/`, `Converters/`
- Creare i ViewModel placeholder: `PokedexViewModel`, `FavoritesViewModel`, `DetailViewModel`
- Creare le View placeholder: `PokedexPage`, `FavoritesPage`, `DetailPage`
- Configurare `AppShell.xaml` con `TabBar` (PokéDex, Favorites)
- Registrare la route `detail` in `AppShell.xaml.cs`
- Configurare DI in `MauiProgram.cs` per ViewModels e Pages
- Rimuovere i file template di default (`MainPage.xaml`, `MainPage.xaml.cs`)
- Verificare compilazione per Android

## File coinvolti nella specifica
- `docs/spec.md` (navigazione prevista, schermate principali)
- `docs/plan.md` (IT-01)
- `docs/architecture.md` (struttura cartelle, DI, navigazione)

## File creati
- `src/PokeDex.MAUI/Views/PokedexPage.xaml`
- `src/PokeDex.MAUI/Views/PokedexPage.xaml.cs`
- `src/PokeDex.MAUI/Views/FavoritesPage.xaml`
- `src/PokeDex.MAUI/Views/FavoritesPage.xaml.cs`
- `src/PokeDex.MAUI/Views/DetailPage.xaml`
- `src/PokeDex.MAUI/Views/DetailPage.xaml.cs`
- `src/PokeDex.MAUI/ViewModels/PokedexViewModel.cs`
- `src/PokeDex.MAUI/ViewModels/FavoritesViewModel.cs`
- `src/PokeDex.MAUI/ViewModels/DetailViewModel.cs`

## File modificati
- `src/PokeDex.MAUI/AppShell.xaml` (sostituito ShellContent singolo con TabBar a 2 tab)
- `src/PokeDex.MAUI/AppShell.xaml.cs` (aggiunta registrazione route `detail`)
- `src/PokeDex.MAUI/MauiProgram.cs` (aggiunte registrazioni DI per ViewModels e Pages)
- `src/PokeDex.MAUI/PokeDex.MAUI.csproj` (aggiunto `CommunityToolkit.Mvvm`)

## File rimossi
- `src/PokeDex.MAUI/MainPage.xaml`
- `src/PokeDex.MAUI/MainPage.xaml.cs`

## Test eseguiti
- [x] T01: Compilazione progetto (`dotnet build -f net10.0-android`) - Build completata senza errori
- [x] T02: Avvio app su emulatore - App si apre con TabBar visibile (PokéDex, Favorites)
- [x] T03: Navigazione tra tab - Le pagine si alternano correttamente

## Problemi trovati
- Nessun problema riscontrato.

## Esito
Completato. Build OK, avvio su emulatore OK, navigazione tab OK. Pronto per IT-02.
