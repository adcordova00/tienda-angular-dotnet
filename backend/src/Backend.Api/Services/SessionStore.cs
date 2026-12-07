using System.Collections.Concurrent;
using System.Security.Cryptography;
using Backend.Api.Dtos;
using Backend.Api.Options;
using Microsoft.Extensions.Options;

namespace Backend.Api.Services;

public interface ISessionStore
{
    UserSession Create(string username);
    UserSession? Touch(string sessionId);
    void Revoke(string sessionId);
}

public class SessionStore(IOptions<AuthOptions> options, TimeProvider clock) : ISessionStore
{
    private readonly ConcurrentDictionary<string, UserSession> _sessions = new();
    private TimeSpan Lifetime => TimeSpan.FromMinutes(options.Value.SessionMinutes);

    public UserSession Create(string username)
    {
        var session = new UserSession(NewToken(), username, NewToken(), clock.GetUtcNow() + Lifetime);
        _sessions[session.Id] = session;
        return session;
    }

    // Devuelve la sesión y renueva su expiración (sesión deslizante); null si no existe o expiró.
    public UserSession? Touch(string sessionId)
    {
        if (!_sessions.TryGetValue(sessionId, out var session)) return null;

        var now = clock.GetUtcNow();
        if (session.ExpiresAt <= now)
        {
            _sessions.TryRemove(sessionId, out _);
            return null;
        }

        var renewed = session with { ExpiresAt = now + Lifetime };
        _sessions[sessionId] = renewed;
        return renewed;
    }

    public void Revoke(string sessionId) => _sessions.TryRemove(sessionId, out _);

    private static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
}
