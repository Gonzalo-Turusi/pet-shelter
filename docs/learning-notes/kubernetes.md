# Kubernetes — Container Orchestration

---

## What is Kubernetes?

Kubernetes (K8s) manages containers at scale: deployment, scaling, self-healing, load balancing. When you have many microservices (PetsRegistry, Identity, Donations, etc.), K8s coordinates them.

---

## Key Concepts

### Pod
- Smallest deployable unit
- One or more containers that share network and storage
- Ephemeral: if a pod dies, K8s creates a new one (no data persistence unless you use PersistentVolumes)

### Deployment
- Declarative way to run a set of Pods
- Defines: how many replicas, which image, health checks, rollout strategy
- Example: "Run 2 replicas of petsregistry-api"

### Service
- Stable network endpoint to reach Pods
- Pods get dynamic IPs; Services provide a stable DNS name (e.g. `petsregistry-api`) and load balance across Pods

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

## Local Kubernetes: minikube, kind, k3d

To learn K8s without cloud costs:

- **minikube**: Single-node cluster inside a VM
- **kind** (Kubernetes in Docker): Runs K8s nodes as Docker containers
- **k3d**: Lightweight K3s inside Docker

All are **free** and run on your machine.

---

## Example: Deploy PetsRegistry to K8s

### Deployment
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: petsregistry-api
spec:
  replicas: 1
  selector:
    matchLabels:
      app: petsregistry-api
  template:
    metadata:
      labels:
        app: petsregistry-api
    spec:
      containers:
      - name: api
        image: petsregistry-api:1.0
        ports:
        - containerPort: 8080
        env:
        - name: MongoDB__ConnectionString
          valueFrom:
            secretKeyRef:
              name: petsregistry-secrets
              key: mongodb-connection
```

### Service
```yaml
apiVersion: v1
kind: Service
metadata:
  name: petsregistry-api
spec:
  selector:
    app: petsregistry-api
  ports:
  - port: 80
    targetPort: 8080
  type: LoadBalancer  # or ClusterIP for internal only
```

---

## Common Issues

### Pod in CrashLoopBackOff
- Check logs: `kubectl logs <pod-name>`
- Often: wrong env vars, cannot reach DB (network/DNS)

### Cannot connect to another service
- Use **Service name** as hostname: `http://petsregistry-api` (not `localhost`)
- Ensure Service selector matches Pod labels

### Resource limits
- Define `resources.requests` and `limits` so K8s can schedule Pods and avoid OOM kills

---

## Applied to Pet Shelter

- Start with **Docker Compose** for local dev
- Add K8s when deploying multiple bounded contexts (PetsRegistry, Identity, etc.)
- Use **minikube** or **kind** locally to practice; avoid AKS until ready for cloud spend
