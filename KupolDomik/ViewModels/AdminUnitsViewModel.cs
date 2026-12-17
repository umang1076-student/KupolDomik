using System.Collections.ObjectModel;
using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class AdminUnitsViewModel : BaseViewModel
{
    private readonly UnitService _units;

    public ObservableCollection<GlampingUnit> Units { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand GoBackCommand { get; }

    public AdminUnitsViewModel(UnitService units)
    {
        _units = units;
        LoadCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await AddAsync());
        DeleteCommand = new Command<GlampingUnit>(async u => await DeleteAsync(u));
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

    private async Task AddAsync()
    {
        try
        {
            var name = await Shell.Current.DisplayPromptAsync("Новый домик", "Название:");
            if (string.IsNullOrWhiteSpace(name)) return;

            var priceStr = await Shell.Current.DisplayPromptAsync("Новый домик", "Цена за ночь (₽):", keyboard: Keyboard.Numeric);
            if (!decimal.TryParse(priceStr, out var price)) price = 5000;

            var capStr = await Shell.Current.DisplayPromptAsync("Новый домик", "Вместимость (гостей):", keyboard: Keyboard.Numeric);
            if (!int.TryParse(capStr, out var cap)) cap = 2;

            var desc = await Shell.Current.DisplayPromptAsync("Новый домик", "Описание:");
            var img = await Shell.Current.DisplayPromptAsync("Новый домик", "URL изображения:") ?? string.Empty;

            await _units.SaveUnitAsync(new GlampingUnit
            {
                Name = name!,
                PricePerNight = price,
                Capacity = cap,
                Description = desc ?? string.Empty,
                ImageUrl = img,
                IsActive = true
            });

            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка добавления: {ex.Message}";
        }
    }

    private async Task DeleteAsync(GlampingUnit? unit)
    {
        if (unit == null) return;
        try
        {
            var confirm = await Shell.Current.DisplayAlert("Удалить",
                $"Удалить «{unit.Name}»?", "Да", "Нет");
            if (!confirm) return;
            await _units.DeleteUnitAsync(unit.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка удаления: {ex.Message}";
        }
    }
}