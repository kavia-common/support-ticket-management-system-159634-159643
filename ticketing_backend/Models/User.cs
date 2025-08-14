using System.ComponentModel.DataAnnotations;

namespace ticketing_backend.Models
{
    /// <summary>
    /// Represents an application user who can create and manage tickets.
    /// </summary>
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Role of the user (e.g., Admin, Agent, User). Used for authorization.
        /// </summary>
        [Required, MaxLength(50)]
        public string Role { get; set; } = "User";

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
