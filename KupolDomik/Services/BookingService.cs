using KupolDomik.Data;
using KupolDomik.Models;

namespace KupolDomik.Services;

public class BookingService
{
    private readonly AppDatabase _database;
    private readonly AvailabilityService _availability;

    public BookingService(AppDatabase database, AvailabilityService availability)
    {
        _database = database;
        _availability = availability;
    }

    public async Task<(bool Success, string Error, Booking? Booking)> CreateAsync(
        int userId, int unitId, DateTime checkIn, DateTime checkOut, int guests, decimal totalPrice)
    {
        if (checkOut.Date <= checkIn.Date)
            return (false, "Дата выезда должна быть позже даты заезда", null);

        var available = await _availability.IsAvailableAsync(unitId, checkIn, checkOut);
        if (!available)
            return (false, "На выбранные даты домик уже занят", null);

        var db = await _database.GetConnectionAsync();
        var booking = new Booking
        {
            UserId = userId,
            UnitId = unitId,
            CheckIn = checkIn.Date,
            CheckOut = checkOut.Date,
            Guests = guests,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        await db.InsertAsync(booking);
        return (true, string.Empty, booking);
    }

    public async Task<List<Booking>> GetByUserAsync(int userId)
    {
        var db = await _database.GetConnectionAsync();
        return await db.Table<Booking>()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        var db = await _database.GetConnectionAsync();
        return await db.Table<Booking>()
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task ConfirmAsync(int bookingId)
    {
        var db = await _database.GetConnectionAsync();
        var booking = await db.Table<Booking>().Where(b => b.Id == bookingId).FirstOrDefaultAsync();
        if (booking == null) return;
        booking.Status = BookingStatus.Confirmed;
        await db.UpdateAsync(booking);
    }

    public async Task CancelAsync(int bookingId)
    {
        var db = await _database.GetConnectionAsync();
        var booking = await db.Table<Booking>().Where(b => b.Id == bookingId).FirstOrDefaultAsync();
        if (booking == null) return;
        booking.Status = BookingStatus.Cancelled;
        await db.UpdateAsync(booking);
    }

    /// Client-side cancellation.
    /// Allowed only for Pending or Confirmed bookings, and only up to 2 days before CheckIn.
    public async Task<(bool Success, string Error)> CancelByClientAsync(int bookingId)
    {
        var db = await _database.GetConnectionAsync();
        var booking = await db.Table<Booking>().Where(b => b.Id == bookingId).FirstOrDefaultAsync();
        if (booking == null) return (false, "Бронирование не найдено");

        if (booking.Status == BookingStatus.Cancelled)
            return (false, "Бронирование уже отменено");

        if (booking.Status == BookingStatus.Confirmed)
        {
            var cutoff = booking.CheckIn.Date.AddDays(-2);
            if (DateTime.Today > cutoff)
                return (false, "Отмена возможна не позднее чем за 2 дня до заезда");
        }

        booking.Status = BookingStatus.Cancelled;
        await db.UpdateAsync(booking);
        return (true, string.Empty);
    }
}