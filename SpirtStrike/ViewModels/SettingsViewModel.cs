using SpirtStrike.Models;
using SpirtStrike.Services;

namespace SpirtStrike.ViewModels;

public sealed class SettingsViewModel : ViewModelBase
{
    private readonly SettingsService _service = new();
    public AppSettings Settings { get; }
    public IReadOnlyList<string> Languages { get; } = new LocalizationService().SupportedLanguages;
    public SettingsViewModel() => Settings = _service.Load();
    public void Save() => _service.Save(Settings);
}