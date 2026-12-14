using ApiGateway.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Authorize]
[Route("api/users/favorites")]
public sealed class FavoritesController : ControllerBase
{
    private readonly ProxyService _proxyService;

    public FavoritesController(ProxyService proxyService)
    {
        _proxyService = proxyService;
    }

    [HttpGet]
    public Task<IActionResult> Get(CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            "api/users/favorites",
            cancellationToken);

    [HttpPut("{currencyName}")]
    public Task<IActionResult> Add(
        [FromRoute] string currencyName,
        CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            $"api/users/favorites/{Uri.EscapeDataString(currencyName)}",
            cancellationToken);

    [HttpDelete("{currencyName}")]
    public Task<IActionResult> Remove(
        [FromRoute] string currencyName,
        CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            $"api/users/favorites/{Uri.EscapeDataString(currencyName)}",
            cancellationToken);
}
