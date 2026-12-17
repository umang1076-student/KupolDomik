using System.Collections.ObjectModel;
using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class CatalogViewModel : BaseViewModel
{
    private readonly UnitService _units;

    public ObservableCollection<GlampingUnit> Units { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand OpenUnitCommand { get; }
    public ICommand GoToMyBookingsCommand { get; }
    public ICommand GoToProfileCommand { get; }

    public CatalogViewModel(UnitService units)
    {
        _units = units;
        LoadCommand = new Command(async () => await LoadAsync());
        OpenUnitCommand = new Command<GlampingUnit>(async unit => await OpenUnitAsync(unit));
        GoToMyBookingsCommand = new Command(async () => await Shell.Current.GoToAsync("//mybookings"));
        GoToProfileCommand = new Command(async () => await Shell.Current.GoToAsync("//profile"));
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var list = await _units.GetActiveUnitsAsync();
            Units.Clear();
            foreach (var u in list)
                Units.Add(u);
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

    private async Task OpenUnitAsync(GlampingUnit? unit)
    {
        if (unit == null) return;
        await Shell.Current.GoToAsync($"unitdetail?id={unit.Id}");
    }
}