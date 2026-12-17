using KupolDomik.Data;
using KupolDomik.Services;
using KupolDomik.ViewModels;
using KupolDomik.Views;
using KupolDomik.Views.Admin;
using Microsoft.Extensions.Logging;
using ZXing.Net.Maui.Controls;

namespace KupolDomik;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseBarcodeReader()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<AppDatabase>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<UnitService>();
        builder.Services.AddSingleton<AvailabilityService>();
        builder.Services.AddSingleton<BookingService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<CatalogViewModel>();
        builder.Services.AddTransient<UnitDetailViewModel>();
        builder.Services.AddTransient<BookingViewModel>();
        builder.Services.AddTransient<PaymentViewModel>();
        builder.Services.AddTransient<QrScannerViewModel>();
        builder.Services.AddTransient<MyBookingsViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<AdminBookingsViewModel>();
        builder.Services.AddTransient<AdminUnitsViewModel>();
        builder.Services.AddTransient<AdminCalendarViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<CatalogPage>();
        builder.Services.AddTransient<UnitDetailPage>();
        builder.Services.AddTransient<BookingPage>();
        builder.Services.AddTransient<PaymentPage>();
        builder.Services.AddTransient<QrScannerPage>();
        builder.Services.AddTransient<MyBookingsPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<AdminBookingsPage>();
        builder.Services.AddTransient<AdminUnitsPage>();
        builder.Services.AddTransient<AdminCalendarPage>();

        return builder.Build();
    }
}