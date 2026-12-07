using Backend.Api.Data;
using Backend.Api.Options;
using Backend.Api.Security;
using Backend.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));
var auth = builder.Configuration.GetSection(AuthOptions.SectionName).Get<AuthOptions>() ?? new AuthOptions();

var connection = builder.Configuration.GetConnectionString("Tienda")!;
builder.Services.AddDbContext<TiendaContext>(o => o.UseSqlite(connection));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ISessionStore, SessionStore>();
builder.Services.AddSingleton<IAuthService, AuthService>();

builder.Services.AddControllers();
builder.Services
    .AddAuthentication(SessionDefaults.Scheme)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(SessionDefaults.Scheme, null);
builder.Services.AddAuthorization();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(auth.AllowedOrigins)
    .WithHeaders("Content-Type", SessionDefaults.XsrfHeader)
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .AllowCredentials()));

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
