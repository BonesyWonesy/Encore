using Encore.Models;
using Encore.Services;
using Encore.DTOs.AdminEvents;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace Encore.Data
{
    public interface IEventDataProvider
    {
        public Task<IEnumerable<Event>> AdminQuery(AdminEventQuery query, CancellationToken cancelToken);
        public Task<Event?> GetById(int eventId, CancellationToken cancelToken);
        public Task<Event> Add(EventCreate newEvent, CancellationToken cancelToken);
        public Task<bool> Update(int eventId, EventUpdate updatedEvent, CancellationToken cancelToken);
        public Task<bool> DeleteById(int eventId, CancellationToken cancelToken);
        public Task<bool> UpdateStatus(int eventId, EventStatus newStaus, CancellationToken cancelToken);
        public Task<EventSummary?> GetEventSummaryById(int eventId, CancellationToken cancelToken);
        public Task<EventAvailability?
            > GetEventAvailabilityById(int eventId, CancellationToken cancelToken);
    }
}
