using KupolDomik.ViewModels;

namespace KupolDomik.Views;

public partial class PaymentPage : ContentPage
{
    private readonly PaymentViewModel _vm;

    public PaymentPage(PaymentViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.ApplyPendingQrIfAny();
    }
}