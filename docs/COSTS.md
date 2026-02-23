# Platform Costs — Overview for Cost-Conscious Development

> Goal: Keep costs at **$0** for local learning. Use cloud services only when necessary, and always prefer free tiers.

---

## Service Cost Summary

| Service | Use Case | Approx. Cost | Free Tier / Alternative |
|---------|----------|--------------|--------------------------|
| **MongoDB Atlas** | PetsRegistry database | $0 | 512 MB free forever, sufficient for learning |
| **Supabase** | Other contexts (PostgreSQL, auth, storage) | $0 | 500 MB DB, 50K MAU, 1 GB storage |
| **Azure Service Bus** | Cross-service messaging | ~$0.05/million ops (Basic tier) | Free up to certain limits; $0 if unused |
| **Azure Container Registry** | Store Docker images | Variable | Free tier: 500 MB |
| **Kubernetes (AKS)** | Orchestration in cloud | Billing per nodes | **Local only**: minikube, kind, k3d = **$0** |
| **Cosmos DB** | Alternative to MongoDB (if migrating) | Pay per RU/s | Free tier: 25 GB + 1000 RU/s |
| **Docker** | Local development | $0 | Free |
| **Elasticsearch** | Reporting (future) | Self-hosted or Elastic Cloud | Self-hosted in Docker = $0 |

---

## Recommended Setup for $0 Learning

1. **MongoDB Atlas** — Free tier for PetsRegistry
2. **Supabase** — Free tier for Identity, Donations, etc.
3. **Docker** — Run MongoDB locally with `docker-compose` to avoid even Atlas when offline
4. **Kubernetes (local)** — Use **minikube**, **kind**, or **k3d** instead of AKS
5. **Azure Service Bus** — Add only when connecting multiple services; until then, use in-memory or local RabbitMQ

---

## When Costs Start (Approximate)

- **Azure Service Bus Standard**: ~$10/month base + usage
- **AKS**: ~$75+/month for a minimal cluster (avoid; use local K8s)
- **Cosmos DB**: After free tier, ~$25+/month
- **Elasticsearch Cloud**: Free trial, then paid

---

## Cost Management Tips

- Use `docs/COSTS.md` to track what you enable and when
- Prefer `docker-compose` for local stacks (MongoDB, PostgreSQL) before cloud
- Document connection strings and env vars in `.env.example` (never commit secrets)
