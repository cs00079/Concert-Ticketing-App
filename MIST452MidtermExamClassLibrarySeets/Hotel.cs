using System.ComponentModel.DataAnnotations;

namespace MIST452MidtermExamClassLibrarySeets
{
    public class Hotel
    {
        [Key]
        public int HotelID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        public string? Amenities { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        public Hotel(string name, string address, string? amenities)
        {
            this.Name = name;
            this.Address = address;
            this.Amenities = amenities;
        }

        public Hotel()
        {
        }
    }
}
