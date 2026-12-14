namespace FinanceService.Domain.Entities;

public sealed class Currency
{
    private Currency()
    {
    }

    public Currency(string name, decimal rate)
    {
        Name = name;
        Rate = rate;
    }

    public long Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public decimal Rate { get; private set; }

    public void UpdateRate(decimal rate) => Rate = rate;

    public static Currency Rehydrate(long id, string name, decimal rate)
        => new()
        {
            Id = id,
            Name = name,
            Rate = rate
        };
}
