using UserService.Application.Common.Models;

namespace UserService.Application.Abstractions;

public interface IFavoriteRepository
{
    Task<long?> GetCurrencyIdByNameAsync(string name, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(long userId, long currencyId, CancellationToken cancellationToken);

    Task AddAsync(long userId, long currencyId, CancellationToken cancellationToken);

    Task RemoveAsync(long userId, long currencyId, CancellationToken cancellationToken);

    Task<IReadOnlyList<FavoriteDto>> GetByUserIdAsync(long userId, CancellationToken cancellationToken);
}
