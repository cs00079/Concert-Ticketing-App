using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class EventRepo : IEventRepo

    {
        private ApplicationDBContext database;
        
        public EventRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public 
        
        public List<Event> GetAllEvents()
        {
            return database.Events.ToList();
        }
    }
}
