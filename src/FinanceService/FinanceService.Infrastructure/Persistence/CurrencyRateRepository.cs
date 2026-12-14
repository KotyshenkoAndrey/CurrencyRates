using CurrencyRates.Persistence;
using FinanceService.Application.Abstractions;
using FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Persistence;

public sealed class CurrencyRateRepository : ICurrencyRateRepository
{
    private readonly AppDbContext _dbContext;

    public CurrencyRateRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Currency>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken)
        => await (from favorite in _dbContext.UserFavorites.AsNoTracking()
                  join currency in _dbContext.Currencies.AsNoTracking()
                      on favorite.CurrencyId equals currency.Id
                  where favorite.UserId == userId
                  orderby currency.Name
                  select currency)
            .ToListAsync(cancellationToken);
}
