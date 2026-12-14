using FluentValidation;
using MediatR;
using UserService.Application.Abstractions;
using UserService.Application.Common.Exceptions;
using UserService.Application.Common.Models;
using UserService.Domain.Entities;

namespace UserService.Application.Features.Auth.Register;

public sealed record RegisterUserCommand(string Name, string Password) : IRequest<UserDto>;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await _users.ExistsByNameAsync(name, cancellationToken))
        {
            throw new ConflictException($"User '{name}' already exists.");
        }

        var user = new User(name, _passwordHasher.Hash(request.Password));

        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Name);
    }
}

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name => name.Trim().Length is >= 3 and <= 50)
            .WithMessage("Name must contain from 3 to 50 characters.");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(8, 100);
    }
}
