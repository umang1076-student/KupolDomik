using KupolDomik.Data;
using KupolDomik.Models;

namespace KupolDomik.Services;

public class AvailabilityService
{
    private readonly AppDatabase _database;

    public AvailabilityService(AppDatabase database)
    {
        _database = database;
    }

    public async Task<bool> IsAvailableAsync(int unitId, DateTime checkIn, DateTime checkOut)
    {
        var db = await _database.GetConnectionAsync();
        var day = checkIn.Date;
        while (day < checkOut.Date)
        {
            var row = await db.Table<AvailabilityDay>()
                .Where(a => a.UnitId == unitId && a.Date == day)
                .FirstOrDefaultAsync();
            if (row != null && !row.IsAvailable)
                return false;
            day = day.AddDays(1);
        }
        return true;
    }

    public async Task SetAvailabilityAsync(int unitId, DateTime date, bool isAvailable)
    {
        var db = await _database.GetConnectionAsync();
        var d = date.Date;
        var row = await db.Table<AvailabilityDay>()
            .Where(a => a.UnitId == unitId && a.Date == d)
            .FirstOrDefaultAsync();

        if (row == null)
        {
            await db.InsertAsync(new AvailabilityDay
            {
                UnitId = unitId,
                Date = d,
                IsAvailable = isAvailable
            });
        }
        else
        {
            row.IsAvailable = isAvailable;
            await db.UpdateAsync(row);
        }
    }

    public async Task<bool> IsDateAvailableAsync(int unitId, DateTime date)
    {
        var db = await _database.GetConnectionAsync();
        var d = date.Date;
        var row = await db.Table<AvailabilityDay>()
            .Where(a => a.UnitId == unitId && a.Date == d)
            .FirstOrDefaultAsync();
        return row == null || row.IsAvailable;
    }

    public async Task ToggleAsync(int unitId, DateTime date)
    {
        var current = await IsDateAvailableAsync(unitId, date);
        await SetAvailabilityAsync(unitId, date, !current);
    }
}