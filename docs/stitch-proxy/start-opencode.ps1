$proxyPort = 9020
$proxyScript = "$PSScriptRoot\stitch-proxy.mjs"

$portInUse = Get-NetTCPConnection -LocalPort $proxyPort -ErrorAction SilentlyContinue
if (-not $portInUse) {
    Write-Host "Starting Stitch MCP proxy on port $proxyPort..."
    Start-Process -WindowStyle Hidden -FilePath "node" -ArgumentList "`"$proxyScript`""
    Start-Sleep -Seconds 1
    Write-Host "Proxy started."
} else {
    Write-Host "Stitch proxy already running on port $proxyPort."
}

& opencode
