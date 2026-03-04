# Pet Shelter — Documentation

Documentation for the Pet Shelter platform: architecture decisions, learning notes on concepts we use, and operational runbooks.

---

## Contents

| Section | Description |
|--------|-------------|
| [ADR](adr/) | Architecture Decision Records — short, dated decisions (e.g. MongoDB replica set in local K8s, outbox pattern). |
| [Learning](learning/) | Concept notes: Docker, Kubernetes, patterns (Repository, Clean Architecture, Outbox), distributed systems, SQL vs NoSQL. |
| [Runbook](runbook/) | How to run and verify: local Kubernetes (Docker Desktop), E2E adoption flow. |
| [PLATFORM-PLAN.md](PLATFORM-PLAN.md) | High-level platform plan (bounded contexts, event backbone, tech stack). |
| [COSTS.md](COSTS.md) | Cost overview and $0 learning setup. |

---

## Per-project docs

- **PetsRegistry**: [PetsRegistry/docs/DOMAIN.md](../PetsRegistry/docs/DOMAIN.md) — domain model, animal hierarchy, status, bounded context.
- **ShelterAdoption**: [ShelterAdoption/docs/README.md](../ShelterAdoption/docs/README.md) — adoption context, flows, events.
