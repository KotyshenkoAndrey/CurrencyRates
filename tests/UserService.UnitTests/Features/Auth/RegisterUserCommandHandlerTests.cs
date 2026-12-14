using FluentAssertions;
using Moq;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;
using UserService.Application.Features.Auth.Register;
using UserService.Domain.Entities;
using Xunit;

namespace UserService.UnitTests.Features.Auth;

public sealed class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private RegisterUserCommandHandler CreateHandler()
        => new(_users.Object, _passwordHasher.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_WhenNameIsUnique_AddsUserAndReturnsDto()
    {
        _users
            .Setup(x => x.ExistsByNameAsync("andrey", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _passwordHasher
            .Setup(x => x.Hash("Secret123"))
            .Returns("hashed-password");

        var result = await CreateHandler().Handle(
            new RegisterUserCommand(" andrey ", "Secret123"),
            CancellationToken.None);

        result.Name.Should().Be("andrey");
        _users.Verify(
            x => x.AddAsync(
                It.Is<User>(user => user.Name == "andrey" && user.PasswordHash == "hashed-password"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNameExists_ThrowsConflict()
    {
        _users
            .Setup(x => x.ExistsByNameAsync("andrey", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var action = async () => await CreateHandler().Handle(
            new RegisterUserCommand("andrey", "Secret123"),
            CancellationToken.None);

        await action.Should().ThrowAsync<ConflictException>();
        _users.Verify(
            x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
