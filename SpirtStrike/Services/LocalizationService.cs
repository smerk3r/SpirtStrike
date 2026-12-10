using System.Text.Json;

namespace SpirtStrike.Services;

public sealed class LocalizationService
{
    public IReadOnlyList<string> SupportedLanguages { get; } =
    ["en","ru","et","lv","lt","de","fr","es","pt","it","nl","pl","cs","sk","uk","tr","ar","zh-CN","zh-TW","ja","ko","hi","id","vi","th","sv","no","da","fi","el","ro","hu","bg","hr","sr"];

    public Dictionary<string, string> Load(string language)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Localization", $"{language}.json");
        if (!File.Exists(path)) path = Path.Combine(AppContext.BaseDirectory, "Localization", "en.json");
        if (!File.Exists(path)) return new();
        try { return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path)) ?? new(); }
        catch (JsonException) { return new(); }
    }
}