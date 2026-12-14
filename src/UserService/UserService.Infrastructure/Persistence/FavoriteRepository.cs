using CurrencyRates.Persistence;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Abstractions;
using UserService.Application.Common.Models;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence;

public sealed class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _dbContext;

    public FavoriteRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<long?> GetCurrencyIdByNameAsync(string name, CancellationToken cancellationToken)
        => _dbContext.Currencies
            .Where(x => x.Name == name)
            .Select(x => (long?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsAsync(long userId, long currencyId, CancellationToken cancellationToken)
        => _dbContext.UserFavorites
            .AnyAsync(x => x.UserId == userId && x.CurrencyId == currencyId, cancellationToken);

    public async Task AddAsync(long userId, long currencyId, CancellationToken cancellationToken)
        => await _dbContext.UserFavorites.AddAsync(new UserFavorite(userId, currencyId), cancellationToken);

    public async Task RemoveAsync(long userId, long currencyId, CancellationToken cancellationToken)
    {
        var favorite = await _dbContext.UserFavorites
            .FirstOrDefaultAsync(x => x.UserId == userId && x.CurrencyId == currencyId, cancellationToken);

        if (favorite is not null)
        {
            _dbContext.UserFavorites.Remove(favorite);
        }
    }

    public async Task<IReadOnlyList<FavoriteDto>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken)
        => await (from favorite in _dbContext.UserFavorites.AsNoTracking()
                  join currency in _dbContext.Currencies.AsNoTracking()
                      on favorite.CurrencyId equals currency.Id
                  where favorite.UserId == userId
                  orderby currency.Name
                  select new FavoriteDto(currency.Id, currency.Name))
            .ToListAsync(cancellationToken);
}
