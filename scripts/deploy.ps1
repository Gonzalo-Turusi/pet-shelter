# Deploy Pet Shelter to local Kubernetes (Docker Desktop)
# One command: build images + apply k8s manifests
# Prerequisites: Docker Desktop with Kubernetes enabled, Ingress controller installed

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $ProjectRoot

Write-Host "=== Building Docker images ===" -ForegroundColor Cyan
docker build -t petshelter/petsregistry:latest -f PetsRegistry/Dockerfile .
docker build -t petshelter/eventecho:latest -f EventEcho/Dockerfile .
docker build -t petshelter/shelteradoption:latest -f ShelterAdoption/src/ShelterAdoption.Api/Dockerfile .

Write-Host "`n=== Applying Kubernetes manifests ===" -ForegroundColor Cyan
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmaps.yaml
kubectl apply -f k8s/rabbitmq.yaml
kubectl apply -f k8s/keycloak.yaml
kubectl apply -f k8s/mongodb.yaml
kubectl delete deployment mongodb -n pet-shelter --ignore-not-found=true
Write-Host "Restarting MongoDB StatefulSet and waiting for ready..." -ForegroundColor Cyan
kubectl rollout restart statefulset/mongodb -n pet-shelter
kubectl rollout status statefulset/mongodb -n pet-shelter --timeout=120s
kubectl apply -f k8s/petsregistry.yaml
kubectl apply -f k8s/eventecho.yaml
kubectl apply -f k8s/shelteradoption.yaml
kubectl apply -f k8s/ingress.yaml
kubectl apply -f k8s/gateway.yaml

Write-Host "`n=== Restarting API deployments (so pods use the new images) ===" -ForegroundColor Cyan
kubectl rollout restart deployment/petsregistry-api deployment/eventecho-api deployment/shelteradoption-api -n pet-shelter
kubectl rollout status deployment/petsregistry-api deployment/eventecho-api deployment/shelteradoption-api -n pet-shelter --timeout=120s

Write-Host "`n=== Waiting 60 seconds for pods to settle (MongoDB replica set + APIs) ===" -ForegroundColor Cyan
Start-Sleep -Seconds 60

Write-Host "`n=== Pods status (pet-shelter) ===" -ForegroundColor Green
kubectl get pods -n pet-shelter

Write-Host "`n=== Done ===" -ForegroundColor Green
$gatewayPort = kubectl get svc pet-shelter-gateway -n pet-shelter -o jsonpath='{.spec.ports[0].nodePort}' 2>$null
if ($gatewayPort) { Write-Host "Gateway: http://localhost:$gatewayPort/" -ForegroundColor Yellow }
