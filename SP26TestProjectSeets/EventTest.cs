using Moq;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Controllers;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;

namespace SP26TestProjectSeets
{
    public class EventTest
    {
        private Mock<IEventRepo> mockEventRepo;
        private Mock<IArtistRepo> mockArtistRepo;
        private Mock<IVenueRepo> mockVenueRepo;
        private Mock<IGenreRepo> mockGenreRepo;
        private EventController controller;

        public EventTest()
        {
            this.mockEventRepo = new Mock<IEventRepo>();
            this.mockArtistRepo = new Mock<IArtistRepo>();
            this.mockVenueRepo = new Mock<IVenueRepo>();
            this.mockGenreRepo = new Mock<IGenreRepo>();
            this.controller = new EventController(mockEventRepo.Object, mockArtistRepo.Object, mockVenueRepo.Object, mockGenreRepo.Object);
        }

        [Fact]
        public void ShouldSearchEventsByDateTime()
        {
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.DateTime = new DateTime(2026, 05, 01);
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
            this.controller.SearchEventsResult(viewModel);
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchEventsByEventName()
        {
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.EventName = "CounTRy";
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
            this.controller.SearchEventsResult(viewModel);
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchEventsByArtist()
        {
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.ArtistID = 1;
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
            this.controller.SearchEventsResult(viewModel);
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchEventsByGenre()
        {
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.GenreID = 1;
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
            this.controller.SearchEventsResult(viewModel);
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchEventsByVenue()
        {
            int expected = 4;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.VenueID = 1;
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
            this.controller.SearchEventsResult(viewModel);
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        public List<Event> CreateMockEvents()
        {
            List<Event> events = new List<Event>();
            Venue venue = new Venue("Venue1", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 1;

            //Future event at venue 1, used for duplicate checking
            events.Add(new Event(venue, "Test Event", DateTime.Today.AddDays(1), false, 100));

            events.Add(new Event(venue, "Event1", new DateTime(2026, 05, 01, 07, 00, 00), false, 100));
            events.Add(new Event(venue, "Event2", new DateTime(2026, 06, 01, 08, 00, 00), false, 100));
            events.Add(new Event(venue, "Country Music Festival", null, false, 100));

            venue = new Venue("Venue2", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 2;
            Event @event = new Event(venue, "NewEvent", null, true, 100);
            Artist colin = new Artist("Colin", "Seets");
            colin.ArtistID = 1;
            Genre genre = new Genre("Country");
            genre.GenreID = 1;
            colin.Genres.Add(genre);
            @event.Artists.Add(colin);
            events.Add(@event);

            @event = new Event(venue, "NewEvent", null, true, 100);
            colin = new Artist("Joe", "Smith");
            colin.ArtistID = 2;
            @event.Artists.Add(colin);
            events.Add(@event);

            return events;
        }

        public List<Venue> CreateMockVenues()
        {
            List<Venue> venues = new List<Venue>();

            Venue venue = new Venue("Venue1", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 1;
            venues.Add(venue);

            venue = new Venue("Venue2", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 2;
            venues.Add(venue);

            return venues;
        }

        [Fact] //Happy Path
        public void ShouldAddEvent()
        {
            //Arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Now.AddDays(1);
            viewModel.OpenSeatingAvailable = true;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Act
            this.controller.AddEvent(viewModel);

            //Assert
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Once);
        }
    }
}