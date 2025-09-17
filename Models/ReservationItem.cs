namespace Encore.Models
{
    public class ReservationItem
    {
        /// <summary>
        /// Unique identifier for the reservation item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated reservation.
        /// </summary>
        public required int ReservationId { get; set; }

        /// <summary>
        /// Identifier for the associated ticket type.
        /// </summary>
        public required int TicketTypeId { get; set; }

        /// <summary>
        /// Number of tickets of this type in the reservation.
        /// </summary>
        public required int Quantity { get; set; }

        /// <summary>
        /// Price of the ticket in cents (e.g., 1999 for $19.99).
        /// </summary>
        public required int PriceInCents { get; set; }

        /// <summary>
        /// Currency code for the ticket price (e.g., USD, EUR).
        /// </summary>
        public required string Currency { get; set; }

        /// <summary>
        /// When reservation item was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When reservation item was last updated (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
