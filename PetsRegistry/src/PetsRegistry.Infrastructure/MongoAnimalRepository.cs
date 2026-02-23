using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PetsRegistry.Application;
using PetsRegistry.Domain.Entities;
using PetsRegistry.Infrastructure.Persistence;

namespace PetsRegistry.Infrastructure;

public class MongoAnimalRepository : IAnimalRepository
{
    private readonly IMongoCollection<AnimalDocument> _collection;

    public MongoAnimalRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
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

    public async Task UpdateAsync(Animal animal, CancellationToken ct = default)
    {
        var doc = AnimalDocumentMapper.ToDocument(animal);
        await _collection.ReplaceOneAsync(x => x.Id == doc.Id, doc, cancellationToken: ct);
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
