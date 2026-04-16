using Microsoft.AspNetCore.Mvc;
using SP26ConcertClassLibrarySeets;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;
namespace SP26ConcertMVCSeets.Controllers
{
    public class EventController : Controller
    {
        //step one create the reference to the repository so that we can use it to get the data from the database. This is done through dependency injection and inversion.
        private IEventRepo _eventRepository;

        /// <summary>
        /// step 2 create the constructor for the controller and inject the repository into the controller so that we can use it to get the data from the database. This is done through dependency injection and inversion.
        /// </summary>
        public EventController(IEventRepository eventRepository)
        {
            this._eventRepository = eventRepository;
        }






        [HttpGet]
        public IActionResult SearchEvents(SearchEventsViewModel viewModel)
        {
            //we need to create a blank form
            viewModel = new SearchEventsViewModel();
            //so you create the blank view model

            return View(viewModel);
            //then return the view with the blank view model so that the form can be filled in by the user
        }









        //Search button in the middle after the get then the post


        [HttpPost]
        public IActionResult ListAllEvents(SearchEventsViewModel viewModel)
        {


            //Collect inputs
            List<Event> events = this._eventRepository.GetAllEvents();


            //Filter the events that match the inputs

            //if user provides a date , then filter the events by that date
            if (viewModel.Date != null)
            {
                events = events.Where(e => e.Date != null).ToList();
                //Ienumerable doesnt return a list, so you have a to convert it to a list before you can use it to filter the events by date. This is done through the ToList() method. On the right side only.
                events = events.Where(e => e.Date.Value.Date == viewModel.Date.Value.Date).ToList();
            }


            //Sort by newest events first if you run it without the the extra events = and then at the end of the line at the .ToList(), it will not work
            //becuase the events variable is a list and not enumerable.
            //event.add is a list method so it will change the list.
            events = events.OrderByDescending(e => e.Date).ToList();


            //Return result
            viewModel.Events = events;



            Event @event = new Event(venue, "NewEvent", null, true, 100);
            Artist Colin = new Artist("Colin", "Seets");
            colin.ArtistID = 1;
            Genre genre = new Genre("Country");
            genre.GenreID = 1;
















            viewModel










            if(viewModel.VenueID != null)
            {
                events = events.Where)e => e.Artists.Any(genre =>)
            }





            //viewModel.SearchResult = ?



            //between when you get and then return it, the view model will be calculated with the search results and then passed to the view to be displayed to the user.
            return View(viewModel);

















        }
    }
}