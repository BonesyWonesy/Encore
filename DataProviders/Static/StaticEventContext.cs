using Encore.DTOs.AdminEvents;
using Encore.Models;
using Encore.Services;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Data.Common;

namespace Encore.Data.Static
{
    /**
     * Provides an implementation of IEventDataContext for performing standard CRUD updates
     * to Event information
     */
    public class StaticEventContext : IEventDataProvider
    {
        private List<Event> eventList;

        public StaticEventContext()
        {
            eventList = new List<Event>
            {
                new Event
                {
                    Id = 1,
                    VenueId = 1,
                    Name = "FreakNight Festival",
                    Description = "A spellbinding world of strange happenings, haunting harmonies, and chilling mystery awaits. Lock in your Halloween weekend plans before it’s too late!",
                    StartDate = new DateTimeOffset(new DateTime(2025, 10, 31)),
                    EndDate = new DateTimeOffset(new DateTime(2025, 11, 1)),
                    SaleStartDate = new DateTimeOffset(new DateTime(2025, 10, 1)),
                    SalesEndDate = new DateTimeOffset(new DateTime(2025, 10, 31)),
                    Capacity = null,
                    Status = EventStatus.Scheduled,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow,
                },
                new Event
                {
                    Id = 2,
                    VenueId = 2,
                    Name = "Big Rock Candy",
                    Description = "We're gonna rock and roll all night, and party every day!",
                    StartDate = new DateTimeOffset(new DateTime(2020, 5, 11, 19, 0, 0)),
                    EndDate = new DateTimeOffset(new DateTime(2025, 5, 12, 2, 0, 0)),
                    SaleStartDate = new DateTimeOffset(new DateTime(2025, 4, 1)),
                    SalesEndDate = new DateTimeOffset(new DateTime(2025, 5, 11, 20, 0, 0)),
                    Capacity = null,
                    Status = EventStatus.Completed,
                    CreatedAt = new DateTimeOffset(new DateTime(2025, 1, 1)),
                    UpdatedAt = DateTimeOffset.UtcNow,
                },
                new Event
                {
                    Id = 3,
                    VenueId = 4,
                    Name = "Bumpershoot",
                    Description = "We return bigger and bolder this Labor Day weekend for our annual celebration of the artists, dreamers and makers who call the pacific northwest home!",
                    StartDate = new DateTimeOffset(new DateTime(2025, 8, 30, 12, 0, 0)),
                    EndDate = new DateTimeOffset(new DateTime(2025, 8, 31, 21, 0, 0)),
                    SaleStartDate =new DateTimeOffset( new DateTime(2025, 6, 1)),
                    SalesEndDate = new DateTimeOffset(new DateTime(2025, 8, 30, 14, 0, 0)),
                    Capacity = null,
                    Status = EventStatus.Completed,
                    CreatedAt = new DateTimeOffset(new DateTime(2025, 5, 1)),
                    UpdatedAt = DateTimeOffset.UtcNow,
                },
                new Event
                {
                    Id = 4,
                    VenueId = 3,
                    Name = "Jazz Hands",
                    Description = "Come check out the smoothest of smooth jazz players, you cool cat you.",
                    StartDate = new DateTimeOffset(new DateTime(2025, 11, 12, 12, 0, 0)),
                    EndDate = new DateTimeOffset(new DateTime(2025, 11, 12, 20, 0, 0)),
                    SaleStartDate = DateTimeOffset.UtcNow,
                    SalesEndDate = new DateTimeOffset(new DateTime(2025, 11, 12, 13, 0, 0)),
                    Capacity = 100,
                    Status = EventStatus.Scheduled,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow,
                },
                new Event
                {
                    Id = 5,
                    VenueId = 2,
                    Name = "Spot on the Money",
                    Description = "Biggest beats from the biggest names",
                    StartDate = DateTimeOffset.UtcNow,
                    EndDate = new DateTimeOffset(DateTime.UtcNow.AddDays(3)),
                    SaleStartDate = DateTimeOffset.UtcNow,
                    SalesEndDate = new DateTimeOffset(DateTime.UtcNow.AddDays(2)),
                    Capacity = 2,
                    Status = EventStatus.Active,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow,
                }
            };
        }

        public Task<IEnumerable<Event>> AdminQuery(AdminEventQuery query, CancellationToken cancelToken)
        {
            // @TODO: Handle query params
            return Task.FromResult(eventList.AsEnumerable());
        }

