using KupolDomik.ViewModels;

namespace KupolDomik.Views;

public partial class MyBookingsPage : ContentPage
{
    private readonly MyBookingsViewModel _vm;

    public MyBookingsPage(MyBookingsViewModel vm)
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