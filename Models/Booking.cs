namespace MeetingRoomBooking.Models;

public class Booking
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string Organizer { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
