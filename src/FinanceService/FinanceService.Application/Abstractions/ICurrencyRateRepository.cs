using FinanceService.Domain.Entities;

namespace FinanceService.Application.Abstractions;

public interface ICurrencyRateRepository
{
    Task<IReadOnlyList<Currency>> GetByUserIdAsync(long userId, CancellationToken cancellationToken);
}
