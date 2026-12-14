using FluentAssertions;
using Moq;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;
using UserService.Application.Common.Models;
using UserService.Application.Features.Auth.Login;
using UserService.Domain.Entities;
using Xunit;

namespace UserService.UnitTests.Features.Auth;

public sealed class LoginUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGenerator = new();

    private LoginUserCommandHandler CreateHandler()
        => new(_users.Object, _passwordHasher.Object, _jwtTokenGenerator.Object);

    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsToken()
    {
        var user = User.Rehydrate(1, "andrey", "hashed-password");
        var expectedToken = new AuthToken("access-token", DateTime.UtcNow.AddHours(1));

        _users
            .Setup(x => x.GetByNameAsync("andrey", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(x => x.Verify("Secret123", "hashed-password"))
            .Returns(true);
        _jwtTokenGenerator
            .Setup(x => x.Generate(user))
            .Returns(expectedToken);

        var result = await CreateHandler().Handle(
            new LoginUserCommand(" andrey ", "Secret123"),
            CancellationToken.None);

        result.Should().Be(expectedToken);
    }

    [Fact]
    public async Task Handle_WithWrongPassword_ThrowsUnauthorized()
    {
        var user = User.Rehydrate(1, "andrey", "hashed-password");
        _users
            .Setup(x => x.GetByNameAsync("andrey", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(x => x.Verify("wrong", "hashed-password"))
            .Returns(false);

        var action = async () => await CreateHandler().Handle(
            new LoginUserCommand("andrey", "wrong"),
            CancellationToken.None);

        await action.Should().ThrowAsync<UnauthorizedException>();
        _jwtTokenGenerator.Verify(
            x => x.Generate(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithUnknownUser_ThrowsUnauthorized()
    {
        _users
            .Setup(x => x.GetByNameAsync("unknown", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var action = async () => await CreateHandler().Handle(
            new LoginUserCommand("unknown", "Secret123"),
            CancellationToken.None);

        await action.Should().ThrowAsync<UnauthorizedException>();
    }
}
