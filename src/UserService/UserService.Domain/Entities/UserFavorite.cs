namespace UserService.Domain.Entities;

public sealed class UserFavorite
{
    private UserFavorite()
    {
    }

    public UserFavorite(long userId, long currencyId)
    {
        UserId = userId;
        CurrencyId = currencyId;
    }

    public long UserId { get; private set; }

    public long CurrencyId { get; private set; }
}
