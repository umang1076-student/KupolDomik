using KupolDomik.ViewModels;

namespace KupolDomik.Views.Admin;

public partial class AdminUnitsPage : ContentPage
{
    private readonly AdminUnitsViewModel _vm;

    public AdminUnitsPage(AdminUnitsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}