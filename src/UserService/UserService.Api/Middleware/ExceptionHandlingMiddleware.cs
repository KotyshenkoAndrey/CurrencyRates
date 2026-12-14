using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using UserService.Application.Common.Exceptions;

namespace UserService.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var (statusCode, title, detail) = exception switch
            {
                ValidationException validationException => (
                    StatusCodes.Status400BadRequest,
                    "Validation failed",
                    string.Join("; ", validationException.Errors.Select(error => error.ErrorMessage))),
                ConflictException conflictException => (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    conflictException.Message),
                UnauthorizedException unauthorizedException => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    unauthorizedException.Message),
                UnauthorizedAccessException unauthorizedAccessException => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    unauthorizedAccessException.Message),
                NotFoundException notFoundException => (
                    StatusCodes.Status404NotFound,
                    "Not found",
                    notFoundException.Message),
                RedisException redisException => (
                    StatusCodes.Status503ServiceUnavailable,
                    "Service unavailable",
                    "Token store is unavailable."),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal server error",
                    "An unexpected error occurred.")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception.");
            }
            else if (exception is RedisException)
            {
                _logger.LogError(exception, "Redis is unavailable.");
            }
            else
            {
                _logger.LogWarning(exception, "Request failed with status {StatusCode}.", statusCode);
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            });
        }
    }
}
