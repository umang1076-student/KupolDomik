using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

[QueryProperty(nameof(UnitId), "unitId")]
[QueryProperty(nameof(CheckInStr), "checkIn")]
[QueryProperty(nameof(CheckOutStr), "checkOut")]
[QueryProperty(nameof(GuestsStr), "guests")]
public class BookingViewModel : BaseViewModel
{
    private readonly UnitService _units;
    private readonly AuthService _auth;

    private int _unitId;
    public int UnitId { get => _unitId; set { _unitId = value; _ = LoadAsync(); } }

    private string _checkInStr = string.Empty;
    public string CheckInStr { get => _checkInStr; set { _checkInStr = value; _ = LoadAsync(); } }

    private string _checkOutStr = string.Empty;
    public string CheckOutStr { get => _checkOutStr; set { _checkOutStr = value; _ = LoadAsync(); } }

    private string _guestsStr = "1";
    public string GuestsStr { get => _guestsStr; set { _guestsStr = value; _ = LoadAsync(); } }

    private GlampingUnit? _unit;
    public GlampingUnit? Unit { get => _unit; set => SetProperty(ref _unit, value); }

    public DateTime CheckInDate { get; private set; }
    public DateTime CheckOutDate { get; private set; }
    public int Guests { get; private set; } = 1;

    public string DatesDisplay => $"{CheckInDate:dd.MM.yyyy} — {CheckOutDate:dd.MM.yyyy}";
    public string GuestsDisplay => $"{Guests} гост.";

    public string NightsDisplay
    {
        get
        {
            var n = Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
            return $"{n} ноч.";
        }
    }

    public string TotalDisplay
    {
        get
        {
            if (Unit == null) return "0 ₽";
            var nights = Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
            return $"{nights * Unit.PricePerNight * Guests:N0} ₽";
        }
    }

    public ICommand ConfirmCommand { get; }
    public ICommand GoBackCommand { get; }

    public BookingViewModel(UnitService units, AuthService auth)
    {
        _units = units;
        _auth = auth;
        ConfirmCommand = new Command(async () => await GoToPaymentAsync());
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//catalog"));
    }

    private async Task LoadAsync()
    {
        if (UnitId == 0) return;

        if (DateTime.TryParse(CheckInStr, out var ci)) CheckInDate = ci.Date;
        if (DateTime.TryParse(CheckOutStr, out var co)) CheckOutDate = co.Date;
        if (int.TryParse(GuestsStr, out var g)) Guests = Math.Max(1, g);

        if (Unit == null || Unit.Id != UnitId)
            Unit = await _units.GetUnitAsync(UnitId);

        OnPropertyChanged(nameof(DatesDisplay));
        OnPropertyChanged(nameof(GuestsDisplay));
        OnPropertyChanged(nameof(NightsDisplay));
        OnPropertyChanged(nameof(TotalDisplay));
    }

    private async Task GoToPaymentAsync()
    {
        if (Unit == null || _auth.CurrentUser == null) return;

        var nights = Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
        var total = nights * Unit.PricePerNight * Guests;

        await Shell.Current.GoToAsync(
            $"payment?unitId={Unit.Id}" +
            $"&checkIn={CheckInDate:yyyy-MM-dd}" +
            $"&checkOut={CheckOutDate:yyyy-MM-dd}" +
            $"&guests={Guests}" +
            $"&total={total.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
    }
}