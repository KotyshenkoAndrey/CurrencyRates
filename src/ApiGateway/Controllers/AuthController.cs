using System.Text.Json;
using ApiGateway.Contracts;
using ApiGateway.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ProxyService _proxyService;

    public AuthController(ProxyService proxyService)
    {
        _proxyService = proxyService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            "api/auth/register",
            cancellationToken,
            JsonSerializer.Serialize(request, JsonOptions));

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            "api/auth/login",
            cancellationToken,
            JsonSerializer.Serialize(request, JsonOptions));

    [HttpPost("logout")]
    [Authorize]
    public Task<IActionResult> Logout(CancellationToken cancellationToken)
        => _proxyService.ForwardAsync(
            HttpContext,
            "user-service",
            "api/auth/logout",
            cancellationToken);
}
