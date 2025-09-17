namespace Encore.Models
{
    /// <summary>
    /// General information about a customer
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Unique identifier for the customer
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Name of the customer
        /// </summary>
        public required string CustomerName { get; set; }
        
        /// <summary>
        /// Email of the customer
        /// </summary>
        public required string CustomerEmail { get; set; }

        /// <summary>
        /// When the entry was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the entry was last modified (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
