using System.Windows.Input;
using KupolDomik.Models;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel(AuthService auth)
    {
        _auth = auth;
        LoginCommand = new Command(async () => await DoLoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//register"));
    }

    private async Task DoLoginAsync()
    {
        if (IsBusy) return;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите email и пароль";
            return;
        }

        IsBusy = true;
        try
        {
            var user = await _auth.LoginAsync(Email, Password);
            if (user == null)
            {
                ErrorMessage = string.IsNullOrEmpty(_auth.LastLoginError)
                    ? "Неверный email или пароль"
                    : _auth.LastLoginError;
                return;
            }

            if (user.Role == UserRole.Admin)
                await Shell.Current.GoToAsync("//adminbookings");
            else
                await Shell.Current.GoToAsync("//catalog");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}