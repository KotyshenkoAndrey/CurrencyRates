using FluentValidation;
using MediatR;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;

namespace UserService.Application.Features.Favorites.Add;

public sealed record AddFavoriteCommand(long UserId, string CurrencyName) : IRequest<Unit>;

public sealed class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, Unit>
{
    private readonly IUserRepository _users;
    private readonly IFavoriteRepository _favorites;
    private readonly IUnitOfWork _unitOfWork;

    public AddFavoriteCommandHandler(
        IUserRepository users,
        IFavoriteRepository favorites,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _favorites = favorites;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        if (await _users.GetByIdAsync(request.UserId, cancellationToken) is null)
        {
            throw new UnauthorizedException("User was not found.");
        }

        var currencyName = request.CurrencyName.Trim().ToUpperInvariant();
        var currencyId = await _favorites.GetCurrencyIdByNameAsync(currencyName, cancellationToken)
                         ?? throw new NotFoundException($"Currency '{currencyName}' was not found.");

        if (!await _favorites.ExistsAsync(request.UserId, currencyId, cancellationToken))
        {
            await _favorites.AddAsync(request.UserId, currencyId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}

public sealed class AddFavoriteCommandValidator : AbstractValidator<AddFavoriteCommand>
{
    public AddFavoriteCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.CurrencyName).NotEmpty().MaximumLength(16);
    }
}
