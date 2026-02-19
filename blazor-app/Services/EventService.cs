// Services/EventService.cs - Service for event data management
using blazor_app.Models;

namespace blazor_app.Services;

public class EventService
{
    private List<Event> _events = new();
    private bool _isInitialized = false;

    public async Task<List<Event>> GetEventsAsync()
    {
        if (!_isInitialized)
        {
            await InitializeMockData();
        }
        return _events.Where(e => e.IsActive).ToList();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        if (!_isInitialized)
        {
            await InitializeMockData();
        }
        return _events.FirstOrDefault(e => e.Id == id);
    }

    public async Task<bool> RegisterForEventAsync(int eventId, User user)
    {
        var evt = await GetEventByIdAsync(eventId);
        if (evt == null) return false;

        if (evt.Registrations.Count >= evt.Capacity)
            return false;

        if (evt.Registrations.Any(r => r.UserEmail.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            return false;

        evt.Registrations.Add(new Registration
        {
            Id = evt.Registrations.Count + 1,
            EventId = eventId,
            UserName = user.Name,
            UserEmail = user.Email,
            RegistrationDate = DateTime.Now
        });

        return true;
    }

    public async Task<List<Registration>> GetAttendanceForEventAsync(int eventId)
    {
        var evt = await GetEventByIdAsync(eventId);
        return evt?.Registrations ?? new List<Registration>();
    }

    public async Task<bool> MarkAttendanceAsync(int eventId, string userEmail, bool attended)
    {
        var evt = await GetEventByIdAsync(eventId);
        if (evt == null) return false;

        var registration = evt.Registrations.FirstOrDefault(r =>
            r.UserEmail.Equals(userEmail, StringComparison.OrdinalIgnoreCase));

        if (registration == null) return false;

        registration.IsAttended = attended;
        return true;
    }

    private Task InitializeMockData()
    {
        _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Name = "Tech Conference 2025",
                Date = new DateTime(2025, 6, 15, 9, 0, 0),
                Location = "Convention Center, San Francisco",
                Description = "Annual technology conference featuring latest innovations in AI, cloud computing, and software development.",
                Capacity = 500,
                ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=400"
            },
            new Event
            {
                Id = 2,
                Name = "Product Launch Party",
                Date = new DateTime(2025, 7, 20, 18, 30, 0),
                Location = "Rooftop Terrace, New York",
                Description = "Celebrate our new product line with food, drinks and networking opportunities.",
                Capacity = 150,
                ImageUrl = "https://images.unsplash.com/photo-1511578314322-379afb476865?w=400"
            },
            new Event
            {
                Id = 3,
                Name = "Workshop: Blazor Development",
                Date = new DateTime(2025, 9, 10, 10, 0, 0),
                Location = "Virtual Event",
                Description = "Hands-on workshop for building modern web apps with Blazor and .NET 10.",
                Capacity = 50,
                ImageUrl = "https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?w=400"
            },
            new Event
            {
                Id = 4,
                Name = "Networking Mixer",
                Date = new DateTime(2025, 8, 5, 17, 0, 0),
                Location = "Grand Hotel, Chicago",
                Description = "Connect with industry professionals and expand your network.",
                Capacity = 200,
                ImageUrl = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?w=400"
            }
        };
        _isInitialized = true;
        return Task.CompletedTask;
    }
}
