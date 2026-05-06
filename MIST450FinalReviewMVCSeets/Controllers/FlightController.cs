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

        //POST
        public IActionResult SearchFlights(SearchFlightsViewModel viewModel)
        {
            //Get all flights

            List<Flight> flights=this.iFlightRepo.GetAllFlights();

            
            
            //filter down by search criteria
            if (viewModel.DepartureAirportID != null)
            {
                flights.Where(f => f.SourceAirport.AirportId == viewModel.DepartureAirportID).ToList();

            }

            if (viewModel.ArrivalAirportID != null)
            {
                flights.Where(f => f.DestinationAirport.AirportId == viewModel.ArrivalAirportID).ToList();

            }

            if(viewModel.AirlineID != null) 
            {
                flights = flights.Where(f => f.Plane.Airline.AirlineID == viewModel.AirlineID).ToList();


            //set the search result on the view model
            viewModel.SearchResult = flights;

            return View(viewModel);

        }
    }
}
