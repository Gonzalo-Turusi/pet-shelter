using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PetsRegistry.Application;
using PetsRegistry.Domain.Entities;
using PetsRegistry.Infrastructure.Outbox;
using PetsRegistry.Infrastructure.Persistence;

namespace PetsRegistry.Infrastructure;

public class MongoAnimalRepository : IAnimalRepository
{
    private readonly IMongoClient _mongoClient;
    private readonly IMongoCollection<AnimalDocument> _collection;
    private readonly IOutboxWriter _outboxWriter;

    public MongoAnimalRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings, IOutboxWriter outboxWriter)
    {
        _mongoClient = mongoClient;
        _outboxWriter = outboxWriter;
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<AnimalDocument>("animals");
    }

    public async Task<Animal?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var cursor = await _collection.FindAsync(x => x.Id == id, cancellationToken: ct);
        var doc = await cursor.FirstOrDefaultAsync(ct);
        return doc != null ? AnimalDocumentMapper.ToDomain(doc) : null;
    }

    public async Task<IReadOnlyList<Animal>> ListAsync(AnimalFilter filter, int skip, int take, CancellationToken ct = default)
    {
        var filterDef = BuildFilter(filter);
        var cursor = await _collection
            .Find(filterDef)
            .SortByDescending(x => x.RegisteredAt)
            .Skip(skip)
            .Limit(take)
            .ToCursorAsync(ct);
        var docs = await cursor.ToListAsync(ct);
        return docs.ConvertAll(AnimalDocumentMapper.ToDomain);
    }

    public async Task<int> CountAsync(AnimalFilter filter, CancellationToken ct = default)
    {
        var filterDef = BuildFilter(filter);
        return (int)await _collection.CountDocumentsAsync(filterDef, cancellationToken: ct);
    }

    public async Task AddAsync(Animal animal, CancellationToken ct = default)
    {
        var doc = AnimalDocumentMapper.ToDocument(animal);
        await _collection.InsertOneAsync(doc, cancellationToken: ct);
    }

    public async Task AddWithOutboxAsync(Animal animal, OutboxEntry outboxEntry, CancellationToken ct = default)
    {
        var doc = AnimalDocumentMapper.ToDocument(animal);
        using var session = await _mongoClient.StartSessionAsync(null, ct);
        session.StartTransaction();
        try
        {
            await _collection.InsertOneAsync(session, doc, null, ct);
            await _outboxWriter.AddEntryAsync(outboxEntry, session, ct);
            await session.CommitTransactionAsync(ct);
        }
        catch
        {
            await session.AbortTransactionAsync(ct);
            throw;
        }
    }

    public async Task UpdateAsync(Animal animal, CancellationToken ct = default)
    {
        var doc = AnimalDocumentMapper.ToDocument(animal);
        await _collection.ReplaceOneAsync(x => x.Id == doc.Id, doc, cancellationToken: ct);
    }

    public async Task UpdateWithOutboxAsync(Animal animal, OutboxEntry outboxEntry, CancellationToken ct = default)
    {
        var doc = AnimalDocumentMapper.ToDocument(animal);
        using var session = await _mongoClient.StartSessionAsync(null, ct);
        session.StartTransaction();
        try
        {
            await _collection.ReplaceOneAsync(session, x => x.Id == doc.Id, doc, cancellationToken: ct);
            await _outboxWriter.AddEntryAsync(outboxEntry, session, ct);
            await session.CommitTransactionAsync(ct);
        }
        catch
        {
            await session.AbortTransactionAsync(ct);
            throw;
        }
    }

    private static FilterDefinition<AnimalDocument> BuildFilter(AnimalFilter filter)
    {
        var builder = Builders<AnimalDocument>.Filter;
        var filters = new List<FilterDefinition<AnimalDocument>>();

        if (!string.IsNullOrEmpty(filter.StatusType))
            filters.Add(builder.Eq(x => x.Status.Type, filter.StatusType));
        if (!string.IsNullOrEmpty(filter.Species))
            filters.Add(builder.Eq(x => x.Species, filter.Species));
        if (filter.CurrentOwnerId.HasValue)
            filters.Add(builder.Eq(x => x.CurrentOwnerId, filter.CurrentOwnerId.Value));

        return filters.Count > 0 ? builder.And(filters) : builder.Empty;
    }
}
