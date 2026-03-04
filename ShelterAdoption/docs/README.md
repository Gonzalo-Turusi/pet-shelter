# ShelterAdoption — Bounded Context

**ShelterAdoption** owns the shelter intake and adoption workflow. It does not own animal identity (that is PetsRegistry) or person identity (Identity context).

---

## Responsibilities

- **Owns**: Adoptable animal view (projection from PetsRegistry events), adoption records, completion and revert (Reverted) state
- **Consumes**: AnimalRegistered, AnimalStatusChanged (from PetsRegistry) to build the adoptable view; AdoptionCompletedFailed (from PetsRegistry) to revert adoptions
- **Publishes**: AdoptionCompleted, AdoptionCompletedFailed (via transactional outbox)

---

## Flows

- **Complete adoption**: API receives animalId + personId; persists adoption and outbox entry in one transaction; worker publishes AdoptionCompleted to RabbitMQ. PetsRegistry consumes and updates animal to Adopted.
- **Rollback**: If PetsRegistry fails persistently, it publishes AdoptionCompletedFailed; ShelterAdoption consumes and marks adoption as Reverted.

See [Runbook: E2E adoption flow](../../docs/runbook/e2e-adoption-flow.md) and [Patterns: Choreographed saga](../../docs/learning/patterns.md).
