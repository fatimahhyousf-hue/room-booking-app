using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Data;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Services;

public class BookingService
{
    private readonly AppDbContext _db;

    public BookingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Booking>> GetAllBookingsAsync()
    {
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .OrderByDescending(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsForDateAsync(DateTime date)
    {
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.StartTime.Date == date.Date)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsForWeekAsync(DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(7);
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.StartTime >= weekStart && b.StartTime < weekEnd)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsForMonthAsync(int year, int month)
    {
        var monthStart = new DateTime(year, month, 1);
        var monthEnd = monthStart.AddMonths(1);
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.StartTime >= monthStart && b.StartTime < monthEnd)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsForRoomAsync(int roomId, DateTime date)
    {
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.RoomId == roomId && b.StartTime.Date == date.Date)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        var query = _db.Bookings.Where(b =>
            b.RoomId == roomId &&
            b.StartTime < end &&
            b.EndTime > start);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsRoomOccupiedAsync(int roomId)
    {
        var now = DateTime.Now;
        return await _db.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            b.StartTime <= now &&
            b.EndTime > now);
    }

    public async Task<Booking?> GetCurrentBookingForRoomAsync(int roomId)
    {
        var now = DateTime.Now;
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b =>
                b.RoomId == roomId &&
                b.StartTime <= now &&
                b.EndTime > now);
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        booking.CreatedAt = DateTime.Now;
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        // Reload with room
        return (await _db.Bookings.Include(b => b.Room).FirstOrDefaultAsync(b => b.Id == booking.Id))!;
    }

    public async Task UpdateBookingAsync(Booking booking)
    {
        var existing = await _db.Bookings.FindAsync(booking.Id);
        if (existing != null)
        {
            _db.Entry(existing).CurrentValues.SetValues(booking);
            await _db.SaveChangesAsync();
        }
    }

    public async Task DeleteBookingAsync(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking != null)
        {
            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();
        }
    }
}
