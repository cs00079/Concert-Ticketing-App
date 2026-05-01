using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class ArtistRepo : IArtistRepo
    {
        private ApplicationDbContext database;
        public ArtistRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public List<Artist> GetAllArtists()
        {
            return this.database.Artists.ToList();
        }
    }
}