using System.Collections.Concurrent;

namespace AuthApi;

public interface IUserStore
{
    bool TryAdd(UserRecord user);
    UserRecord? FindByUsername(string username);
}

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, UserRecord> _users = new(StringComparer.OrdinalIgnoreCase);

    public bool TryAdd(UserRecord user) => _users.TryAdd(user.Username, user);

    public UserRecord? FindByUsername(string username) =>
        _users.TryGetValue(username, out var user) ? user : null;
}
