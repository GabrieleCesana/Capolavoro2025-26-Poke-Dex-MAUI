# IT-07 - Tema chiaro/scuro con persistenza

## Obiettivo
Implementare il toggle tema chiaro/scuro con persistenza via `Preferences`. Applicare `AppThemeBinding` coerente su tutte le pagine. Aggiungere pulsante toggle nella toolbar Shell.

## Piano
- Creare `Services/IThemeService.cs` e `ThemeService.cs` con logica toggle + `Preferences`
- Applicare tema salvato all'avvio in `App.xaml.cs` via `IPlatformApplication.Services`
- Aggiungere `ToolbarItem` con icona sole/luna in `AppShell.xaml`
- Gestire toggle in `AppShell.xaml.cs` con code-behind (eccezione pragmatica per Shell)
- Registrare `IThemeService` e `AppShell` in `MauiProgram.cs`
- Verificare `AppThemeBinding` esistente su tutte le pagine
- Build e verifica

## File creati
- `src/PokeDex.MAUI/Services/IThemeService.cs`
- `src/PokeDex.MAUI/Services/ThemeService.cs`

## File modificati
| File | Modifica |
|---|---|
| `App.xaml.cs` | risoluzione AppShell da DI via `IPlatformApplication.Services` |
| `AppShell.xaml` | aggiunto `Shell.ToolbarItems` con `ToolbarItem` toggle tema (☾/☀) |
| `AppShell.xaml.cs` | iniettato `IThemeService`, handler `OnToggleThemeClicked`, `UpdateThemeIcon` |
| `MauiProgram.cs` | registrato `IThemeService` singleton + `AppShell` transient |

## Scelte tecniche
- **`UserAppTheme`**: MAUI built-in `Application.Current.UserAppTheme` per applicare il tema runtime (Dark/Light).
- **`Preferences`**: chiave `app_theme` con valori `"dark"`/`"light"`. Persiste al riavvio.
- **ToolbarItem**: unicorno ☾ (luna calante, tema chiaro) / ☀ (sole nero, tema scuro) nella toolbar Shell. Visibile su tutte le pagine.
- **AppShell via DI**: risolto con `IPlatformApplication.Current.Services.GetRequiredService<AppShell>()` per supportare constructor injection.
- **Tradeoff code-behind**: `OnToggleThemeClicked` in `AppShell.xaml.cs` è un'eccezione pragmatica. Shell non supporta binding ViewModel nativo per `ToolbarItem`. Il service è comunque iniettato, non istanziato direttamente.

## Verifica AppThemeBinding
Le pagine esistenti usano già `AppThemeBinding` per sfondi (`BackgroundColor`) e colori (`TextColor`):
- `PokedexPage.xaml`: `BackgroundColor="{AppThemeBinding Light=White, Dark=#1E1E1E}"` sulle card
- `DetailPage.xaml`: idem + stella dorata (`Light=#F5C518, Dark=#FFD700`)
- `FavoritesPage.xaml`: idem

Nessuna modifica XAML necessaria: il tema si applica correttamente tramite `UserAppTheme`.

## Test eseguiti
- [x] T35: Toggle chiaro → scuro
- [x] T36: Toggle scuro → chiaro
- [x] T37: Persistenza dopo riavvio
- [x] T38: Leggibilità colori tipo su tema scuro
- [x] T39: Pagina Preferiti su tema scuro
- [x] T40: Ricerca su tema scuro
- [x] T41: Stats ProgressBar su tema scuro

## Problemi trovati
- **`ToolbarItem.Text` Unicode non scalabile**: icone Unicode ☾/☀ troppo piccole e senza controllo colore. Fix: SVG dedicati (`icon_sun`, `icon_moon`, `icon_sun_white`) via `IconImageSource`.
- File lock Visual Studio su APK packaging. Compilazione C# OK.

## Esito
Completato. Tutti i test passati (T35-T41). Build OK. Progetto completato.
