using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibrarySeets
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required]
        public string VenueName { get; set; }

        [Required]
        public string AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        [DataType(DataType.PostalCode)]
        public string ZipCode { get; set; }

        [Required]
        public string Country { get; set; }

        //MANY = LIST

        public List<Event> Events { get; set; } = new List<Event>();

        //LIST = NULL or EMPTY

        public VenueType VenueType { get; set; }

        public int Capacity { get; set; }

        public string AddressFriendlyName
        {
            get
            {
                return AddressLine1 + " " + AddressLine2 + " " + City + " " + State + ", " + ZipCode + " " + Country;
            }
        }

        public Venue(string venueName, string addressLine1, string? addressLine2, string city, string state, string zipCode, string country, VenueType venueType, int capacity)
        {
            VenueName = venueName;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            City = city;
            State = state;
            ZipCode = zipCode;
            Country = country;
            VenueType = venueType;
            Capacity = capacity;
        }
    }

    public enum VenueType
    {
        Indoor,
        Outdoor
    }
}