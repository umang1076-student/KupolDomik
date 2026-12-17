using System.Windows.Input;
using ZXing.Net.Maui;

namespace KupolDomik.ViewModels;

public class QrScannerViewModel : BaseViewModel
{
    public event Action<string>? QrScanned;

    /// <summary>
    /// Last scanned value — read by PaymentPage.OnAppearing after PopAsync.
    /// </summary>
    public static string? PendingResult { get; set; }

    private bool _handled;

    public ICommand SimulateScanCommand { get; }
    public ICommand CancelCommand { get; }

    public QrScannerViewModel()
    {
        SimulateScanCommand = new Command(async () => await SimulateScanAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public void HandleResult(BarcodeResult[] results)
    {
        if (_handled) return;
        var first = results?.FirstOrDefault();
        if (first == null) return;

        _handled = true;
        var value = first.Value ?? string.Empty;
        PendingResult = value;
        QrScanned?.Invoke(value);
    }

    private async Task SimulateScanAsync()
    {
        await Task.Delay(200);
        PendingResult = "9001431516";
        QrScanned?.Invoke("9001431516");
    }

    public void Reset()
    {
        _handled = false;
        PendingResult = null;
    }
}