using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Models
{
    public interface IEventRepo
    {
        public List<Event> GetAllEvents();
    }
}