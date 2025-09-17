namespace Encore.Models
{
    public class Order
    {
        /// <summary>
        /// Unique identifier for the order.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated event.
        /// </summary>
        public required int EventId { get; set; }

        /// <summary>
        /// Identifier for the associated reservation, if any.
        /// </summary>
        public int? ReservationId { get; set; }

        /// <summary>
        /// Unique order ID for tracking and reference.
        /// </summary>
        public required string OrderNumber { get; set; }

        /// <summary>
        /// ID of the customer who placed the order.
        /// </summary>
        public required int CustomerId { get; set; }

        /// <summary>
        /// Total amount of the order in cents (e.g., 1999 for $19.99).
        /// </summary>
        public required int TotalCents { get; set; }

        /// <summary>
        /// Order date and time (UTC).
        /// </summary>
        public required DateTime OrderPaidDate { get; set; }

        /// <summary>
        /// Date and time when the order was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date and time when the order was last updated (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
