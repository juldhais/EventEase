using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Event> _events;

    public EventService()
    {
        // Initialize with mock data
        _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Name = "Tech Innovation Summit 2024",
                Description = "Join industry leaders for a day of innovation, networking, and insight into the latest technology trends.",
                Date = DateTime.Now.AddDays(30),
                Location = "San Francisco Convention Center, CA",
                Category = "Technology",
                Capacity = 500,
                RegisteredAttendees = 342,
                ImageUrl = "https://via.placeholder.com/300x200/0066cc/ffffff?text=Tech+Summit"
            },
            new Event
            {
                Id = 2,
                Name = "Annual Marketing Conference",
                Description = "Discover cutting-edge marketing strategies and connect with top professionals in the field.",
                Date = DateTime.Now.AddDays(45),
                Location = "New York Marriott, NY",
                Category = "Business",
                Capacity = 300,
                RegisteredAttendees = 156,
                ImageUrl = "https://via.placeholder.com/300x200/00cc66/ffffff?text=Marketing+Conf"
            },
            new Event
            {
                Id = 3,
                Name = "Developer Workshop: Cloud Architecture",
                Description = "Hands-on workshop covering modern cloud architecture patterns and best practices.",
                Date = DateTime.Now.AddDays(15),
                Location = "Online Virtual Event",
                Category = "Technology",
                Capacity = 200,
                RegisteredAttendees = 187,
                ImageUrl = "https://via.placeholder.com/300x200/cc6600/ffffff?text=Cloud+Workshop"
            },
            new Event
            {
                Id = 4,
                Name = "Corporate Team Building Retreat",
                Description = "Strengthen your team with outdoor activities, workshops, and team-building exercises.",
                Date = DateTime.Now.AddDays(60),
                Location = "Lake Tahoe Resort, CA",
                Category = "Corporate",
                Capacity = 100,
                RegisteredAttendees = 45,
                ImageUrl = "https://via.placeholder.com/300x200/cc0066/ffffff?text=Team+Building"
            },
            new Event
            {
                Id = 5,
                Name = "AI & Machine Learning Expo",
                Description = "Explore the future of AI and machine learning with demos, talks, and networking.",
                Date = DateTime.Now.AddDays(20),
                Location = "Austin Convention Center, TX",
                Category = "Technology",
                Capacity = 600,
                RegisteredAttendees = 423,
                ImageUrl = "https://via.placeholder.com/300x200/6600cc/ffffff?text=AI+Expo"
            },
            new Event
            {
                Id = 6,
                Name = "Holiday Gala & Networking",
                Description = "Celebrate the season with colleagues and industry peers at our annual holiday gala.",
                Date = DateTime.Now.AddDays(90),
                Location = "Chicago Hilton, IL",
                Category = "Social",
                Capacity = 250,
                RegisteredAttendees = 89,
                ImageUrl = "https://via.placeholder.com/300x200/cc00cc/ffffff?text=Holiday+Gala"
            }
        };
    }

    public Task<List<Event>> GetAllEventsAsync()
    {
        return Task.FromResult(_events.OrderBy(e => e.Date).ToList());
    }

    public Task<Event?> GetEventByIdAsync(int id)
    {
        return Task.FromResult(_events.FirstOrDefault(e => e.Id == id));
    }

    public Task<List<Event>> GetEventsByCategoryAsync(string category)
    {
        return Task.FromResult(_events.Where(e => e.Category == category).OrderBy(e => e.Date).ToList());
    }

    public Task<bool> RegisterForEventAsync(int eventId, int numberOfTickets)
    {
        var eventItem = _events.FirstOrDefault(e => e.Id == eventId);
        if (eventItem == null || eventItem.AvailableSpots < numberOfTickets)
        {
            return Task.FromResult(false);
        }

        eventItem.RegisteredAttendees += numberOfTickets;
        return Task.FromResult(true);
    }
}
