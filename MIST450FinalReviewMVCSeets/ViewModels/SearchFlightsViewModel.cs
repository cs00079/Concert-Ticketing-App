using MIST450FinalReviewClassLibrarySeets;

namespace MIST450FinalReviewMVCSeets.ViewModels
{
    public class SearchFlightsViewModel
    {
        //Inputs
        public int? DepartureAirportID { get; set; }

        public int? ArrivalAirportID { get; set; }
        public int? AirlineID { get; set; }

        public int? DateTime { get; set; }

        public List<Flight> SearchResult { get; set; }




    }
}
