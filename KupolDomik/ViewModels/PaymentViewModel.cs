using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

[QueryProperty(nameof(UnitId), "unitId")]
[QueryProperty(nameof(CheckInStr), "checkIn")]
[QueryProperty(nameof(CheckOutStr), "checkOut")]
[QueryProperty(nameof(GuestsStr), "guests")]
[QueryProperty(nameof(TotalStr), "total")]
public class PaymentViewModel : BaseViewModel
{
    private readonly UnitService _units;
    private readonly BookingService _bookings;
    private readonly AuthService _auth;

    private int _unitId;
    public int UnitId { get => _unitId; set { _unitId = value; _ = LoadAsync(); } }

    private string _checkInStr = string.Empty;
    public string CheckInStr { get => _checkInStr; set { _checkInStr = value; _ = LoadAsync(); } }

    private string _checkOutStr = string.Empty;
    public string CheckOutStr { get => _checkOutStr; set { _checkOutStr = value; _ = LoadAsync(); } }

    private string _guestsStr = "1";
    public string GuestsStr { get => _guestsStr; set { _guestsStr = value; _ = LoadAsync(); } }

    private string _totalStr = string.Empty;
    public string TotalStr { get => _totalStr; set { _totalStr = value; _ = LoadAsync(); } }

    private GlampingUnit? _unit;
    public string UnitName => _unit?.Name ?? "—";
    public DateTime CheckInDate { get; private set; }
    public DateTime CheckOutDate { get; private set; }
    public int Guests { get; private set; } = 1;
    public decimal Total { get; private set; }

    public string DatesDisplay => $"{CheckInDate:dd.MM.yyyy} — {CheckOutDate:dd.MM.yyyy}";
    public string NightsGuestsDisplay
    {
        get
        {
            var n = Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
            return $"{n} ноч. · {Guests} гост.";
        }
    }
    public string TotalDisplay => $"{Total:N0} ₽";

    private bool _isCardSelected = true;
    public bool IsCardSelected
    {
        get => _isCardSelected;
        set
        {
            if (SetProperty(ref _isCardSelected, value))
            {
                OnPropertyChanged(nameof(IsSbpSelected));
                OnPropertyChanged(nameof(CardTabColor));
                OnPropertyChanged(nameof(SbpTabColor));
            }
        }
    }
    public bool IsSbpSelected => !IsCardSelected;
    public string CardTabColor => IsCardSelected ? "#3C8C4A" : "#1B2A22";
    public string SbpTabColor => IsSbpSelected ? "#3C8C4A" : "#1B2A22";

    public string CardNumber { get; set; } = string.Empty;
    public string CardExpiry { get; set; } = string.Empty;
    public string CardCvv { get; set; } = string.Empty;
    public string CardHolder { get; set; } = string.Empty;

    // SBP — user types 10 digits only (the body after +7)
    private string _sbpPhone = string.Empty;
    public string SbpPhone
    {
        get => _sbpPhone;
        set
        {
            var digits = OnlyDigits(value);
            if (digits.Length > 10) digits = digits[..10];
            if (SetProperty(ref _sbpPhone, digits))
            {
                OnPropertyChanged(nameof(SbpPhonePreview));
                OnPropertyChanged(nameof(SbpPhoneHint));
                OnPropertyChanged(nameof(HasSbpPhone));
            }
        }
    }

    public bool HasSbpPhone => _sbpPhone.Length == 10;

    public string SbpPhonePreview => _sbpPhone.Length == 10
        ? "+7 (" + _sbpPhone[..3] + ") " + _sbpPhone[3..6] + "-" + _sbpPhone[6..8] + "-" + _sbpPhone[8..10]
        : string.Empty;

    public string SbpPhoneHint => _sbpPhone.Length == 0
        ? "Введите 10 цифр номера (без +7)"
        : $"Введено: {_sbpPhone.Length} / 10";

    public ICommand SelectCardCommand { get; }
    public ICommand SelectSbpCommand { get; }
    public ICommand PayCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand ScanQrCommand { get; }

