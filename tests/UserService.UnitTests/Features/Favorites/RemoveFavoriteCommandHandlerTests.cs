using Moq;
using UserService.Application.Abstractions;
using UserService.Application.Features.Favorites.Remove;
using Xunit;

namespace UserService.UnitTests.Features.Favorites;

public sealed class RemoveFavoriteCommandHandlerTests
{
    private readonly Mock<IFavoriteRepository> _favorites = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private RemoveFavoriteCommandHandler CreateHandler()
        => new(_favorites.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_WhenFavoriteExists_RemovesAndSaves()
    {
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(10L);
        _favorites
            .Setup(x => x.ExistsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await CreateHandler().Handle(
            new RemoveFavoriteCommand(1, "usd"),
            CancellationToken.None);

        _favorites.Verify(
            x => x.RemoveAsync(1, 10, It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCurrencyDoesNotExist_DoesNothing()
    {
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("XXX", It.IsAny<CancellationToken>()))
            .ReturnsAsync((long?)null);

        await CreateHandler().Handle(
            new RemoveFavoriteCommand(1, "XXX"),
            CancellationToken.None);

        _favorites.Verify(
            x => x.RemoveAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenFavoriteDoesNotExist_DoesNothing()
    {
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(10L);
        _favorites
            .Setup(x => x.ExistsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await CreateHandler().Handle(
            new RemoveFavoriteCommand(1, "USD"),
            CancellationToken.None);

        _favorites.Verify(
            x => x.RemoveAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
