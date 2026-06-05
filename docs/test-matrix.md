# Matrice di test

## Obiettivo

Documentare le verifiche eseguite sul progetto in modo sistematico.
Ogni test ha un identificativo, un'area, una descrizione e un esito.
I test sono raggruppati per iterazione di competenza.

---

## IT-01 - Bootstrap e Shell

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T01 | Build | Compilazione progetto | `dotnet build` | Build completata senza errori | ✅ | IT-01 |
| T02 | Navigazione | Avvio app su emulatore | Avviare app | App si apre con TabBar visibile (PokéDex, Favorites) | ✅ | IT-01 |
| T03 | Navigazione | Navigazione tra tab | Toccare tab Favorites, poi PokéDex | Le pagine si alternano correttamente | ✅ | IT-01 |

---

## IT-02 - Lista Pokémon con paginazione

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T04 | API | Caricamento prima pagina | Aprire app | Lista con 20 Pokémon visibili (nome + sprite) | ✅ | IT-02 |
| T05 | API | Infinite scroll | Scrollare fino in fondo alla lista | Altri 20 Pokémon caricati in coda | ✅ | IT-02 |
| T06 | UI | Stato loading | Aprire app | ActivityIndicator visibile durante caricamento | ✅ | IT-02 |
| T07 | API | Rete assente | Disattivare WiFi, aprire app | Messaggio errore + pulsante Riprova | ✅ | IT-02 |
| T08 | API | Riprova dopo errore | In stato errore, toccare Riprova | Nuovo tentativo di caricamento | ✅ | IT-02 |
| T09 | UI | Sprite non disponibile | (se API restituisce sprite null) | Placeholder mostrato al posto dello sprite | ✅ | IT-02 |

---

## IT-03 - Ricerca per nome

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T10 | Input | Ricerca valida | Digitare "pikachu", premere Invio | Lista filtrata con Pokémon corrispondenti | ✅ | IT-03 |
| T11 | Input | Ricerca senza risultati | Digitare "xyz123", premere Invio | Messaggio "Nessun Pokémon trovato" | ✅ | IT-03 |
| T12 | Input | Ricerca vuota | Lasciare SearchBar vuota, premere Invio | Lista originale o messaggio "Inserire un nome" | ✅ | IT-03 |
| T13 | Input | Ricerca parziale | Digitare "char" | Pokémon con nome contenente "char" mostrati | ✅ | IT-03 |

---

## IT-04 - Dettaglio Pokémon

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T14 | Navigazione | Apertura dettaglio da lista | Toccare un Pokémon nella lista | Pagina dettaglio si apre con dati corretti | ✅ | IT-04 |
| T15 | UI | Dati dettaglio completi | Aprire dettaglio di Pikachu | Sprite, tipo (Electric), peso, altezza, 6 stats visibili | ✅ | IT-04 |
| T16 | UI | Statistiche con ProgressBar | Aprire dettaglio qualsiasi Pokémon | 6 ProgressBar mostrano valori proporzionali (max 255) | ✅ | IT-04 |
| T17 | UI | Tipo con colore | Aprire dettaglio Pokémon Fuoco | Tipo visualizzato con colore rosso/arancione | ✅ | IT-04 |
| T18 | Navigazione | Tasto back da dettaglio | Premere back dal dettaglio | Torna alla lista precedente, scroll position conservata | ✅ | IT-04 |
| T19 | API | Dettaglio con rete assente | Disattivare WiFi, aprire dettaglio | Messaggio errore + pulsante Riprova | ✅ | IT-04 |
| T20 | UI | Stato loading dettaglio | Aprire dettaglio Pokémon | ActivityIndicator visibile durante caricamento | ✅ | IT-04 |
| T21 | UI | Sprite dettaglio non disponibile | (se API restituisce sprite null) | Placeholder mostrato | ✅ | IT-04 |

---

