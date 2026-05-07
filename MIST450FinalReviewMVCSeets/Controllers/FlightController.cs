using Microsoft.AspNetCore.Mvc;
using MIST450FinalReviewClassLibrarySeets;
using MIST450FinalReviewMVCSeets.Models;
using MIST450FinalReviewMVCSeets.ViewModels;

namespace MIST450FinalReviewMVCSeets.Controllers
{
    public class FlightController : Controller
    {
        private IFlightRepo iFlightRepo;

        public FlightController(IFlightRepo flightRepo)
        {
            this.iFlightRepo = flightRepo;
        }

        // GET - List all flights
        public IActionResult Index()
        {
            List<Flight> flights = this.iFlightRepo.GetAllFlights();
            return View(flights);
        }

        // POST - Search flights
        public IActionResult SearchFlights(SearchFlightsViewModel viewModel)
        {
            List<Flight> flights = this.iFlightRepo.GetAllFlights();

            if (viewModel.DepartureAirportID != null)
            {
                flights = flights.Where(f => f.SourceAirport.AirportId == viewModel.DepartureAirportID).ToList();
            }

            if (viewModel.ArrivalAirportID != null)
            {
                flights = flights.Where(f => f.DestinationAirport.AirportId == viewModel.ArrivalAirportID).ToList();
            }

            if (viewModel.AirlineID != null)
            {
                flights = flights.Where(f => f.Plane.Airline.AirlineID == viewModel.AirlineID).ToList();
            }

            viewModel.SearchResult = flights;
            return View(viewModel);
        }
    }
}