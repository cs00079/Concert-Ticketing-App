using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibrarySeets
{
    public class Artist
    {
        [Key]
        public int ArtistID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; } 

        public string FullName { get; set; }

        public string FullName
        {
            get
            {
                return this.FullName + " " + this.LastName;

            }
        }

        public List<Ticket> Tickets { get; set; } ) new List<Ticket>();
        Public List<Artist> Artists { get } 

            public Artist(string first, string last)
            this.FirstName = First
            this.LastName = LastName

        
    }
}
