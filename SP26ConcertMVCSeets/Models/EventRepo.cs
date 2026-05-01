using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class EventRepo : IEventRepo
    {
        private ApplicationDbContext database;

        public EventRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        List<Event> IEventRepo.GetAllEvents()
        {
            return database.Events
                .Include(e => e.Artists)
                .ThenInclude(a => a.Genres)
                .Include(e => e.Venue)
                .ToList();
        }
    }
}