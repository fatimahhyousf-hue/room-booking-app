using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Data;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Services;

public class RoomService
{
    private readonly AppDbContext _db;

    public RoomService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Room>> GetAllRoomsAsync()
    {
        return await _db.Rooms.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
    }

    public async Task<List<Room>> GetActiveRoomsAsync()
    {
        return await _db.Rooms.AsNoTracking().Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync();
    }

    public async Task<Room?> GetRoomByIdAsync(int id)
    {
        return await _db.Rooms.FindAsync(id);
    }

    public async Task AddRoomAsync(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateRoomAsync(Room room)
    {
        var existing = await _db.Rooms.FindAsync(room.Id);
        if (existing != null)
        {
            _db.Entry(existing).CurrentValues.SetValues(room);
            await _db.SaveChangesAsync();
        }
    }

    public async Task DeleteRoomAsync(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room != null)
        {
            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();
        }
    }
}