## IT-05 - Preferiti locali

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T22 | Persistenza | Aggiunta preferito | Aprire dettaglio, toccare stella | Pokémon salvato, stella si riempie (★) | ✅ | IT-05 |
| T23 | Persistenza | Lista preferiti popolata | Andare al tab Favorites | Pokémon aggiunto visibile nella lista | ✅ | IT-05 |
| T24 | Persistenza | Apertura dettaglio da preferiti | Toccare un preferito nella lista Favorites | Dettaglio si apre con dati caricati | ✅ | IT-05 |
| T25 | Persistenza | Persistenza dopo riavvio | Aggiungere preferito, chiudere e riaprire app | Preferito ancora presente nella lista Favorites | ✅ | IT-05 |
| T26 | Persistenza | Rimozione preferito con swipe | Swipe sinistra su preferito, toccare Elimina | Elemento rimosso dalla lista | ✅ | IT-05 |
| T27 | Persistenza | Rimozione preferito da dettaglio | Aprire dettaglio Pokémon preferito, toccare ★ | Pokémon rimosso dai preferiti | ✅ | IT-05 |
| T28 | Persistenza | Aggiunta duplicata | Aggiungere un Pokémon già preferito | Nessun duplicato | ✅ | IT-05 |

---

## IT-06 - Hardening MVP

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T29 | Device | Tema chiaro | Verificare app con tema chiaro | UI leggibile e coerente | ⬜ | IT-06 |
| T30 | Device | Tema scuro | Attivare tema scuro Android | UI leggibile e coerente | ⬜ | IT-06 |
| T31 | Device | Rotazione schermo | Ruotare dispositivo durante caricamento | UI non crasha, layout adattato | ⬜ | IT-06 |
| T32 | Input | Doppio tap rapido | Toccare rapidamente due volte un Pokémon | Si apre un solo dettaglio, nessun crash | ⬜ | IT-06 |
| T33 | Build | Build Release Android | `dotnet publish -f net8.0-android -c Release` | Build completata senza errori | ⬜ | IT-06 |
| T34 | API | Timeout richiesta | Simulare rete lenta o timeout | Messaggio timeout mostrato, app non bloccata | ⬜ | IT-06 |

---

## IT-07 - Tema chiaro/scuro

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T35 | UI | Toggle tema chiaro → scuro | Toccare pulsante tema | Interfaccia passa a tema scuro: sfondo scuro, testo chiaro, bordi visibili | ✅ | IT-07 |
| T36 | UI | Toggle tema scuro → chiaro | Toccare pulsante tema (di nuovo) | Interfaccia torna a tema chiaro | ✅ | IT-07 |
| T37 | Persistenza | Tema persiste dopo riavvio | Cambiare tema, chiudere e riaprire app | Il tema scelto è ancora applicato | ✅ | IT-07 |
| T38 | UI | Leggibilità colori tipo su tema scuro | Tema scuro, aprire dettaglio Pokémon | I badge dei tipi rimangono leggibili (testo bianco su sfondo colorato) | ✅ | IT-07 |
| T39 | UI | Pagina Preferiti su tema scuro | Tema scuro, aprire tab Favorites | Lista preferiti leggibile, swipe visibile | ✅ | IT-07 |
| T40 | UI | Ricerca su tema scuro | Tema scuro, usare SearchBar | Testo e risultati leggibili | ✅ | IT-07 |
| T41 | UI | Stats ProgressBar su tema scuro | Tema scuro, aprire dettaglio | Barre di progresso visibili e proporzionate | ✅ | IT-07 |

---

## IT-08 - Mosse Pokémon

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T42 | UI | Sezione mosse collassata di default | Aprire dettaglio Pokémon | Sezione "Moves" visibile ma collassata (nessuna mossa caricata) | ✅ | IT-08 |
| T43 | UI | Espansione sezione mosse | Toccare "Moves" per espandere | Lista mosse caricata: nome, tipo, PP, potenza, descrizione visibili | ✅ | IT-08 |
| T44 | UI | Tipo mossa con colore | Espandere mosse di Pikachu | Mossa "Thunder Shock" con badge tipo Electric giallo | ✅ | IT-08 |
| T45 | UI | Potenza assente (mossa status) | Espandere mosse di un Pokémon con mosse status | Mostrato "—" al posto della potenza | ✅ | IT-08 |
| T46 | UI | Descrizione mossa in inglese | Espandere mosse | La descrizione dell'effetto è mostrata in inglese | ✅ | IT-08 |
| T47 | UI | Collasso sezione mosse | Toccare "Moves" per collassare | Lista mosse nascosta, sezione collassata | ✅ | IT-08 |
| T48 | API | Lazy loading mosse | Aprire dettaglio senza espandere mosse | Nessuna chiamata API `/move/{id}` finché la sezione non viene espansa | ✅ | IT-08 |
| T49 | UI | Molte mosse (50+) | Espandere mosse di Mew | Lista scorrevole, performance accettabile | ✅ | IT-08 |

