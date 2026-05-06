using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST450FinalReviewClassLibrarySeets
{
    public class Airline
    {
        [Key]

        public int AirlineID { get; set; }
        [Required]
        public string AirlineName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }

        public List<Plane> Planes { get; set; } = new List<Plane>();
        
        public Airline(string name, string email)
        {
            this.AirlineName = name;
            this.EmailAddress = email;
        }

        public Airline()
        {
            
        }

    }
}
