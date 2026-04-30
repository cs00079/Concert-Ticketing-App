using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class ArtistRepo : IArtistRepo
    {
        private readonly ApplicationDbContext _context;
        public ArtistRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Artist> GetAllArtists()
        {
            return _context.Artists.ToList();
        }
    }
}