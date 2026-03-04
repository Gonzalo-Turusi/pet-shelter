# PetsRegistry — Domain Documentation

---

## Bounded Context

**PetsRegistry** is responsible for the global identity and lifecycle baseline of animals in the Pet Shelter platform. It owns animal profile data, status (Shelter, Adopted, External/Owned, Deceased), and the link to the current owner when applicable.

---

## Responsibilities

- **Owns**: Animal identity (basic profile), status transitions, microchip info, owner reference
- **Does not own**: Person data (references `PersonId` from Identity context), adoption workflow details (ShelterAdoption context)

---

## Domain Model

### Animal Hierarchy (Aggregate Root)

`Animal` is an abstract aggregate root. Concrete types are `Dog`, `Cat`, and `Bird`, each with species-specific properties.

```mermaid
classDiagram
  class Animal {
    <<abstract>>
    +AnimalId Id
    +string Name
    +DateOnly BirthDate
    +int Age
    +AnimalStatus Status
    +MicrochipInfo Microchip
    +PersonId CurrentOwnerId
    +DateTime RegisteredAt
    +DateTime UpdatedAt
  }
  class Dog {
    +DogBreed Breed
    +bool Neutered
    +string TrainingLevel
  }
  class Cat {
    +CatBreed Breed
    +bool IndoorOnly
  }
  class Bird {
    +BirdBreed Breed
    +string CageRequirements
  }
  Animal <|-- Dog
  Animal <|-- Cat
  Animal <|-- Bird
```

### Age (Computed Property)

`Age` is **not stored** in the database. It is computed at runtime as:

```
Age (years) = (Today - BirthDate) / 365.25
```

- Returns `null` if `BirthDate` is not set
- Uses UTC for consistency

### Status (Value Objects)

Each status type carries the relevant timestamp(s):

```mermaid
classDiagram
  class AnimalStatus {
    <<abstract>>
    +string Type
  }
  class ShelterStatus {
    +DateTime EnteredAt
  }
  class AdoptedStatus {
    +DateTime AdoptedAt
    +PersonId OwnerId
  }
  class ExternalOwnedStatus {
    +DateTime AcquiredAt
    +PersonId OwnerId
  }
  class DeceasedStatus {
    +DateTime DeceasedAt
  }
  class MicrochipInfo {
    +string Brand
    +string Id
    +DateTime InstalledAt
  }
  AnimalStatus <|-- ShelterStatus
  AnimalStatus <|-- AdoptedStatus
  AnimalStatus <|-- ExternalOwnedStatus
  AnimalStatus <|-- DeceasedStatus
```

| Status        | When Used                    | Key Fields                      |
|---------------|------------------------------|---------------------------------|
| Shelter       | Animal enters the shelter    | EnteredAt                       |
| Adopted       | Adoption completed           | AdoptedAt, OwnerId              |
| ExternalOwned | Animal owned outside shelter | AcquiredAt?, OwnerId            |
| Deceased      | Animal has passed away      | DeceasedAt                      |

### Microchip (Value Object)

`MicrochipInfo` contains:
- **Brand**: Manufacturer (e.g., AVID, HomeAgain)
- **Id**: Chip identifier
- **InstalledAt**: Installation date (UTC)

### Breed Enums (per Species)

- **DogBreed**: Husky, Bulldog, Labrador, GermanShepherd, etc.
- **CatBreed**: Persian, Siamese, MaineCoon, Ragdoll, etc.
- **BirdBreed**: Parakeet, Canary, Cockatiel, etc.

---

## Domain Events

Published via transactional outbox to RabbitMQ (exchange `animal-events`):
- `AnimalRegistered`
- `AnimalInfoUpdated`
- `AnimalStatusChanged`
- `AnimalOwnerChanged`

Consumed: `AdoptionCompleted` (from ShelterAdoption); on persistent failure we publish `AdoptionCompletedFailed`.

---

## Glossary

| Term          | Definition                                                                 |
|---------------|-----------------------------------------------------------------------------|
| AnimalId      | Unique identifier for an animal (Guid wrapper)                              |
| PersonId      | Reference to a person in the Identity context (Guid wrapper)               |
| Shelter       | Animal is in the shelter system                                            |
| Adopted       | Animal was adopted; has a current owner                                    |
| ExternalOwned | Animal is owned outside the shelter (e.g., brought for vet only)           |
| Deceased      | Animal has passed away                                                     |
