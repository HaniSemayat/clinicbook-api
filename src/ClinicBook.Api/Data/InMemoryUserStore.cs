using ClinicBook.Api.Models;

namespace ClinicBook.Api.Data;

public class InMemoryUserStore
{
    private readonly Dictionary<string, ApplicationUser> _users =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly object _lock = new();

    private int _nextId = 1;

    public bool TryAdd(ApplicationUser user)
    {
        lock (_lock)
        {
            if (_users.ContainsKey(user.Email))
            {
                return false;
            }

            user.Id = _nextId++;
            user.CreatedAtUtc = DateTime.UtcNow;

            _users.Add(user.Email, user);

            return true;
        }
    }

    public ApplicationUser? FindByEmail(string email)
    {
        lock (_lock)
        {
            return _users.TryGetValue(email, out var user)
                ? user
                : null;
        }
    }

    public ApplicationUser? FindById(int id)
    {
        lock (_lock)
        {
            return _users.Values.FirstOrDefault(user => user.Id == id);
        }
    }
}
