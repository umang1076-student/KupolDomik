using KupolDomik.ViewModels;

namespace KupolDomik.Views.Admin;

public partial class AdminCalendarPage : ContentPage
{
    private readonly AdminCalendarViewModel _vm;

    public AdminCalendarPage(AdminCalendarViewModel vm)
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