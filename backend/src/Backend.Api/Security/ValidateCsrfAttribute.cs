using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Backend.Api.Security;

// Doble envío: el header X-XSRF-TOKEN debe coincidir con el token asociado a la sesión en el servidor.
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class ValidateCsrfAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var expected = context.HttpContext.User.FindFirst(SessionDefaults.CsrfClaim)?.Value;
        var received = context.HttpContext.Request.Headers[SessionDefaults.XsrfHeader].ToString();

        if (string.IsNullOrEmpty(expected) || !Matches(expected, received))
        {
            context.Result = new ObjectResult(new { status = 403, code = "csrf_invalid", title = "Token CSRF inválido." })
            {
                StatusCode = StatusCodes.Status403Forbidden,
            };
        }
    }

    private static bool Matches(string a, string b) =>
        a.Length == b.Length && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
