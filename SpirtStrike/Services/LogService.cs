using SpirtStrike.Core;

namespace SpirtStrike.Services;

public sealed class LogService
{
    private readonly object _sync = new();
    public void Write(string message, Exception? exception = null)
    {
        AppPaths.EnsureCreated();
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message} {exception}\n";
        lock (_sync) File.AppendAllText(Path.Combine(AppPaths.Logs, $"spirtstrike-{DateTime.Now:yyyyMMdd}.log"), line);
    }
}