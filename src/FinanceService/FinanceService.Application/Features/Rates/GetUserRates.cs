using FinanceService.Application.Abstractions;
using FinanceService.Application.Common.Models;
using MediatR;

namespace FinanceService.Application.Features.Rates;

public sealed record GetUserRatesQuery(long UserId) : IRequest<IReadOnlyList<CurrencyRateDto>>;

public sealed class GetUserRatesQueryHandler : IRequestHandler<GetUserRatesQuery, IReadOnlyList<CurrencyRateDto>>
{
    private readonly ICurrencyRateRepository _currencyRates;

    public GetUserRatesQueryHandler(ICurrencyRateRepository currencyRates)
    {
        _currencyRates = currencyRates;
    }

    public async Task<IReadOnlyList<CurrencyRateDto>> Handle(
        GetUserRatesQuery request,
        CancellationToken cancellationToken)
    {
        var currencies = await _currencyRates.GetByUserIdAsync(request.UserId, cancellationToken);

        return currencies
            .Select(currency => new CurrencyRateDto(currency.Name, currency.Rate))
            .OrderBy(rate => rate.Name)
            .ToList();
    }
}
