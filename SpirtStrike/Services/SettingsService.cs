using System.Text.Json;
using SpirtStrike.Core;
using SpirtStrike.Models;

namespace SpirtStrike.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    public AppSettings Load()
    {
        AppPaths.EnsureCreated();
        try
        {
            if (File.Exists(AppPaths.Settings))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(AppPaths.Settings)) ?? new();
        }
        catch (JsonException) { }
        return new AppSettings();
    }
    public void Save(AppSettings settings)
    {
        AppPaths.EnsureCreated();
        File.WriteAllText(AppPaths.Settings, JsonSerializer.Serialize(settings, Options));
    }
}