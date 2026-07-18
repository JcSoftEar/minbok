using StackExchange.Redis;

namespace MinBok.Services.System;

public class RedisService : IDisposable
{
    private readonly ConnectionMultiplexer _connection;
    private readonly IDatabase _db;
    private readonly IServer? _server;

    public RedisService(string configuration)
    {
        _connection = ConnectionMultiplexer.Connect(configuration);
        _db = _connection.GetDatabase();
        try { _server = _connection.GetServer(_connection.GetEndPoints().FirstOrDefault()!); } catch { }
    }

    public async Task<string?> GetAsync(string key) =>
        await _db.StringGetAsync(key);

    public async Task SetAsync(string key, string value, TimeSpan? expiry = null) =>
        await _db.StringSetAsync(key, value, expiry);

    public async Task<bool> DeleteAsync(string key) =>
        await _db.KeyDeleteAsync(key);

    public async Task<bool> KeyExistsAsync(string key) =>
        await _db.KeyExistsAsync(key);

    public async Task<bool> SetNxAsync(string key, string value, TimeSpan? expiry = null) =>
        await _db.StringSetAsync(key, value, expiry, When.NotExists);

    public async Task<long> IncrementAsync(string key, TimeSpan? expiry = null)
    {
        var result = await _db.StringIncrementAsync(key);
        if (expiry.HasValue)
            await _db.KeyExpireAsync(key, expiry);
        return result;
    }

    public async Task<bool> LockTakeAsync(string key, string token, TimeSpan expiry) =>
        await _db.LockTakeAsync(key, token, expiry);

    public async Task<bool> LockReleaseAsync(string key, string token) =>
        await _db.LockReleaseAsync(key, token);

    public void Dispose() => _connection?.Dispose();
}
