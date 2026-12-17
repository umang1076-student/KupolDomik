using SQLite;

namespace KupolDomik.Models;

[Table("availability")]
public class AvailabilityDay
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UnitId { get; set; }

    public DateTime Date { get; set; }

    public bool IsAvailable { get; set; } = true;
}