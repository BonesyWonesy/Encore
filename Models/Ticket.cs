using System.Net.Sockets;

namespace Encore.Models
{
    public enum TicketStatus
    {
        Issued = 1,
        CheckedIn = 2,
        Cancelled = 3,
        Invalid = 4
    }

    /// <summary>
    /// Core definition for a Ticket within the event management system.
    /// 
    /// It's got a unique identifier, links to an order item, event, and ticket type
    /// 
    /// The serial and QR payload are used for ticket validation at entry
    /// </summary>
    public class Ticket
    {
        /// <summary>
        /// Unique identifier for the ticket.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated order item.
        /// Could be null in case CS or someone had to manually
        /// assign a ticket to a person. @TODO - Should that be
        /// encapsulated in a new order #?
        /// </summary>
        public int? OrderItemId { get; set; }

        /// <summary>
        /// Identifier for the associated event.
        /// </summary>
        public required int EventId { get; set; }

        /// <summary>
        /// Identifier for the associated ticket type.
        /// </summary>
        public required int TicketTypeId { get; set; }

        /// <summary>
        /// Unique serial number for the ticket.
        /// </summary>
        public required string Serial { get; set; }

        /// <summary>
        /// QR code payload for ticket validation.
        /// </summary>
        public required string QRPayload { get; set; }
        
        /// <summary>
        /// Current status of the ticket.
        /// </summary>
        public required TicketStatus Status { get; set; }
        
        /// <summary>
        /// Current seat for the ticket
        /// </summary>
        public string? SeatLabel { get; set; }

        /// <summary>
        /// When the ticket was issued (UTC).
        /// </summary>
        public required DateTime IssuedAt { get; set; }

        /// <summary>
        /// When the ticket was checked in (UTC). Null if not checked in.
        /// </summary>
        public DateTime? CheckedInAt { get; set; }

        /// <summary>
        /// When the ticket was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the ticket was last updated (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
