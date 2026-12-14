using FluentAssertions;
using UserService.Application.Features.Auth.Register;
using Xunit;

namespace UserService.UnitTests.Validation;

public sealed class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public async Task Validate_WithValidData_ReturnsValid()
    {
        var result = await _validator.ValidateAsync(
            new RegisterUserCommand("andrey", "Secret123"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("ab", "Secret123")]
    [InlineData("andrey", "short")]
    public async Task Validate_WithInvalidData_ReturnsErrors(string name, string password)
    {
        var result = await _validator.ValidateAsync(
            new RegisterUserCommand(name, password));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_WithNullName_ReturnsError()
    {
        var result = await _validator.ValidateAsync(
            new RegisterUserCommand(null!, "Secret123"));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_WithWhitespaceOnlyName_ReturnsError()
    {
        var result = await _validator.ValidateAsync(
            new RegisterUserCommand("   ", "Secret123"));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.Name));
    }
}
