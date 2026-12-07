using System.Security.Claims;
using System.Text.Encodings.Web;
using Backend.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Backend.Api.Security;

public static class SessionDefaults
{
    public const string Scheme = "Session";
    public const string SessionCookie = "sid";
    public const string XsrfCookie = "XSRF-TOKEN";
    public const string XsrfHeader = "X-XSRF-TOKEN";
    public const string SessionIdClaim = "sid";
    public const string CsrfClaim = "csrf";
}

public class SessionAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ISessionStore sessions) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Cookies.TryGetValue(SessionDefaults.SessionCookie, out var sid) || string.IsNullOrEmpty(sid))
            return Task.FromResult(AuthenticateResult.NoResult());

        var session = sessions.Touch(sid);
        if (session is null)
            return Task.FromResult(AuthenticateResult.Fail("session_expired"));

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, session.Username),
            new Claim(SessionDefaults.SessionIdClaim, session.Id),
            new Claim(SessionDefaults.CsrfClaim, session.CsrfToken),
        ], SessionDefaults.Scheme);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SessionDefaults.Scheme);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        var expired = Request.Cookies.ContainsKey(SessionDefaults.SessionCookie);
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        await Response.WriteAsJsonAsync(new
        {
            status = 401,
            code = expired ? "session_expired" : "unauthenticated",
            title = expired ? "La sesión expiró o no es válida." : "Debes iniciar sesión.",
        });
    }
}
