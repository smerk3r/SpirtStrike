using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var databasePath = builder.Configuration["SpirtLog:DatabasePath"] ?? "data/spirtlog.db";
var sessionDays = Math.Clamp(builder.Configuration.GetValue("SpirtLog:SessionDays", 30), 1, 90);
var fullDatabasePath = Path.GetFullPath(databasePath);
Directory.CreateDirectory(Path.GetDirectoryName(fullDatabasePath)!);
var connectionString = new SqliteConnectionStringBuilder { DataSource = fullDatabasePath }.ToString();

var app = builder.Build();
await InitializeDatabase();

app.MapGet("/", () => Results.Ok(new { service = "SpirtLog", version = "1.0.0", status = "online" }));

app.MapPost("/api/auth/register", async (RegisterRequest request) =>
{
    var username = NormalizeUsername(request.Username);
    if (!IsValidUsername(username))
        return (IResult)Results.BadRequest(new { error = "Username must be 3-20 characters: letters, numbers, or underscore." });
    if (request.Password is null || request.Password.Length < 10 || request.Password.Length > 128)
        return (IResult)Results.BadRequest(new { error = "Password must contain 10-128 characters." });

    var salt = RandomNumberGenerator.GetBytes(16);
    var passwordHash = HashPassword(request.Password, salt);
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var insert = db.CreateCommand();
    insert.CommandText = """
        INSERT INTO users(username, password_hash, password_salt, created_utc)
        VALUES($username, $hash, $salt, $created);
        """;
    insert.Parameters.AddWithValue("$username", username);
    insert.Parameters.AddWithValue("$hash", Convert.ToBase64String(passwordHash));
    insert.Parameters.AddWithValue("$salt", Convert.ToBase64String(salt));
    insert.Parameters.AddWithValue("$created", DateTimeOffset.UtcNow.ToString("O"));
    try { await insert.ExecuteNonQueryAsync(); }
    catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
    { return (IResult)Results.Conflict(new { error = "This username is already taken." }); }

    var userId = db.LastInsertRowId;
    var token = await CreateSession(db, userId);
    return (IResult)Results.Created("/api/account/me", new AuthResponse(token, username, DateTimeOffset.UtcNow.AddDays(sessionDays)));
});

app.MapPost("/api/auth/login", async (LoginRequest request) =>
{
    var username = NormalizeUsername(request.Username);
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var query = db.CreateCommand();
    query.CommandText = "SELECT id, password_hash, password_salt FROM users WHERE username = $username;";
    query.Parameters.AddWithValue("$username", username);
    await using var reader = await query.ExecuteReaderAsync();
    if (!await reader.ReadAsync()) return (IResult)Results.Unauthorized();
    var userId = reader.GetInt64(0);
    var storedHash = Convert.FromBase64String(reader.GetString(1));
    var salt = Convert.FromBase64String(reader.GetString(2));
    await reader.CloseAsync();
    if (request.Password is null || !CryptographicOperations.FixedTimeEquals(HashPassword(request.Password, salt), storedHash))
        return Results.Unauthorized();
    var token = await CreateSession(db, userId);
    return (IResult)Results.Ok(new AuthResponse(token, username, DateTimeOffset.UtcNow.AddDays(sessionDays)));
});

app.MapGet("/api/account/me", async (HttpRequest request) =>
{
    var user = await FindUser(request, connectionString);
    return user is null ? (IResult)Results.Unauthorized() : Results.Ok(new { user.Username, user.CreatedUtc });
});

app.MapGet("/api/account/stats", async (HttpRequest request) =>
{
    var user = await FindUser(request, connectionString);
    if (user is null) return (IResult)Results.Unauthorized();
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var query = db.CreateCommand();
    query.CommandText = "SELECT payload, updated_utc FROM stats WHERE user_id = $id;";
    query.Parameters.AddWithValue("$id", user.Id);
    await using var reader = await query.ExecuteReaderAsync();
    return await reader.ReadAsync()
        ? (IResult)Results.Content(reader.GetString(0), "application/json")
        : Results.Content("{}", "application/json");
});

