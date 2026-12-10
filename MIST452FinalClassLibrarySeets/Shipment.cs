using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST452FinalClassLibrarySeets
{
    public class Shipment
    {
        [Key]
        public int ShipmentID { get; set; }
        [Required]
        public DateTime ExpectedPickupDate { get; set; }
        [Required]
        public DateTime ExpectedDeliveryDate { get; set; }

        //Actual dates are not required because they are not known until the pickup/delivery happens
        public DateTime? ActualPickupDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        [Required]
        public Status Status { get; set; }
        [Required]
        public decimal Weight { get; set; }
        [Required]
        public bool Insurance { get; set; } = false;
        public decimal ShipmentCost { get; set; }

        //Saved so the report can count how many discounts were given
        public bool DiscountApplied { get; set; } = false;
        [Required]
        public Customer Customer { get; set; }
        [Required]
        public Recipient Recipient { get; set; }
        [Required]
        public Address OriginAddress { get; set; }
        [Required]
        public Address DestinationAddress { get; set; }

        public Shipment(Address originaddress, Address destinationaddress, Customer customer, Recipient recipient, DateTime expectedpickupdate, DateTime expecteddeliverydate, Status status, decimal weight, bool insurance)
        {
            this.OriginAddress = originaddress;
            this.DestinationAddress = destinationaddress;
            this.Customer = customer;
            this.Recipient = recipient;
            this.ExpectedPickupDate = expectedpickupdate;
            this.ExpectedDeliveryDate = expecteddeliverydate;
            this.Status = status;
            this.Weight = weight;
            this.Insurance = insurance;
        }

        public Shipment()
        {

        }
    }

    public enum Status
    {
        OrderConfirmed,
        Shipped,
        InTransit,
        OutForDelivery,
        Delivered,
        Lost
    }
}