    public PaymentViewModel(UnitService units, BookingService bookings, AuthService auth)
    {
        _units = units;
        _bookings = bookings;
        _auth = auth;

        SelectCardCommand = new Command(() => IsCardSelected = true);
        SelectSbpCommand = new Command(() => IsCardSelected = false);
        PayCommand = new Command(async () => await PayAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        ScanQrCommand = new Command(async () => await Shell.Current.GoToAsync("qrscanner"));
    }

    private async Task LoadAsync()
    {
        if (UnitId == 0) return;

        if (_unit == null || _unit.Id != UnitId)
            _unit = await _units.GetUnitAsync(UnitId);

        if (DateTime.TryParse(CheckInStr, out var ci)) CheckInDate = ci.Date;
        if (DateTime.TryParse(CheckOutStr, out var co)) CheckOutDate = co.Date;
        if (int.TryParse(GuestsStr, out var g)) Guests = Math.Max(1, g);
        if (decimal.TryParse(TotalStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var t))
            Total = t;
        else if (_unit != null)
            Total = Math.Max(1, (CheckOutDate - CheckInDate).Days) * _unit.PricePerNight * Guests;

        OnPropertyChanged(nameof(UnitName));
        OnPropertyChanged(nameof(DatesDisplay));
        OnPropertyChanged(nameof(NightsGuestsDisplay));
        OnPropertyChanged(nameof(TotalDisplay));
    }

    /// Called by PaymentPage.OnAppearing — consumes any QR result passed via QrScannerViewModel.PendingResult.
    public void ApplyPendingQrIfAny()
    {
        var value = QrScannerViewModel.PendingResult;
        if (string.IsNullOrEmpty(value)) return;

        QrScannerViewModel.PendingResult = null;
        ApplyScannedQr(value);
    }

    /// Applies a scanned QR. If it contains 10 phone digits, fills the phone field.
    /// Otherwise shows the payload and asks the user to type the phone manually.
    public void ApplyScannedQr(string value)
    {
        IsCardSelected = false;

        var body = Normalize(value);

        if (body.Length == 10)
        {
            SbpPhone = body;
            Shell.Current.DisplayAlert("QR распознан",
                $"Номер для оплаты: {SbpPhonePreview}\n\nНажмите «Оплатить» для подтверждения.",
                "OK");
        }
        else
        {
            Shell.Current.DisplayAlert("QR распознан",
                $"Данные для оплаты получены:\n{value}\n\nВведите номер телефона вручную (10 цифр) и нажмите «Оплатить».",
                "OK");
        }
    }

    private async Task PayAsync()
    {
        if (IsBusy) return;
        ErrorMessage = string.Empty;

        if (IsCardSelected)
        {
            var digits = OnlyDigits(CardNumber);
            if (digits.Length != 16) { ErrorMessage = "Номер карты — 16 цифр"; return; }
            if (string.IsNullOrWhiteSpace(CardExpiry) || CardExpiry.Length != 5 || !CardExpiry.Contains('/'))
            { ErrorMessage = "Срок действия — в формате ММ/ГГ"; return; }
            if (OnlyDigits(CardCvv).Length != 3) { ErrorMessage = "CVV — 3 цифры"; return; }
            if (string.IsNullOrWhiteSpace(CardHolder))
            { ErrorMessage = "Укажите имя держателя карты"; return; }

            await Shell.Current.DisplayAlert("Оплата картой",
                $"Списано {TotalDisplay} с карты ••••{digits[^4..]}.\nПлатёж успешно выполнен.", "OK");
        }
        else
        {
            if (_sbpPhone.Length != 10)
            {
                ErrorMessage = "Введите 10 цифр номера телефона или отсканируйте QR";
                return;
            }

            var confirmed = await Shell.Current.DisplayAlert("СБП",
                $"Отправлен запрос на оплату {TotalDisplay} на номер {SbpPhonePreview}.\nПодтвердите операцию в приложении банка.",
                "Подтвердить", "Отмена");

            if (!confirmed)
            {
                ErrorMessage = "Оплата через СБП отменена";
                return;
            }
        }

        if (_auth.CurrentUser == null)
        {
            ErrorMessage = "Необходимо войти в систему";
            return;
        }

        IsBusy = true;
        try
        {
            var (success, error, _) = await _bookings.CreateAsync(
                _auth.CurrentUser.Id, _unit!.Id, CheckInDate, CheckOutDate, Guests, Total);

            if (!success)
            {
                ErrorMessage = error;
                return;
            }

            await Shell.Current.DisplayAlert("Успешно",
                "Бронирование оплачено и отправлено администратору.", "OK");
            await Shell.Current.GoToAsync("//mybookings");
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

    private static string OnlyDigits(string? s) =>
        new((s ?? string.Empty).Where(char.IsDigit).ToArray());

    /// Normalizes any phone input into just the 10 body digits (drops leading 7 or 8).
    private static string Normalize(string? value)
    {
        var d = OnlyDigits(value);
        if (d.Length >= 11 && (d[0] == '7' || d[0] == '8'))
            d = d[1..];
        if (d.Length > 10) d = d[..10];
        return d;
    }
}