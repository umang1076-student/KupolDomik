using System.Collections.ObjectModel;
using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class BookingListItem
{
    public int Id { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string Dates { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusColor { get; set; } = "#000000";
    public string Total { get; set; } = string.Empty;
    public string Guests { get; set; } = string.Empty;
    public bool CanCancel { get; set; }
    public string CancelHint { get; set; } = string.Empty;
    public bool ShowHint => !string.IsNullOrEmpty(CancelHint);
}

public class MyBookingsViewModel : BaseViewModel
{
    private readonly BookingService _bookings;
    private readonly UnitService _units;
    private readonly AuthService _auth;

    public ObservableCollection<BookingListItem> Items { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand GoBackCommand { get; }
    public ICommand CancelCommand { get; }

    public MyBookingsViewModel(BookingService bookings, UnitService units, AuthService auth)
    {
        _bookings = bookings;
        _units = units;
        _auth = auth;
        LoadCommand = new Command(async () => await LoadAsync());
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//catalog"));
        CancelCommand = new Command<BookingListItem>(async item => await CancelAsync(item));
    }

    public async Task LoadAsync()
    {
        if (_auth.CurrentUser == null) return;
        if (IsBusy) return;

        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var bookings = await _bookings.GetByUserAsync(_auth.CurrentUser.Id);
            var units = await _units.GetAllUnitsAsync();
            var unitMap = units.ToDictionary(u => u.Id, u => u.Name);

            Items.Clear();
            foreach (var b in bookings)
            {
                var cutoff = b.CheckIn.Date.AddDays(-2);
                var cancelAllowed = b.Status != BookingStatus.Cancelled
                                    && DateTime.Today <= cutoff;

                string hint = string.Empty;
                if (b.Status == BookingStatus.Confirmed && DateTime.Today > cutoff)
                    hint = "Отмена невозможна (менее 2 дней до заезда)";

                Items.Add(new BookingListItem
                {
                    Id = b.Id,
                    UnitName = unitMap.TryGetValue(b.UnitId, out var name) ? name : "Домик",
                    Dates = $"{b.CheckIn:dd.MM.yyyy} — {b.CheckOut:dd.MM.yyyy}",
                    Guests = $"{b.Guests} гост.",
                    Total = $"{b.TotalPrice:N0} ₽",
                    StatusText = b.Status switch
                    {
                        BookingStatus.Pending => "Ожидает подтверждения",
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
                    CanCancel = cancelAllowed,
                    CancelHint = hint
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CancelAsync(BookingListItem? item)
    {
        if (item == null) return;

        var confirm = await Shell.Current.DisplayAlert("Отмена бронирования",
            $"Отменить бронирование «{item.UnitName}» на {item.Dates}?", "Да, отменить", "Нет");
        if (!confirm) return;

        var (success, error) = await _bookings.CancelByClientAsync(item.Id);
        if (!success)
        {
            await Shell.Current.DisplayAlert("Отмена невозможна", error, "OK");
            return;
        }

        await LoadAsync();
    }
}