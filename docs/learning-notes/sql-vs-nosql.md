# SQL vs NoSQL — Trade-offs and Why We Chose NoSQL for PetsRegistry

---

## Summary Table

| Aspect | SQL (PostgreSQL, etc.) | NoSQL (MongoDB, etc.) |
|--------|------------------------|------------------------|
| Data model | Tables, rows, columns, fixed schema | Documents, key-value, flexible schema |
| Joins | Native, powerful | Avoid; prefer embedding or application-level |
| ACID | Full transaction support | Varies (MongoDB: single-document ACID) |
| Scale-out | More complex (replication, sharding) | Designed for horizontal scaling |
| Use case | Relational data, reporting, integrity | Flexible shapes, high write throughput, document-oriented |

---

## When SQL Fits Better

- **Strict relationships**: Many-to-many, foreign keys, referential integrity
- **Complex queries**: Joins, aggregations, reporting
- **Strong consistency**: Banking, inventory that must be exact
- **Example**: Financial ledger, Identity (Person + roles), Reporting (denormalized but query-heavy)

---

## When NoSQL Fits Better

- **Variable structure**: Different records have different fields (polymorphic data)
- **Embedded documents**: Status with `{ type, adoptedAt, ownerId }`, Microchip with `{ brand, id, installedAt }`
- **Schema evolution**: Add new fields without migrations
- **Write-heavy, read-by-id**: Logs, event stores, registries

---

## PetsRegistry: Why MongoDB (NoSQL)

### 1. Polymorphic Animal
We have **Dog**, **Cat**, **Bird** — each with different properties:
- Dog: `Neutered`, `TrainingLevel`
- Cat: `IndoorOnly`
- Bird: `CageRequirements`

In SQL, you need Table Per Hierarchy (TPH) or Table Per Type (TPT), with nullable columns or extra tables. In MongoDB, each document naturally has its own shape:

```json
{ "species": "Dog", "breed": "Husky", "neutered": true }
{ "species": "Cat", "breed": "Persian", "indoorOnly": true }
```

### 2. Rich Status Object
Status is not a simple enum; it has type-specific fields:
- `ShelterStatus`: `{ type: "Shelter", enteredAt: "..." }`
- `AdoptedStatus`: `{ type: "Adopted", adoptedAt: "...", ownerId: "..." }`
- `DeceasedStatus`: `{ type: "Deceased", deceasedAt: "..." }`

Documents store these as nested objects without extra tables.

### 3. Microchip as Embedded Object
`{ brand: "AVID", id: "123", installedAt: "..." }` — one subdocument per animal.

### 4. Breed per Species
Dog has `DogBreed`, Cat has `CatBreed`. In a document, `breed` is just a string/enum value; no need for breed lookup tables per species.

### 5. Cost
MongoDB Atlas free tier (512 MB) is sufficient for learning. Same for PostgreSQL (Supabase), but the **fit** for our model favors documents.

---

## What We Give Up with NoSQL

- **Joins**: We don't join Animal with Person; we store `PersonId` and resolve in another context (Identity)
- **Complex reporting queries**: Reporting will consume events and build its own indexes (Elasticsearch, etc.)
- **Referential integrity**: We enforce `PersonId` exists only by convention (Identity publishes PersonRegistered); no DB-level FK

---

## Abstraction Layer for Flexibility

We define `IAnimalRepository` in the domain/application. Implementations:
- `MongoAnimalRepository` (current)
- `CosmosAnimalRepository` (if we move to Azure)
- `PostgresAnimalRepository` (if we switch to SQL later)

Changing the database means swapping the implementation; the domain and API stay unchanged.
