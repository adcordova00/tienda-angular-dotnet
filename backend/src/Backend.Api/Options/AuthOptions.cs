namespace Backend.Api.Options;

public class AuthOptions
{
    public const string SectionName = "Auth";

    public List<UserCredential> Users { get; set; } = [];
    public int SessionMinutes { get; set; } = 20;
    public int MaxFailedAttempts { get; set; } = 5;
    public int LockoutSeconds { get; set; } = 60;
    public bool CookieSecure { get; set; } = true;
    public string[] AllowedOrigins { get; set; } = ["http://localhost:4200"];
}

public class UserCredential
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
