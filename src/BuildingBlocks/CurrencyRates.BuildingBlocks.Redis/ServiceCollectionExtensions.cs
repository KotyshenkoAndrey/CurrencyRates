using CurrencyRates.BuildingBlocks.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace CurrencyRates.BuildingBlocks.Redis;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRedisTokenBlacklist(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<RedisOptions>()
            .Bind(configuration.GetSection(RedisOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Connection), "Redis:Connection is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.BlacklistPrefix), "Redis:BlacklistPrefix is required.")
            .ValidateOnStart();

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<RedisOptions>>().Value;
            var configurationOptions = ConfigurationOptions.Parse(options.Connection);
            configurationOptions.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(configurationOptions);
        });

        services.AddSingleton<ITokenBlacklist, RedisTokenBlacklist>();
        return services;
    }
}
