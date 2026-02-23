# Distributed Systems — Key Concepts

---

## Eventual Consistency

### What it means
In distributed systems, data may not be immediately consistent across all nodes. Eventually, if no new updates arrive, all nodes converge to the same state.

### Why it happens
- Each bounded context owns its own database
- Communication is **asynchronous** (events)
- No distributed transactions across contexts

### Example (Pet Shelter)
When **ShelterAdoption** publishes `AdoptionCompleted`:
1. PetsRegistry receives the event (seconds or milliseconds later)
2. Until processed, PetsRegistry still shows the animal as "Shelter"
3. After the handler runs, status becomes "Adopted"
4. **Eventually** both contexts agree

### Mitigation
- Design for eventual consistency: UIs should not assume instant sync
- Use correlation IDs to trace a flow across services
- Consider idempotent handlers (see below)

---

## Idempotency

### What it means
Applying the same operation multiple times has the same effect as applying it once.

### Why it matters
- Events can be **delivered more than once** (retries, at-least-once delivery)
- Without idempotency, duplicate processing causes wrong data (e.g., double adoption)

### How to achieve
1. **Event ID / Correlation ID**: Store processed event IDs; ignore duplicates
2. **Idempotency key** in the request: client sends a key; server ignores repeat requests with same key
3. **Natural idempotency**: e.g., "set status to Adopted" — doing it twice is harmless

### Example (Pet Shelter)
When processing `AdoptionCompleted`:
```csharp
// In the handler
if (await _processedEvents.Contains(eventId))
    return; // Already processed, skip
await UpdateAnimalStatus(animalId, AdoptedStatus(...));
await _processedEvents.Store(eventId);
```

---

## Resilience

### Retries
Transient failures (network blip, DB busy) often succeed on retry.
- Use **exponential backoff** to avoid hammering a failing service
- Libraries: Polly (.NET)

### Circuit Breaker
If a dependency fails repeatedly, stop calling it for a period to allow recovery.
- States: Closed → Open (after N failures) → Half-Open (probe) → Closed
- Prevents cascading failures

### Dead-Letter Queue (DLQ)
Failed messages go to a DLQ for manual inspection instead of blocking the main queue.
- Azure Service Bus: configure `MaxDeliveryCount`; excess messages go to DLQ

---

## Saga / Compensation

### Problem
No distributed transactions: you cannot roll back across services with a single `COMMIT`.

### Saga pattern
Break a workflow into steps. Each step has a **compensation** (undo) action. If a later step fails, run compensations for completed steps.

### Example (simplified)
Adoption flow:
1. ShelterAdoption: create adoption record
2. PetsRegistry: update animal status
3. Financial: record adoption fee

If step 3 fails: compensate 2 (revert status), compensate 1 (cancel adoption). Complexity grows with the number of steps.

### When to use
- Complex multi-service workflows
- For Pet Shelter MVP, prefer simpler flows; add sagas when needed

---

## Applied to Pet Shelter

| Concept | Where we use it |
|---------|-----------------|
| Eventual consistency | All cross-context communication via events |
| Idempotency | Event handlers (AdoptionCompleted, etc.) |
| Retries | HTTP clients, messaging (Polly) |
| Circuit breaker | Calls to Identity, Financial (future) |
| DLQ | Azure Service Bus subscriptions |
| Saga | Complex flows later (e.g., adoption + payment + registry update) |
