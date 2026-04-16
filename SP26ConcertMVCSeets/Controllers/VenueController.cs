using Microsoft.AspNetCore.Mvc;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;

namespace SP26ConcertMVCSeets.Controllers
{
    public class VenueController : Controller
    {
        private IVenueRepo ivenueRepo;
        private object iVenueRepo;

        public VenueController()
        {
        }

        //Dependency Injection
        //Dependency Inversion
        public VenueController(IVenueRepo venueRepo)
        {
            
            this.iVenueRepo = venueRepo;
        }



        public IActionResult ListAllVenues()
        {

            //Connnect to the database - not directly connect to DB
            List<Venue> venues = this.iVenueRepo.GetAllVenues();



            //Create a list of venues

            //Get venues from the database

            //Add venues to the list
            return View(venues);
        }
    }
}
