# SQL vs NoSQL — Trade-offs and Why We Chose NoSQL for PetsRegistry

---

## Summary Table

| Aspect | SQL (PostgreSQL, etc.) | NoSQL (MongoDB, etc.) |
|--------|------------------------|------------------------|
| Data model | Tables, rows, columns, fixed schema | Documents, key-value, flexible schema |
| Joins | Native, powerful | Avoid; prefer embedding or application-level |
| ACID | Full transaction support | Varies (MongoDB: replica set for multi-doc transactions) |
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
We have **Dog**, **Cat**, **Bird** — each with different properties. In MongoDB, each document naturally has its own shape; in SQL you need TPH/TPT or nullable columns.

### 2. Rich Status Object
Status has type-specific fields (ShelterStatus, AdoptedStatus, etc.). Documents store these as nested objects without extra tables.

### 3. Microchip as Embedded Object
One subdocument per animal; no separate microchip table.

### 4. Transactions when needed
MongoDB replica set supports multi-document transactions; we use them for the transactional outbox (domain write + outbox in one transaction). See [ADR 0001](../adr/0001-mongodb-replica-set-local-k8s.md) and [ADR 0002](../adr/0002-transactional-outbox.md).

### 5. Cost
MongoDB Atlas free tier (512 MB) is sufficient for learning. For local dev we run MongoDB in Kubernetes as a single-node replica set.

---

## What We Give Up with NoSQL

- **Joins**: We store `PersonId` and resolve in another context (Identity)
- **Complex reporting queries**: Reporting will consume events and build its own indexes
- **Referential integrity**: Enforced by convention (Identity publishes PersonRegistered); no DB-level FK

---

## Abstraction Layer

We define `IAnimalRepository` in the application. Implementations: `MongoAnimalRepository` (current); swapping the implementation allows changing the database without touching domain or API.
