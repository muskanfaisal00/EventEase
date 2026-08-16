using EventEase.Models;

namespace EventEase.Data;

public static class EventData
{
    public static List<EventItem> Events = new()
    {
        new EventItem
        {
            Id = 1,
            Title = "Tech Conference 2026",
            Category = "Technology",
            Date = "20 August 2026",
            Location = "Lahore",
            Description = "A conference for technology enthusiasts and students."
        },

        new EventItem
        {
            Id = 2,
            Title = "Music Festival",
            Category = "Music",
            Date = "25 August 2026",
            Location = "Islamabad",
            Description = "Enjoy live music and an exciting atmosphere."
        },

        new EventItem
        {
            Id = 3,
            Title = "Art Exhibition",
            Category = "Art",
            Date = "30 August 2026",
            Location = "Karachi",
            Description = "Explore creative artwork from talented artists."
        }
    };
}