using Moq;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;
using SP26ConcertMVCSeets.Controllers;

namespace SP26TestProjectSeets
{
    public class EventTest
    {
        private EventController _eventController;
        private Mock<IEventRepo> _mockEventRepository;
        private Mock<IArtistRepo> _mockArtistRepository;

        public EventTest()
        {
            _mockEventRepository = new Mock<IEventRepo>();
            _mockArtistRepository = new Mock<IArtistRepo>();
            this._eventController = new EventController(_mockEventRepository.Object, _mockArtistRepository.Object);
        }

        [Fact]
        public void ShouldListAllEventsByDateTime()
        {
            int expectedCount = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.Date = new DateTime(2026, 05, 01);
            List<Event> fakeEvents = new List<Event>();
            this._mockEventRepository.Setup(repo => repo.GetAllEvents()).Returns(CreateMockEvents());
            this._eventController.ListAllEvents(viewModel);
            Assert.Equal(expectedCount, viewModel.Events.Count);
        }

        [Fact]
        public void ShouldListAllEventsByEventName()
        {
            int expectedCount = 4;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.EventName = "CounTRy";
            this._mockEventRepository.Setup(repo => repo.GetAllEvents()).Returns(CreateMockEvents());
            this._eventController.ListAllEvents(viewModel);
            Assert.Equal(expectedCount, viewModel.Events.Count);
        }

        [Fact]
        public void ShouldListAllEventsByArtist()
        {
            int expectedCount = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.ArtistID = 1;
            this._mockEventRepository.Setup(repo => repo.GetAllEvents()).Returns(CreateMockEvents());
            this._eventController.ListAllEvents(viewModel);
            Assert.Equal(expectedCount, viewModel.Events.Count);
        }

        [Fact]
        public void ShouldListAllEventsByGenre()
        {
            int expectedCount = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.GenreID = 1;
            this._mockEventRepository.Setup(repo => repo.GetAllEvents()).Returns(CreateMockEvents());
            this._eventController.ListAllEvents(viewModel);
            Assert.Equal(expectedCount, viewModel.Events.Count);
        }

        [Fact]
        public void ShouldListAllEventsByVenue()
        {
            int expectedCount = 3;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.VenueID = 1;
            this._mockEventRepository.Setup(repo => repo.GetAllEvents()).Returns(CreateMockEvents());
            this._eventController.ListAllEvents(viewModel);
            Assert.Equal(expectedCount, viewModel.Events.Count);
        }

        public List<Event> CreateMockEvents()
        {
            List<Event> fakeEvents = new List<Event>();
            Artist artist = new Artist { ArtistId = 1, FirstName = "Artist1" };
            Venue venue = new Venue("Venue1", "add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 300);
            venue.VenueID = 1;
            fakeEvents.Add(new Event(venue, "CounTRY", new DateTime(2026, 05, 01, 07, 05, 00), true, 50));
            fakeEvents.Add(new Event(venue, "Country", new DateTime(2026, 06, 01, 07, 05, 00), false, 75));
            fakeEvents.Add(new Event(venue, "Country Music Events", null, true, 100));
            Venue venue2 = new Venue("Venue2", "add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 300);
            venue2.VenueID = 2;
            fakeEvents.Add(new Event(venue2, "Country Music Events", null, true, 100) { Artists = new List<Artist> { artist } });
            Artist jaren = new Artist { ArtistId = 2, FirstName = "Jaren" };
            jaren.ArtistId = 2;
            Genre genre = new Genre { GenreID = 1, GenreName = "Genre1" };
            jaren.Genres.Add(genre);
            fakeEvents.Add(new Event(venue2, "Genre Match Event", new DateTime(2026, 07, 01), true, 120)
            {
                Artists = new List<Artist> { jaren }
            });
            return fakeEvents;
        }
    }
}