        public Task<Event?> GetById(int eventId, CancellationToken cancelToken)
        {
            return Task.FromResult(eventList.Find(e => e.Id == eventId));
        }

        public Task<Event> Add(EventCreate createData, CancellationToken cancelToken)
        {
            int newId = eventList.Max(e => e.Id) + 1;

            EventStatus currentStatus = EventStatus.Inactive;

            if (createData.Status == null) {
                if (DateTimeOffset.UtcNow < createData.StartsAtUtc)
                {
                    currentStatus = EventStatus.Scheduled;
                }
                else if (DateTimeOffset.UtcNow > createData.EndsAtUtc)
                {
                    currentStatus = EventStatus.Completed;
                } else
                {
                    currentStatus = EventStatus.Active;
                }
            }

            Event newEvent = new Event
            {
                Id = newId,
                VenueId = createData.VenueId,
                Name = createData.Name,
                Description = createData.Description,
                StartDate = createData.StartsAtUtc,
                EndDate = createData.EndsAtUtc,
                SaleStartDate = createData.SalesStartUtc,
                SalesEndDate = createData.SalesEndUtc,
                Capacity = createData.Capacity,
                Status = currentStatus
            };

            return Task.FromResult(newEvent);
        }

        public Task<bool> Update(int eventId, EventUpdate updatedEvent, CancellationToken cancelToken)
        {
            Event? targetEvent = eventList.Find(e => e.Id == eventId) ?? null;

            if (targetEvent == null)
            {
                return Task.FromResult(false);
            }

            targetEvent.VenueId = updatedEvent.VenueId ?? targetEvent.VenueId;
            targetEvent.Name = updatedEvent.Name ?? targetEvent.Name;
            targetEvent.Description = updatedEvent.Description ?? targetEvent.Description;
            targetEvent.StartDate = updatedEvent.StartsAtUtc ?? targetEvent.StartDate;
            targetEvent.EndDate = updatedEvent.EndsAtUtc ?? targetEvent.EndDate;
            targetEvent.SaleStartDate = updatedEvent.SalesStartUtc ?? targetEvent.SaleStartDate;
            targetEvent.SalesEndDate = updatedEvent.SalesEndUtc ?? targetEvent.SalesEndDate;
            targetEvent.Status = updatedEvent.Status ?? targetEvent.Status;
            targetEvent.Capacity = updatedEvent.Capacity ?? targetEvent.Capacity;
            targetEvent.UpdatedAt = DateTimeOffset.UtcNow;

            return Task.FromResult(true);
        }
        
        public Task<bool> UpdateStatus(int eventId, EventStatus newStatus, CancellationToken cancelToken)
        {
            Event targetEvent = eventList.Find(e => e.Id == eventId) ?? null;

            if (targetEvent == null)
            {
                return Task.FromResult(false);
            }

            targetEvent.Status = newStatus;
            return Task.FromResult(true);
        }
        public Task<bool> DeleteById(int eventId, CancellationToken cancelToken)
        {
            Event targetEvent = eventList.Find(e => e.Id == eventId) ?? null;

            if (targetEvent == null)
            {
                return Task.FromResult(false);
            }

            eventList.Remove(targetEvent);
            return Task.FromResult(true);
        }

        public Task<EventSummary?> GetEventSummaryById(int eventId, CancellationToken cancelToken)
        {
            Event targetEvent = eventList.Find(e => e.Id == eventId) ?? null;

            if (targetEvent == null)
            {
                return Task.FromResult<EventSummary?>(null);
            }

            EventSummary summary = new EventSummary(
                targetEvent.Id,
                targetEvent.Name,
                targetEvent.Description,
                targetEvent.VenueId,
                targetEvent.StartDate,
                targetEvent.SaleStartDate,
                targetEvent.SalesEndDate,
                targetEvent.Status
            );

            return Task.FromResult(summary);
        }

        public Task<EventAvailability?> GetEventAvailabilityById(int eventId, CancellationToken cancelToken)
        {
            Event targetEvent = eventList.Find(e => e.Id == eventId) ?? null;

            if (targetEvent == null)
            {
                return Task.FromResult<EventAvailability?>(null);
            }

            EventAvailability availability = new EventAvailability(
                targetEvent.Id,
                targetEvent.Capacity,
                0,
                0,
                0,
                DateTimeOffset.UtcNow,
                []
            );

            return Task.FromResult(availability);
        }

    }
}
