using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class VenueRepo : IVenueRepo
    {
        private ApplicationDbContext _database;  // ← fix typo "AppliacationDbContext"

        // Dependency Injection
        public VenueRepo(ApplicationDbContext dbContext)
        {
            this._database = dbContext;  // ← assign it here
        }

        public List<Venue> GetAllVenues()  // ← remove the semicolon after ()
        {
            return _database.Venues.ToList();
        }
    }
}
