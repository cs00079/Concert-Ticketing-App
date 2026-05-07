using MIST450FinalReviewClassLibrarySeets;

namespace MIST450FinalReviewMVCSeets.Models
{
    public class FlightRepo : IFlightRepo
    {
        public List<Flight> GetAllFlights()
        {
            Airline airline = new Airline("Southwest", "info@southwest.com");
            airline.AirlineID = 1;
            Plane plane = new Plane("737", 100, airline);
            Airport source = new Airport("PIT", "Pittsburgh");
            source.AirportId = 1;
            Airport dest = new Airport("ORL", "Orlando");
            dest.AirportId = 2;

            List<Flight> flights = new List<Flight>();
            flights.Add(new Flight(new DateTime(2026, 05, 01), new DateTime(2026, 05, 02), 100m, plane, source, dest));
            flights.Add(new Flight(new DateTime(2026, 05, 03), new DateTime(2026, 05, 04), 200m, plane, dest, source));

            return flights;
        }
    }
}
