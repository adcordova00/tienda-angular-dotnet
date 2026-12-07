using System.ComponentModel.DataAnnotations;

namespace Backend.Api.Dtos;

public record LoginRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(100, MinimumLength = 6)] string Password);

public record SessionResponse(string Username, DateTimeOffset ExpiresAt);

public record UserSession(string Id, string Username, string CsrfToken, DateTimeOffset ExpiresAt);
