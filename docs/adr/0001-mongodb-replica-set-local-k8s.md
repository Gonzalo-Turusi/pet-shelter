# ADR 0001: MongoDB as single-node replica set in local Kubernetes

**Status:** Accepted  
**Date:** 2025

## Context

PetsRegistry and ShelterAdoption use MongoDB **transactions** for the transactional outbox (domain write + outbox write in one transaction). MongoDB only supports multi-document transactions when running as a **replica set**, not in standalone mode.

In local Kubernetes (Docker Desktop), we need a single-node replica set that is stable across pod restarts.

## Decision

- Run MongoDB in K8s as a **StatefulSet** (1 replica) with a **headless Service**.
- Use a **stable pod DNS** for the replica set member: `mongodb-0.mongodb.pet-shelter.svc.cluster.local:27017` (FQDN so it resolves from inside the pod).
- Initialize the replica set via a **readiness probe** script: idempotent `rs.initiate()` with the FQDN; probe succeeds only when the node is PRIMARY.
- Application connection strings use the same FQDN with `replicaSet=rs0`.

## Consequences

- Transactions work in local dev (same behaviour as production replica set).
- No external operators or Helm; plain Kubernetes manifests only.
- If the Service was previously a ClusterIP (non-headless), it must be deleted and re-created to set `clusterIP: None`.
