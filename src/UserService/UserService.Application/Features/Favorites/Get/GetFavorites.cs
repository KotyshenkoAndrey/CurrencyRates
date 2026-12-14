using FluentValidation;
using MediatR;
using UserService.Application.Abstractions;
using UserService.Application.Common.Models;

namespace UserService.Application.Features.Favorites.Get;

public sealed record GetFavoritesQuery(long UserId) : IRequest<IReadOnlyList<FavoriteDto>>;

public sealed class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, IReadOnlyList<FavoriteDto>>
{
    private readonly IFavoriteRepository _favorites;

    public GetFavoritesQueryHandler(IFavoriteRepository favorites)
    {
        _favorites = favorites;
    }

    public Task<IReadOnlyList<FavoriteDto>> Handle(
        GetFavoritesQuery request,
        CancellationToken cancellationToken)
        => _favorites.GetByUserIdAsync(request.UserId, cancellationToken);
}

public sealed class GetFavoritesQueryValidator : AbstractValidator<GetFavoritesQuery>
{
    public GetFavoritesQueryValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}
