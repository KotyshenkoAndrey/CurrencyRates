using FluentAssertions;
using Moq;
using UserService.Application.Abstractions;
using UserService.Application.Common.Models;
using UserService.Application.Features.Favorites.Get;
using Xunit;

namespace UserService.UnitTests.Features.Favorites;

public sealed class GetFavoritesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsFavoritesForUser()
    {
        var favorites = new List<FavoriteDto>
        {
            new(1, "EUR"),
            new(2, "USD")
        };

        var repository = new Mock<IFavoriteRepository>();
        repository
            .Setup(x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(favorites);

        var handler = new GetFavoritesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetFavoritesQuery(7), CancellationToken.None);

        result.Should().BeEquivalentTo(favorites);
        repository.Verify(
            x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoFavorites_ReturnsEmptyList()
    {
        var repository = new Mock<IFavoriteRepository>();
        repository
            .Setup(x => x.GetByUserIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<FavoriteDto>());

        var handler = new GetFavoritesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetFavoritesQuery(7), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
