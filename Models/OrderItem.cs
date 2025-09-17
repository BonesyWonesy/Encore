namespace Encore.Models
{
    public class OrderItem
    {
        /// <summary>
        /// Unique identifier for the order item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier for the associated order.
        /// </summary>
        public required int OrderId { get; set; }

        /// <summary>
        /// Identifier for the associated ticket type.
        /// </summary>
        public required int TicketTypeId { get; set; }
        
        /// <summary>
        /// Number of tickets purchased
        /// </summary>
        public required int Quantity { get; set; }

        /// <summary>
        /// Price of a single ticket in cents (e.g., 1999 for $19.99).
        /// </summary>
        public required int UnitPriceCents { get; set; }

        /// <summary>
        /// Currency code for the ticket price (e.g., USD, EUR).
        /// </summary>
        public required string Currency { get; set; }

        /// <summary>
        /// When the entry was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the last entry was updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
