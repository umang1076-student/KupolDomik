using KupolDomik.Models;
using KupolDomik.Services;
using SQLite;

namespace KupolDomik.Data;

public class AppDatabase
{
    private SQLiteAsyncConnection? _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null)
            return _connection;

        await _initLock.WaitAsync();
        try
        {
            if (_connection != null)
                return _connection;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "kupoldomik.db3");
            var conn = new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);

            await conn.CreateTableAsync<User>();
            await conn.CreateTableAsync<GlampingUnit>();
            await conn.CreateTableAsync<Booking>();
            await conn.CreateTableAsync<AvailabilityDay>();

            await SeedAsync(conn);

            _connection = conn;
            return _connection;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static async Task SeedAsync(SQLiteAsyncConnection db)
    {
        var usersCount = await db.Table<User>().CountAsync();
        if (usersCount == 0)
        {
            var admin = new User
            {
                Email = "admin@kupol.ru",
                FullName = "Администратор",
                Role = UserRole.Admin
            };
            (admin.PasswordHash, admin.Salt) = PasswordHasher.Hash("admin123");
            await db.InsertAsync(admin);
        }

        var unitsCount = await db.Table<GlampingUnit>().CountAsync();
        if (unitsCount == 0)
        {
            var units = new List<GlampingUnit>
            {
                new() { Name = "Купол в лесу",        Description = "Прозрачный геокупол среди сосен с панорамным видом на небо. Панорамная крыша, кровать king-size, дровяная печь.", PricePerNight = 8500,  Capacity = 2, ImageUrl = "unit1.jpg" },
                new() { Name = "Домик у озера",       Description = "Уютный деревянный домик на берегу лесного озера. Терраса с выходом к воде, камин, лодка в аренду.",           PricePerNight = 12000, Capacity = 4, ImageUrl = "unit2.jpg" },
                new() { Name = "Шатер в горах",        Description = "Премиальный шатёр с видом на горный хребет. Кровать с подогревом, душевая, завтрак включён.",                   PricePerNight = 15000, Capacity = 2, ImageUrl = "unit3.jpg" },
                new() { Name = "Барнхаус на поляне",   Description = "Стильный барнхаус на цветущей поляне. Большие окна, кухня, мангальная зона на улице.",                          PricePerNight = 10000, Capacity = 5, ImageUrl = "unit4.jpg" },
                new() { Name = "Купол на скале",       Description = "Геокупол на скальном выступе с видом на закат. Джакузи под открытым небом, приватная зона.",                    PricePerNight = 18000, Capacity = 2, ImageUrl = "unit5.jpg" },
                new() { Name = "Домик в ельнике",      Description = "Тихий домик в густом ельнике. Уединение, тишина, лесные прогулки прямо с крыльца.",                             PricePerNight = 7500,  Capacity = 3, ImageUrl = "unit6.jpg" },
                new() { Name = "Шатер у реки",         Description = "Шатёр на берегу горной реки. Звук воды, гамак, завтрак на террасе.",                                            PricePerNight = 9000,  Capacity = 3, ImageUrl = "unit7.jpg" },
                new() { Name = "VIP-купол с джакузи",  Description = "Флагманский купол с джакузи, сауной и панорамным видом. Идеально для романтического отдыха.",                   PricePerNight = 22000, Capacity = 2, ImageUrl = "unit8.jpg" },
            };
            await db.InsertAllAsync(units);
        }
    }
}