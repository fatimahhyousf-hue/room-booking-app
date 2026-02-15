using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Horizon", Location = "Floor 1, Wing A", Capacity = 8, Color = "#77BC1F", Amenities = "Projector, Whiteboard, Video Conference", IsActive = true },
            new Room { Id = 2, Name = "Summit", Location = "Floor 1, Wing B", Capacity = 12, Color = "#00A3E0", Amenities = "Projector, Whiteboard, Video Conference, Phone", IsActive = true },
            new Room { Id = 3, Name = "Oasis", Location = "Floor 2, Wing A", Capacity = 4, Color = "#004F71", Amenities = "TV Screen, Whiteboard", IsActive = true },
            new Room { Id = 4, Name = "Pinnacle", Location = "Floor 2, Wing B", Capacity = 20, Color = "#77BC1F", Amenities = "Projector, Whiteboard, Video Conference, Phone, Catering", IsActive = true },
            new Room { Id = 5, Name = "Zen", Location = "Floor 3, Wing A", Capacity = 6, Color = "#00A3E0", Amenities = "TV Screen, Whiteboard, Video Conference", IsActive = true },
            new Room { Id = 6, Name = "Aurora", Location = "Floor 3, Wing B", Capacity = 16, Color = "#004F71", Amenities = "Projector, Whiteboard, Video Conference, Phone", IsActive = true }
        );

        // Seed some sample bookings for today
        var today = DateTime.Today;
        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, Title = "Sprint Planning", RoomId = 1, Organizer = "Ahmed", StartTime = today.AddHours(9), EndTime = today.AddHours(10), CreatedAt = today },
            new Booking { Id = 2, Title = "Design Review", RoomId = 2, Organizer = "Sara", StartTime = today.AddHours(10), EndTime = today.AddHours(11).AddMinutes(30), CreatedAt = today },
            new Booking { Id = 3, Title = "Client Call", RoomId = 3, Organizer = "Omar", StartTime = today.AddHours(13), EndTime = today.AddHours(14), CreatedAt = today },
            new Booking { Id = 4, Title = "Team Standup", RoomId = 1, Organizer = "Fatima", StartTime = today.AddHours(14), EndTime = today.AddHours(14).AddMinutes(30), CreatedAt = today },
            new Booking { Id = 5, Title = "Workshop", RoomId = 4, Organizer = "Ali", StartTime = today.AddHours(11), EndTime = today.AddHours(13), CreatedAt = today },
            new Booking { Id = 6, Title = "1:1 Meeting", RoomId = 5, Organizer = "Nora", StartTime = today.AddHours(15), EndTime = today.AddHours(15).AddMinutes(30), CreatedAt = today }
        );
    }
}
