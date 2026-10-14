using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;

namespace SP26ConcertMVCSeets.Controllers
{
    public class EventController : Controller
    {
        private IEventRepo iEventRepo;
        private IArtistRepo iArtistRepo;
        private IVenueRepo iVenueRepo;
        private IGenreRepo iGenreRepo;

        public EventController(IEventRepo eventRepo, IArtistRepo artistRepo, IVenueRepo venueRepo, IGenreRepo genreRepo)
        {
            this.iEventRepo = eventRepo;
            this.iArtistRepo = artistRepo;
            this.iVenueRepo = venueRepo;
            this.iGenreRepo = genreRepo;
        }

        public void CreateDropdowns()
        {
            ViewData["ArtistDropdown"] = new SelectList(this.iArtistRepo.GetAllArtists(), "ArtistID", "FullName");
            ViewData["VenueDropdown"] = new SelectList(this.iVenueRepo.GetAllVenues(), "VenueID", "VenueName");
            ViewData["GenreDropdown"] = new SelectList(this.iGenreRepo.GetAllGenres(), "GenreID", "GenreName");
        }

        // ---------------- SEARCH ----------------

        [HttpGet]
        public IActionResult SearchEvents()
        {
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            CreateDropdowns();
            return View(viewModel);
        }

        public IActionResult SearchEventsResult(SearchEventsViewModel viewModel)
        {
            CreateDropdowns();
            List<Event> events = this.iEventRepo.GetAllEvents();

            if (viewModel.DateTime != null)
            {
                events = events.Where(e => e.DateTime != null).ToList();
                events = events.Where(e => e.DateTime.Value.Date == viewModel.DateTime.Value.Date).ToList();
            }
            if (!String.IsNullOrEmpty(viewModel.EventName))
            {
                events = events.Where(e => e.EventName.ToLower().Contains(viewModel.EventName.ToLower().Trim())).ToList();
            }
            if (viewModel.ArtistID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.ArtistID == viewModel.ArtistID)).ToList();
            }
            if (viewModel.GenreID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.Genres.Any(g => g.GenreID == viewModel.GenreID))).ToList();
            }
            if (viewModel.VenueID != null)
            {
                events = events.Where(e => e.Venue.VenueID == viewModel.VenueID).ToList();
            }

            events = events.OrderBy(e => e.DateTime).ToList();
            viewModel.SearchResult = events;

            return View("SearchEvents", viewModel);
        }

        //HTTP GET = READ
        //HTTP POST = ADD
        //HTTP PATCH = UPDATE
        //HTTP DELETE = DELETE
        //HTTP PUT = UPDATE

        // ---------------- ADD ----------------

        [HttpGet]
        [Authorize(Roles = "Admin,Employee")]
        public IActionResult AddEvent(int? venueID)
        {
            //Present the user with a form
            EventViewModel viewModel = new EventViewModel();

            //If coming from a venue page, pre-select that venue
            if (venueID.HasValue)
            {
                viewModel.VenueID = venueID.Value;
            }

            CreateDropdowns();
            return View(viewModel);
        }

        [HttpPost] //Submit the form
        [Authorize(Roles = "Admin,Employee")]
        public IActionResult AddEvent(EventViewModel viewModel)
        {
            //Input Validation
            if (!ModelState.IsValid)
            {
                CreateDropdowns();
                return View(viewModel);
            }

            List<Event> events = this.iEventRepo.GetAllEvents();

            //Venue cannot have 2 events at the same time
            if (events.Any(e => e.Venue != null && e.Venue.VenueID == viewModel.VenueID && e.DateTime != null && e.DateTime == viewModel.DateTime))
            {
                ModelState.AddModelError("DateTime", "There is already an event at this venue at this time.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Cannot have 2 events with the same name at the same time
            if (events.Any(e => e.EventName != null && e.EventName.ToLower() == viewModel.EventName.ToLower().Trim() && e.DateTime != null && e.DateTime == viewModel.DateTime))
            {
                ModelState.AddModelError("EventName", "There is already an event with this name at this time.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Event should not be in the past
            if (viewModel.DateTime != null && viewModel.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("DateTime", "Event cannot be in the past.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Add Event
            Venue venue = this.iVenueRepo.GetAllVenues().Where(v => v.VenueID == viewModel.VenueID).FirstOrDefault();
            Event @event = new Event(venue, viewModel.EventName, viewModel.DateTime, viewModel.OpenSeatingAvailable, viewModel.GeneralAdmissionPrice);

            //Save in DB
            this.iEventRepo.AddEvent(@event);

            //Return success
            return RedirectToAction("SearchEvents");
        }

        // ---------------- EDIT ----------------

        [HttpGet]
        [Authorize(Roles = "Admin,Employee")]
        public IActionResult EditEvent(int eventID)
        {
            if (eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            //Find the existing event
            Event @event = this.iEventRepo.FindEvent(eventID);
            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            //Fill the form with the existing values
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = @event.EventID;
            viewModel.EventName = @event.EventName;
            viewModel.DateTime = @event.DateTime;
            viewModel.GeneralAdmissionPrice = @event.GeneralAdmissionPrice;
            viewModel.OpenSeatingAvailable = @event.OpenSeatingAvailable;
            viewModel.VenueID = @event.Venue.VenueID;

            CreateDropdowns();
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employee")]
        public IActionResult EditEvent(EventViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                CreateDropdowns();
                return View(viewModel);
            }

            //Skip the event being edited when checking for duplicates
            List<Event> events = this.iEventRepo.GetAllEvents();

            //Venue cannot have 2 events at the same time
            if (events.Any(e => e.EventID != viewModel.EventID && e.Venue != null && e.Venue.VenueID == viewModel.VenueID && e.DateTime != null && e.DateTime == viewModel.DateTime))
            {
                ModelState.AddModelError("DateTime", "There is already an event at this venue at this time.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Cannot have 2 events with the same name at the same time
            if (events.Any(e => e.EventID != viewModel.EventID && e.EventName != null && e.EventName.ToLower() == viewModel.EventName.ToLower().Trim() && e.DateTime != null && e.DateTime == viewModel.DateTime))
            {
                ModelState.AddModelError("EventName", "There is already an event with this name at this time.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Cannot edit an event that already took place
            if (viewModel.DateTime != null && viewModel.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("DateTime", "Event already took place.");
                CreateDropdowns();
                return View(viewModel);
            }

            //Find the existing event
            Event @event = this.iEventRepo.FindEvent(viewModel.EventID);
            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            //Update it with the values from the form
            Venue venue = this.iVenueRepo.GetAllVenues().Where(v => v.VenueID == viewModel.VenueID).FirstOrDefault();
            @event.Venue = venue;
            @event.EventName = viewModel.EventName;
            @event.DateTime = viewModel.DateTime;
            @event.OpenSeatingAvailable = viewModel.OpenSeatingAvailable;
            @event.GeneralAdmissionPrice = viewModel.GeneralAdmissionPrice;

            //Save in DB
            this.iEventRepo.UpdateEvent(@event);

            return RedirectToAction("SearchEvents");
        }

        // ---------------- DELETE ----------------

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ConfirmDeleteEvent(int eventID)
        {
            if (eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            Event @event = this.iEventRepo.FindEvent(eventID);
            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = @event.EventID;
            viewModel.EventName = @event.EventName;
            viewModel.DateTime = @event.DateTime;
            viewModel.GeneralAdmissionPrice = @event.GeneralAdmissionPrice;
            viewModel.OpenSeatingAvailable = @event.OpenSeatingAvailable;
            viewModel.VenueID = @event.Venue.VenueID;

            CreateDropdowns();
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEvent(EventViewModel viewModel)
        {
            //Verify the primary key is valid
            if (viewModel.EventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            Event @event = this.iEventRepo.FindEvent(viewModel.EventID);
            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            //Cannot delete an event that already took place
            if (@event.DateTime != null && @event.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("DateTime", "Event already took place.");
                CreateDropdowns();
                return View("ConfirmDeleteEvent", viewModel);
            }

            //Cannot delete an event that has tickets sold
            if (@event.Tickets.Any())
            {
                ModelState.AddModelError("EventID", "Cannot delete an event with tickets sold.");
                CreateDropdowns();
                return View("ConfirmDeleteEvent", viewModel);
            }

            //Delete the record
            this.iEventRepo.DeleteEvent(viewModel.EventID);

            return RedirectToAction("SearchEvents");
        }

        // ---------------- DETAILS ----------------

        [HttpGet]
        public IActionResult ViewEventDetails(int eventID)
        {
            if (eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            Event @event = this.iEventRepo.FindEvent(eventID);
            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            return View(@event);
        }
    }//class
}//namespace