using FluentValidation;
using MediatR;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;
using UserService.Application.Common.Models;

namespace UserService.Application.Features.Auth.Login;

public sealed record LoginUserCommand(string Name, string Password) : IRequest<AuthToken>;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthToken>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthToken> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByNameAsync(request.Name.Trim(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid name or password.");
        }

        return _jwtTokenGenerator.Generate(user);
    }
}

public sealed class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
