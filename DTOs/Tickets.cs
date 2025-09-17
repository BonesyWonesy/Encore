namespace Encore.DTOs
{
    public sealed record TicketTypeAvailability(
        int TicketTypeId,
        string Name,
        int? Capacity,
        int Paid,
        int Held,
        int Available
    );
    
}
