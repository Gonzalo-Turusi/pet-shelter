# Runbook: Local Kubernetes (Docker Desktop)

How to run Pet Shelter on Kubernetes with Docker Desktop.

---

## Prerequisites

1. **Docker Desktop** with Kubernetes enabled: *Settings → Kubernetes → Enable Kubernetes* → Apply & Restart.
2. (Optional) **Ingress controller** for `http://localhost` access:
   ```powershell
   kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/controller-v1.11.1/deploy/static/provider/cloud/deploy.yaml
   ```

Verify: `kubectl cluster-info`

---

## Deploy (recommended)

From the **repo root**:

```powershell
.\scripts\deploy.ps1
```

This builds Docker images, applies all manifests in order, restarts MongoDB StatefulSet and API deployments, waits for pods, and prints the gateway URL.

---

## Deploy (manual)

From the repo root:

```powershell
# Build images
docker build -t petshelter/petsregistry:latest -f PetsRegistry/Dockerfile .
docker build -t petshelter/eventecho:latest -f EventEcho/Dockerfile .
docker build -t petshelter/shelteradoption:latest -f ShelterAdoption/src/ShelterAdoption.Api/Dockerfile .

# Apply manifests (order matters)
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmaps.yaml
kubectl apply -f k8s/rabbitmq.yaml
kubectl apply -f k8s/mongodb.yaml
kubectl delete deployment mongodb -n pet-shelter --ignore-not-found=true
kubectl rollout restart statefulset/mongodb -n pet-shelter
kubectl rollout status statefulset/mongodb -n pet-shelter --timeout=120s
kubectl apply -f k8s/petsregistry.yaml
kubectl apply -f k8s/eventecho.yaml
kubectl apply -f k8s/shelteradoption.yaml
kubectl apply -f k8s/ingress.yaml
kubectl apply -f k8s/gateway.yaml
```

---

## MongoDB: Replica set and reset

MongoDB runs as a **StatefulSet** (1 replica) with a **headless Service**. The replica set is initialized via the pod readiness probe using the FQDN `mongodb-0.mongodb.pet-shelter.svc.cluster.local:27017`. See [ADR 0001](../adr/0001-mongodb-replica-set-local-k8s.md).

If you need to **reset MongoDB data** (e.g. clean replica set state):

```powershell
.\scripts\reset-mongodb-pvc.ps1
.\scripts\deploy.ps1
```

---

## Check status

```powershell
kubectl get pods -n pet-shelter
kubectl get svc -n pet-shelter
.\scripts\pods-status.ps1
```

Gateway URL (NodePort):

```powershell
kubectl get svc pet-shelter-gateway -n pet-shelter -o jsonpath='{.spec.ports[0].nodePort}'
# Use http://localhost:<port>/
```

API paths via gateway: `/petsregistry/...`, `/shelteradoption/...`, `/eventecho/...`.

---

## RabbitMQ Management UI

```powershell
kubectl port-forward -n pet-shelter svc/rabbitmq 15672:15672
```

Open http://localhost:15672 — login `guest` / `guest`.

---

## Troubleshooting

| Issue | Action |
|-------|--------|
| Pod CrashLoopBackOff | `kubectl logs <pod> -n pet-shelter` — check DB/broker connectivity, env vars |
| MongoDB not Ready | Replica set init runs in readiness probe; ensure headless Service exists. If Service was previously ClusterIP, delete it and re-apply `k8s/mongodb.yaml`. |
| Gateway unreachable | Try port-forward: `kubectl port-forward -n pet-shelter svc/pet-shelter-gateway 8080:8080` then http://localhost:8080 |
| "Invalid URL" in Bruno | Select the **local** environment so `{{baseUrl}}` resolves to e.g. http://localhost:30880 |
