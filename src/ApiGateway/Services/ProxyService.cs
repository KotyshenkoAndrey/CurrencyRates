using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Services;

public sealed class ProxyService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ProxyService> _logger;

    public ProxyService(
        IHttpClientFactory httpClientFactory,
        ILogger<ProxyService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IActionResult> ForwardAsync(
        HttpContext context,
        string clientName,
        string targetPath,
        CancellationToken cancellationToken,
        string? jsonBody = null)
    {
        var client = _httpClientFactory.CreateClient(clientName);
        var targetUri = targetPath + context.Request.QueryString;

        using var request = new HttpRequestMessage(new HttpMethod(context.Request.Method), targetUri);

        if (jsonBody is not null)
        {
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
        }
        else if (context.Request.ContentLength is > 0
                 || context.Request.Headers.ContainsKey("Transfer-Encoding"))
        {
            request.Content = new StreamContent(context.Request.Body);

            if (!string.IsNullOrWhiteSpace(context.Request.ContentType)
                && MediaTypeHeaderValue.TryParse(context.Request.ContentType, out var contentType))
            {
                request.Content.Headers.ContentType = contentType;
            }
        }

        if (context.Request.Headers.TryGetValue("Authorization", out var authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization.ToString());
        }

        if (context.Request.Headers.TryGetValue("Accept", out var accept))
        {
            request.Headers.TryAddWithoutValidation("Accept", accept.ToString());
        }

        HttpResponseMessage response;

        try
        {
            response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(exception, "Downstream request to {ClientName} failed.", clientName);

            return new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status502BadGateway,
                Title = "Bad gateway",
                Detail = "Downstream service is unavailable."
            })
            {
                StatusCode = StatusCodes.Status502BadGateway
            };
        }

        using (response)
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.Headers.TryGetValues("WWW-Authenticate", out var wwwAuthenticate))
            {
                context.Response.Headers["WWW-Authenticate"] = wwwAuthenticate.ToArray();
            }

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString() ?? "application/json"
            };
        }
    }
}
