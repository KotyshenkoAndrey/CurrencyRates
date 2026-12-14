using CurrencyRates.BuildingBlocks.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Common.Models;
using UserService.Application.Features.Favorites.Add;
using UserService.Application.Features.Favorites.Get;
using UserService.Application.Features.Favorites.Remove;

namespace UserService.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users/favorites")]
public sealed class FavoritesController : ControllerBase
{
    private readonly IMediator _mediator;

    public FavoritesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FavoriteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FavoriteDto>>> Get(CancellationToken cancellationToken)
    {
        var favorites = await _mediator.Send(
            new GetFavoritesQuery(User.GetUserId()),
            cancellationToken);

        return Ok(favorites);
    }

    [HttpPut("{currencyName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(
        [FromRoute] string currencyName,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new AddFavoriteCommand(User.GetUserId(), currencyName),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{currencyName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(
        [FromRoute] string currencyName,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new RemoveFavoriteCommand(User.GetUserId(), currencyName),
            cancellationToken);

        return NoContent();
    }
}
