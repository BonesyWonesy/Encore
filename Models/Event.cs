namespace Encore.Models
{
    public enum EventStatus
    {
        Inactive = 0,
        Active,
        Cancelled,
        Postponed,
        Scheduled,
        Completed,
    }

    /// <summary>
    /// Data model representing an event
    /// </summary>
    public class Event
    {
        /// <summary>
        /// The unique identifier for the event.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Location where the event is held.
        /// </summary>
        public required int VenueId { get; set; }

        /// <summary>
        /// Name of the venue.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Detailed description of the event.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Date and time when the event starts (UTC).
        /// </summary>
        public required DateTimeOffset StartDate { get; set; }

        /// <summary>
        /// Date and time when the event ends (UTC).
        /// </summary>
        public required DateTimeOffset EndDate { get; set; }

        /// <summary>
        /// Date and time when ticket sales start (UTC).
        /// </summary>
        public required DateTimeOffset SaleStartDate { get; set; }

        /// <summary>
        /// Date and time when ticket sales end (UTC).
        /// </summary>
        public required DateTimeOffset SalesEndDate { get; set; }

        /// <summary>
        /// Maximum number of attendees allowed for the event.
        /// If null, then limit to ticket_type capacity, or venue capacity if ticket_type capacity is also null.
        /// </summary>
        public int? Capacity { get; set; }

        /// <summary>
        /// Current status of the event.
        /// </summary>
        public required EventStatus Status { get; set; }

        /// <summary>
        /// Timestamp when the event was created (UTC).
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Timestamp when the event was last updated (UTC).
        /// </summary>
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
