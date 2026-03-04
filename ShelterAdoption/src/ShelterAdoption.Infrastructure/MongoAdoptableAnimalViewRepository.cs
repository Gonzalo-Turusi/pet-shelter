using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ShelterAdoption.Application;
using ShelterAdoption.Domain;
using ShelterAdoption.Infrastructure.Persistence;

namespace ShelterAdoption.Infrastructure;

public class MongoAdoptableAnimalViewRepository : IAdoptableAnimalViewRepository
{
    private readonly IMongoCollection<AdoptableAnimalViewDocument> _collection;

    public MongoAdoptableAnimalViewRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var db = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _collection = db.GetCollection<AdoptableAnimalViewDocument>("adoptable_animals");
    }

    public async Task<IReadOnlyList<AdoptableAnimalView>> ListAdoptableAsync(int skip, int take, CancellationToken ct = default)
    {
        var filter = Builders<AdoptableAnimalViewDocument>.Filter.Eq(x => x.IsAvailable, true);
        var cursor = await _collection.Find(filter).Skip(skip).Limit(take).ToCursorAsync(ct);
        var docs = await cursor.ToListAsync(ct);
        return docs.Select(ToDomain).ToList();
    }

    public async Task<AdoptableAnimalView?> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default)
    {
        var doc = await _collection.Find(x => x.AnimalId == animalId).FirstOrDefaultAsync(ct);
        return doc != null ? ToDomain(doc) : null;
    }

    public async Task UpsertAsync(AdoptableAnimalView view, CancellationToken ct = default)
    {
        var doc = ToDocument(view);
        await _collection.ReplaceOneAsync(
            x => x.AnimalId == doc.AnimalId,
            doc,
            new ReplaceOptions { IsUpsert = true },
            ct);
    }

    public async Task SetUnavailableAsync(Guid animalId, CancellationToken ct = default)
    {
        await _collection.UpdateOneAsync(
            x => x.AnimalId == animalId,
            Builders<AdoptableAnimalViewDocument>.Update.Set(x => x.IsAvailable, false).Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: ct);
    }

    private static AdoptableAnimalView ToDomain(AdoptableAnimalViewDocument d) =>
        new()
        {
            AnimalId = d.AnimalId,
            Name = d.Name,
            Species = d.Species,
            Breed = d.Breed,
            BirthDate = d.BirthDate,
            Description = d.Description,
            PhotoUrl = d.PhotoUrl,
            UpdatedAt = d.UpdatedAt,
            IsAvailable = d.IsAvailable
        };

    private static AdoptableAnimalViewDocument ToDocument(AdoptableAnimalView v) =>
        new()
        {
            AnimalId = v.AnimalId,
            Name = v.Name,
            Species = v.Species,
            Breed = v.Breed,
            BirthDate = v.BirthDate,
            Description = v.Description,
            PhotoUrl = v.PhotoUrl,
            UpdatedAt = v.UpdatedAt,
            IsAvailable = v.IsAvailable
        };
}
