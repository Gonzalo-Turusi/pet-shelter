# ADR 0002: Transactional outbox for event publishing

**Status:** Accepted  
**Date:** 2025

## Context

When a service updates domain data and then publishes an event to the message broker (e.g. RabbitMQ), a failure after the write but before or during publish can leave the system inconsistent (data updated but event never sent).

## Decision

Use the **transactional outbox** pattern:

1. Write the domain change and an **outbox entry** (event type + payload) in the **same database transaction**.
2. A background worker periodically reads pending outbox rows and publishes them to the broker, then marks them as sent.
3. Use MongoDB multi-document transactions (replica set required); see [ADR 0001](0001-mongodb-replica-set-local-k8s.md).

Applied in:
- **PetsRegistry**: animal create/update + outbox (e.g. AnimalRegistered, AnimalStatusChanged).
- **ShelterAdoption**: adoption save + outbox (AdoptionCompleted, AdoptionCompletedFailed).

## Consequences

- No lost events: either both domain write and outbox row commit, or neither.
- At-least-once delivery: worker retries failed publishes; consumers must be idempotent.
