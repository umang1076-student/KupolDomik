using KupolDomik.ViewModels;
using ZXing.Net.Maui;

namespace KupolDomik.Views;

public partial class QrScannerPage : ContentPage
{
    private readonly QrScannerViewModel _vm;

    public QrScannerPage(QrScannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.Reset();

#if ANDROID
        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Камера", "Разрешение на камеру не выдано. Сканирование недоступно.", "OK");
            await Shell.Current.GoToAsync("..");
        }
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (Scanner?.Handler != null)
            Scanner.Handler.DisconnectHandler();
    }

    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _vm.HandleResult(e.Results);

            // Give the event a moment, then return to PaymentPage
            await Task.Delay(150);
            await Shell.Current.Navigation.PopAsync();
        });
    }
}