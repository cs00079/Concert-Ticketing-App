using System.ComponentModel.DataAnnotations;

namespace SP26ConcertMVCSeets.ViewModels
{
    public class EventViewModel
    {
        public int EventID { get; set; }

        [Required]
        public DateTime? DateTime {  get; set; }

        [Required]
        public string EventName { get; set; }

        [Required]
        public bool OpenSeatingAvailable { get; set; }

        [DataType(DataType.Currency)]
        public decimal GeneralAdmissionPrice { get; set; }

        [Required]
        public int VenueID { get; set; }
    }
}
