using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalReviewClassLibrarySeets
{
    public class Flight
    {
        [Key]
        public int FlightID { get; set; }
        [Required]
        public DateTime Departure { get; set; }
        [Required]
        public DateTime Arrival { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public Plane Plane { get; set; }

        [Required]

        public Airport SourceAirport { get; set; }

        [Required]
        public Airport DestinationAirport {get; set; }

        public Flight(DateTime departure, DateTime arrival, decimal price, Plane plane, Airport sourceAirport, Airport destinationAirport

            )
        {
            this.Departure = departure;
            this.Arrival = arrival;
            this.Price = price;
            this.Plane = plane;
            this.SourceAirport = sourceAirport;
            this.DestinationAirport = destinationAirport;
        }

        public Flight()
        {
        }
    }
}