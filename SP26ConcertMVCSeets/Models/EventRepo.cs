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
            return _context.Events.Include(e => e.Artists).
                ThenInclude(a => a.Genres).
                Include(e => e.Venue).
                ToList();
        }

        public int AddEvent(Event @event)
        {
            _context.Events.Add(@event);
            _context.SaveChanges();
            return @event.EventID;
        }
        public Event FindEvent(int eventID)
        {
            return _context.Events.Include(e => e.Venue).Include(e => e.Artists).Where(e => e.EventID == eventID).FirstOrDefault();

        }
        public void UpdateEvent(Event @event)
        {
            _context.Events.Update(@event);
            _context.SaveChanges();
        }

        public void DeleteEvent(int eventID)
        {
            var pulledEvent = _context.Events.Find(eventID);
            _context.Events.Remove(pulledEvent);
            _context.SaveChanges();
        }

    }

}