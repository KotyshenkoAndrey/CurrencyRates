using CurrencyRates.BuildingBlocks.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace CurrencyRates.BuildingBlocks.Redis;

public sealed class RedisTokenBlacklist : ITokenBlacklist
{
    private readonly IConnectionMultiplexer _connection;
    private readonly RedisOptions _options;
    private readonly ILogger<RedisTokenBlacklist> _logger;

    public RedisTokenBlacklist(
        IConnectionMultiplexer connection,
        IOptions<RedisOptions> options,
        ILogger<RedisTokenBlacklist> logger)
    {
        _connection = connection;
        _options = options.Value;
        _logger = logger;
    }

    public async Task AddAsync(string jti, DateTime expiresAtUtc, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var ttl = expiresAtUtc - DateTime.UtcNow;
        if (ttl <= TimeSpan.Zero)
        {
            return;
        }

        var db = _connection.GetDatabase();
        await db.StringSetAsync(Key(jti), "1", ttl);
        _logger.LogInformation("JWT {Jti} added to the blacklist for {Ttl}.", jti, ttl);
    }

    public async Task<bool> ContainsAsync(string jti, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var db = _connection.GetDatabase();
        return await db.KeyExistsAsync(Key(jti));
    }

    private string Key(string jti) => $"{_options.BlacklistPrefix}{jti}";
}
