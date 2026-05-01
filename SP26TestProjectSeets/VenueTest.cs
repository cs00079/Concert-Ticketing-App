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
            List<Venue> expectedvenues = new List<Venue>();
            expectedvenues.Add(new Venue("Test1", "TestAddressLine1", null, "City",
                "State", "Zip", "USA", VenueType.Indoor, 100));
            expectedvenues.Add(new Venue("Test2", "TestAddressLine2", null, "City",
                "State", "Zip", "USA", VenueType.Outdoor, 200));

            Mock<IVenueRepo> mockVenueRepo = new Mock<IVenueRepo>();
            mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(expectedvenues);

            //Act
            VenueController controller = new VenueController(mockVenueRepo.Object);
            ViewResult result = controller.ListAllVenues() as ViewResult;
            List<Venue> actualVenues = result.Model as List<Venue>;

            //Assert
            Assert.Equal(expectedvenues.Count, actualVenues.Count);
        }
    }
}