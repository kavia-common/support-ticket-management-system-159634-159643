using System.ComponentModel.DataAnnotations;

namespace ticketing_backend.DTOs.Auth
{
    /// <summary>
    /// Request payload to register a new user.
    /// </summary>
    public class RegisterRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required, MinLength(2), MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Optional role for the new user. Defaults to "User" if not provided.
        /// </summary>
        public string? Role { get; set; }
    }
}
