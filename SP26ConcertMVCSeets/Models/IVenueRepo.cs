using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Models
{
    public interface IVenueRepo
    {
        public List<Venue> GetAllVenues();
    }
}
