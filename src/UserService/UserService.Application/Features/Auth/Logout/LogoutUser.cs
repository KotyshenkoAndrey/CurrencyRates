using FluentValidation;
using MediatR;
using CurrencyRates.BuildingBlocks.Auth;

namespace UserService.Application.Features.Auth.Logout;

public sealed record LogoutUserCommand(string Jti, DateTime ExpiresAtUtc) : IRequest<Unit>;

public sealed class LogoutUserCommandHandler : IRequestHandler<LogoutUserCommand, Unit>
{
    private readonly ITokenBlacklist _tokenBlacklist;

    public LogoutUserCommandHandler(ITokenBlacklist tokenBlacklist)
    {
        _tokenBlacklist = tokenBlacklist;
    }

    public async Task<Unit> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        await _tokenBlacklist.AddAsync(request.Jti, request.ExpiresAtUtc, cancellationToken);
        return Unit.Value;
    }
}

public sealed class LogoutUserCommandValidator : AbstractValidator<LogoutUserCommand>
{
    public LogoutUserCommandValidator()
    {
        RuleFor(x => x.Jti).NotEmpty();
    }
}
