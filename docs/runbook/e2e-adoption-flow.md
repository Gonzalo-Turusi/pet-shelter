# Runbook: E2E Adoption Flow

How to test the full adoption flow, retries, and rollback (AdoptionCompletedFailed).

---

## Prerequisites

- RabbitMQ, MongoDB, PetsRegistry, ShelterAdoption, and EventEcho running (e.g. via `.\scripts\deploy.ps1`).
- An animal in **Shelter** state (create with `POST /animals/dog` or similar).

---

## Base URL (K8s gateway)

Get the gateway port:

```powershell
kubectl get svc pet-shelter-gateway -n pet-shelter -o jsonpath='{.spec.ports[0].nodePort}'
```

| Service | Path prefix | Example |
|---------|-------------|---------|
| PetsRegistry | `/petsregistry` | `http://localhost:30880/petsregistry/animals/dog` |
| ShelterAdoption | `/shelteradoption` | `http://localhost:30880/shelteradoption/api/v1/adoptables` |
| EventEcho | `/eventecho` | `http://localhost:30880/eventecho/events` |

Use `{{baseUrl}}` in Bruno (e.g. http://localhost:30880) with these prefixes.

---

## Normal flow (successful adoption)

1. **Create animal (PetsRegistry)**  
   `POST {base}/petsregistry/animals/dog` (or cat/bird). Animal stays in Shelter.

2. **List adoptables (ShelterAdoption)**  
   `GET {base}/shelteradoption/api/v1/adoptables` — should include the animal once ShelterAdoption has consumed AnimalRegistered/AnimalStatusChanged.

3. **Complete adoption (ShelterAdoption)**  
   `POST {base}/shelteradoption/api/v1/adoptions/complete` with body:
   ```json
   { "animalId": "<animal-guid>", "personId": "<adopter-guid>" }
   ```
   ShelterAdoption persists the adoption and writes AdoptionCompleted to the outbox; the worker publishes to RabbitMQ.

4. **Verify (PetsRegistry)**  
   PetsRegistry consumes AdoptionCompleted and updates the animal to Adopted.  
   `GET {base}/petsregistry/animals/{id}` should show state "Adopted" and `currentOwnerId`.

---

## Simulating failures (retries and rollback)

PetsRegistry exposes a test endpoint to make the **AdoptionCompleted** consumer fail the next N times:

- **Endpoint:** `POST {base}/petsregistry/animals/test/simulate-adoption-failure`
- **Body:** `{ "failCount": 2 }` — the next 2 processing attempts will fail.

With Polly configured for 3 retries, failing 2 times and succeeding on the third processes the message correctly.

**To test rollback:**

1. Call `POST {base}/petsregistry/animals/test/simulate-adoption-failure` with `{ "failCount": 5 }` (greater than retry count).
2. Complete adoption in ShelterAdoption.
3. PetsRegistry will retry and eventually write **AdoptionCompletedFailed** to the outbox and publish it.
4. ShelterAdoption consumes AdoptionCompletedFailed and marks the adoption as **Reverted**.

Check that the adoption has status "Reverted" and the animal in PetsRegistry remains in Shelter.

---

## Event summary

| Source | Event | Destination | Action |
|--------|-------|-------------|--------|
| ShelterAdoption | AdoptionCompleted | PetsRegistry | Update animal to Adopted, set owner |
| PetsRegistry | AdoptionCompletedFailed | ShelterAdoption | Mark adoption as Reverted |

The simulation endpoint should only be used in development or test environments.
