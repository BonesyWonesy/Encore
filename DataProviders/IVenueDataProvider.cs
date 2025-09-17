using Encore.Models;

namespace Encore.Data
{
    public interface IVenueDataProvider
    {
        public IEnumerable<Venue> Get { get; }
        public Venue? GetById(int id);
        public Venue Add(Venue newVenue);
        public bool Update(int id, Venue updatedVenue);
        public bool Delete(int id);
    }
}
