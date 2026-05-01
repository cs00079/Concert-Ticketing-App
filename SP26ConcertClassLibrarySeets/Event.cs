using SP26ConcertClassLibrarySeets;
using SP26ConcertClassLibrarySeets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibrarySeets
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }
        [Required]
        public string EventName { get; set; }
        public DateTime? DateTime { get; set; }
        [Required] //Don't have to add Required bc bool is only either true or false.
        public bool OpenSeatingAvailable { get; set; }
        [Required]
        [DataType(DataType.Currency)] //making it Required isn't necessary yet again bc it is 0.00
        public decimal GeneralAdmissionPrice { get; set; }

        //behind the scenes, this is VenueID
        //everytime we make a foreign key we have to go to the other side and create a list because it is many. 
        [Required]
        public Venue Venue { get; set; } //if we didn't have it as required we could add a question mark next to Venue but it is not needed bc the default value is null due to it being a complex datatype
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
        public List<Artist> Artists { get; set; } = new List<Artist>();

        public Event(Venue venue, string eventName, DateTime? datetime, bool openSeatingAvailable,
            decimal generalAdmissionPrice) //If you think that you will use DateTime most the time, add it in constructor. Otherwsie you can leave it out since it isn't required.
        {
            this.Venue = venue;
            this.EventName = eventName;
            this.DateTime = datetime;
            this.OpenSeatingAvailable = openSeatingAvailable;
            this.GeneralAdmissionPrice = generalAdmissionPrice;
        }

        public Event()
        {
        }
    }
}
