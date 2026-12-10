using Microsoft.AspNetCore.Mvc;
using MIST452FinalClassLibrarySeets;
using MIST452FinalMVCSeets.Controllers;
using MIST452FinalMVCSeets.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST452FinalTestSeets
{
    public class ShipmentTest
    {
        private Mock<ICustomerRepo> mockCustomerRepo;
        private Mock<IRecipientRepo> mockRecipientRepo;
        private Mock<IAddressRepo> mockAddressRepo;
        private Mock<IShipmentRepo> mockShipmentRepo;

        private ShipmentController controller;

        public ShipmentTest()
        {
            this.mockCustomerRepo = new Mock<ICustomerRepo>();
            this.mockRecipientRepo = new Mock<IRecipientRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();
            this.mockShipmentRepo = new Mock<IShipmentRepo>();

            this.controller = new ShipmentController(
                this.mockCustomerRepo.Object,
                this.mockRecipientRepo.Object,
                this.mockAddressRepo.Object,
                this.mockShipmentRepo.Object);
        }

        [Fact]
        public void ShouldScheduleShipment()
        {
            //Arrange

            Customer customer = new Customer("Colin", "Seets", "colin@mix.wvu.edu");
            customer.CustomerID = 1;

            Recipient recipient = new Recipient("John", "Doe", "john@test.com");
            recipient.RecipientID = 1;

            Address originAddress = new Address("123 High St", "Morgantown", "WV", "26505", "USA");
            originAddress.AddressID = 1;

            Address destinationAddress = new Address("456 Main St", "Charleston", "WV", "25301", "USA");
            destinationAddress.AddressID = 2;

            this.mockCustomerRepo.Setup(m => m.FindCustomer(1)).Returns(customer);
            this.mockRecipientRepo.Setup(m => m.FindRecipient(1)).Returns(recipient);
            this.mockAddressRepo.Setup(m => m.FindAddress(1)).Returns(originAddress);
            this.mockAddressRepo.Setup(m => m.FindAddress(2)).Returns(destinationAddress);

            Shipment newShipment = null;

            this.mockShipmentRepo.Setup(m => m.AddShipment(It.IsAny<Shipment>())).Callback<Shipment>(s => newShipment = s);

            //Act

            this.controller.ScheduleShipment(1, 1, 1, 2, 200, true);

            //Assert

            this.mockShipmentRepo.Verify(m => m.AddShipment(It.IsAny<Shipment>()), Times.Once);

            Assert.Equal(Status.OrderConfirmed, newShipment.Status);

            Assert.Equal(82.5m, newShipment.ShipmentCost);
        }

        [Fact]
        public void ShouldGiveReturnCustomerDiscount()
        {
            //Arrange

            Customer customer = new Customer("Colin", "Seets", "colin@mix.wvu.edu");
            customer.CustomerID = 1;

            Shipment pastShipment = new Shipment();
            pastShipment.ExpectedPickupDate = DateTime.Now.AddDays(-3);
            customer.Shipments.Add(pastShipment);

            Recipient recipient = new Recipient("John", "Doe", "john@test.com");

            Address originAddress = new Address("123 High St", "Morgantown", "WV", "26505", "USA");

            Address destinationAddress = new Address("789 Tryon St", "Charlotte", "NC", "28202", "USA");

            this.mockCustomerRepo.Setup(m => m.FindCustomer(1)).Returns(customer);
            this.mockRecipientRepo.Setup(m => m.FindRecipient(1)).Returns(recipient);
            this.mockAddressRepo.Setup(m => m.FindAddress(1)).Returns(originAddress);
            this.mockAddressRepo.Setup(m => m.FindAddress(2)).Returns(destinationAddress);

            Shipment newShipment = null;

            this.mockShipmentRepo.Setup(m => m.AddShipment(It.IsAny<Shipment>())).Callback<Shipment>(s => newShipment = s);

            //Act

            this.controller.ScheduleShipment(1, 1, 1, 2, 10, false);

            //Assert

            Assert.Equal(45m, newShipment.ShipmentCost);

            Assert.True(newShipment.DiscountApplied);
        }

        [Fact]
        public void ShouldNotScheduleShipmentInvalidInput()
        {
            //Arrange

            this.mockCustomerRepo.Setup(m => m.FindCustomer(1)).Returns((Customer)null);

            //Act

            this.controller.ScheduleShipment(1, 1, 1, 2, 200, true);

            //Assert

            this.mockShipmentRepo.Verify(m => m.AddShipment(It.IsAny<Shipment>()), Times.Never);
        }

        [Fact]
        public void ShouldCalculateShippingMetrics()
        {
            //Arrange

            Shipment shipment1 = new Shipment();
            shipment1.ExpectedPickupDate = DateTime.Now.AddDays(-10);
            shipment1.ExpectedDeliveryDate = DateTime.Now.AddDays(-5);
            shipment1.ActualDeliveryDate = DateTime.Now.AddDays(-6);
            shipment1.Insurance = true;
            shipment1.ShipmentCost = 100;

            Shipment shipment2 = new Shipment();
            shipment2.ExpectedPickupDate = DateTime.Now.AddDays(-15);
            shipment2.ExpectedDeliveryDate = DateTime.Now.AddDays(-10);
            shipment2.ActualDeliveryDate = DateTime.Now.AddDays(-9);
            shipment2.Insurance = false;
            shipment2.ShipmentCost = 45;
            shipment2.DiscountApplied = true;

            Shipment oldShipment = new Shipment();
            oldShipment.ExpectedPickupDate = DateTime.Now.AddMonths(-2);
            oldShipment.ShipmentCost = 500;

            List<Shipment> shipments = new List<Shipment>();
            shipments.Add(shipment1);
            shipments.Add(shipment2);
            shipments.Add(oldShipment);

            this.mockShipmentRepo.Setup(m => m.GetShipments()).Returns(shipments);

            //Act

            ViewResult result = this.controller.CalculateShippingMetrics() as ViewResult;
            ShippingMetrics metrics = result.Model as ShippingMetrics;

            //Assert

            Assert.Equal(145m, metrics.TotalRevenue);

            Assert.Equal(50m, metrics.OnTimePercentage);

            Assert.Equal(50m, metrics.InsurancePercentage);

            Assert.Equal(1, metrics.DiscountsGiven);
        }
    }
}