namespace Encore.Models
{
    /// <summary>
    /// General representation for a venue.
    /// </summary>
    public class Venue
    {
        /// <summary>
        /// Unique identifier for the venue.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the venue.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Primary address of the venue.
        /// </summary>
        public required string Address1 { get; set; }

        /// <summary>
        /// Secondary address information.
        /// </summary>
        public string? Address2 { get; set; }

        /// <summary>
        /// City the venue resides in.
        /// </summary>
        public required string City { get; set; }

        /// <summary>
        /// State/Provice the venue is located at.
        /// </summary>
        public required string StateProvince { get; set; }

        /// <summary>
        /// PostalCode for venue.
        /// </summary>
        public required string PostalCode { get; set; }

        /// <summary>
        /// Country venue is in.
        /// </summary>
        public required string Country { get; set; }

        /// <summary>
        /// Capacity of the venue. Venues should always have a capacity limit.
        /// </summary>
        public required uint Capacity { get; set; }

        /// <summary>
        /// Date entry was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date entry was last modified (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
