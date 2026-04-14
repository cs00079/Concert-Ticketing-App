using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class VenueRepo : IVenueRepo
    {
        private AppliacationDbContext database;
        //Dependency Injection
        public VenueRepo(ApplicationDbContext dbContext)
        {
            this.database 
            
        }

        public List<Venue> GetAllVenues()
        {
            //Connect to DB

            //Get all venues

            //
        }
    }
}
