using SP26ConcertClassLibrarySeets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibrarySeets
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required]
        public DateTime? Date { get; set; }
        [Required]
        public string EventName { get; set; }
        [Required]
        public bool OpenSeating { get; set; }


        [DataType(DataType.Currency)]
        public decimal GeneralAdmissionPrice { get; set; }

        //Behind the scenes , this will be VenueID

        //sometimes you will have a 0 to 1 relationship between two classes. In this case, an event may or may not have a venue. This is because some events may be virtual and do not require a physical location. In this case, the VenueID property can be nullable to allow for events that do not have a venue.
        //here is the object for reference to a fk relationship

        [Required]
        public Venue Venue { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
        public List<Artist> Artists { get; set; } = new List<Artist>();
        public Event(Venue venue, string eventName, DateTime? date, bool openSeating, decimal generalAdmissionPrice)
        {
            this.Venue = venue;
            this.EventName = eventName;
            this.Date = date;
            this.OpenSeating = openSeating;
            this.GeneralAdmissionPrice = generalAdmissionPrice;

        }
        //connect venue to event with a foreign key relationship
        //VenueID goes into Event


        public Event()
        {
        }
    }
}
