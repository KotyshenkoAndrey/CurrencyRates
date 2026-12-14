using FluentValidation;
using MediatR;
using UserService.Application.Abstractions;

namespace UserService.Application.Features.Favorites.Remove;

public sealed record RemoveFavoriteCommand(long UserId, string CurrencyName) : IRequest<Unit>;

public sealed class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, Unit>
{
    private readonly IFavoriteRepository _favorites;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveFavoriteCommandHandler(
        IFavoriteRepository favorites,
        IUnitOfWork unitOfWork)
    {
        _favorites = favorites;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyName = request.CurrencyName.Trim().ToUpperInvariant();
        var currencyId = await _favorites.GetCurrencyIdByNameAsync(currencyName, cancellationToken);

        if (currencyId is null)
        {
            return Unit.Value;
        }

        if (await _favorites.ExistsAsync(request.UserId, currencyId.Value, cancellationToken))
        {
            await _favorites.RemoveAsync(request.UserId, currencyId.Value, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}

public sealed class RemoveFavoriteCommandValidator : AbstractValidator<RemoveFavoriteCommand>
{
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.CurrencyName).NotEmpty().MaximumLength(16);
    }
}
