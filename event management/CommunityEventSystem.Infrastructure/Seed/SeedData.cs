using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Infrastructure.Identity;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        var roles = new[] { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if (!await userManager.Users.AnyAsync())
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin@community.com",
                Email = "admin@community.com",
                FullName = "System Admin",
                EmailConfirmed = true
            };

            await userManager.CreateAsync(adminUser, "Admin@12345");
            await userManager.AddToRoleAsync(adminUser, "Admin");

            var standardUser = new ApplicationUser
            {
                UserName = "user@community.com",
                Email = "user@community.com",
                FullName = "Community Member",
                EmailConfirmed = true
            };

            await userManager.CreateAsync(standardUser, "User@12345");
            await userManager.AddToRoleAsync(standardUser, "User");
        }

        if (!await context.Venues.AnyAsync())
        {
            var venues = new List<Venue>
            {
                new() { VenueName = "City Hall Auditorium", Address = "123 Main Street", Capacity = 400, Description = "Central venue for civic events." },
                new() { VenueName = "Riverside Park", Address = "456 River Road", Capacity = 800, Description = "Outdoor park for festivals and community gatherings." }
            };
            await context.Venues.AddRangeAsync(venues);
            await context.SaveChangesAsync();
        }

        if (!await context.Activities.AnyAsync())
        {
            var activities = new List<Activity>
            {
                new() { ActivityName = "Workshop", Description = "Hands-on learning session", Duration = 90 },
                new() { ActivityName = "Networking", Description = "Meet and greet", Duration = 60 },
                new() { ActivityName = "Keynote", Description = "Main speaker session", Duration = 45 }
            };
            await context.Activities.AddRangeAsync(activities);
            await context.SaveChangesAsync();
        }

        if (!await context.Participants.AnyAsync())
        {
            var participants = new List<Participant>
            {
                new() { FullName = "Alex Morgan", Email = "alex@example.com", Phone = "555-0101", Address = "101 Maple Ave" },
                new() { FullName = "Taylor Reed", Email = "taylor@example.com", Phone = "555-0102", Address = "202 Oak St" }
            };
            await context.Participants.AddRangeAsync(participants);
            await context.SaveChangesAsync();
        }

        if (!await context.Events.AnyAsync())
        {
            var venue = await context.Venues.FirstAsync();
            var events = new List<Event>
            {
                new()
                {
                    Title = "Community Leadership Summit",
                    Description = "A summit for local leaders and organizers.",
                    EventDate = DateTime.UtcNow.Date.AddDays(7),
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(12, 30, 0),
                    Category = "Leadership",
                    BannerImage = "/images/event-1.jpg",
                    VenueId = venue.VenueId,
                    MaxParticipants = 200,
                    Status = "Open",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Title = "Neighborhood Cleanup Day",
                    Description = "Join us for a city-wide cleanup drive.",
                    EventDate = DateTime.UtcNow.Date.AddDays(14),
                    StartTime = new TimeSpan(8, 30, 0),
                    EndTime = new TimeSpan(11, 0, 0),
                    Category = "Volunteer",
                    BannerImage = "/images/event-2.jpg",
                    VenueId = venue.VenueId,
                    MaxParticipants = 300,
                    Status = "Open",
                    CreatedAt = DateTime.UtcNow
                }
            };
            await context.Events.AddRangeAsync(events);
            await context.SaveChangesAsync();
        }

        if (!await context.EventActivities.AnyAsync())
        {
            var firstEvent = await context.Events.FirstAsync();
            var firstActivity = await context.Activities.FirstAsync();
            var secondActivity = await context.Activities.Skip(1).FirstAsync();

            await context.EventActivities.AddRangeAsync(new EventActivity { EventId = firstEvent.EventId, ActivityId = firstActivity.ActivityId },
                new EventActivity { EventId = firstEvent.EventId, ActivityId = secondActivity.ActivityId });
            await context.SaveChangesAsync();
        }
    }
}
