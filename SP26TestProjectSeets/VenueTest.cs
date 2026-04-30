using Microsoft.AspNetCore.Mvc;
using Moq;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Controllers;
using SP26ConcertMVCSeets.Models;

namespace SP26TestProjectSeets
{
    public class VenueTest
    {
        [Fact]
        public void ShouldListAllVenues()
        {
            //Arrange
            List<Venue> expectedVenues = new List<Venue>();
            expectedVenues.Add(new Venue("Test1", "ADdddress1", null, "morgantown", "wv", "26810", "US", VenueType.Indoor, 300));
            expectedVenues.Add(new Venue("Test2", "ADdddress12", null, "morgantown3", "ww", "26810", "USA", VenueType.Indoor, 300));
            expectedVenues.Add(new Venue("Test4", "ADdddress14", null, "morgantown4", "wv", "26810", "USW", VenueType.Indoor, 400));

            Mock<IVenueRepo> mockVenueRepo = new Mock<IVenueRepo>();
            mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(expectedVenues);

            //Act
            VenueController controller = new VenueController(mockVenueRepo.Object);
            ViewResult result = controller.ListAllVenues() as ViewResult;
            List<Venue> actualVenues = result?.Model as List<Venue>;

            //Assert
            Assert.Equal(expectedVenues.Count, actualVenues?.Count);
        }
    }
}