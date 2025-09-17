using Encore.Models;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Encore.Services;

namespace Encore.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/events")]
    public class AdminEventsController : Controller
    {
        private readonly IAdminEventService _adminEventService;
        
        public AdminEventsController(IAdminEventService adminEventService)
        {
            _adminEventService = adminEventService;
        }

        /// <summary>
        /// This endpoint is going to reveal the full details about the first 100 events in the system
        /// GET: api/v1/admin/events
        /// </summary>
        /// <returns>A list of events</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<Event>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchAsync([FromQuery] AdminEventQuery query, CancellationToken cancelToken)
        {
            (IEnumerable<Event>, int) response = await _adminEventService.SearchAsync(query, cancelToken);
            // Guard against size
            //int querySize = Math.Clamp()
            return Ok(response.Item1);
            //return Ok(_eventDataContext.Get);
        }

        /// <summary>
        /// This endpoint is going to return all the event data for a specific event by id
        /// Get api/v1/admin/events/:eventId
        /// </summary>
        /// <param name="eventId">Id of the event to query for</param>
        /// <returns>404 if not found, 200 with event data on success</returns>
        [HttpGet("{eventId}")]
        public async Task<ActionResult<Event?>> GetEventById(int eventId, CancellationToken cancelToken)
        {
            Event? foundEvent = await _adminEventService.GetAsync(eventId, cancelToken);

            if (foundEvent == null)
            {
                return NotFound();
            }

            return Ok(foundEvent);
        }
    }
}
