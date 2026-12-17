using System.Collections.ObjectModel;
using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class CalendarDayItem : BaseViewModel
{
    private bool _isAvailable;
    public DateTime Date { get; set; }
    public string DayNumber => Date.Day.ToString();
    public string DayLabel => Date.ToString("ddd").Substring(0, 2);
    public bool IsAvailable
    {
        get => _isAvailable;
        set
        {
            if (SetProperty(ref _isAvailable, value))
                OnPropertyChanged(nameof(BackgroundColor));
        }
    }
    public string BackgroundColor => IsAvailable ? "#3C8C4A" : "#B03A3A";
}

public class AdminCalendarViewModel : BaseViewModel
{
    private readonly UnitService _units;
    private readonly AvailabilityService _availability;

    public ObservableCollection<GlampingUnit> Units { get; } = new();
    public ObservableCollection<CalendarDayItem> Days { get; } = new();

    private GlampingUnit? _selectedUnit;
    public GlampingUnit? SelectedUnit
    {
        get => _selectedUnit;
        set
        {
            if (SetProperty(ref _selectedUnit, value))
                _ = LoadDaysAsync();
        }
    }

    private DateTime _currentMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    public string MonthTitleRu => GetRussianMonth(_currentMonth);

    public ICommand LoadCommand { get; }
    public ICommand PrevMonthCommand { get; }
    public ICommand NextMonthCommand { get; }
    public ICommand ToggleDayCommand { get; }
    public ICommand GoBackCommand { get; }

    public AdminCalendarViewModel(UnitService units, AvailabilityService availability)
    {
        _units = units;
        _availability = availability;

        LoadCommand = new Command(async () => await LoadAsync());
        PrevMonthCommand = new Command(async () =>
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            OnPropertyChanged(nameof(MonthTitleRu));
            await LoadDaysAsync();
        });
        NextMonthCommand = new Command(async () =>
        {
            _currentMonth = _currentMonth.AddMonths(1);
            OnPropertyChanged(nameof(MonthTitleRu));
            await LoadDaysAsync();
        });
        ToggleDayCommand = new Command<CalendarDayItem>(async d => await ToggleAsync(d));
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//adminbookings"));
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var list = await _units.GetAllUnitsAsync();
            Units.Clear();
            foreach (var u in list) Units.Add(u);
            if (SelectedUnit == null && Units.Count > 0) SelectedUnit = Units[0];
            await LoadDaysAsync();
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

    private async Task LoadDaysAsync()
    {
        if (SelectedUnit == null) return;
        try
        {
            Days.Clear();
            var daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);
            for (int d = 1; d <= daysInMonth; d++)
            {
                var date = new DateTime(_currentMonth.Year, _currentMonth.Month, d);
                var avail = await _availability.IsDateAvailableAsync(SelectedUnit.Id, date);
                Days.Add(new CalendarDayItem
                {
                    Date = date,
                    IsAvailable = avail
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка календаря: {ex.Message}";
        }
    }

    private async Task ToggleAsync(CalendarDayItem? day)
    {
        if (day == null || SelectedUnit == null) return;
        try
        {
            await _availability.ToggleAsync(SelectedUnit.Id, day.Date);
            day.IsAvailable = !day.IsAvailable;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
    }

    private static string GetRussianMonth(DateTime d)
    {
        string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
        return $"{months[d.Month - 1]} {d.Year}";
    }
}