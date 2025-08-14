using System.ComponentModel.DataAnnotations;

namespace ticketing_backend.Models
{
    /// <summary>
    /// A support ticket created by a user.
    /// </summary>
    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }

        /// <summary>
        /// The owner of the ticket.
        /// </summary>
        [Required]
        public Guid OwnerId { get; set; }
        public User? Owner { get; set; }
    }

    /// <summary>
    /// Status of a ticket through its lifecycle.
    /// </summary>
    public enum TicketStatus
    {
        Open = 0,
        InProgress = 1,
        Resolved = 2,
        Closed = 3
    }

    /// <summary>
    /// Priority of a ticket.
    /// </summary>
    public enum TicketPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }
}
