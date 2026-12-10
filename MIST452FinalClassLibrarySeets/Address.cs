using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST452FinalClassLibrarySeets
{
    public class Address
    {
        [Key]
        public int AddressID { get; set; }
        [Required]
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string State { get; set; }
        [Required]
        [DataType(DataType.PostalCode)]
        public string PostalCode { get; set; }
        [Required]
        public string Country { get; set; }

        public Address(string addressline1, string city, string state, string postalcode, string country)
        {
            this.AddressLine1 = addressline1;
            this.City = city;
            this.State = state;
            this.PostalCode = postalcode;
            this.Country = country;
        }

        public Address()
        {

        }
    }
}