using Encore.Models;

namespace Encore.Data.Static
{
    public class StaticTicketTypeContext
    {
        private List<TicketType> _ticketTypes;

        public StaticTicketTypeContext() {
            _ticketTypes = new List<TicketType>
            {
                new TicketType
                {
                    Id = 1,
                    EventID = 1,
                    Name = "VIP",
                    Description = "Ultimate fright night experience",
                    PriceInCents = 12000, // $120
                    Currency = "USD",
                    Capacity = 300, // limited quantity
                    IsAssignedSeating = false,
                    MaxPerOrder = 10,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 2,
                    EventID = 1,
                    Name = "General Admission",
                    Description = "General access to event",
                    PriceInCents = 6000, // $60
                    Currency = "USD",
                    Capacity = null,
                    IsAssignedSeating = false,
                    MaxPerOrder = 20,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 3,
                    EventID = 2,
                    Name = "General Admission",
                    Description = "General event access",
                    PriceInCents = 1000, // $10
                    Currency = "USD",
                    Capacity = null,
                    IsAssignedSeating = false,
                    MaxPerOrder = 20,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 4,
                    EventID = 3,
                    Name = "Backstage Passes",
                    Description = "Only for the most elite",
                    PriceInCents = 50000, // $500
                    Currency = "USD",
                    Capacity = 50,
                    IsAssignedSeating = false,
                    MaxPerOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 5,
                    EventID = 3,
                    Name = "VIP Experience",
                    Description = "General event access plus some extra stuff",
                    PriceInCents = 10000, // $100
                    Currency = "USD",
                    Capacity = 120,
                    IsAssignedSeating = false,
                    MaxPerOrder = 12,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 6,
                    EventID = 3,
                    Name = "General Event Access",
                    Description = "General event access",
                    PriceInCents = 4000, // $40
                    Currency = "USD",
                    Capacity = null,
                    IsAssignedSeating = false,
                    MaxPerOrder = 20,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 7,
                    EventID = 4,
                    Name = "General Admission",
                    Description = "Space is limited, get your tickets before they're gone!",
                    PriceInCents = 6000, // $60
                    Currency = "USD",
                    Capacity = null,
                    IsAssignedSeating = false,
                    MaxPerOrder = 5,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
                new TicketType
                {
                    Id = 8,
                    EventID = 5,
                    Name = "First Come First Served",
                    Description = "Get the before everyone else, space is limited!",
                    PriceInCents = 100000, // $1000
                    Currency = "USD",
                    Capacity = null,
                    IsAssignedSeating = true,
                    MaxPerOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                }
            };
        }
    }
}
