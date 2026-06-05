# Specifica del progetto

## Titolo del progetto

PokéDex MAUI

## Descrizione sintetica

PokéDex MAUI è una enciclopedia Pokémon completa con elenchi paginati, statistiche dettagliate,
tipi, abilità e funzionalità di preferiti. L'app consuma la PokeAPI pubblica per offrire dati
aggiornati e ricchi su tutti i Pokémon.

## Utente target

- Appassionati di Pokémon che vogliono consultare dati dettagliati sui Pokémon.
- Giocatori che cercano statistiche, tipi e debolezze per costruire strategie.
- Contesto d'uso: consultazione rapida su dispositivo mobile, sia online che con accesso ai preferiti salvati localmente.

## Problema affrontato

Consultare rapidamente statistiche, tipi, evoluzioni e dettagli di ogni Pokémon senza dover
aprire un browser, navigare siti pesanti o scaricare app piene di pubblicità.

## Obiettivi del progetto

- O1: Fornire una lista navigabile e ricercabile di tutti i Pokémon con caricamento progressivo.
- O2: Mostrare una schermata di dettaglio completa con sprite, tipo, peso, altezza e statistiche base.
- O3: Permettere il salvataggio locale dei Pokémon preferiti con persistenza SQLite.
- O4: Garantire una navigazione fluida tra lista e dettaglio.
- O5: Gestire correttamente stati di caricamento, errore e assenza di dati.

## Funzionalità obbligatorie (MVP)

- F1: Lista Pokémon con sprite e nome, caricamento progressivo (paginazione / infinite scroll).
- F2: Ricerca Pokémon per nome tramite SearchBar.
- F3: Schermata di dettaglio con immagine (sprite), tipo/i, peso, altezza e statistiche base (HP, Attack, Defense, Sp. Attack, Sp. Defense, Speed).
- F4: Salvataggio dei Pokémon preferiti in locale (SQLite), visualizzabili in una pagina dedicata.
- F5: Navigazione Shell tra lista (PokéDex), ricerca, dettaglio e preferiti.
- F6: Gestione stati UI: loading, errore, empty state, dati caricati.

## Funzionalità opzionali (post-MVP)

- FO1: Filtri per tipo (Fuoco, Acqua, Erba, ecc.) e per generazione.
- FO2: Grafico radar per le statistiche base del Pokémon.
- FO3: Costruzione di un Team personale (6 Pokémon) con persistenza SQLite.
- FO4: Visualizzazione delle evoluzioni del Pokémon selezionato.
- FO5: Confronto tra due Pokémon selezionati.
- FO6: Tema chiaro/scuro.

## Non-obiettivi

- Autenticazione utente o account personali.
- Backend custom (si usa solo PokeAPI pubblica).
- Notifiche push.
- Multiplayer o funzionalità social.
- Sincronizzazione cloud dei preferiti.

## API esterne

| API | Scopo | Endpoint principali | Autenticazione | Limiti noti |
|---|---|---|---|---|
| PokeAPI | Dati Pokémon | GET /api/v2/pokemon?limit=20&offset=0, GET /api/v2/pokemon/{id/nome}, GET /api/v2/pokemon-species/{id} | Nessuna | Rate limit generoso per uso didattico |

## Dati locali

- Preferiti: SQLite (tabella con id, nome, sprite URL, tipo principale, data aggiunta).
- Impostazioni: Preferences (tema, ultima ricerca, preferenze UI).

## Schermate principali

| Schermata | Scopo | Componenti MAUI | Dati mostrati | Azioni possibili |
|---|---|---|---|---|
| PokéDex (lista) | Elenco Pokémon con sprite e nome | CollectionView, Image, ActivityIndicator | Lista paginata di Pokémon (nome, sprite) | Scroll infinito, tap per dettaglio |
| Search | Ricerca Pokémon per nome | SearchBar, CollectionView | Risultati filtrati per nome | Cercare, selezionare |
| Detail | Dettaglio Pokémon | ScrollView, Grid, ProgressBar, Image | Sprite, tipo, peso, altezza, statistiche base, abilità | Aggiungere/rimuovere preferito |
| Favorites | Preferiti salvati | CollectionView, SwipeView | Lista Pokémon preferiti | Rimuovere, aprire dettaglio |

## Navigazione prevista

Struttura Shell con TabBar:
- Tab 1: PokéDex (lista con SearchBar integrata)
- Tab 2: Favorites

Route registrate:
- `detail` → DetailPage (riceve Pokémon ID o nome come parametro)

Flusso: PokéDex/Search → tap elemento → Detail ↔ aggiungi/rimuovi preferito → Favorites

## Permessi richiesti

- [x] Internet (ACCESS_NETWORK_STATE, INTERNET)

## Vincoli

- Target principale: Android (API level 24+).
- Framework: .NET MAUI (.NET 8 o 9).
- Architettura: MVVM con CommunityToolkit.Mvvm.
- Navigazione: esclusivamente Shell.
- Nessuna libreria UI di terze parti non motivata.
- App single-user, no backend custom.
- Sviluppo iterativo con workflow Man-in-the-Loop.

## Criteri di accettazione

- **Lista**: Dato che l'utente apre l'app, quando scrolla la lista, allora i Pokémon vengono caricati progressivamente a gruppi di 20 con sprite e nome visibili.
- **Ricerca**: Dato che l'utente digita un nome nella SearchBar, quando preme Invio, allora la lista mostra solo i Pokémon il cui nome corrisponde alla query.
- **Dettaglio**: Dato che l'utente seleziona un Pokémon dalla lista, quando la pagina si apre, allora vengono mostrati sprite, tipo/i, peso, altezza e statistiche base con barre di progresso.
- **Preferiti**: Dato che l'utente è nella pagina dettaglio, quando preme "Aggiungi ai preferiti", allora il Pokémon viene salvato in SQLite e appare nella pagina Preferiti.
- **Persistenza**: Dato che l'utente ha aggiunto Pokémon ai preferiti, quando chiude e riapre l'app, allora i preferiti sono ancora presenti.
- **Gestione errori**: Dato che la rete non è disponibile, quando l'utente tenta di caricare dati, allora viene mostrato un messaggio di errore chiaro con opzione "Riprova".

## Casi limite da considerare

- Input vuoto nella ricerca.
- Ricerca senza risultati.
- Rete assente durante il caricamento della lista o del dettaglio.
- Risposta API con JSON incompleto o malformato.
- Sprite non disponibile (placeholder).
- Doppio tap rapido su elementi della lista.
- Lista con molti elementi scrollata velocemente.
- Aggiunta duplicata di un Pokémon ai preferiti.
- Rimozione preferito mentre il dettaglio è aperto.

## Rischi principali

| Rischio | Probabilità | Impatto | Mitigazione |
|---|---|---|---|
| R1: PokeAPI non disponibile durante sviluppo | Bassa | Alto | Dati mock locali per sviluppo e test |
| R2: Rate limit PokeAPI | Bassa | Basso | Caricamento progressivo, caching immagini |
| R3: JSON con struttura inattesa | Media | Medio | Parsing difensivo con valori di default |
| R4: Performance scrolling con molte immagini | Media | Medio | Caching immagini, lazy loading |
| R5: Tempi stretti per rifinitura UI | Media | Medio | Prioritizzare MVP, rimandare features opzionali |

## Versione MVP

L'app deve permettere: visualizzare la lista Pokémon con scroll infinito, cercare per nome,
aprire il dettaglio con statistiche complete, salvare e visualizzare i preferiti in locale.
La gestione degli errori e degli stati di caricamento deve essere presente.
La navigazione tra tutte le schermate deve funzionare correttamente.
