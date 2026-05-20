using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<EventActivity> EventActivities => Set<EventActivity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<EventActivity>()
            .HasKey(ea => new { ea.EventId, ea.ActivityId });

        builder.Entity<EventActivity>()
            .HasOne(ea => ea.Event)
            .WithMany(e => e.EventActivities)
            .HasForeignKey(ea => ea.EventId);

        builder.Entity<EventActivity>()
            .HasOne(ea => ea.Activity)
            .WithMany(a => a.EventActivities)
            .HasForeignKey(ea => ea.ActivityId);

        builder.Entity<Event>()
            .HasOne(e => e.Venue)
            .WithMany(v => v.Events)
            .HasForeignKey(e => e.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Registration>()
            .HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId);

        builder.Entity<Registration>()
            .HasOne(r => r.Participant)
            .WithMany(p => p.Registrations)
            .HasForeignKey(r => r.ParticipantId);
    }
}
