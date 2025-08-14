using System.ComponentModel.DataAnnotations;

namespace ticketing_backend.DTOs.Auth
{
    /// <summary>
    /// Request payload to authenticate a user.
    /// </summary>
    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
