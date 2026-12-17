using KupolDomik.Data;
using KupolDomik.Models;

namespace KupolDomik.Services;

public class UnitService
{
    private readonly AppDatabase _database;

    public UnitService(AppDatabase database)
    {
        _database = database;
    }

    public async Task<List<GlampingUnit>> GetActiveUnitsAsync()
    {
        var db = await _database.GetConnectionAsync();
        return await db.Table<GlampingUnit>()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Id)
            .ToListAsync();
    }

    public async Task<List<GlampingUnit>> GetAllUnitsAsync()
    {
        var db = await _database.GetConnectionAsync();
        return await db.Table<GlampingUnit>().ToListAsync();
    }

    public async Task<GlampingUnit?> GetUnitAsync(int id)
    {
        var db = await _database.GetConnectionAsync();
        return await db.Table<GlampingUnit>().Where(u => u.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveUnitAsync(GlampingUnit unit)
    {
        var db = await _database.GetConnectionAsync();
        if (unit.Id == 0)
            return await db.InsertAsync(unit);
        return await db.UpdateAsync(unit);
    }

    public async Task<int> DeleteUnitAsync(int id)
    {
        var db = await _database.GetConnectionAsync();
        return await db.DeleteAsync<GlampingUnit>(id);
    }
}