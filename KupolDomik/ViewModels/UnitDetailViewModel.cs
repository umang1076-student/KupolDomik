using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

[QueryProperty(nameof(UnitId), "id")]
public class UnitDetailViewModel : BaseViewModel
{
    private readonly UnitService _units;

    public const int MaxGuests = 49;

    private int _unitId;
    public int UnitId
    {
        get => _unitId;
        set
        {
            _unitId = value;
            _ = LoadAsync();
        }
    }

    private GlampingUnit? _unit;
    public GlampingUnit? Unit
    {
        get => _unit;
        set
        {
            if (SetProperty(ref _unit, value))
            {
                OnPropertyChanged(nameof(PriceDisplay));
                OnPropertyChanged(nameof(CapacityDisplay));
                OnPropertyChanged(nameof(TotalDisplay));
            }
        }
    }

    public string PriceDisplay => Unit != null ? $"{Unit.PricePerNight:N0} ₽ / ночь" : string.Empty;
    public string CapacityDisplay => Unit != null ? $"до {Unit.Capacity} гостей" : string.Empty;

    private DateTime _checkIn = DateTime.Today.AddDays(1);
    public DateTime CheckIn
    {
        get => _checkIn;
        set { if (SetProperty(ref _checkIn, value)) UpdateTotal(); }
    }

    private DateTime _checkOut = DateTime.Today.AddDays(3);
    public DateTime CheckOut
    {
        get => _checkOut;
        set { if (SetProperty(ref _checkOut, value)) UpdateTotal(); }
    }

    private int _guests = 1;
    public int Guests
    {
        get => _guests;
        set
        {
            if (SetProperty(ref _guests, value))
            {
                OnPropertyChanged(nameof(GuestsDisplay));
                UpdateTotal();
            }
        }
    }

    public string GuestsDisplay => Guests.ToString();

    public string TotalDisplay
    {
        get
        {
            if (Unit == null) return "0 ₽";
            var nights = Math.Max(1, (CheckOut.Date - CheckIn.Date).Days);
            var total = nights * Unit.PricePerNight * Guests;
            return $"{total:N0} ₽";
        }
    }

    public ICommand IncrementGuestsCommand { get; }
    public ICommand DecrementGuestsCommand { get; }
    public ICommand BookCommand { get; }
    public ICommand GoBackCommand { get; }

    public UnitDetailViewModel(UnitService units)
    {
        _units = units;
        IncrementGuestsCommand = new Command(() =>
        {
            if (Guests < MaxGuests) Guests++;
        });
        DecrementGuestsCommand = new Command(() =>
        {
            if (Guests > 1) Guests--;
        });
        BookCommand = new Command(async () => await BookAsync());
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//catalog"));
    }

    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            Unit = await _units.GetUnitAsync(UnitId);
            UpdateTotal();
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

    private void UpdateTotal()
    {
        OnPropertyChanged(nameof(TotalDisplay));
    }

    private async Task BookAsync()
    {
        if (Unit == null) return;
        if (CheckOut.Date <= CheckIn.Date)
        {
            ErrorMessage = "Дата выезда должна быть позже даты заезда";
            return;
        }
        ErrorMessage = string.Empty;
        await Shell.Current.GoToAsync(
            $"booking?unitId={Unit.Id}&checkIn={CheckIn:yyyy-MM-dd}&checkOut={CheckOut:yyyy-MM-dd}&guests={Guests}");
    }
}