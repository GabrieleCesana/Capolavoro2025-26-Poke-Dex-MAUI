# IT-17 - Connessione Stitch MCP Proxy per UI design

## Obiettivo
Installare, configurare e avviare il proxy MCP locale di Stitch per permettere a opencode di comunicare con `stitch.googleapis.com/mcp`, risolvendo il bug dei `$ref` cross-referenziati. Il proxy permetterà a Stitch di sincronizzare l'interfaccia grafica preparata su Stitch con il progetto MAUI.

## Piano
- Creare directory `~/.config/opencode/stitch-proxy/`
- Copiare i file `stitch-proxy.mjs`, `start-opencode.ps1`, `stitch-proxy-guide.md`
- Aggiornare `opencode.json` (URL da `https://stitch.googleapis.com/mcp` a `http://127.0.0.1:9020/mcp`)
- Avviare il proxy Node.js su porta 9020
- Verificare che il proxy risponda (HTTP 200 su `tools/list`)
- Aggiornare documentazione

## File coinvolti
- `~/.config/opencode/stitch-proxy/stitch-proxy.mjs` — copiato da `docs/stitch-proxy/`
- `~/.config/opencode/stitch-proxy/start-opencode.ps1` — copiato da `docs/stitch-proxy/`
- `~/.config/opencode/stitch-proxy/stitch-proxy-guide.md` — copiato da `docs/stitch-proxy/`
- `.config/opencode/opencode.json` — URL aggiornato a `http://127.0.0.1:9020/mcp`

## Test eseguiti
- [x] T103: Installazione proxy — cartella copiata in `~/.config/opencode/stitch-proxy/`
- [x] T104: Avvio proxy — proxy risponde su `127.0.0.1:9020`, `curl` restituisce HTTP 200
- [x] T105: Connessione opencode — `opencode.json` configurato con URL locale e API key
- [ ] T106: Generazione screen di prova — da verificare con Stitch UI (richiede comandi Stitch da opencode in sessione successiva)

## Problemi trovati
- Nessun problema. Il proxy si avvia correttamente e risponde 200 alle richieste MCP.

## Esito
Proxy installato e attivo. opencode.json configurato per connettersi al proxy locale. Pronto per la sincronizzazione dell'interfaccia Stitch.
