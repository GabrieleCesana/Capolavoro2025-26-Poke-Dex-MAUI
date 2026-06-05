# Stitch MCP Proxy

## Problema

Il server MCP di Stitch (`stitch.googleapis.com`) restituisce JSON Schema con riferimenti `$ref` cross-referenziati tra `inputSchema` e `outputSchema` che opencode non riesce a risolvere, causando l'errore:

```
can't resolve reference #/$defs/ScreenInstance from id #
failed to get tools from client
```

## Soluzione

Un proxy Node.js locale che:
- Riceve le richieste MCP su `http://127.0.0.1:9020/mcp`
- Le inoltra a `https://stitch.googleapis.com/mcp` con la tua API key
- Rimuove tutti i `$ref` dalle risposte `tools/list` prima di inoltrarle a opencode

### Cosa fa esattamente il proxy

OpenCode, quando si connette a un server MCP, invia una richiesta `tools/list` per scoprire quali strumenti sono disponibili. La risposta di Stitch contiene gli schemi JSON dei parametri di ogni tool, con riferimenti incrociati tra `$defs` (definizioni riutilizzabili) tramite `$ref`. Il validatore JSON Schema di OpenCode non riesce a risolvere alcuni di questi riferimenti (perché puntano a definizioni in un altro ramo dello schema) e va in errore, impedendo di caricare i tool.

Il proxy intercetta la risposta `tools/list` e **elimina tutti i `$ref`**, sostituendoli con `{}` (un tipo generico "qualsiasi oggetto"). Questo basta a far accettare la risposta a OpenCode. Le chiamate successive ai tool (es. `create_project`, `generate_screen_from_text`) passano attraverso il proxy **inalterate**, perché non contengono `$ref` problematici.

### Quando smettere di usarlo

Il proxy è un workaround temporaneo. Non sarà più necessario quando:

- **OpenCode** rilasserà la validazione JSON Schema per i `$ref` non risolvibili (invece di andare in errore, accettando lo schema così com'è), oppure
- **Stitch** modificherà i propri schemi per non usare `$ref` cross-referenziati tra `inputSchema` e `outputSchema`

Quando ciò accadrà, basterà ripristinare in `opencode.json` l'URL diretto:

```json
"stitch": {
  "type": "remote",
  "url": "https://stitch.googleapis.com/mcp",
  "enabled": true,
  "headers": {
    "X-Goog-Api-Key": "la-tua-api-key"
  }
}
```

e smettere di avviare il proxy.

## File necessari

- `stitch-proxy.mjs` — il proxy
- `start-opencode.ps1` — script PowerShell per avviare proxy + opencode

## Installazione su una nuova macchina

1. Copia l'intera cartella `stitch-proxy/` in `~/.config/opencode/stitch-proxy/`

2. Nel file `~/.config/opencode/opencode.json`, modifica il blocco `stitch` in `mcp`:

```json
"stitch": {
  "type": "remote",
  "url": "http://127.0.0.1:9020/mcp",
  "enabled": true,
  "headers": {
    "X-Goog-Api-Key": "la-tua-api-key"
  }
}
```

Il proxy legge la chiave dagli header della richiesta in arrivo e la inoltra a Stitch — non serve modificare il proxy.

## Avviare il proxy

```powershell
Start-Process -WindowStyle Hidden -FilePath node -ArgumentList "$env:USERPROFILE\.config\opencode\stitch-proxy\stitch-proxy.mjs"
```

Oppure, per avviare proxy e opencode insieme:

```powershell
powershell -File "$env:USERPROFILE\.config\opencode\stitch-proxy\start-opencode.ps1"
```

## Fermare il proxy

```powershell
Get-Process -Name "node" | Where-Object { $_.CommandLine -like "*stitch-proxy*" } | Stop-Process -Force
```

## Verificare che il proxy sia attivo

```powershell
Test-NetConnection -ComputerName 127.0.0.1 -Port 9020
```

Se `TcpTestSucceeded` è `True`, il proxy è in esecuzione.

## Usare il proxy con Claude Code

Se usi anche Claude Code, puoi puntarlo allo stesso proxy. Aggiungi al tuo file di configurazione MCP di Claude Code:

```json
{
  "mcpServers": {
    "stitch": {
      "type": "http",
      "url": "http://127.0.0.1:9020/mcp"
    }
  }
}
```
