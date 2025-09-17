using Encore.Data;
using Encore.Models;
using Encore.ResponseTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;

namespace Encore.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/events")]    
    public class EventsController : Controller
    {
        private readonly IEventDataProvider _eventDataContext;
        private readonly IVenueDataProvider _venueDataContext;

        public EventsController(IEventDataProvider eventDataContext, IVenueDataProvider venueDataContext)
        {
            _eventDataContext = eventDataContext;
            _venueDataContext = venueDataContext;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Encore.ResponseTypes.EventResponse>> Get()
        {
            return NoContent();
        }

        [HttpGet("{id}")]
        public ActionResult<Encore.ResponseTypes.EventResponse> GetEventById(int id)
        {
            return NoContent();
        }

        /**
         * Returns aggregate availability per ticket type and event-level
         * 
         * Availability = TicketType.Capacity (or Event.Capacity if null) - paid tickets - active holds
         */
        [HttpGet("{id}/availability")]
        public ActionResult<Event> GetEventAvailabilityById(int id)
        {
            return NotFound();
        }
    }
}
