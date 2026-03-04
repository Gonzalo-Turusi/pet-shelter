# Show status of pods in pet-shelter namespace
# Run from repo root: .\scripts\pods-status.ps1

$ErrorActionPreference = "Stop"
$ns = "pet-shelter"

Write-Host "=== Pods (pet-shelter) ===" -ForegroundColor Cyan
kubectl get pods -n $ns

Write-Host "`n=== Gateway URL ===" -ForegroundColor Cyan
$port = kubectl get svc pet-shelter-gateway -n $ns -o jsonpath='{.spec.ports[0].nodePort}' 2>$null
if ($port) { Write-Host "http://localhost:$port/" -ForegroundColor Yellow } else { Write-Host "Gateway service not found." -ForegroundColor Red }