app.MapPut("/api/account/stats", async (HttpRequest request, HttpContext context) =>
{
    var user = await FindUser(request, connectionString);
    if (user is null) return Results.Unauthorized();
    using var document = await System.Text.Json.JsonDocument.ParseAsync(context.Request.Body);
    if (document.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object)
        return (IResult)Results.BadRequest(new { error = "Statistics must be a JSON object." });
    var payload = document.RootElement.GetRawText();
    if (Encoding.UTF8.GetByteCount(payload) > 64 * 1024)
        return (IResult)Results.BadRequest(new { error = "Statistics payload is too large." });
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var save = db.CreateCommand();
    save.CommandText = """
        INSERT INTO stats(user_id, payload, updated_utc) VALUES($id, $payload, $updated)
        ON CONFLICT(user_id) DO UPDATE SET payload=excluded.payload, updated_utc=excluded.updated_utc;
        """;
    save.Parameters.AddWithValue("$id", user.Id);
    save.Parameters.AddWithValue("$payload", payload);
    save.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O"));
    await save.ExecuteNonQueryAsync();
    return Results.NoContent();
});

app.MapPost("/api/auth/logout", async (HttpRequest request) =>
{
    var token = ReadBearerToken(request);
    if (token is null) return Results.NoContent();
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var delete = db.CreateCommand();
    delete.CommandText = "DELETE FROM sessions WHERE token_hash = $hash;";
    delete.Parameters.AddWithValue("$hash", HashToken(token));
    await delete.ExecuteNonQueryAsync();
    return Results.NoContent();
});

app.Run();

async Task InitializeDatabase()
{
    await using var db = new SqliteConnection(connectionString);
    await db.OpenAsync();
    await using var command = db.CreateCommand();
    command.CommandText = """
        PRAGMA journal_mode=WAL;
        CREATE TABLE IF NOT EXISTS users (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          username TEXT NOT NULL COLLATE NOCASE UNIQUE,
          password_hash TEXT NOT NULL,
          password_salt TEXT NOT NULL,
          created_utc TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS sessions (
          token_hash TEXT PRIMARY KEY,
          user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
          expires_utc TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS stats (
          user_id INTEGER PRIMARY KEY REFERENCES users(id) ON DELETE CASCADE,
          payload TEXT NOT NULL,
          updated_utc TEXT NOT NULL
        );
        CREATE INDEX IF NOT EXISTS ix_sessions_expiry ON sessions(expires_utc);
        """;
    await command.ExecuteNonQueryAsync();
}

async Task<string> CreateSession(SqliteConnection db, long userId)
{
    var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');
    await using var command = db.CreateCommand();
    command.CommandText = "INSERT INTO sessions(token_hash, user_id, expires_utc) VALUES($hash, $id, $expires);";
    command.Parameters.AddWithValue("$hash", HashToken(token));
    command.Parameters.AddWithValue("$id", userId);
    command.Parameters.AddWithValue("$expires", DateTimeOffset.UtcNow.AddDays(sessionDays).ToString("O"));
    await command.ExecuteNonQueryAsync();
    return token;
}

static async Task<UserInfo?> FindUser(HttpRequest request, string cs)
{
    var token = ReadBearerToken(request);
    if (token is null) return null;
    await using var db = new SqliteConnection(cs);
    await db.OpenAsync();
    await using var query = db.CreateCommand();
    query.CommandText = """
        SELECT u.id, u.username, u.created_utc
        FROM sessions s JOIN users u ON u.id=s.user_id
        WHERE s.token_hash=$hash AND s.expires_utc>$now;
        """;
    query.Parameters.AddWithValue("$hash", HashToken(token));
    query.Parameters.AddWithValue("$now", DateTimeOffset.UtcNow.ToString("O"));
    await using var reader = await query.ExecuteReaderAsync();
    return await reader.ReadAsync()
        ? new UserInfo(reader.GetInt64(0), reader.GetString(1), reader.GetString(2))
        : null;
}

static string? ReadBearerToken(HttpRequest request)
{
    var header = request.Headers.Authorization.ToString();
    return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header[7..].Trim() : null;
}
static string NormalizeUsername(string? value) => (value ?? "").Trim();
static bool IsValidUsername(string value) =>
    value.Length is >= 3 and <= 20 && value.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');
static byte[] HashPassword(string password, byte[] salt) =>
    Rfc2898DeriveBytes.Pbkdf2(password, salt, 310_000, HashAlgorithmName.SHA256, 32);
static string HashToken(string token) =>
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

record RegisterRequest(string? Username, string? Password);
record LoginRequest(string? Username, string? Password);
record AuthResponse(string AccessToken, string Username, DateTimeOffset ExpiresUtc);
record UserInfo(long Id, string Username, string CreatedUtc);
