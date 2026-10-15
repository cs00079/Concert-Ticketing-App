using System.ComponentModel.DataAnnotations;

namespace MIST452MidtermExamClassLibrarySeets
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string RoomType { get; set; } 
        [Required]
        [DataType(DataType.Currency)]
        public decimal PricePerNight { get; set; }

        [Required]
        public Hotel Hotel { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        public Room(Hotel hotel, string roomNumber, string roomType, decimal pricePerNight)
        {
            this.Hotel = hotel;
            this.RoomNumber = roomNumber;
            this.RoomType = roomType;
            this.PricePerNight = pricePerNight;
        }

        public Room()
        {
        }
    }
}
