using System.ComponentModel.DataAnnotations;

namespace SP26ConcertClassLibrarySeets
{
    public class Artist
    {


        [Key]
        public int ArtistId { get; set; }



        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }


        public string FullName
        {
            get
            {
                return this.FirstName + " " + this.LastName;
            }
        }
        //navigation property for the events that the artist is performing at.
        public List<Event> Events { get; set; } = new List<Event>();

        public List<Genre> Genres { get; set; } = new List<Genre>();

        public Artist(string firstName, string lastName)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
        }
        public Artist()
        {

        }
    }
}
