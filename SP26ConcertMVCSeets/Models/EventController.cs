

using Microsoft.CodeAnalysis.CSharp.Syntax;
using SP26ConcertClassLibrarySeets;

public IActionResult SearchEvent(SearchEventViewModel viewModel)
{
    //Collect inputs
    List<Event> events = This.iEventRepo.GetAllEvents();

    //Filter events that match inputs
    if (viewModel.DateTime != null)
    {
        events = events.Where(e => e.DateTime != null).ToList();
        events = events.Where(e => e.DateTime.Value.Date ==
        viewModel.DateTime.Value.Date).ToList();

    }

    if(!string.IsNullOrEmpty(viewModel.EventName))
    {
        events = events.Where(e => e, EventName.ToLower().Contains
            (viewModel.EventName.ToLower(), Trim()).ToList);


        if (viewModel.AritstID != null
            )

            events = events.Where(e => e.Artists.Any(e
                )
            )

                List<Event> events = new List<Event>

            Event @event = new Event(Venue, "NewEvent", null, null, true, 100);
            @event.Artist.Add(new Artist("Colin", "Seets")
            colin.ArtistID = 1;
            @event.Artists.Add(colin);

            events.Add(@event);





            Event @event = new Event(Venue, "NewEvent", null, null, true, 100);
            colin = new Artist("Joe", "Smits");
            colin.ArtistID = 2;
            @event.Artists.Add(colin);

            events.Add(@event);


    }
}