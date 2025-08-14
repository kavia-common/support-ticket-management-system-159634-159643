using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NSwag;
using NSwag.Generation.Processors.Security;
using ticketing_backend.Data;
using ticketing_backend.Endpoints;
using ticketing_backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration: Read environment variables for JWT and DB
var configuration = builder.Configuration;

// Add services
builder.Services.AddEndpointsApiExplorer();

// OpenAPI with metadata and security
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "Ticketing Backend API";
    settings.Description = "RESTful APIs for ticket management and user authentication.";
    settings.Version = "1.0.0";
    settings.AddSecurity("Bearer", Enumerable.Empty<string>(), new OpenApiSecurityScheme
    {
        Type = OpenApiSecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter 'Bearer {token}'"
    });
    settings.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("Bearer"));
});

// CORS (allow all by default; can be tightened via env in future)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowCredentials()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// DbContext: Use InMemory by default (can be swapped to a real provider)
var dbProvider = Environment.GetEnvironmentVariable("DB_PROVIDER") ?? "InMemory";
if (string.Equals(dbProvider, "InMemory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ticketing-db"));
}
else
{
    // Placeholder for real DB provider (e.g., PostgreSQL/MySQL/SQLServer).
    // To enable, add the relevant EF Core provider package and configure using env var e.g. DB_CONNECTION_STRING.
    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        // Fallback to InMemory if no connection string provided
        builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ticketing-db"));
    }
    else
    {
        builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ticketing-db"));
    }
}

// Authentication & Authorization
builder.Services.Configure<JwtOptions>(options =>
{
    options.Issuer = configuration["JWT:Issuer"] ?? "ticketing-backend";
    options.Audience = configuration["JWT:Audience"] ?? "ticketing-api-clients";
    options.Secret = configuration["JWT:Secret"] ?? Environment.GetEnvironmentVariable("JWT__Secret") ?? "";
    if (int.TryParse(configuration["JWT:ExpirationMinutes"], out var exp))
    {
        options.ExpirationMinutes = exp;
    }
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var secret = configuration["JWT:Secret"] ?? Environment.GetEnvironmentVariable("JWT__Secret");
        var issuer = configuration["JWT:Issuer"] ?? "ticketing-backend";
        var audience = configuration["JWT:Audience"] ?? "ticketing-api-clients";

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret ?? "")),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

// Middleware
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Configure OpenAPI/Swagger
app.UseOpenApi();
app.UseSwaggerUi(config =>
{
    config.Path = "/docs";
});

// Health check endpoint
app.MapGet("/", () => new { message = "Healthy" })
    .WithName("Health");

// Map endpoints
app.MapAuthEndpoints();
app.MapTicketEndpoints();

app.Run();
