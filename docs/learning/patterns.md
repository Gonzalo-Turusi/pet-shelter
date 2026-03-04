# Patterns We Use in Pet Shelter

---

## Repository Pattern

### What
An abstraction over data access. The application talks to `IAnimalRepository` instead of MongoDB/PostgreSQL directly.

### Why
- Domain and application stay independent of infrastructure
- Easy to swap databases or add caching
- Testable: mock the repository in unit tests

### Example
```csharp
public interface IAnimalRepository
{
    Task<Animal?> GetByIdAsync(AnimalId id, CancellationToken ct = default);
    Task AddAsync(Animal animal, CancellationToken ct = default);
    Task UpdateAsync(Animal animal, CancellationToken ct = default);
}
```

Implementation lives in **Infrastructure**; interface in **Application** or **Domain**.

---

## Clean Architecture (Simplified)

### Layers (inside out)
1. **Domain** — entities, value objects, domain events; no dependencies
2. **Application** — use cases, interfaces (IAnimalRepository, IEventPublisher)
3. **Infrastructure** — implementations (MongoDB, RabbitMQ)
4. **Api** — HTTP endpoints, DTOs, validation

### Dependency Rule
Dependencies point **inward**. Domain has zero; Application depends on Domain; Infrastructure and Api depend on Application.

### Applied to PetsRegistry
- `PetsRegistry.Domain`: Animal, Dog, Cat, Bird, AnimalStatus, MicrochipInfo, AnimalId, PersonId
- `PetsRegistry.Application`: CreateAnimalHandler, GetAnimalHandler, IAnimalRepository
- `PetsRegistry.Infrastructure`: MongoAnimalRepository, Outbox, Messaging
- `PetsRegistry.Api`: Minimal API, DTOs, FluentValidation

---

## Event-Driven Architecture

### What
Services communicate via **domain events** (messages), not direct HTTP calls. Publisher does not know who consumes.

### Benefits
- Loose coupling: PetsRegistry does not call ShelterAdoption
- Scalability: add consumers without changing producers
- Resilience: if a consumer is down, messages queue up

### Events in Pet Shelter
- **PetsRegistry** publishes: AnimalRegistered, AnimalInfoUpdated, AnimalStatusChanged, AnimalOwnerChanged
- **ShelterAdoption** consumes: AnimalRegistered (to know new animals); publishes AdoptionCompleted
- **PetsRegistry** consumes: AdoptionCompleted (to update status to Adopted)

### At-least-once delivery
Messages may be delivered more than once → handlers must be **idempotent** (see [distributed-systems-concepts.md](distributed-systems-concepts.md)).

---

## Transactional Outbox

### What
Instead of publishing an event to the message broker **after** saving domain data (which can lose the event if the broker or network fails), we write the event into an **outbox** table/collection in the **same transaction** as the domain write. A background worker then reads pending outbox rows and publishes them to the broker, marking them as sent.

### Why
- **Reliability**: Domain change and "event to publish" are committed together; no event is lost if RabbitMQ is temporarily down.
- **Consistency**: Either both the write and the outbox row are committed, or neither is.

### Where we use it
- **PetsRegistry**: on create/update we write the animal and an outbox document in one MongoDB transaction; a worker publishes to RabbitMQ.
- **ShelterAdoption**: same pattern for AdoptionCompleted / AdoptionCompletedFailed (outbox + worker).

### Implementation (MongoDB)
- **Collections**: `outbox` (pending and recently sent), `outbox_archive` (historical).
- **Flow**: Repository method runs in a single MongoDB transaction: domain write + insert into `outbox`. Outbox publisher (BackgroundService) reads pending rows, publishes to RabbitMQ, sets `SentAt`. Archive job moves old sent rows to `outbox_archive`.

See [ADR 0002](../adr/0002-transactional-outbox.md).

---

## Choreographed Saga (Adoption flow)

### What
A **choreographed saga** has no central orchestrator: each service reacts to **events** and publishes new events. The flow advances through the message chain (event-driven). In Pet Shelter, the "complete adoption" flow is a saga between **ShelterAdoption** and **PetsRegistry**.

### Flow
1. **ShelterAdoption**: user completes adoption → persist adoption and write **AdoptionCompleted** to outbox (same transaction) → worker publishes to RabbitMQ (exchange `adoption-events`, routing key `adoption.completed`).
2. **PetsRegistry**: consumes **AdoptionCompleted** → updates animal to Adopted and sets owner → on success, message is processed and ack’d.
3. If PetsRegistry **fails persistently** (after N retries): writes **AdoptionCompletedFailed** to outbox and publishes it (routing key `adoption.completed.failed`).
4. **ShelterAdoption**: consumes **AdoptionCompletedFailed** → marks adoption as **Reverted** (rollback/compensation).

### Retries
- **AdoptionCompleted** consumer (PetsRegistry) uses **Polly** with `WaitAndRetryAsync` (e.g. 3 attempts with exponential backoff).
- Message is not ack’d until processed successfully (or until AdoptionCompletedFailed is written to outbox after exhausting retries).

### Idempotency
- PetsRegistry stores processed **EventId** (or AdoptionId) in a `processed_adoption_events` collection.
- If the same event is redelivered, it is ignored and ack’d so the same change is not applied twice.

### Summary
| Event | Published by | Consumed by | Action / Compensation |
|-------|--------------|-------------|------------------------|
| AdoptionCompleted | ShelterAdoption | PetsRegistry | Update animal to Adopted |
| AdoptionCompletedFailed | PetsRegistry | ShelterAdoption | Mark adoption as Reverted |

See [Runbook: E2E adoption flow](../runbook/e2e-adoption-flow.md) to test the flow and failure simulation.

---

## Dependency Injection (DI)

### What
The framework injects dependencies (repositories, services) into constructors instead of classes creating them.

### Why
- Testability: inject mocks
- Flexibility: swap implementations via configuration
- Single Responsibility: classes don't care how dependencies are built

---

## CQRS (Command Query Responsibility Segregation)

### What
Separate write model (commands) from read model (queries). Not always needed for simple CRUD.

### When we use it
- **PetsRegistry**: one model for read/write for now
- **Reporting**: pure CQRS — consumes events, builds read models; no commands

---

## External Service Abstraction

### What
Wrap every external dependency (DB, message bus, storage) behind an interface.

### Implementations
| Interface | Current | Future |
|-----------|---------|--------|
| IAnimalRepository | MongoAnimalRepository | CosmosAnimalRepository, etc. |
| IEventPublisher | RabbitMqEventPublisher | AzureServiceBusPublisher |
