using KupolDomik.Views;
using KupolDomik.Views.Admin;

namespace KupolDomik;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("unitdetail", typeof(UnitDetailPage));
        Routing.RegisterRoute("booking", typeof(BookingPage));
        Routing.RegisterRoute("payment", typeof(PaymentPage));
        Routing.RegisterRoute("qrscanner", typeof(QrScannerPage));
    }
}