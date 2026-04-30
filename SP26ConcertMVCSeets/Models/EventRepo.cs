using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibrarySeets;
using SP26ConcertMVCSeets.Data;

namespace SP26ConcertMVCSeets.Models
{
    public class EventRepo : IEventRepo
    {
        private readonly ApplicationDbContext _context;

        public EventRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Event> GetAllEvents()
        {
            return _context.Events.ToList();
        }






    }
}
