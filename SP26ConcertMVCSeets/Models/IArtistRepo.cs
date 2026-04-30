using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Models
{
    public interface IArtistRepo
    {
        public List<Artist> GetAllArtists();
    }
}