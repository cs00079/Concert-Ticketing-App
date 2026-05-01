using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;
using System.CodeDom;



namespace SP26ConcertMVCSeets.Models
{
    public class GenreRepo : IGenreRepo
    {
        private ApplicationDbContext database;

        public GenreRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public List<Genre> GetAllGenres()
        {
            return this.database.Genres.ToList();
        }
    }
}
