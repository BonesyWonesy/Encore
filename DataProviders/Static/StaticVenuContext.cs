using Encore.Models;

namespace Encore.Data.Static
{
    public class StaticVenuContext : IVenueDataProvider
    {
        private List<Venue> venueList; 

        public StaticVenuContext() { 
            venueList = new List<Venue>
            {
                new Venue { Id = 1, Name = "WAMU Theater", Address1 = "800 Occidental Ave. S.", City = "Seattle", StateProvince = "Washington", Country = "United States", PostalCode = "98134", Capacity = 20900, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Venue { Id = 2, Name = "The Showbox", Address1 = "1426 1st Ave.", City = "Seattle", StateProvince = "Washington", Country = "United States", PostalCode = "98101", Capacity = 1100, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Venue { Id = 3, Name = "Showbox SoDo", Address1 = "1700 1st Ave. S.", City = "Seattle", StateProvince = "Washington", Country = "United States", PostalCode = "98134", Capacity = 1800, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Venue { Id = 4, Name = "Climate Pledge Arena", Address1 = "334 1st Ave. N.", City = "Seattle", StateProvince = "Washington", Country = "United States", PostalCode = "98109", Capacity = 18300, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
            };
        }

        public IEnumerable<Venue> Get { get { return venueList; } }
        
        public Venue? GetById(int id)
        {
            return venueList.Find(v => v.Id == id);
        }

        public Venue Add(Venue newVenue)
        {
            int newId = venueList.Max(v => v.Id) + 1;

            newVenue.Id = newId;

            venueList.Add(newVenue);

            return newVenue;
        }
        public bool Update(int id, Venue updatedVenue)
        {
            Venue? targetVenue = venueList.Find(v => v.Id == id) ?? null;

            if (targetVenue == null)
            {
                return false;
            }

            targetVenue.Address1 = updatedVenue.Address1;
            targetVenue.Address2 = updatedVenue.Address2;
            targetVenue.City = updatedVenue.City;
            targetVenue.StateProvince = updatedVenue.StateProvince;
            targetVenue.PostalCode = updatedVenue.PostalCode;
            targetVenue.Country = updatedVenue.Country;
            targetVenue.Capacity = updatedVenue.Capacity;
            targetVenue.UpdatedAt = DateTime.Now;

            return true;
        }
        public bool Delete(int id)
        {
            Venue targetVenue = venueList.Find(v => v.Id == id) ?? null;

            if (targetVenue == null)
            {
                return false;
            }

            venueList.Remove(targetVenue);
            return true;
        }
    }
}
