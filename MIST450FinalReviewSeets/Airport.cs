using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalReviewClassLibrarySeets
{
    public class Airport
    {
        [Key]
        public int AirportId { get; set; }

        [Required]

        public string AirportCode { get; set; }

        [Required]
        public string AirportName { get; set; }

        public List<Flight> DepartingFlights { get; set; } = new List<Flight>();

        public List<Flight> ArrivingFlights { get; set; } = new List<Flight>();
        public Airport(string code, string name)
        {
            this.AirportCode=code;
            this.AirportName=name;
        
        }

        public Airport()
        {
            
        }
    }
}
