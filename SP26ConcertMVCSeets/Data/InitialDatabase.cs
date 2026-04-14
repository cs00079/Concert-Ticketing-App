using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Data
{
    public class InitialDatabase
    {
        //Scope
        public void InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database = 
                services.GetRequiredService<ApplicationDbContext>();
            //Venue
            //Method Signature
            //Name, Number and Order of Parameters
            //Method Overloading

            //Declaration -> Venue Seets
            //Instantiation

            if (!database.Venues.Any()) {
                Venue venue = new Venue("Venue1", "AddressLine1", null, "Morgantown", "WV",
                    "26505", "USA", VenueType.Indoor, 100);
                database.Venues.Add(venue);

                venue = new Venue("Venue2", "AddressLine1", null, "Charlotte", "NC",
                    "28027", "USA", VenueType.Outdoor, 200);

                database.SaveChanges();
            }

            if(!database.Events.Any()) 
            {
                //LINQ = Language Integrated Query
                Venue venue = database.Venues.Where(v => v.VenueName == "Venue1").First();
                Event @event = new Event();

            

            }



        }
    }
}
