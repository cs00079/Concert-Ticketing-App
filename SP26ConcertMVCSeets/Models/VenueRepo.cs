using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class VenueRepo : IVenueRepo
    {
        private ApplicationDbContext database;

        //dependency injection
        public VenueRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public List<Venue> GetAllVenues()
        {
            //Get all venues
            return database.Venues.Include(v => v.Events).ToList();
        }
    }
}