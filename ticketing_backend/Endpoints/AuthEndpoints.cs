using System.Security.Claims;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ticketing_backend.Data;
using ticketing_backend.DTOs.Auth;
using ticketing_backend.Models;
using ticketing_backend.Services;

namespace ticketing_backend.Endpoints
{
    /// <summary>
    /// Auth endpoints for registration, login, and current user retrieval.
    /// </summary>
    public static class AuthEndpoints
    {
        // PUBLIC_INTERFACE
        /// <summary>
        /// Maps authentication endpoints to the application.
        /// </summary>
        /// <param name="app">The web application.</param>
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/auth").WithTags("Authentication");

            group.MapPost("/register", RegisterAsync)
                .WithName("Register")
                .Produces<AuthResponse>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest);

            group.MapPost("/login", LoginAsync)
                .WithName("Login")
                .Produces<AuthResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized);

            group.MapGet("/me", MeAsync)
                .RequireAuthorization()
                .WithName("CurrentUser")
                .Produces<User>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized);
        }

        private static async Task<IResult> RegisterAsync([FromBody] RegisterRequest request, AppDbContext db, IJwtTokenService jwt)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { message = "Invalid request." });
            }

            var existing = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == request.Email);
            if (existing != null)
            {
                return Results.BadRequest(new { message = "Email already registered." });
            }

            var user = new User
            {
                Email = request.Email.Trim().ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FullName = request.FullName.Trim(),
                Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role!.Trim()
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var (token, expires) = jwt.GenerateToken(user);
            var response = new AuthResponse
            {
                Token = token,
                ExpiresIn = expires,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            };

            return Results.Created($"/api/users/{user.Id}", response);
        }

        private static async Task<IResult> LoginAsync([FromBody] LoginRequest request, AppDbContext db, IJwtTokenService jwt)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Results.Unauthorized();
            }

            var (token, expires) = jwt.GenerateToken(user);
            var response = new AuthResponse
            {
                Token = token,
                ExpiresIn = expires,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            };

            return Results.Ok(response);
        }

        private static async Task<IResult> MeAsync(ClaimsPrincipal principal, AppDbContext db)
        {
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue(ClaimTypes.Name) ?? principal.FindFirstValue(ClaimTypes.Sid);
            var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");

            Guid id;
            if (!Guid.TryParse(sub ?? userId, out id))
            {
                return Results.Unauthorized();
            }

            var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                return Results.NotFound();
            }

            // Hide sensitive info
            user.PasswordHash = string.Empty;
            return Results.Ok(user);
        }
    }
}
