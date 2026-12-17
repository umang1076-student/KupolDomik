using KupolDomik.ViewModels;

namespace KupolDomik.Views.Admin;

public partial class AdminBookingsPage : ContentPage
{
    private readonly AdminBookingsViewModel _vm;

    public AdminBookingsPage(AdminBookingsViewModel vm)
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