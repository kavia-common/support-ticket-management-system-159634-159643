using System.ComponentModel.DataAnnotations;
using ticketing_backend.Models;

namespace ticketing_backend.DTOs.Tickets
{
    /// <summary>
    /// Payload to create a new ticket.
    /// </summary>
    public class TicketCreateRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }

    /// <summary>
    /// Payload to update an existing ticket.
    /// </summary>
    public class TicketUpdateRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }
}
