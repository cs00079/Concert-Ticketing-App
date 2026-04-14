using Microsoft.AspNetCore.Mvc;
using Moq;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Controllers;
using SP26ConcertMVCSeets.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26TestProjectSeets
{
    public class VenueTest

    {
        //TDD - Test Driven Development

        //Red
        //Green
        //Refactor

        [Fact]
        public void ShouldListAllVenues()
        {
            //AAA Approach

            //Arrange
            List<Venue> expectedVenues = new List<Venue>();
            expectedVenues.Add(new Venue("Test1", "TestAddress1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100));

            expectedVenues.Add(new Venue("Test1", "TestAddress2", null, "City", "State", "Zip", "USA", VenueType.Outdoor, 200));

            //Prepare an IVenueRepo
            //Mock
            Mock<IVenueRepo> mockVenueRepo = new Mock<IVenueRepo>();

            //Act
            VenueController controller = new VenueController();
            ViewResult result = controller.ListAllVenues() as ViewResult;
            List<Venue> actualVenues = result.Model as List<Venue>;

            //Assert
            Assert.Equal(expectedVenues.Count, actualVenues.Count);
        }
    }
}
