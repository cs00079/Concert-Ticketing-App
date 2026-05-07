using MIST450FinalReviewClassLibrarySeets;
using MIST450FinalReviewMVCSeets.Controllers;
using MIST450FinalReviewMVCSeets.Models;
using MIST450FinalReviewMVCSeets.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalReviewTestSeets
{
    public class FlightTest
    {
        private Mock<IFlightRepo> mockFlightRepo;
        private FlightController controller;

        public FlightTest()
        {
            this.mockFlightRepo = new Mock<IFlightRepo>();
            this.controller = new FlightController(this.mockFlightRepo.Object);
        }

        [Fact]
        public void ShouldListAllFlights()
        {
            // Arrange
            int expected = 2;
            this.mockFlightRepo.Setup(m => m.GetAllFlights()).Returns(CreateMockFlights());

            // Act
            var result = this.controller.Index() as ViewResult;
            var flights = result.Model as List<Flight>;

            // Assert
            Assert.Equal(expected, flights.Count);
        }

        [Fact]
        public void ShouldSearchFlightsByOriginAirport()
        {
            // Arrange
            int expected = 1;
            SearchFlightsViewModel viewModel = new SearchFlightsViewModel();
            viewModel.DepartureAirportID = 1;
            this.mockFlightRepo.Setup(m => m.GetAllFlights()).Returns(CreateMockFlights());

            // Act
            this.controller.SearchFlights(viewModel);

            // Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchFlightsByDestinationAirport()
        {
            // Arrange
            int expected = 1;
            SearchFlightsViewModel viewModel = new SearchFlightsViewModel();
            viewModel.ArrivalAirportID = 1;
            this.mockFlightRepo.Setup(m => m.GetAllFlights()).Returns(CreateMockFlights());

            // Act
            this.controller.SearchFlights(viewModel);

            // Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchFlightsByAirline()
        {
            // Arrange
            int expected = 2;
            SearchFlightsViewModel viewModel = new SearchFlightsViewModel();
            viewModel.AirlineID = 1;
            this.mockFlightRepo.Setup(m => m.GetAllFlights()).Returns(CreateMockFlights());

            // Act
            this.controller.SearchFlights(viewModel);

            // Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        public List<Flight> CreateMockFlights()
        {
            List<Flight> flights = new List<Flight>();

            Airline airline = new Airline("Southwest", "info@southwest.com");
            airline.AirlineID = 1;
            Plane plane = new Plane("737", 100, airline);
            Airport source = new Airport("PIT", "Pittsburgh");
            source.AirportId = 1;
            Airport dest = new Airport("ORL", "Orlando");
            dest.AirportId = 2;

            Flight flight1 = new Flight(new DateTime(2026, 05, 01), new DateTime(2026, 05, 02), 100m, plane, source, dest);
            flights.Add(flight1);
            Flight flight2 = new Flight(new DateTime(2026, 05, 03), new DateTime(2026, 05, 04), 200m, plane, dest, source);
            flights.Add(flight2);

            return flights;
        }
    }
}