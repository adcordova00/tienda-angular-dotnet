using Backend.Api.Dtos;
using Backend.Api.Options;
using Backend.Api.Security;
using Backend.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth, ISessionStore sessions, IOptions<AuthOptions> options) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<SessionResponse> Login(LoginRequest request)
    {
        var result = auth.Validate(request.Username, request.Password);

        if (result.Status == LoginStatus.LockedOut)
        {
            Response.Headers.RetryAfter = ((int)Math.Ceiling(result.RetryAfter!.Value.TotalSeconds)).ToString();
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                status = 429,
                code = "too_many_attempts",
                title = "Demasiados intentos. Intenta de nuevo más tarde.",
            });
        }

        if (result.Status == LoginStatus.InvalidCredentials)
            return Unauthorized(new { status = 401, code = "invalid_credentials", title = "Usuario o contraseña incorrectos." });

        // Regeneración de sesión: se descarta cualquier sesión previa y se emite un ID nuevo.
        if (Request.Cookies.TryGetValue(SessionDefaults.SessionCookie, out var previous))
            sessions.Revoke(previous);

        var session = sessions.Create(request.Username);
        WriteCookies(session);
        return Ok(new SessionResponse(session.Username, session.ExpiresAt));
    }

    [HttpGet("validate")]
    [Authorize(AuthenticationSchemes = SessionDefaults.Scheme)]
    public ActionResult<SessionResponse> Validate()
    {
        var session = sessions.Touch(User.FindFirst(SessionDefaults.SessionIdClaim)!.Value);
        if (session is null) return Unauthorized();

        WriteCookies(session);
        return Ok(new SessionResponse(session.Username, session.ExpiresAt));
    }

    [HttpPost("logout")]
    [Authorize(AuthenticationSchemes = SessionDefaults.Scheme)]
    [ValidateCsrf]
    public IActionResult Logout()
    {
        sessions.Revoke(User.FindFirst(SessionDefaults.SessionIdClaim)!.Value);
        Response.Cookies.Delete(SessionDefaults.SessionCookie, CookieOptions(httpOnly: true));
        Response.Cookies.Delete(SessionDefaults.XsrfCookie, CookieOptions(httpOnly: false));
        return NoContent();
    }

    private void WriteCookies(UserSession session)
    {
        Response.Cookies.Append(SessionDefaults.SessionCookie, session.Id, CookieOptions(httpOnly: true, session.ExpiresAt));
        Response.Cookies.Append(SessionDefaults.XsrfCookie, session.CsrfToken, CookieOptions(httpOnly: false, session.ExpiresAt));
    }

    private CookieOptions CookieOptions(bool httpOnly, DateTimeOffset? expires = null) => new()
    {
        HttpOnly = httpOnly,
        Secure = options.Value.CookieSecure,
        SameSite = SameSiteMode.Lax,
        Path = "/",
        Expires = expires,
    };
}
