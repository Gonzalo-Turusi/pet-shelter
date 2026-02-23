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
    Task<IReadOnlyList<Animal>> ListAsync(AnimalFilter filter, int skip, int take, CancellationToken ct = default);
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
3. **Infrastructure** — implementations (MongoDB, Service Bus)
4. **Api** — HTTP endpoints, DTOs, validation

### Dependency Rule
Dependencies point **inward**. Domain has zero; Application depends on Domain; Infrastructure and Api depend on Application.

### Applied to PetsRegistry
- `PetsRegistry.Domain`: Animal, Dog, Cat, Bird, AnimalStatus, MicrochipInfo, AnimalId, PersonId
- `PetsRegistry.Application`: CreateAnimalHandler, GetAnimalHandler, IAnimalRepository
- `PetsRegistry.Infrastructure`: MongoAnimalRepository, MongoDB configuration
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
Messages may be delivered more than once → handlers must be **idempotent** (see [distributed-systems-concepts](distributed-systems-concepts.md)).

---

## Dependency Injection (DI)

### What
The framework injects dependencies (repositories, services) into constructors instead of classes creating them.

### Why
- Testability: inject mocks
- Flexibility: swap implementations via configuration
- Single Responsibility: classes don't care how dependencies are built

### Example (.NET)
```csharp
// In Program.cs
builder.Services.AddScoped<IAnimalRepository, MongoAnimalRepository>();

// In a handler
public class CreateAnimalHandler
{
    private readonly IAnimalRepository _repository;
    public CreateAnimalHandler(IAnimalRepository repository) => _repository = repository;
}
```

---

## CQRS (Command Query Responsibility Segregation)

### What
Separate write model (commands) from read model (queries). Not always needed for simple CRUD.

### When we use it
- **PetsRegistry**: simple for now; one model for read/write
- **Reporting**: pure CQRS — consumes events, builds read models (Elasticsearch); no commands

### Future
If PetsRegistry read patterns diverge from write patterns (e.g., complex filters, aggregations), we can introduce a read model.

---

## External Service Abstraction

### What
Wrap every external dependency (DB, message bus, storage) behind an interface.

### Implementations
| Interface | Current | Future |
|-----------|---------|--------|
| IAnimalRepository | MongoAnimalRepository | CosmosAnimalRepository, etc. |
| IEventPublisher | NoOpEventPublisher | AzureServiceBusPublisher |
| IBlobStorage | LocalFileStorage | SupabaseStorage, AzureBlobStorage |

### Why
- Local dev without cloud dependencies
- Easy migration (e.g., MongoDB → Cosmos DB)
- Testability
