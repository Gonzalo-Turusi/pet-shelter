# Reset MongoDB data (StatefulSet). Use when you need a clean replica set.
# Run from repo root: .\scripts\reset-mongodb-pvc.ps1 then .\scripts\deploy.ps1
# The StatefulSet uses volumeClaimTemplates; the PVC is named "data-mongodb-0".

$ErrorActionPreference = "Stop"
$ns = "pet-shelter"

Write-Host "Scaling MongoDB StatefulSet to 0 (pod must release the volume)..." -ForegroundColor Cyan
kubectl scale statefulset mongodb -n $ns --replicas=0 2>$null
if ($LASTEXITCODE -ne 0) { Write-Host "StatefulSet mongodb not found; continuing." -ForegroundColor Yellow }

Write-Host "Waiting for MongoDB pod to terminate..." -ForegroundColor Cyan
$timeout = 30
$elapsed = 0
while ($elapsed -lt $timeout) {
  $pod = kubectl get pods -n $ns -l app=mongodb -o name 2>$null
  if (-not $pod) { break }
  Start-Sleep -Seconds 2
  $elapsed += 2
}
if ($elapsed -ge $timeout) { Write-Host "Pod may still be terminating; deleting PVC anyway." -ForegroundColor Yellow }

Write-Host "Deleting PVC data-mongodb-0..." -ForegroundColor Cyan
kubectl delete pvc data-mongodb-0 -n $ns --ignore-not-found=true
Write-Host "Done. Run .\scripts\deploy.ps1 to redeploy (MongoDB will get a new PVC)." -ForegroundColor Green
