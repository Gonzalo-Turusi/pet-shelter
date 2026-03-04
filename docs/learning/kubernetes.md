# Kubernetes — Container Orchestration

---

## What is Kubernetes?

Kubernetes (K8s) manages containers at scale: deployment, scaling, self-healing, load balancing. When you have many microservices (PetsRegistry, ShelterAdoption, EventEcho, etc.), K8s coordinates them.

---

## Key Concepts

### Pod
- Smallest deployable unit
- One or more containers that share network and storage
- Ephemeral: if a pod dies, K8s creates a new one (no data persistence unless you use PersistentVolumes)

### Deployment
- Declarative way to run a set of Pods
- Defines: how many replicas, which image, health checks, rollout strategy
- Example: "Run 2 replicas of eventecho-api"

### StatefulSet
- Like a Deployment but with stable pod identity and persistent storage per pod
- Pods get stable names: `mongodb-0`, `mongodb-1`, ...
- Used for MongoDB (single-node replica set) so the pod DNS is stable for replica set config

### Service
- Stable network endpoint to reach Pods
- Pods get dynamic IPs; Services provide a stable DNS name (e.g. `petsregistry-api`) and load balance across Pods
- **Headless** (`clusterIP: None`): no cluster IP; DNS returns pod IPs (used with StatefulSet for `mongodb-0.mongodb`)

### ConfigMap / Secret
- Configuration and secrets injected into Pods
- Connection strings, API keys, etc. (never in the image)

---

## K8s vs Docker Compose

| Aspect | Docker Compose | Kubernetes |
|--------|----------------|------------|
| Scale | Single machine | Multi-node clusters |
| Use case | Local dev, small stacks | Production, multi-service |
| Complexity | Simple YAML | More concepts, more YAML |
| Self-healing | No | Yes (restart failed Pods) |
| Rolling updates | Manual | Built-in |

**When to use what**
- **Docker Compose**: local dev (PetsRegistry + MongoDB)
- **Kubernetes**: when you run several services together and need scaling, resilience, or production-like env

---

## Local Kubernetes: Docker Desktop

In Pet Shelter we use **Docker Desktop** only for Kubernetes: enable the built-in cluster in *Settings → Kubernetes → Enable*. We do not use minikube or kind.

- **No extra cost**: the K8s cluster is included with Docker Desktop.
- **Ingress**: we use **ingress-nginx** (open source). Typical install:
  ```bash
  kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/controller-v1.11.1/deploy/static/provider/cloud/deploy.yaml
  ```
  (On some Windows/Docker Desktop setups a different provider may be needed; see the [official doc](https://kubernetes.github.io/ingress-nginx/deploy/)).

Other local options (minikube, kind, k3d) are also free if you do not use Docker Desktop.

---

## Manifests in the repo (k8s/)

The **k8s/** folder at the repo root contains:

| File | Content |
|------|---------|
| `namespace.yaml` | Namespace `pet-shelter` |
| `configmaps.yaml` | MongoDB/RabbitMQ config for PetsRegistry, EventEcho, ShelterAdoption |
| `rabbitmq.yaml` | RabbitMQ Deployment + Service |
| `mongodb.yaml` | MongoDB StatefulSet (1 replica) + headless Service + volumeClaimTemplates |
| `petsregistry.yaml` | PetsRegistry API Deployment + Service |
| `eventecho.yaml` | EventEcho Deployment (2 replicas) + Service |
| `shelteradoption.yaml` | ShelterAdoption API Deployment + Service |
| `ingress.yaml` | Ingress (path-based routes) |
| `gateway.yaml` | Nginx gateway (NodePort) for single entry without Ingress on 80 |

### Gateway as API entry

The **gateway** exposes one NodePort (e.g. 30880). Routes by path:

- `/petsregistry` → petsregistry-api
- `/eventecho` → eventecho-api
- `/shelteradoption` → shelteradoption-api

See [Runbook: Local Kubernetes](../runbook/local-kubernetes.md) for deploy order and verification.

---

## Common Issues

### Pod in CrashLoopBackOff
- Check logs: `kubectl logs <pod-name> -n pet-shelter`
- Often: wrong env vars, cannot reach DB (network/DNS)

### Cannot connect to another service
- Use **Service name** as hostname: `http://petsregistry-api` (not `localhost`)
- Ensure Service selector matches Pod labels

### Resource limits
- Define `resources.requests` and `limits` so K8s can schedule Pods and avoid OOM kills