---

## IT-09 - Versione Shiny

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T50 | UI | Toggle shiny su immagine | Toccare sprite Pokémon nel dettaglio | Immagine passa a versione shiny HD, accanto al nome compaiono ✨ | ✅ | IT-09 |
| T51 | UI | Toggle shiny inverso | Toccare di nuovo lo sprite shiny | Immagine torna alla versione normale, ✨ scompaiono | ✅ | IT-09 |
| T52 | UI | Stelline ✨ accanto al nome | Attivare modalità shiny | Stelline ✨ visibili accanto al nome del Pokémon | ✅ | IT-09 |
| T53 | UI | Pokémon senza sprite shiny | Toccare sprite di Pokémon senza variante shiny | Nessun cambiamento visibile, nessuna stellina, nessun crash | ✅ | IT-09 |
| T54 | UI | Toggle multiplo | Toccare sprite 3+ volte alternando | Lo sprite alterna correttamente normale ↔ shiny a ogni tocco | ✅ | IT-09 |
| T55 | UI | Sprite shiny HD visibile | Toggle shiny su Charizard | Sprite shiny nero di Charizard visibile in HD, proporzionato | ✅ | IT-09 |

---

## IT-10 - Grafico radar (prisma) statistiche

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T56 | UI | Prisma visibile sotto stats | Aprire dettaglio Pokémon | Prisma esagonale visibile con 6 vertici etichettati (HP, ATK, DEF, SPA, SPD, SPE) | ✅ | IT-10 |
| T57 | UI | Area proporzionale alle stats | Aprire dettaglio di Mew (100 uniformi) | Esagono regolare, area uniforme su tutti i lati | ✅ | IT-10 |
| T58 | UI | Stats sbilanciate | Aprire dettaglio di Shuckle (DEF 230, ATK 10) | Prisma deformato: vertice DEF molto esteso, ATK quasi al centro | ✅ | IT-10 |
| T59 | UI | Colore prisma = primo tipo | Aprire dettaglio Charmander (Fuoco) | Area prisma color arancione (#EE8130) | ✅ | IT-10 |
| T60 | UI | Etichette contratte leggibili | Aprire dettaglio qualsiasi Pokémon | HP, ATK, DEF, SPA, SPD, SPE visibili e centrati sui vertici | ✅ | IT-10 |
| T61 | UI | Grid di riferimento a 5 livelli | Aprire dettaglio qualsiasi Pokémon | Linee guida esagonali a 50, 100, 150, 200, 255 | ✅ | IT-10 |
| T62 | UI | Tema scuro leggibile | Tema scuro, aprire dettaglio | Griglia ed etichette bianche/grigie su sfondo scuro | ✅ | IT-10 |

---

## IT-11 - Abilità (passive) del Pokémon

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T63 | UI | Sezione Abilities collassata | Aprire dettaglio Pokémon | Sezione "Abilities" visibile ma collassata di default | ✅ | IT-11 |
| T64 | UI | Espansione e caricamento abilità | Toccare "Show Abilities" | Nome abilità, descrizione EN, eventuale badge "Hidden" visibili | ✅ | IT-11 |
| T65 | UI | Abilità normale (non nascosta) | Espandere abilità di Blastoise | "Torrent" visibile senza badge Hidden | ✅ | IT-11 |
| T66 | UI | Abilità nascosta con badge | Espandere abilità di Venusaur | "Chlorophyll" con badge arancione "Hidden" | ✅ | IT-11 |
| T67 | URL | Descrizione abilità in inglese | Espandere abilità di qualsiasi Pokémon | Effetto descritto in inglese (es. "Powers up Water-type moves...") | ✅ | IT-11 |
| T68 | API | Lazy loading abilità | Aprire dettaglio senza espandere Abilities | Nessuna chiamata API `/ability/` finché la sezione non viene espansa | ✅ | IT-11 |
| T69 | UI | Collasso sezione abilità | Toccare di nuovo per collassare | Lista abilità nascosta | ✅ | IT-11 |

---

## IT-12 - Team Builder

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T70 | UI | Terzo tab Team visibile | Avviare app | Tab "Team" visibile nella barra inferiore con icona | ✅ | IT-12 |
| T71 | UI | Team vuoto (6 slot placeholder) | Aprire tab Team senza Pokémon aggiunti | 6 slot con placeholder "Empty Slot" visibili | ✅ | IT-12 |
| T72 | Persistenza | Aggiungi Pokémon al team | Dettaglio → "Add to Team" | Pokémon aggiunto al primo slot libero, pulsante diventa "Remove from Team" | ✅ | IT-12 |
| T73 | UI | Team mostra sprite e tipo | Aprire tab Team dopo aggiunta | Slot mostra sprite HD e tipo colorato del Pokémon | ✅ | IT-12 |
| T74 | Persistenza | Rimuovi dal team (da dettaglio) | Dettaglio Pokémon già in team → "Remove from Team" | Pokémon rimosso, slot si libera, pulsante torna "Add to Team" | ✅ | IT-12 |
| T75 | UI | Rimuovi dal team (da tab Team) | Tab Team → tocca "Remove" su uno slot | Pokémon rimosso, slot torna placeholder | ✅ | IT-12 |
| T76 | Persistenza | Team pieno (6 Pokémon) | Aggiungere 6 Pokémon, poi tentare il settimo | Messaggio "Team is full" o pulsante disabilitato | ✅ | IT-12 |
| T77 | Persistenza | Persistenza dopo riavvio | Aggiungere Pokémon al team, chiudere e riaprire app | Team ancora popolato con gli stessi Pokémon | ✅ | IT-12 |
| T78 | Navigazione | Apri dettaglio da Team | Toccare uno slot occupato nel tab Team | Dettaglio Pokémon si apre con dati caricati | ✅ | IT-12 |

---

## IT-13 - Ricerca per numero Pokédex

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T79 | Input | Ricerca per numero valido | Digitare "25", premere Invio | Lista mostra solo Pikachu (#25) | ✅ | IT-13 |
| T80 | Input | Ricerca per numero fuori range | Digitare "9999", premere Invio | Messaggio errore: "Pokémon number not found" | ✅ | IT-13 |
| T81 | Input | Ricerca per "0" o negativo | Digitare "0", premere Invio | Messaggio errore o nessun risultato | ✅ | IT-13 |
| T82 | Input | Input misto (numero + testo) | Digitare "abc123", premere Invio | Ricerca per nome (non per numero), comportamento coerente | ✅ | IT-13 |
| T83 | Input | Ricerca per nome (regressione) | Digitare "char", premere Invio | Lista filtrata per nome "char" (Charmander, Charizard...) | ✅ | IT-13 |

---

## IT-14 - Impostazioni e guida alla navigazione

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T84 | Navigazione | Apertura impostazioni | Toccare icona ⚙ nella toolbar | Pagina Impostazioni si apre | ✅ | IT-14 |
| T85 | UI | Toggle tema da impostazioni | Nella pagina impostazioni, attivare/disattivare "Dark Mode" | Tema cambia correttamente chiaro↔scuro | ✅ | IT-14 |
| T86 | UI | Guida visibile e scrollabile | Scorrere la pagina impostazioni | Tutte le sezioni della guida sono visibili e leggibili | ✅ | IT-14 |
| T87 | UI | Guida leggibile tema scuro | Tema scuro, aprire impostazioni | Testo guida leggibile su sfondo scuro | ✅ | IT-14 |
| T88 | Navigazione | Back da impostazioni | Premere back dalle impostazioni | Torna alla pagina precedente | ✅ | IT-14 |

---

## IT-15 - Profilo Allenatore Pokémon

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T89 | Navigazione | Apertura profilo da impostazioni | Impostazioni → "Trainer Profile" | Pagina profilo si apre | ✅ | IT-15 |
| T90 | Input | Inserimento nome allenatore | Digitare un nome nel campo testo | Nome visualizzato e salvato | ✅ | IT-15 |
| T91 | UI | Selezione avatar | Toccare un volto trainer nella griglia | Avatar evidenziato con bordo, selezione salvata | ✅ | IT-15 |
| T92 | Persistenza | Persistenza nome e avatar | Modificare nome/avatar, chiudere e riaprire app | Nome e avatar ripristinati correttamente | ✅ | IT-15 |
| T93 | UI | Data installazione visibile | Aprire profilo | Scritta "Trainer since: gg/mm/aaaa" con data corretta | ✅ | IT-15 |
| T94 | UI | Data non modificabile | Provare a modificare la data | Data non è un campo editabile (solo label) | ✅ | IT-15 |
| T95 | Navigazione | Back da profilo a impostazioni | Premere back dal profilo | Torna alla pagina impostazioni | ✅ | IT-15 |

---

## IT-16 - Who's That Pokémon? (Mini-game)

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T96 | UI | Silhouette visibile | Aprire tab Quiz | Pokémon in silhouette (immagine scurita da overlay nero) visibile | ✅ | IT-16 |
| T97 | Input | Guess corretta | Digitare nome esatto, premere Invio | Streak +1, silhouette si dissolve, nuovo Pokémon | ✅ | IT-16 |
| T98 | Input | Guess errata | Digitare nome sbagliato, premere Invio | Tentativi rimanenti decrementati (3→2→1) | ✅ | IT-16 |
| T99 | UI | 3 tentativi → reveal | Sbagliare 3 volte di fila | Silhouette si dissolve, Pokémon rivelato, streak azzerato | ✅ | IT-16 |
| T100 | Input | Pulsante Skip | Toccare "Skip" | Nuovo Pokémon casuale, streak azzerato, tentativi resettati | ✅ | IT-16 |
| T101 | Input | Guess case-insensitive | Digitare "PIKACHU" per Pikachu | Guess accettata come corretta (case-insensitive) | ✅ | IT-16 |
| T102 | Navigazione | Navigazione tra tab | Passare da Quiz a PokéDex e tornare | Gioco riprende dallo stato precedente (no reset) | ✅ | IT-16 |

---

## IT-17 - Connessione Stitch MCP Proxy

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T103 | Setup | Installazione proxy | Copiare cartella `docs/stitch-proxy/` in `~/.config/opencode/` | File `stitch-proxy.mjs` presente nella directory di destinazione | ✅ | IT-17 |
| T104 | Setup | Avvio proxy | Eseguire `node stitch-proxy.mjs` | Proxy risponde su `127.0.0.1:9020`, `Test-NetConnection` positivo | ✅ | IT-17 |
| T105 | Setup | Connessione opencode | Avviare opencode con `start-opencode.ps1` | Comandi Stitch (`create_project`, `generate_screen_from_text`) disponibili | ✅ | IT-17 |
| T106 | Funzionale | Generazione screen di prova | Usare `generate_screen_from_text` su opencode tramite Stitch | File MAUI (XAML + ViewModel + Service) generati correttamente | ⬜ | IT-17 |

---

## IT-18 - Implementazione UI tramite Stitch

| ID | Area | Caso di test | Passi | Risultato atteso | Esito | Iterazione |
|---|---|---|---|---|---|---|
| T107 | Build | Compilazione dopo aggiornamento XAML | Applicare design Stitch, eseguire `dotnet build` | Build completata senza errori | ✅ | IT-18 |
| T108 | UI | Coerenza colori design system | Verificare ogni pagina | Colori corrispondono al design Stitch | ✅ | IT-18 |
| T109 | UI | Layout pagine corrisponde a Stitch | Confrontare emulatore con design Stitch | Layout di ogni pagina corrisponde al design | ✅ | IT-18 |
| T110 | Regressione | Funzionalità esistenti dopo aggiornamento | Eseguire test funzionali principali | Navigazione, ricerca, dettaglio, preferiti, team, quiz funzionano | ✅ | IT-18 |

---

## Casi limite

| ID | Caso | Esito | Iterazione |
|---|---|---|---|
| E01 | Input molto lungo nella SearchBar (100+ caratteri) | ⬜ | IT-03 |
| E02 | Caratteri speciali nella ricerca (@, #, emoji) | ⬜ | IT-03 |
| E03 | Risposta JSON incompleta o malformata | ⬜ | IT-02 |
| E04 | Permesso di rete negato dall'utente | ⬜ | IT-06 |
| E05 | Scroll rapido con 100+ Pokémon in lista | ✅ | IT-02 |
| E06 | App in background e riaperta dopo molto tempo | ⬜ | IT-06 |
| E07 | Lista preferiti vuota (messaggio appropriato) | ✅ | IT-05 |
| E08 | Prova ad aggiungere preferito quando il DB non è inizializzato | ✅ | IT-05 |

---

## Bug trovati

| ID bug | Descrizione | Gravità | Iterazione | Stato |
|---|---|---|---|---|
| — | — | — | — | — |

---

## Esito complessivo

*Da compilare a fine MVP.*
