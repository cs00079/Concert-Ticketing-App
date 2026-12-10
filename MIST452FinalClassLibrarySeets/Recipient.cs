using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST452FinalClassLibrarySeets
{
    public class Recipient
    {
        [Key]
        public int RecipientID { get; set; }
        [Required]
        public string RecipientFirstName { get; set; }
        [Required]
        public string RecipientLastName { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public List<Shipment> Shipments { get; set; } = new List<Shipment>();

        public Recipient(string recipientfirstname, string recipientlastname, string email)
        {
            this.RecipientFirstName = recipientfirstname;
            this.RecipientLastName = recipientlastname;
            this.Email = email;
        }

        public Recipient()
        {

        }
    }
}