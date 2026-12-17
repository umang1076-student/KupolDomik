using KupolDomik.ViewModels;

namespace KupolDomik.Views;

public partial class UnitDetailPage : ContentPage
{
    public UnitDetailPage(UnitDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}