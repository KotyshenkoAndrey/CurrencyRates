using CurrencyRates.BuildingBlocks.Auth;
using FinanceService.Application.Common.Models;
using FinanceService.Application.Features.Rates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceService.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/finance")]
public sealed class RatesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RatesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("rates")]
    [ProducesResponseType(typeof(IReadOnlyList<CurrencyRateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CurrencyRateDto>>> Get(CancellationToken cancellationToken)
    {
        var rates = await _mediator.Send(
            new GetUserRatesQuery(User.GetUserId()),
            cancellationToken);

        return Ok(rates);
    }
}
