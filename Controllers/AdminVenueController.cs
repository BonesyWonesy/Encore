using Encore.Data;
using Encore.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Encore.Controllers
{
    [Route("api/admin/venue")]
    [ApiController]
    public class AdminVenueController : ControllerBase
    {
        private readonly IVenueDataProvider _venuDataContext;
        public AdminVenueController(IVenueDataProvider venuDataContext)
        {
            _venuDataContext = venuDataContext;
        }

        // GET: api/admin/<VenueController>
        [HttpGet]
        public ActionResult<IEnumerable<Venue>> Get()
        {
            return Ok(_venuDataContext.Get);
        }

        // GET api/admin/<VenueController>/:id
        [HttpGet("{id}")]
        public ActionResult<Venue> GetVenueById(int id)
        {
            Venue? venue = _venuDataContext.GetById(id);

            if (venue == null)
            {
                return NotFound();
            }

            return Ok(venue);
        }

        // POST api/admin/<VenueController>
        [HttpPost]
        public ActionResult<Venue> AddVenue(Venue newVenue)
        {
            if (newVenue == null)
            {
                return BadRequest();
            }

            Venue addedVenue = _venuDataContext.Add(newVenue);

            return CreatedAtAction(nameof(GetVenueById), new { id = addedVenue.Id }, addedVenue);
        }

        // PUT api/admin/<VenueController>/:id
        [HttpPut("{id}")]
        public IActionResult UpdateVenue(int id, Venue updatedVenue)
        {
            return _venuDataContext.Update(id, updatedVenue) ? NoContent() : NotFound();
        }

        // DELETE api/admin/<VenueController>/:id
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _venuDataContext.Delete(id);

            // Always return NoContent to avoid leaking information about what was deleted
            return NoContent();
        }
    }
}
