using System.Windows.Input;
using KupolDomik.Services;

namespace KupolDomik.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private string _fullName = string.Empty;
    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }

    private string _email = string.Empty;
    public string Email { get => _email; set => SetProperty(ref _email, value); }

    private string _password = string.Empty;
    public string Password { get => _password; set => SetProperty(ref _password, value); }

    public ICommand RegisterCommand { get; }

    public RegisterViewModel(AuthService auth)
    {
        _auth = auth;
        RegisterCommand = new Command(async () => await DoRegisterAsync());
    }

    private async Task DoRegisterAsync()
    {
        if (IsBusy) return;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните все поля";
            return;
        }
        if (Password.Length < 6)
        {
            ErrorMessage = "Пароль должен быть не менее 6 символов";
            return;
        }

        IsBusy = true;
        try
        {
            var user = await _auth.RegisterAsync(Email, Password, FullName);
            if (user == null)
            {
                ErrorMessage = "Пользователь с таким email уже существует";
                return;
            }
            await Shell.Current.GoToAsync("//catalog");
        }
        finally
        {
            IsBusy = false;
        }
    }
}