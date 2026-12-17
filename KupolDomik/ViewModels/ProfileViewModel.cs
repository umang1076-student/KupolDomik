using System.Windows.Input;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    public string FullName => _auth.CurrentUser?.FullName ?? "—";
    public string Email => _auth.CurrentUser?.Email ?? "—";
    public string RoleDisplay => _auth.CurrentUser?.Role == Models.UserRole.Admin ? "Администратор" : "Клиент";

    public ICommand LogoutCommand { get; }
    public ICommand GoBackCommand { get; }

    public ProfileViewModel(AuthService auth)
    {
        _auth = auth;
        LogoutCommand = new Command(async () =>
        {
            var confirm = await Shell.Current.DisplayAlert("Выход",
                "Вы уверены, что хотите выйти?", "Да", "Нет");
            if (!confirm) return;

            _auth.Logout();
            await Shell.Current.GoToAsync("//login");
        });
        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("//catalog"));
    }

    public void Refresh()
    {
        OnPropertyChanged(nameof(FullName));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(RoleDisplay));
    }
}