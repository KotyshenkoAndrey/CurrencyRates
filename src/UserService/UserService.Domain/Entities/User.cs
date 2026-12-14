namespace UserService.Domain.Entities;

public sealed class User
{
    private User()
    {
    }

    public User(string name, string passwordHash)
    {
        Name = name;
        PasswordHash = passwordHash;
    }

    public long Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public ICollection<UserFavorite> Favorites { get; private set; } = new List<UserFavorite>();

    public static User Rehydrate(long id, string name, string passwordHash)
        => new()
        {
            Id = id,
            Name = name,
            PasswordHash = passwordHash
        };
}
