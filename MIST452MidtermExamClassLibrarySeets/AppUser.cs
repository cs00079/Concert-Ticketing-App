using System.ComponentModel.DataAnnotations;

namespace MIST452MidtermExamClassLibrarySeets
{
    public class AppUser
    {
        [Key]
        public int AppUserID { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }

        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        public AppUser(string firstName, string lastName, string email)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
        }

        public AppUser()
        {
        }
    }
}
