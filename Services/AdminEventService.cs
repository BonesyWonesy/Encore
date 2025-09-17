using Encore.Data;
using Encore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Encore.Services
{
    public sealed class AdminEventQuery
    {
        [FromQuery(Name = "filter[venueId]")]
        public int VenueId { get; init; }

        [FromQuery(Name = "filter[status]")]
        public string? Status { get; init; }

        [FromQuery(Name = "filter[dateFrom]")]
        public DateTimeOffset? DateFrom { get; init; }

        [FromQuery(Name = "filter[dateTo]")]
        public DateTimeOffset? DateTo { get; init; }

        [FromQuery(Name = "sort")]
        public string? Sort { get; init; }

        [FromQuery(Name = "page[number]")]
        public int PageNumber { get; init; } = 1;

        [FromQuery(Name = "page[size]")]
        public int PageSize { get; init; } = 20;
    }
    public interface IAdminEventService
    {
        Task<(IEnumerable<Event> Events, int TotalCount)> SearchAsync(AdminEventQuery query, CancellationToken cancelToken);
        Task<Event?> GetAsync(int eventId, CancellationToken cancelToken);
        Task<Event> CreateAsync(Encore.DTOs.AdminEvents.EventCreate dto, CancellationToken cancelToken);
        Task<bool> UpdateAsync(int eventId, DTOs.AdminEvents.EventUpdate dto, CancellationToken cancelToken);
        Task<bool> DeleteAsync(int eventId, CancellationToken cancelToken);
        Task<bool> PatchStatusAsync(int eventId, EventStatus status, CancellationToken cancelToken);
        Task<DTOs.AdminEvents.EventAvailability> GetAvailabilityAsync(int eventId, CancellationToken canceltoken);        
    }
    
    /// <summary>
    /// Core implementation of the IAdminEventService
    /// </summary>
    public sealed class AdminEventService  : IAdminEventService
    {
        private IEventDataProvider _dataProvider;
        private ILogger _logger;
        public AdminEventService(IEventDataProvider dataProvider, ILogger<AdminEventService> logger)
        {
            _logger = logger;
            _dataProvider = dataProvider;
        }

        public async Task<(IEnumerable<Event> Events, int TotalCount)> SearchAsync(AdminEventQuery query, CancellationToken cancelToken)
        {
            IEnumerable<Event> events = await _dataProvider.AdminQuery(query, cancelToken);
            return (events, events.Count());
        }

        public async Task<Event?> GetAsync(int eventId, CancellationToken cancelToken)
        {
            Event? foundEvent = await _dataProvider.GetById(eventId, cancelToken);
            return foundEvent;
        }

        public async Task<Event> CreateAsync(DTOs.AdminEvents.EventCreate dto, CancellationToken cancelToken)
        {
            Event newEvent = await _dataProvider.Add(dto, cancelToken);
            return newEvent;
        }

        public async Task<bool> UpdateAsync(int eventId, DTOs.AdminEvents.EventUpdate dto, CancellationToken cancelToken)
        {
            bool updated = await _dataProvider.Update(eventId, dto, cancelToken);
            return updated;
        }

        public async Task<bool> DeleteAsync(int eventId, CancellationToken cancelToken)
        {
            bool deleted = await _dataProvider.DeleteById(eventId, cancelToken);
            return deleted;
        }

        public async Task<bool> PatchStatusAsync(int eventId, EventStatus status, CancellationToken cancelToken)
        {
            bool updated = await _dataProvider.UpdateStatus(eventId, status, cancelToken);
            return updated;
        }

        public async Task<DTOs.AdminEvents.EventAvailability?> GetAvailabilityAsync(int eventId, CancellationToken cancelToken)
        {
            DTOs.AdminEvents.EventAvailability? availability = await _dataProvider.GetEventAvailabilityById(eventId, cancelToken);
            return availability;
        }
    }
}