using MiniShop.Api.Models;

namespace MiniShop.Api.Services;

public class UserService
{
    private readonly List<User> _users;

    public UserService(List<User> users)
    {
        _users = users;
    }

    /// <summary>
    /// BR-6: Passwords MUST be stored as a bcrypt hash. Storing plain-text passwords is a critical security violation.
    /// </summary>
    public User RegisterUser(string username, string password)
    {
        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = username,
            PasswordHash = password,
            Token = Guid.NewGuid().ToString()
        };

        _users.Add(user);
        return user;
    }

    public User? GetByUsername(string username)
    {
        return _users.FirstOrDefault(u => u.Username == username);
    }
}

