namespace UserService.Application.Common.Models;

public sealed record AuthToken(string AccessToken, DateTime ExpiresAtUtc);
