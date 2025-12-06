using System.Security.Claims;
using Composition_App.Models;

namespace Composition_App.Middleware;

public class ApiKeyAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;

    public ApiKeyAuthMiddleware(RequestDelegate next, IConfiguration configuration, IWebHostEnvironment env)
    {
        _next = next;
        _configuration = configuration;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // ТІЛЬКИ для Development і ТІЛЬКИ для /api/*
        if (_env.IsDevelopment()
            && context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase)
            && (context.User?.Identity?.IsAuthenticated != true))
        {
            var expectedKey = _configuration["ApiTest:Key"];

            if (!string.IsNullOrWhiteSpace(expectedKey)
                && context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey)
                && providedKey.Count > 0
                && string.Equals(providedKey[0], expectedKey, StringComparison.Ordinal))
            {
                var claims = new[]
                {
                    // "1" — щоб було схоже на seeded admin (зазвичай це Id=1)
                    new Claim(ClaimTypes.NameIdentifier, "1"),
                    new Claim(ClaimTypes.Name, "API Test"),
                    new Claim(ClaimTypes.Role, EmployeeRole.Admin.ToString())
                };

                var identity = new ClaimsIdentity(claims, "ApiKey");
                context.User = new ClaimsPrincipal(identity);
            }
        }

        await _next(context);
    }
}
