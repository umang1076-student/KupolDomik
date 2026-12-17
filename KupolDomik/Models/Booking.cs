using SQLite;

namespace KupolDomik.Models;

[Table("bookings")]
public class Booking
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed]
    public int UnitId { get; set; }

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int Guests { get; set; } = 1;

    public decimal TotalPrice { get; set; }
}