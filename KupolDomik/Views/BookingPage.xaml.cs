using KupolDomik.ViewModels;

namespace KupolDomik.Views;

public partial class BookingPage : ContentPage
{
    public BookingPage(BookingViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}