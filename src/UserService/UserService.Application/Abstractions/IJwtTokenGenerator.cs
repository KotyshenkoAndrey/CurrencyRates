using UserService.Application.Common.Models;
using UserService.Domain.Entities;

namespace UserService.Application.Abstractions;

public interface IJwtTokenGenerator
{
    AuthToken Generate(User user);
}
