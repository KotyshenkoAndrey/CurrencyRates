using ApiGateway.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Authorize]
[Route("api/finance")]
public sealed class FinanceController : ControllerBase
{
    private readonly ProxyService _proxyService;

    public FinanceController(ProxyService proxyService)
    {
        _proxyService = proxyService;
    }

    [HttpGet("rates")]
    public Task<IActionResult> Get(CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "finance-service",
            "api/finance/rates",
            cancellationToken);
}
