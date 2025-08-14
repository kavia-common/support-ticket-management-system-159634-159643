using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ticketing_backend.Models;

namespace ticketing_backend.Services
{
    /// <summary>
    /// Configuration options for JWT generation.
    /// </summary>
    public class JwtOptions
    {
        /// <summary>
        /// Issuer of the token.
        /// </summary>
        public string Issuer { get; set; } = "ticketing-backend";

        /// <summary>
        /// Audience for which the token is intended.
        /// </summary>
        public string Audience { get; set; } = "ticketing-api-clients";

        /// <summary>
        /// Symmetric secret used to sign the token. MUST be provided via environment variable JWT__Secret.
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration in minutes.
        /// </summary>
        public int ExpirationMinutes { get; set; } = 60;
    }

    /// <summary>
    /// Service to issue JWT tokens for authenticated users.
    /// </summary>
    public interface IJwtTokenService
    {
        // PUBLIC_INTERFACE
        /// <summary>
        /// Generates a signed JWT for the given user.
        /// </summary>
        /// <param name="user">The authenticated user.</param>
        /// <returns>Tuple (token string, expiresAt UNIX seconds).</returns>
        (string token, long expiresIn) GenerateToken(User user);
    }

    /// <inheritdoc />
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtOptions _options;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public (string token, long expiresIn) GenerateToken(User user)
        {
            if (string.IsNullOrWhiteSpace(_options.Secret) || _options.Secret.Length < 16)
            {
                throw new InvalidOperationException("JWT secret is not configured or too short. Please set environment variable JWT__Secret to a strong value (>=16 chars).");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.Role, user.Role),
                new("full_name", user.FullName),
            };

            var expires = DateTime.UtcNow.AddMinutes(_options.ExpirationMinutes);
            var tokenDescriptor = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.WriteToken(tokenDescriptor);
            var expiresIn = (long)(expires - DateTime.UtcNow).TotalSeconds;

            return (jwt, expiresIn);
        }
    }
}
