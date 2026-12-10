using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SpirtStrike;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(35) };
    private readonly Random _random = new();
    private readonly List<double> _results = new();
    private readonly string _statsPath;
    private DateTime _goAt;
    private bool _waiting;
    private bool _ready;
    private bool _visualMode;
    private int _rounds;
    private double _best = double.MaxValue;

    public MainWindow() : this("Player", "player", "Rookie") { }

    public MainWindow(string displayName, string username, string rank)
    {
        InitializeComponent();
        ProfileText.Text = displayName;
        RankText.Text = rank.ToUpperInvariant() + "  •  @" + username;
        var safeUser = string.Concat(username.Where(char.IsLetterOrDigit));
        _statsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SpirtStrike", "Profiles", safeUser, "stats.json");
        _timer.Tick += Timer_Tick;
        LoadStats();
        UpdateStats();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        _waiting = true; _ready = false;
        CurrentResultText.Text = "—";
        PlayArea.IsEnabled = true;
        PlayArea.Background = Brush("#242B3B");
        PlayArea.Content = _visualMode ? "FIND THE UNIQUE SYMBOL" : "WAIT FOR GREEN…";
        StartButton.IsEnabled = false;
        _timer.Interval = TimeSpan.FromMilliseconds(_random.Next(1500, 4200));
        _timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _timer.Stop();
        if (_visualMode) { ShowVisualTarget(); return; }
        _ready = true; _goAt = DateTime.UtcNow;
        PlayArea.Background = Brush("#168B62");
        PlayArea.Content = "CLICK NOW!";
    }

    private void PlayArea_Click(object sender, RoutedEventArgs e)
    {
        if (!_waiting) return;
        if (!_ready)
        {
            _timer.Stop(); _waiting = false; StartButton.IsEnabled = true;
            PlayArea.Background = Brush("#873E52"); PlayArea.Content = "TOO EARLY — TRY AGAIN";
            CurrentResultText.Text = "False start"; return;
        }
        double ms = (DateTime.UtcNow - _goAt).TotalMilliseconds;
        _waiting = false; _ready = false; _rounds++; _results.Add(ms);
        if (ms < _best) _best = ms;
        CurrentResultText.Text = $"{ms:0} ms"; LastResultText.Text = $"{ms:0} ms";
        PlayArea.Background = Brush("#242B3B"); PlayArea.Content = "NICE! ROUND COMPLETE";
        StartButton.IsEnabled = true; SaveStats(); UpdateStats();
    }

    private void ShowVisualTarget()
    {
        _ready = true; _goAt = DateTime.UtcNow;
        PlayArea.Background = Brush("#30285A");
        PlayArea.Content = "◆   ●   ◆   ▲   ◆\n\nClick the different symbol: ▲";
    }

    private void ReactionMode_Click(object sender, RoutedEventArgs e)
    {
        _visualMode = false; ModeTitle.Text = "REACTION TEST";
        InstructionText.Text = "Press START. Wait until the panel turns green, then click it as quickly as you can.";
        ResetRound(); PlayArea.Content = "PRESS START TO BEGIN";
    }

    private void VisualMode_Click(object sender, RoutedEventArgs e)
    {
        _visualMode = true; ModeTitle.Text = "VISUAL SCAN";
        InstructionText.Text = "Press START, then quickly identify the different symbol shown in the panel.";
        ResetRound(); PlayArea.Content = "PRESS START TO BEGIN";
    }

    private void ResetRound()
    {
        PlayArea.Background = Brush("#242B3B"); _waiting = false; _ready = false;
        _timer.Stop(); StartButton.IsEnabled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _results.Clear(); _rounds = 0; _best = double.MaxValue;
        LastResultText.Text = "—"; CurrentResultText.Text = "—";
        SaveStats(); UpdateStats();
    }

    private void UpdateStats()
    {
        BestText.Text = _best == double.MaxValue ? "—" : $"{_best:0} ms";
        AverageText.Text = _results.Count == 0 ? "—" : $"{_results.Average():0} ms";
        RoundsText.Text = _rounds.ToString();
    }

    private void LoadStats()
    {
        try
        {
            if (!File.Exists(_statsPath)) return;
            var data = JsonSerializer.Deserialize<StatsData>(File.ReadAllText(_statsPath));
            if (data is null) return;
            _results.AddRange(data.Results); _rounds = data.Rounds; _best = data.Best;
            if (_results.Count > 0) LastResultText.Text = $"{_results[^1]:0} ms";
        }
        catch { /* A damaged stats file must not prevent startup. */ }
    }

    private void SaveStats()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_statsPath)!);
            File.WriteAllText(_statsPath, JsonSerializer.Serialize(new StatsData(_rounds, _best, _results)));
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static SolidColorBrush Brush(string color) => new((Color)ColorConverter.ConvertFromString(color));
    private sealed record StatsData(int Rounds, double Best, List<double> Results);
}
