using FluentAssertions;
using Moq;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;
using UserService.Application.Features.Favorites.Add;
using UserService.Domain.Entities;
using Xunit;

namespace UserService.UnitTests.Features.Favorites;

public sealed class AddFavoriteCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IFavoriteRepository> _favorites = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private AddFavoriteCommandHandler CreateHandler()
        => new(_users.Object, _favorites.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_WhenFavoriteDoesNotExist_AddsAndSaves()
    {
        _users
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Rehydrate(1, "andrey", "hash"));
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(10L);
        _favorites
            .Setup(x => x.ExistsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await CreateHandler().Handle(
            new AddFavoriteCommand(1, " usd "),
            CancellationToken.None);

        _favorites.Verify(
            x => x.AddAsync(1, 10, It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenFavoriteAlreadyExists_DoesNotDuplicate()
    {
        _users
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Rehydrate(1, "andrey", "hash"));
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(10L);
        _favorites
            .Setup(x => x.ExistsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await CreateHandler().Handle(
            new AddFavoriteCommand(1, "USD"),
            CancellationToken.None);

        _favorites.Verify(
            x => x.AddAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCurrencyDoesNotExist_ThrowsNotFound()
    {
        _users
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Rehydrate(1, "andrey", "hash"));
        _favorites
            .Setup(x => x.GetCurrencyIdByNameAsync("XXX", It.IsAny<CancellationToken>()))
            .ReturnsAsync((long?)null);

        var action = async () => await CreateHandler().Handle(
            new AddFavoriteCommand(1, "XXX"),
            CancellationToken.None);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ThrowsUnauthorized()
    {
        _users
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var action = async () => await CreateHandler().Handle(
            new AddFavoriteCommand(1, "USD"),
            CancellationToken.None);

        await action.Should().ThrowAsync<UnauthorizedException>();
    }
}
