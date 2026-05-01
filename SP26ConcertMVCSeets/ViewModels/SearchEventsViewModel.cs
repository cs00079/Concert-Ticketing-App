using SP26ConcertClassLibrarySeets;
using System.ComponentModel.DataAnnotations;

namespace SP26ConcertMVCSeets.ViewModels
{
    public class SearchEventsViewModel
    {
        [DataType(DataType.Date)]
        public DateTime? DateTime { get; set; }
        public string? EventName { get; set; }
        public int? ArtistID { get; set; }
        public int? GenreID { get; set; }
        public int? VenueID { get; set; }

        public List<Event> SearchResult { get; set; }
    }
}
