using CurrencyRates.Persistence;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Abstractions;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken)
        => _dbContext.Users.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

    public Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken)
        => _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        => _dbContext.Users.AnyAsync(x => x.Name == name, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken)
        => await _dbContext.Users.AddAsync(user, cancellationToken);
}
