namespace Encore.Models
{
    public enum ReservationCode
    {
        Pending = 1,
        Confirmed = 2,
        Expired = 3,
        Cancelled = 4
    }
    public class Reservation
    {
        /// <summary>
        /// Unique identifier for the reservation.
        /// </summary>        
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated event.
        /// </summary>
        public int EventId { get; set; }

        /// <summary>
        /// Identifier for the associated ticket type.
        /// </summary>
        public required string ReservationCode { get; set; }

        /// <summary>
        /// Status of the reservation.
        /// </summary>
        public required int Status { get; set; }

        /// <summary>
        /// When reservation expires and is no longer valid (UTC).
        /// </summary>
        public required DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Email of the customer who made the reservation.
        /// </summary>
        public string? CustomerEmail { get; set; }

        /// <summary>
        /// Name of the customer who made the reservation.
        /// </summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// When reservation was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When reservation was last updated (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
