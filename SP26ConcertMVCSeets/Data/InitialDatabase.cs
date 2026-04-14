using Microsoft.AspNetCore.Identity;
using SP26ConcertClassLibrarySeets;
using static System.Net.Mime.MediaTypeNames;

namespace SP26ConcertMVCSeets.Data
{
    public class InitialDatabase
    {
        //Scope
        public static void InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database = 
                services.GetRequiredService<ApplicationDbContext>();
            UserManager<AppUser> userManager = 
                services.GetRequiredService<UserManager<AppUser>>();
            //Venue
            //Method Signature
            //Name, Number and Order of Parameters
            //Method Overloading

            //Declaration -> Venue Seets
            //Instantiation

            if (!database.AppUsers.Any())
            {
                AppUser customer = new AppUser("Test.Customer1@test.com", "Test.Customer1", "Colin", "Seets");
                userManager.CreateAsync(customer).Wait();
            }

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
                Event @event = new Event(venue, "Event1", new DateTime(2026,05,05), 
                    true,100m);
                database.Events.Add(@event);

                @event = new Event(venue, "Event2", new DateTime(2026, 06, 06),
                    false, 0);
                database.Events.Add(@event);

                database.SaveChanges() ;

            }

            if (!database.Tickets.Any())
            {
                AppUser customer = database.AppUsers.Where(a => a.Email ==
                    "Test.Customer1@test.com").First();
                Event @event = database.Events.First();

                
                Ticket ticket = new Ticket(customer,@event,true,100);
                database.Tickets.Add(ticket);

                @event = database.Events.Where(e => e.EventName == "Event2").First();

                ticket = new Ticket(customer, @event, true, 200);
                database.Tickets.Add(ticket);




                database.SaveChanges();
            }


        }
    }
}
