
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MIST452MidtermExamClassLibrarySeets
{
    public class Reservation
    {
        [Key]
        public int ReservationID { get; set; }

        [Required]
        public AppUser AppUser { get; set; }

        [Required]
        public Hotel Hotel { get; set; }

        [Required]
        public Room Room { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        public bool HasInsurance { get; set; }

        [Required]
        public string Status { get; set; } = "New";

        // Optional review left at checkout
        public Review? Review { get; set; }

        public Reservation(AppUser user, Hotel hotel, Room room,
            DateTime checkInDate, DateTime checkOutDate,
            decimal cost, bool hasInsurance)
        {
            this.AppUser = user;
            this.Hotel = hotel;
            this.Room = room;
            this.CheckInDate = checkInDate;
            this.CheckOutDate = checkOutDate;
            this.Cost = cost;
            this.HasInsurance = hasInsurance;
        }

        public Reservation()
        {
        }
    }
}
