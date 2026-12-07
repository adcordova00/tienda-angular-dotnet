using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Backend.Api.Options;
using Microsoft.Extensions.Options;

namespace Backend.Api.Services;

public enum LoginStatus { Success, InvalidCredentials, LockedOut }

public record LoginResult(LoginStatus Status, TimeSpan? RetryAfter = null);

public interface IAuthService
{
    LoginResult Validate(string username, string password);
}

public class AuthService(IOptions<AuthOptions> options, TimeProvider clock) : IAuthService
{
    private record Attempts(int Count, DateTimeOffset? LockedUntil);

    private readonly ConcurrentDictionary<string, Attempts> _attempts = new(StringComparer.OrdinalIgnoreCase);

    public LoginResult Validate(string username, string password)
    {
        var now = clock.GetUtcNow();
        var cfg = options.Value;

        if (_attempts.TryGetValue(username, out var state) && state.LockedUntil is { } until)
        {
            if (until > now) return new LoginResult(LoginStatus.LockedOut, until - now);
            _attempts.TryRemove(username, out _);
        }

        var user = cfg.Users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user is not null && FixedTimeEquals(user.Password, password))
        {
            _attempts.TryRemove(username, out _);
            return new LoginResult(LoginStatus.Success);
        }

        var updated = _attempts.AddOrUpdate(
            username,
            _ => new Attempts(1, null),
            (_, current) => new Attempts(current.Count + 1, null));

        if (updated.Count >= cfg.MaxFailedAttempts)
        {
            var lockout = TimeSpan.FromSeconds(cfg.LockoutSeconds);
            _attempts[username] = new Attempts(0, now + lockout);
        }

        return new LoginResult(LoginStatus.InvalidCredentials);
    }

    private static bool FixedTimeEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(a)),
            SHA256.HashData(Encoding.UTF8.GetBytes(b)));
}
