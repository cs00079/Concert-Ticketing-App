using Microsoft.AspNetCore.Mvc;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;

namespace SP26ConcertMVCSeets.Controllers
{
    public class VenueController : Controller
    {
        private IVenueRepo _ivenueRepo;

        public VenueController(IVenueRepo venueRepo)
        {
            this._ivenueRepo = venueRepo;
        }

        public IActionResult ListAllVenues()
        {
            List<Venue> venues = this._ivenueRepo.GetAllVenues();
            return View(venues);
        }
    }
}