using FluentAssertions;
using Moq;
using FinanceService.Application.Abstractions;
using FinanceService.Application.Features.Rates;
using FinanceService.Domain.Entities;
using Xunit;

namespace FinanceService.UnitTests.Features.Rates;

public sealed class GetUserRatesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsMappedAndOrderedRatesForUser()
    {
        var repository = new Mock<ICurrencyRateRepository>();
        repository
            .Setup(x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Currency>
            {
                Currency.Rehydrate(1, "USD", 79.5m),
                Currency.Rehydrate(2, "EUR", 92.1m)
            });

        var handler = new GetUserRatesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetUserRatesQuery(7), CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("EUR");
        result[1].Name.Should().Be("USD");
        result[1].Rate.Should().Be(79.5m);
        repository.Verify(
            x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserHasNoFavorites_ReturnsEmptyList()
    {
        var repository = new Mock<ICurrencyRateRepository>();
        repository
            .Setup(x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Currency>());

        var handler = new GetUserRatesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetUserRatesQuery(7), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
