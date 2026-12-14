namespace CurrencyRates.BuildingBlocks.Redis;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string Connection { get; set; } = "localhost:6379";

    public string BlacklistPrefix { get; set; } = "jwt:blacklist:";
}
