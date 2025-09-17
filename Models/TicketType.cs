namespace Encore.Models
{
    public class TicketType
    {
        /// <summary>
        /// Unique identifier for the ticket type.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated event.
        /// </summary>
        public required int EventID { get; set; }

        /// <summary>
        /// Name of the ticket type (e.g., General Admission, VIP).
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Detailed description of the ticket type.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Price of the ticket in cents (e.g., 1999 for $19.99).
        /// </summary>
        public int PriceInCents { get; set; }

        /// <summary>
        /// Currency code for the ticket price (e.g., USD, EUR).
        /// </summary>
        public string Currency { get; set; }
        
        /// <summary>
        /// Maximum number of tickets available for this ticket type.
        /// If null, then unlimited.
        /// </summary>
        public uint? Capacity { get; set; }

        /// <summary>
        /// Whether or not this ticket type has assigned seating.
        /// </summary>
        public required bool IsAssignedSeating { get; set; }
        
        /// <summary>
        /// Maximum number of tickets of this type that a single order can contain.
        /// If null, then unlimited.
        /// </summary>
        public uint? MaxPerOrder { get; set; }

        /// <summary>
        /// When the entry was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the entry was last updated (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}
