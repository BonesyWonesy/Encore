using Encore.Models;
using Microsoft.EntityFrameworkCore;

namespace Encore.Data.Db
{
    public class VenuDbContext : DbContext, IVenueDataProvider
    {
        public VenuDbContext(DbContextOptions<VenuDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Venue> Venues { get; set; } = null!;

        public IEnumerable<Venue> Get { get { return []; } }

        public Venue? GetById(int id)
        {
            return null;
        }

        public Venue Add(Venue newVenue)
        {
            return newVenue;
        }
        public bool Update(int id, Venue updatedVenue)
        {
            return false;
        }
        public bool Delete(int id)
        {
            return false;
        }
    }
}
