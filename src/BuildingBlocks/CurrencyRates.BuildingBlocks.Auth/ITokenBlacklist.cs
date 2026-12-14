namespace CurrencyRates.BuildingBlocks.Auth;

public interface ITokenBlacklist
{
    Task AddAsync(string jti, DateTime expiresAtUtc, CancellationToken cancellationToken = default);

    Task<bool> ContainsAsync(string jti, CancellationToken cancellationToken = default);
}
