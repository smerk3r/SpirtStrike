namespace SpirtStrike.Models;

public sealed class AppSettings
{
    public string Language { get; set; } = "en";
    public string Theme { get; set; } = "dark";
    public int MinimumFpsTarget { get; set; } = 90;
    public int TargetFps { get; set; } = 0;
    public string GraphicsQuality { get; set; } = "medium";
    public bool ReduceAnimations { get; set; }
    public bool SoundEnabled { get; set; } = true;
    public double MasterVolume { get; set; } = 0.8;
    public string PlayerName { get; set; } = "Player";
}