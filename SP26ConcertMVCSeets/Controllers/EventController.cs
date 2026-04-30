using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;

namespace SP26ConcertMVCSeets.Controllers
{
    public class EventController : Controller
    {
        private IEventRepo _eventRepository;
        private IArtistRepo _artistRepo;

        public EventController(IEventRepo eventRepository, IArtistRepo artistRepo)
        {
            this._eventRepository = eventRepository;
            this._artistRepo = artistRepo;
        }

        [HttpGet]
        public IActionResult ListAllEvents()
        {
            var viewModel = new SearchEventsViewModel
            {
                Events = new List<Event>()
            };
            ViewData["ArtistDropdown"] = new SelectList(
                _artistRepo.GetAllArtists(),
                "ArtistId",
                "FullName");
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult SearchEvents()
        {
            return RedirectToAction(nameof(ListAllEvents));
        }

        [HttpPost]
        public IActionResult ListAllEvents(SearchEventsViewModel viewModel)
        {
            List<Event> events = this._eventRepository.GetAllEvents();

            if (viewModel.Date != null)
            {
                events = events.Where(e => e.Date != null).ToList();
                events = events.Where(e => e.Date.Value.Date == viewModel.Date.Value.Date).ToList();
            }
            if (!String.IsNullOrEmpty(viewModel.EventName))
            {
                events = events.Where(e => e.EventName.ToLower().Contains(viewModel.EventName.ToLower().Trim())).ToList();
            }
            if (viewModel.ArtistID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.ArtistId == viewModel.ArtistID)).ToList();
            }
            if (viewModel.GenreID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.Genres.Any(g => g.GenreID == viewModel.GenreID))).ToList();
            }
            if (viewModel.VenueID != null)
            {
                events = events.Where(e => e.Venue.VenueID == viewModel.VenueID).ToList();
            }

            events = events.OrderByDescending(e => e.Date).ToList();
            viewModel.Events = events;

            ViewData["ArtistDropdown"] = new SelectList(
                _artistRepo.GetAllArtists(),
                "ArtistId",
                "FullName",
                viewModel.ArtistID);

            return View(viewModel);
        }
    }
}