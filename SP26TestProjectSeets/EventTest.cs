using Moq;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Controllers;
using SP26ConcertMVCSeets.Models;
using SP26ConcertMVCSeets.ViewModels;
using System.ComponentModel.DataAnnotations;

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

            //Default empty lists so the dropdowns never get a null list
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());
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

        // ---------------- ADD ----------------

        [Fact] //Happy Path
        public void ShouldAddEvent()
        {
            //Arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Now.AddDays(1);
            viewModel.OpenSeatingAvailable = true;
            viewModel.GeneralAdmissionPrice = 100;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Capture the event the controller tries to save
            Event @event = null;
            this.mockEventRepo.Setup(m => m.AddEvent(It.IsAny<Event>())).Callback<Event>(e => @event = e);

            //Act
            this.controller.AddEvent(viewModel);

            //Assert
            Assert.NotNull(@event);
            Assert.Equal(viewModel.EventName, @event.EventName);
            Assert.Equal(viewModel.DateTime, @event.DateTime);
            Assert.Equal(viewModel.OpenSeatingAvailable, @event.OpenSeatingAvailable);
            Assert.Equal(viewModel.VenueID, @event.Venue.VenueID);
        }

        [Fact]
        public void ShouldNotAddEventDuplicate()
        {
            //Arrange - same venue and same date/time as "Test Event" in the mock data
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test Event";
            viewModel.DateTime = DateTime.Today.AddDays(1);
            viewModel.OpenSeatingAvailable = false;
            viewModel.GeneralAdmissionPrice = 100;
            viewModel.VenueID = 1;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Act
            this.controller.AddEvent(viewModel);

            //Assert - nothing should be saved
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Never);
        }

        [Fact]
        public void ShouldNotAddEventPast()
        {
            //Arrange - date is in the past
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Past Event";
            viewModel.DateTime = DateTime.Today.AddDays(-1);
            viewModel.OpenSeatingAvailable = false;
            viewModel.GeneralAdmissionPrice = 100;
            viewModel.VenueID = 1;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Act
            this.controller.AddEvent(viewModel);

            //Assert
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Never);
        }

        [Fact]
        public void ShouldNotAddEventInvalidModel()
        {
            //Arrange - empty form, nothing filled in
            EventViewModel viewModel = new EventViewModel();
            List<ValidationResult> validationResults = new List<ValidationResult>();

            //Act - run the [Required] checks on the ViewModel
            bool isValid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), validationResults);

            //Assert - DateTime is the first required field, so its error comes first
            Assert.False(isValid);
            Assert.Equal("The DateTime field is required.", validationResults.First().ErrorMessage);
        }

        // ---------------- EDIT ----------------

        [Fact] //Happy Path
        public void ShouldEditEvent()
        {
            //Arrange
            Event existingEvent = CreateMockEvents().First();
            existingEvent.EventID = 1;
            existingEvent.EventName = "Original Event";

            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = 1;
            viewModel.EventName = "Updated Event";
            viewModel.DateTime = DateTime.Now.AddDays(1);
            viewModel.OpenSeatingAvailable = true;
            viewModel.GeneralAdmissionPrice = 100;
            viewModel.VenueID = 1;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(new List<Event>());
            this.mockEventRepo.Setup(m => m.FindEvent(1)).Returns(existingEvent);
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Capture the event the controller tries to update
            Event updatedEvent = null;
            this.mockEventRepo.Setup(m => m.UpdateEvent(It.IsAny<Event>())).Callback<Event>(e => updatedEvent = e);

            //Act
            this.controller.EditEvent(viewModel);

            //Assert
            Assert.NotNull(updatedEvent);
            Assert.Equal(viewModel.EventName, updatedEvent.EventName);
            Assert.Equal(viewModel.DateTime, updatedEvent.DateTime);
            Assert.Equal(viewModel.VenueID, updatedEvent.Venue.VenueID);
        }

        [Fact]
        public void ShouldNotEditDuplicateEvent()
        {
            //Arrange - a second event already sits at the same venue and time
            Event existingEvent = CreateMockEvents().First();
            existingEvent.EventID = 1;

            Event duplicateEvent = new Event(existingEvent.Venue, "Another Event", existingEvent.DateTime, false, 100);
            duplicateEvent.EventID = 2;

            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = existingEvent.EventID;
            viewModel.EventName = "Updated Event";
            viewModel.DateTime = existingEvent.DateTime;
            viewModel.OpenSeatingAvailable = true;
            viewModel.GeneralAdmissionPrice = 100;
            viewModel.VenueID = existingEvent.Venue.VenueID;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(new List<Event> { existingEvent, duplicateEvent });
            this.mockEventRepo.Setup(m => m.FindEvent(1)).Returns(existingEvent);
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Act
            this.controller.EditEvent(viewModel);

            //Assert
            this.mockEventRepo.Verify(m => m.UpdateEvent(It.IsAny<Event>()), Times.Never);
        }

        [Fact]
        public void ShouldNotEditEventThatAlreadyTookPlace()
        {
            //Arrange - event date is yesterday
            Event existingEvent = CreateMockEvents().First();
            existingEvent.EventID = 1;
            existingEvent.DateTime = DateTime.Now.AddDays(-1);

            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = existingEvent.EventID;
            viewModel.EventName = "Updated Event";
            viewModel.DateTime = existingEvent.DateTime;
            viewModel.OpenSeatingAvailable = true;
            viewModel.GeneralAdmissionPrice = 100;
            viewModel.VenueID = existingEvent.Venue.VenueID;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(new List<Event>());
            this.mockEventRepo.Setup(m => m.FindEvent(1)).Returns(existingEvent);
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            //Act
            this.controller.EditEvent(viewModel);

            //Assert
            this.mockEventRepo.Verify(m => m.UpdateEvent(It.IsAny<Event>()), Times.Never);
        }

        // ---------------- DELETE ----------------

        [Fact] //Happy Path
        public void ShouldDeleteEvent()
        {
            //Arrange - a future event with no tickets sold
            Event existingEvent = CreateMockEvents().First();
            existingEvent.EventID = 1;

            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = 1;
            viewModel.EventName = existingEvent.EventName;
            viewModel.DateTime = existingEvent.DateTime;
            viewModel.VenueID = 1;

            this.mockEventRepo.Setup(m => m.FindEvent(1)).Returns(existingEvent);

            //Act
            this.controller.DeleteEvent(viewModel);

            //Assert - deleted exactly once, using the right primary key
            this.mockEventRepo.Verify(m => m.DeleteEvent(1), Times.Once);
        }

    }
}