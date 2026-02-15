namespace MeetingRoomBooking.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Color { get; set; } = "#3B82F6";
    public string Amenities { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
