using System.Security.Cryptography;
using System.Text.Json;

namespace SpirtStrike.CrossPlatform;

public sealed class LocalAccounts
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SpirtStrike", "accounts.json");

    private sealed class Account
    {
        public string Login { get; set; } = "";
        public string Nickname { get; set; } = "";
        public string Salt { get; set; } = "";
        public string Hash { get; set; } = "";
        public string Rank { get; set; } = "Rookie";
        public int Rating { get; set; }
        public List<string> Friends { get; set; } = new();
    }

    private List<Account> Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? JsonSerializer.Deserialize<List<Account>>(File.ReadAllText(FilePath)) ?? new()
                : new();
        }
        catch { return new(); }
    }

    private bool Save(List<Account> accounts)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var temp = FilePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(accounts));
            File.Move(temp, FilePath, true);
            return true;
        }
        catch { return false; }
    }

    public (bool Ok, string Message, string Nickname, string Rank) Register(
        string login, string nickname, string password, string repeat)
    {
        login = login.Trim();
        if (login.Length < 3 || login.Length > 20 ||
            login.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
            return (false, "Логин: 3–20 символов, буквы, цифры и _.", "", "");
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Введите пароль.", "", "");
        if (password.Length < 10)
            return (false, "Пароль должен содержать минимум 10 символов.", "", "");
        if (password != repeat)
            return (false, "Пароли не совпадают.", "", "");
        var all = Load();
        if (all.Any(a => a.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            return (false, "Этот логин уже занят.", "", "");
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 310000, HashAlgorithmName.SHA256, 32);
        var nick = string.IsNullOrWhiteSpace(nickname) ? login : nickname.Trim();
        all.Add(new Account { Login = login, Nickname = nick, Salt = Convert.ToBase64String(salt), Hash = Convert.ToBase64String(hash) });
        return Save(all) ? (true, "Аккаунт создан!", nick, "Rookie") : (false, "Не удалось сохранить аккаунт.", "", "");
    }

    public (bool Ok, string Message, string Nickname, string Rank) Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login)) return (false, "Введите логин.", "", "");
        if (string.IsNullOrWhiteSpace(password)) return (false, "Введите пароль.", "", "");
        var account = Load().FirstOrDefault(a => a.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase));
        if (account is null) return (false, "Неправильный логин или пароль.", "", "");
        try
        {
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(account.Salt),
                310000, HashAlgorithmName.SHA256, 32);
            if (!CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(account.Hash)))
                return (false, "Неправильный логин или пароль.", "", "");
            return (true, "Вход выполнен!", account.Nickname, account.Rank);
        }
        catch { return (false, "Неправильный логин или пароль.", "", ""); }
    }
}