using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ShelterAdoption.Application;
using ShelterAdoption.Domain;
using ShelterAdoption.Infrastructure.Outbox;
using ShelterAdoption.Infrastructure.Persistence;

namespace ShelterAdoption.Infrastructure;

public class MongoAdoptionRepository : IAdoptionRepository
{
    private readonly IMongoClient _mongoClient;
    private readonly IMongoCollection<AdoptionDocument> _collection;
    private readonly IOutboxWriter _outboxWriter;

    public MongoAdoptionRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings, IOutboxWriter outboxWriter)
    {
        _mongoClient = mongoClient;
        _outboxWriter = outboxWriter;
        var db = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _collection = db.GetCollection<AdoptionDocument>("adoptions");
    }

    public async Task<Adoption?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
        return doc != null ? ToDomain(doc) : null;
    }

    public async Task<Adoption?> GetByAnimalAndPersonAsync(Guid animalId, Guid personId, CancellationToken ct = default)
    {
        var doc = await _collection.Find(x => x.AnimalId == animalId && x.PersonId == personId).FirstOrDefaultAsync(ct);
        return doc != null ? ToDomain(doc) : null;
    }

    public async Task AddAsync(Adoption adoption, CancellationToken ct = default)
    {
        var doc = ToDocument(adoption);
        await _collection.InsertOneAsync(doc, cancellationToken: ct);
    }

    public async Task UpdateAsync(Adoption adoption, CancellationToken ct = default)
    {
        var doc = ToDocument(adoption);
        await _collection.ReplaceOneAsync(x => x.Id == doc.Id, doc, cancellationToken: ct);
    }

    public async Task SaveAdoptionWithOutboxAsync(Adoption adoption, OutboxEntry outboxEntry, CancellationToken ct = default)
    {
        var doc = ToDocument(adoption);
        using var session = await _mongoClient.StartSessionAsync(null, ct);
        session.StartTransaction();
        try
        {
            var filter = Builders<AdoptionDocument>.Filter.Eq(x => x.Id, doc.Id);
            var existing = await _collection.Find(session, filter).FirstOrDefaultAsync(ct);
            if (existing == null)
                await _collection.InsertOneAsync(session, doc, cancellationToken: ct);
            else
                await _collection.ReplaceOneAsync(session, filter, doc, cancellationToken: ct);
            await _outboxWriter.AddEntryAsync(outboxEntry, session, ct);
            await session.CommitTransactionAsync(ct);
        }
        catch
        {
            await session.AbortTransactionAsync(ct);
            throw;
        }
    }

    private static Adoption ToDomain(AdoptionDocument d) =>
        Adoption.FromPersistence(d.Id, d.AnimalId, d.PersonId, d.CreatedAt, Enum.Parse<Domain.AdoptionStatus>(d.Status), d.CompletedAt, d.RevertedAt);

    private static AdoptionDocument ToDocument(Adoption a) =>
        new()
        {
            Id = a.Id,
            AnimalId = a.AnimalId,
            PersonId = a.PersonId,
            Status = a.Status.ToString(),
            CreatedAt = a.CreatedAt,
            CompletedAt = a.CompletedAt,
            RevertedAt = a.RevertedAt
        };
}
