using System.Text.Json;
using SpirtStrike.Core;
using SpirtStrike.Models;

namespace SpirtStrike.Services;

public sealed class StatisticsService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    public List<TrainingResult> Load()
    {
        AppPaths.EnsureCreated();
        try
        {
            if (!File.Exists(AppPaths.Statistics)) return [];
            return JsonSerializer.Deserialize<List<TrainingResult>>(File.ReadAllText(AppPaths.Statistics)) ?? [];
        }
        catch (JsonException) { return []; }
    }
    public void Save(IEnumerable<TrainingResult> results)
    {
        AppPaths.EnsureCreated();
        File.WriteAllText(AppPaths.Statistics, JsonSerializer.Serialize(results, Options));
    }
    public void Clear() => Save([]);
}