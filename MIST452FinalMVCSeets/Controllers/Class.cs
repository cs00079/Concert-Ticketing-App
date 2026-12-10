using Microsoft.AspNetCore.Mvc;
using MIST452FinalClassLibrarySeets;
using MIST452FinalMVCSeets.Models;

namespace MIST452FinalMVCSeets.Controllers
{
    public class ShipmentController : Controller
    {
        private ICustomerRepo iCustomerRepo;
        private IRecipientRepo iRecipientRepo;
        private IAddressRepo iAddressRepo;
        private IShipmentRepo iShipmentRepo;

        public ShipmentController(ICustomerRepo customerRepo, IRecipientRepo recipientRepo, IAddressRepo addressRepo, IShipmentRepo shipmentRepo)
        {
            this.iCustomerRepo = customerRepo;
            this.iRecipientRepo = recipientRepo;
            this.iAddressRepo = addressRepo;
            this.iShipmentRepo = shipmentRepo;
        }

        [HttpPost]
        public IActionResult ScheduleShipment(int customerID, int recipientID, int originAddressID, int destinationAddressID, decimal weight, bool insurance)
        {
            Customer customer = this.iCustomerRepo.FindCustomer(customerID);

            Recipient recipient = this.iRecipientRepo.FindRecipient(recipientID);

            Address originAddress = this.iAddressRepo.FindAddress(originAddressID);

            Address destinationAddress = this.iAddressRepo.FindAddress(destinationAddressID);

            if (customer == null || recipient == null || originAddress == null || destinationAddress == null)
            {
                return View();
            }

            Shipment shipment = new Shipment(originAddress, destinationAddress, customer, recipient, DateTime.Now, DateTime.Now.AddDays(3), Status.OrderConfirmed, weight, insurance);

            decimal shipmentCost;

            if (originAddress.State == destinationAddress.State)
            {
                shipmentCost = 25;
            }
            else
            {
                shipmentCost = 50;
            }

            if (shipment.Weight > 150)
            {
                shipmentCost += 50;
            }

            if (shipment.Insurance)
            {
                shipmentCost += shipmentCost * .10m;
            }

            bool returningCustomer = customer.Shipments.Any(s => s.ExpectedPickupDate >= DateTime.Now.AddDays(-7));

            if (returningCustomer)
            {
                shipmentCost -= 5;
                shipment.DiscountApplied = true;
            }

            shipment.ShipmentCost = shipmentCost;

            this.iShipmentRepo.AddShipment(shipment);

            return View(shipment);
        }

        public IActionResult CalculateShippingMetrics()
        {
            List<Shipment> shipments = this.iShipmentRepo.GetShipments();

            shipments = shipments.Where(s => s.ExpectedPickupDate >= DateTime.Now.AddMonths(-1) && s.ExpectedPickupDate <= DateTime.Now).ToList();

            ShippingMetrics metrics = new ShippingMetrics();

            metrics.TotalRevenue = shipments.Sum(s => s.ShipmentCost);

            List<Shipment> deliveredShipments = shipments.Where(s => s.ActualDeliveryDate != null).ToList();

            if (deliveredShipments.Count > 0)
            {
                metrics.OnTimePercentage = (decimal)deliveredShipments.Count(s => s.ActualDeliveryDate.Value.Date <= s.ExpectedDeliveryDate.Date) / deliveredShipments.Count * 100;
            }

            if (shipments.Count > 0)
            {
                metrics.InsurancePercentage = (decimal)shipments.Count(s => s.Insurance) / shipments.Count * 100;
            }

            metrics.DiscountsGiven = shipments.Count(s => s.DiscountApplied);

            return View(metrics);
        }
    }
}