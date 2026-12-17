using KupolDomik.Data;
using KupolDomik.Models;

namespace KupolDomik.Services;

public class AuthService
{
    private readonly AppDatabase _database;
    private User? _currentUser;
    private string _lastLoginError = string.Empty;

    public AuthService(AppDatabase database)
    {
        _database = database;
    }

    public User? CurrentUser => _currentUser;
    public bool IsLoggedIn => _currentUser != null;
    public string LastLoginError => _lastLoginError;

    public async Task<User?> LoginAsync(string email, string password)
    {
        var db = await _database.GetConnectionAsync();
        var normalized = email.Trim().ToLower();

        var user = await db.Table<User>()
            .Where(u => u.Email == normalized)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            _lastLoginError = $"Пользователь '{normalized}' не найден";
            return null;
        }

        if (!PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
        {
            _lastLoginError = $"Email найден, но пароль не совпал (длина: {password.Length})";
            return null;
        }

        _lastLoginError = string.Empty;
        _currentUser = user;
        return user;
    }

    public async Task<User?> RegisterAsync(string email, string password, string fullName)
    {
        var db = await _database.GetConnectionAsync();
        var normalized = email.Trim().ToLower();

        var existing = await db.Table<User>()
            .Where(u => u.Email == normalized)
            .FirstOrDefaultAsync();
        if (existing != null) return null;

        var (hash, salt) = PasswordHasher.Hash(password);
        var user = new User
        {
            Email = normalized,
            PasswordHash = hash,
            Salt = salt,
            FullName = fullName.Trim(),
            Role = UserRole.Client
        };
        await db.InsertAsync(user);
        _currentUser = user;
        return user;
    }

    public void Logout()
    {
        _currentUser = null;
    }
}