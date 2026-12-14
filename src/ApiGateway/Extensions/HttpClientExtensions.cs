using Polly;

namespace ApiGateway.Extensions;

public static class HttpClientExtensions
{
    public static IServiceCollection AddResilientHttpClient(
        this IServiceCollection services,
        string clientName,
        string baseAddress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseAddress);

        services
            .AddHttpClient(clientName, client =>
            {
                client.BaseAddress = new Uri(baseAddress);
                client.Timeout = TimeSpan.FromSeconds(10);
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 5;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.Retry.BackoffType = DelayBackoffType.Exponential;
                options.Retry.UseJitter = true;
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(60);
            });

        return services;
    }
}
