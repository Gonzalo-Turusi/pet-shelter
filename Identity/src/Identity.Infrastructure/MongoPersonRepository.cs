using Identity.Application;
using Identity.Domain;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Persistence;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Identity.Infrastructure;

public class MongoPersonRepository : IPersonRepository
{
    private readonly IMongoCollection<PersonDocument> _collection;

    public MongoPersonRepository(IMongoClient client, IOptions<MongoDbSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _collection = db.GetCollection<PersonDocument>("persons");
    }

    public async Task<Person?> GetByIdAsync(PersonId id, CancellationToken ct = default)
    {
        var doc = await _collection.Find(d => d.Id == id.Value).FirstOrDefaultAsync(ct);
        return doc == null ? null : PersonDocumentMapper.ToDomain(doc);
    }

    public async Task<Person?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var doc = await _collection.Find(d => d.Email == email).FirstOrDefaultAsync(ct);
        return doc == null ? null : PersonDocumentMapper.ToDomain(doc);
    }

    public async Task AddAsync(Person person, CancellationToken ct = default)
    {
        var doc = PersonDocumentMapper.ToDocument(person);
        await _collection.InsertOneAsync(doc, cancellationToken: ct);
    }

    public async Task UpdateAsync(Person person, CancellationToken ct = default)
    {
        var doc = PersonDocumentMapper.ToDocument(person);
        await _collection.ReplaceOneAsync(d => d.Id == person.Id.Value, doc, cancellationToken: ct);
    }
}
