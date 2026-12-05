using System.Security.Claims;
using System.Text;
using AuthApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key must be configured.");

builder.Services.AddSingleton<IUserStore, InMemoryUserStore>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestampUtc = DateTime.UtcNow }));

app.MapPost("/register", (RegisterRequest request, IUserStore users) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        return Results.BadRequest(new { error = "Username and password are required." });

    if (request.Password.Length < 8)
        return Results.BadRequest(new { error = "Password must be at least 8 characters." });

    var normalizedRole = string.Equals(request.Role, "Admin", StringComparison.OrdinalIgnoreCase)
        ? "Admin"
        : "User";

    var record = new UserRecord
    {
        Id = Guid.NewGuid(),
        Username = request.Username.Trim(),
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
        Role = normalizedRole
    };

    if (!users.TryAdd(record))
        return Results.Conflict(new { error = "Username already exists." });

    return Results.Created($"/users/{record.Id}", new
    {
        record.Id,
        record.Username,
        record.Role,
        record.CreatedAtUtc
    });
});

app.MapPost("/login", (LoginRequest request, IUserStore users, IJwtTokenService tokenService) =>
{
    var user = users.FindByUsername(request.Username?.Trim() ?? string.Empty);
    if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        return Results.Unauthorized();

    var (token, expiresAt) = tokenService.GenerateToken(user);
    return Results.Ok(new AuthResponse(token, user.Username, user.Role, expiresAt));
});

app.MapGet("/me", (ClaimsPrincipal user) =>
{
    var username = user.Identity?.Name;
    var role = user.FindFirstValue(ClaimTypes.Role);
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    return Results.Ok(new
    {
        userId,
        username,
        role,
        authenticatedAtUtc = DateTime.UtcNow
    });
}).RequireAuthorization();

app.MapGet("/admin-only", (ClaimsPrincipal user) =>
{
    return Results.Ok(new
    {
        message = $"Admin access granted to {user.Identity?.Name}.",
        role = user.FindFirstValue(ClaimTypes.Role)
    });
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();
