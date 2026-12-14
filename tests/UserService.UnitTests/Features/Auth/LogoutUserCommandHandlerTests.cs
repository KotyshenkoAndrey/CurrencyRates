using CurrencyRates.BuildingBlocks.Auth;
using FluentAssertions;
using Moq;
using UserService.Application.Features.Auth.Logout;
using Xunit;

namespace UserService.UnitTests.Features.Auth;

public sealed class LogoutUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_AddsTokenToBlacklistWithExpiration()
    {
        var blacklist = new Mock<ITokenBlacklist>();
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(30);
        var handler = new LogoutUserCommandHandler(blacklist.Object);

        var result = await handler.Handle(
            new LogoutUserCommand("token-id", expiresAtUtc),
            CancellationToken.None);

        result.Should().Be(MediatR.Unit.Value);
        blacklist.Verify(
            x => x.AddAsync("token-id", expiresAtUtc, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
