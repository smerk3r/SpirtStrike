using System.Security.Cryptography;
using System.Text.Json;
using SpirtStrike.Models;

namespace SpirtStrike.Services;

/// <summary>
/// Local-first account storage. Passwords are never stored in plain text.
/// Online friends, matchmaking and cloud sync require the deployed SpirtLog API.
/// </summary>
public sealed class LocalAccountService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly string DataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SpirtStrike", "accounts.json");

    public IReadOnlyList<LocalAccount> GetAccounts()
    {
        try
        {
            if (!File.Exists(DataPath)) return Array.Empty<LocalAccount>();
            return JsonSerializer.Deserialize<List<LocalAccount>>(File.ReadAllText(DataPath)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return Array.Empty<LocalAccount>();
        }
    }

    public (bool Success, string Message, LocalAccount? Account) Register(
        string username, string displayName, string password, string repeatedPassword)
    {
        username = username.Trim();
        displayName = displayName.Trim();
        if (string.IsNullOrWhiteSpace(username)) return (false, "Введите логин.", null);
        if (string.IsNullOrWhiteSpace(password)) return (false, "Введите пароль.", null);
        if (username.Length < 3 || username.Length > 20 ||
            username.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
            return (false, "Логин: 3–20 символов, только буквы, цифры и _.", null);
        if (password.Length < 10) return (false, "Пароль должен содержать минимум 10 символов.", null);
        if (password != repeatedPassword) return (false, "Пароли не совпадают.", null);

        var accounts = GetAccounts().ToList();
        if (accounts.Any(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)))
            return (false, "Этот логин уже занят.", null);

        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 310_000, HashAlgorithmName.SHA256, 32);
        var account = new LocalAccount
        {
            Username = username,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? username : displayName,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(hash)
        };
        accounts.Add(account);
        if (!Save(accounts)) return (false, "Не удалось сохранить аккаунт на этом компьютере.", null);
        return (true, "Аккаунт создан!", account);
    }

    public (bool Success, string Message, LocalAccount? Account) Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username)) return (false, "Введите логин.", null);
        if (string.IsNullOrWhiteSpace(password)) return (false, "Введите пароль.", null);

        var account = GetAccounts().FirstOrDefault(a =>
            string.Equals(a.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
        if (account is null) return (false, "Неправильный логин или пароль.", null);

        try
        {
            var salt = Convert.FromBase64String(account.PasswordSalt);
            var expected = Convert.FromBase64String(account.PasswordHash);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 310_000, HashAlgorithmName.SHA256, 32);
            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
                return (false, "Неправильный логин или пароль.", null);
            return (true, "Вход выполнен!", account);
        }
        catch (FormatException)
        {
            return (false, "Данные аккаунта повреждены. Создайте новый аккаунт.", null);
        }
    }

    private static bool Save(List<LocalAccount> accounts)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DataPath)!);
            var temp = DataPath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(accounts, JsonOptions));
            File.Move(temp, DataPath, true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
