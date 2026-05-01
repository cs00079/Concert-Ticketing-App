using Microsoft.AspNetCore.Identity;
using SP26ConcertClassLibrarySeets;

namespace SP26ConcertMVCSeets.Data
{
    public class InitialDatabase
    {
        public static void InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database = services.GetRequiredService<ApplicationDbContext>();
            UserManager<AppUser> userManager = services.GetRequiredService<UserManager<AppUser>>();

            if (!database.AppUsers.Any())
            {
                AppUser customer = new AppUser("Test.Customer1@test.com",
                    "Test.Customer1", "Colin", "Seets");
                userManager.CreateAsync(customer).Wait();
            }

            if (!database.Venues.Any())
            {
                Venue venue = new Venue("Venue1", "AddressLine1", null, "Morgantown",
                    "WV", "26000", "USA", VenueType.Indoor, 100);
                database.Venues.Add(venue);
                venue = new Venue("Venue2", "AddressLine1", null, "Tampa",
                    "FL", "27000", "USA", VenueType.Outdoor, 200);
                database.Venues.Add(venue);
                database.SaveChanges();
            }

            if (!database.Genres.Any())
            {
                Genre genre = new Genre("Country");
                database.Genres.Add(genre);
                database.SaveChanges();
            }

            if (!database.Artists.Any())
            {
                Artist artist = new Artist("Taylor", "Swift");
                Genre genre = database.Genres.Where(g => g.GenreName == "Country").First();
                artist.Genres.Add(genre);
                database.Artists.Add(artist);
                artist = new Artist("John", "Smith");
                database.Artists.Add(artist);
                artist = new Artist("Joe", "Doe");
                database.Artists.Add(artist);
                database.SaveChanges();
            }

            if (!database.Events.Any())
            {
                Venue venue = database.Venues.Where(v => v.VenueName == "Venue1").First();
                Event @event = new Event(venue, "Event 1", new DateTime(2026, 05, 05),
                    true, 100);
                Artist artist = database.Artists.First();
                @event.Artists.Add(artist);
                database.Events.Add(@event);
                @event = new Event(venue, "Event 2", new DateTime(2026, 06, 06),
                    false, 0);
                @event.Artists.Add(artist);
                artist = database.Artists.Where(a => a.FirstName == "John" && a.LastName == "Smith").First();
                @event.Artists.Add(artist);
                database.Events.Add(@event);
                database.SaveChanges();
            }

            if (!database.Tickets.Any())
            {
                AppUser customer = database.AppUsers.Where(a => a.Email ==
                    "Test.Customer1@test.com").First();
                Event @event = database.Events.First();
                Ticket ticket = new Ticket(customer, @event, true, 100m);
                database.Tickets.Add(ticket);
                @event = database.Events.Where(e => e.EventName == "Event 2").First();
                ticket = new Ticket(customer, @event, true, 200);
                database.Tickets.Add(ticket);
                database.SaveChanges();
            }
        }
    }
}