using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PetsRegistry.Application;
using PetsRegistry.Infrastructure.Persistence;

namespace PetsRegistry.Infrastructure.Outbox;

public class MongoOutboxStore : IOutboxWriter
{
    private readonly IMongoCollection<OutboxDocument> _outbox;
    private readonly IMongoCollection<OutboxArchiveDocument> _archive;
    private readonly TimeProvider _timeProvider;

    public MongoOutboxStore(IMongoClient mongoClient, IOptions<MongoDbSettings> settings, TimeProvider? timeProvider = null)
    {
        var db = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _outbox = db.GetCollection<OutboxDocument>("outbox");
        _archive = db.GetCollection<OutboxArchiveDocument>("outbox_archive");
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task AddEntryAsync(OutboxEntry entry, IClientSessionHandle session, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        var doc = ToDocument(entry);
        await _outbox.InsertOneAsync(session, doc, null, ct);
    }

    public async Task AddEntryStandaloneAsync(OutboxEntry entry, CancellationToken ct = default)
    {
        var doc = ToDocument(entry);
        await _outbox.InsertOneAsync(doc, null, ct);
    }

    private OutboxDocument ToDocument(OutboxEntry entry) => new()
    {
        Id = Guid.NewGuid(),
        EventType = entry.EventType,
        Payload = entry.Payload,
        CreatedAt = _timeProvider.GetUtcNow().UtcDateTime,
        SentAt = null,
        Error = null,
        RetryCount = 0
    };

    public async Task<IReadOnlyList<OutboxDocument>> GetPendingAsync(int limit, CancellationToken ct = default)
    {
        var filter = Builders<OutboxDocument>.Filter.Eq(x => x.SentAt, null);
        var cursor = await _outbox.Find(filter).Limit(limit).ToCursorAsync(ct);
        return await cursor.ToListAsync(ct);
    }

    public async Task MarkSentAsync(Guid id, CancellationToken ct = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        await _outbox.UpdateOneAsync(
            Builders<OutboxDocument>.Filter.Eq(x => x.Id, id),
            Builders<OutboxDocument>.Update
                .Set(x => x.SentAt, now)
                .Unset(x => x.Error),
            cancellationToken: ct);
    }

    public async Task MarkFailedAsync(Guid id, string error, int retryCount, CancellationToken ct = default)
    {
        await _outbox.UpdateOneAsync(
            Builders<OutboxDocument>.Filter.Eq(x => x.Id, id),
            Builders<OutboxDocument>.Update
                .Set(x => x.Error, error)
                .Set(x => x.RetryCount, retryCount),
            cancellationToken: ct);
    }

    public async Task<IReadOnlyList<OutboxDocument>> GetSentOlderThanAsync(DateTime cutoff, int limit, CancellationToken ct = default)
    {
        var filter = Builders<OutboxDocument>.Filter.And(
            Builders<OutboxDocument>.Filter.Ne(x => x.SentAt, null),
            Builders<OutboxDocument>.Filter.Lt(x => x.SentAt, cutoff));
        var cursor = await _outbox.Find(filter).Limit(limit).ToCursorAsync(ct);
        return await cursor.ToListAsync(ct);
    }

    public async Task ArchiveAndDeleteAsync(IReadOnlyList<OutboxDocument> docs, CancellationToken ct = default)
    {
        if (docs.Count == 0) return;
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var archived = docs.Select(d => new OutboxArchiveDocument
        {
            Id = d.Id,
            EventType = d.EventType,
            Payload = d.Payload,
            CreatedAt = d.CreatedAt,
            SentAt = d.SentAt,
            Error = d.Error,
            RetryCount = d.RetryCount,
            ArchivedAt = now
        }).ToList();
        await _archive.InsertManyAsync(archived, cancellationToken: ct);
        var ids = docs.Select(d => d.Id).ToList();
        await _outbox.DeleteManyAsync(Builders<OutboxDocument>.Filter.In(x => x.Id, ids), ct);
    }
}
