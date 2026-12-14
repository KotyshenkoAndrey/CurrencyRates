using CurrencyRates.Persistence;
using FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyWorker.Cbr;

public sealed class CurrencyRateSynchronizer
{
    private readonly AppDbContext _dbContext;
    private readonly CbrClient _cbrClient;
    private readonly ILogger<CurrencyRateSynchronizer> _logger;

    public CurrencyRateSynchronizer(
        AppDbContext dbContext,
        CbrClient cbrClient,
        ILogger<CurrencyRateSynchronizer> logger)
    {
        _dbContext = dbContext;
        _cbrClient = cbrClient;
        _logger = logger;
    }

    public async Task SyncAsync(CancellationToken cancellationToken)
    {
        var xml = await _cbrClient.GetXmlAsync(cancellationToken);
        var rates = CbrXmlParser.Parse(xml);

        if (rates.Count == 0)
        {
            _logger.LogWarning("CBR returned no currencies.");
            return;
        }

        var existing = await _dbContext.Currencies
            .ToDictionaryAsync(
                currency => currency.Name,
                StringComparer.OrdinalIgnoreCase,
                cancellationToken);

        var added = 0;
        var updated = 0;

        foreach (var rate in rates)
        {
            if (existing.TryGetValue(rate.CharCode, out var currency))
            {
                if (currency.Rate != rate.Rate)
                {
                    currency.UpdateRate(rate.Rate);
                    updated++;
                }
            }
            else
            {
                await _dbContext.Currencies.AddAsync(
                    new Currency(rate.CharCode, rate.Rate),
                    cancellationToken);

                added++;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "CBR synchronization completed: {Added} added, {Updated} updated.",
            added,
            updated);
    }
}
