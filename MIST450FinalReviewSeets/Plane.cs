using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalReviewClassLibrarySeets
{
    public class Plane
    {
        [Key]
        public string PlaneID { get; set; }
        [Required]
        public string Model {  get; set; }
        [Required]

        public int Capacity { get; set; }
        
        [Required]
        public Airline Airline { get; set; }

        public List<Flight> Flights { get; set; } = new List<Flight>();

        public Plane(string model, int capacity, Airline airline)
        {
            this.Model = model;
            this.Capacity = capacity;
            Airline = airline;
        }
        public Plane()
        {
            
        }
    }
}
