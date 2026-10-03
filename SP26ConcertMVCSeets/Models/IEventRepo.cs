using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Models
{
    public interface IEventRepo
    {
        public List<Event> GetAllEvents();
        public int AddEvent(Event @event);

        public Event FindEvent(int eventID);
        public void UpdateEvent (Event @event);

        public void DeleteEvent(int eventID);

    }
}