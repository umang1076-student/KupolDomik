using System.Collections.ObjectModel;
using System.Windows.Input;
using KupolDomik.Data;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class AdminBookingItem
{
    public int Id { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string Dates { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusColor { get; set; } = "#000000";
    public string Total { get; set; } = string.Empty;
    public bool CanConfirm { get; set; }
    public bool CanCancel { get; set; }
}

public class AdminBookingsViewModel : BaseViewModel
{
    private readonly BookingService _bookings;
    private readonly UnitService _units;
    private readonly AuthService _auth;
    private readonly AppDatabase _db;

    public ObservableCollection<AdminBookingItem> Items { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand GoToUnitsCommand { get; }
    public ICommand GoToCalendarCommand { get; }
    public ICommand LogoutCommand { get; }

    public AdminBookingsViewModel(BookingService bookings, UnitService units, AuthService auth, AppDatabase db)
    {
        _bookings = bookings;
        _units = units;
        _auth = auth;
        _db = db;

        LoadCommand = new Command(async () => await LoadAsync());
        ConfirmCommand = new Command<AdminBookingItem>(async item => await ConfirmAsync(item));
        CancelCommand = new Command<AdminBookingItem>(async item => await CancelAsync(item));
        GoToUnitsCommand = new Command(async () => await Shell.Current.GoToAsync("//adminunits"));
        GoToCalendarCommand = new Command(async () => await Shell.Current.GoToAsync("//admincalendar"));
        LogoutCommand = new Command(async () =>
        {
            _auth.Logout();
            await Shell.Current.GoToAsync("//login");
        });
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var bookings = await _bookings.GetAllAsync();
            var units = await _units.GetAllUnitsAsync();
            var unitMap = units.ToDictionary(u => u.Id, u => u.Name);

            var conn = await _db.GetConnectionAsync();
            var users = await conn.Table<User>().ToListAsync();
            var userMap = users.ToDictionary(u => u.Id, u => u.Email);

            Items.Clear();
            foreach (var b in bookings)
            {
                Items.Add(new AdminBookingItem
                {
                    Id = b.Id,
                    UnitName = unitMap.TryGetValue(b.UnitId, out var un) ? un : $"#{b.UnitId}",
                    ClientEmail = userMap.TryGetValue(b.UserId, out var em) ? em : $"#{b.UserId}",
                    Dates = $"{b.CheckIn:dd.MM.yyyy} — {b.CheckOut:dd.MM.yyyy}",
                    Total = $"{b.TotalPrice:N0} ₽",
                    StatusText = b.Status switch
                    {
                        BookingStatus.Pending => "Ожидает",
                        BookingStatus.Confirmed => "Подтверждено",
                        BookingStatus.Cancelled => "Отменено",
                        _ => "—"
                    },
                    StatusColor = b.Status switch
                    {
                        BookingStatus.Pending => "#C89B3C",
                        BookingStatus.Confirmed => "#3C8C4A",
                        BookingStatus.Cancelled => "#B03A3A",
                        _ => "#6E8577"
                    },
                    CanConfirm = b.Status == BookingStatus.Pending,
                    CanCancel = b.Status != BookingStatus.Cancelled
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ConfirmAsync(AdminBookingItem? item)
    {
        if (item == null) return;
        try
        {
            await _bookings.ConfirmAsync(item.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка подтверждения: {ex.Message}";
        }
    }

    private async Task CancelAsync(AdminBookingItem? item)
    {
        if (item == null) return;
        try
        {
            await _bookings.CancelAsync(item.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка отмены: {ex.Message}";
        }
    }
}