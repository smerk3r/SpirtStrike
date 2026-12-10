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
    private readonly string _statsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SpirtStrike", "stats.json");
    private Stopwatch? _stopwatch;
    private DateTime _goAt;
    private bool _waiting;
    private bool _ready;
    private bool _visualMode;
    private int _rounds;
    private double _best = double.MaxValue;

    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick += Timer_Tick;
        LoadStats();
        UpdateStats();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        _waiting = true;
        _ready = false;
        _stopwatch = null;
        StatusText.Text = "GET READY";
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
        if (_visualMode)
        {
            ShowVisualTarget();
            return;
        }

        _ready = true;
        _goAt = DateTime.UtcNow;
        PlayArea.Background = Brush("#168B62");
        PlayArea.Content = "CLICK NOW!";
        StatusText.Text = "GO!";
    }

    private void PlayArea_Click(object sender, RoutedEventArgs e)
    {
        if (!_waiting)
        {
            return;
        }

        if (!_ready)
        {
            _timer.Stop();
            _waiting = false;
            StartButton.IsEnabled = true;
            StatusText.Text = "TOO EARLY";
            PlayArea.Background = Brush("#873E52");
            PlayArea.Content = "TOO EARLY — TRY AGAIN";
            CurrentResultText.Text = "False start";
            return;
        }

        double ms = (DateTime.UtcNow - _goAt).TotalMilliseconds;
        _waiting = false;
        _ready = false;
        _rounds++;
        _results.Add(ms);
        if (ms < _best) _best = ms;
        CurrentResultText.Text = $"{ms:0} ms";
        LastResultText.Text = $"{ms:0} ms";
        PlayArea.Background = Brush("#242B3B");
        PlayArea.Content = "NICE! ROUND COMPLETE";
        StatusText.Text = "RESULT SAVED";
        StartButton.IsEnabled = true;
        SaveStats();
        UpdateStats();
    }

    private void ShowVisualTarget()
    {
        _ready = true;
        _goAt = DateTime.UtcNow;
        PlayArea.Background = Brush("#30285A");
        PlayArea.Content = "◆   ●   ◆   ▲   ◆\n\nClick the different symbol: ▲";
        StatusText.Text = "FIND IT";
    }

    private void ReactionMode_Click(object sender, RoutedEventArgs e)
    {
        _visualMode = false;
        ModeTitle.Text = "REACTION TEST";
        InstructionText.Text = "Press START. Wait until the panel turns green, then click it as quickly as you can.";
        PlayArea.Content = "PRESS START TO BEGIN";
        PlayArea.Background = Brush("#242B3B");
        StatusText.Text = "READY";
        _waiting = false;
        _ready = false;
        _timer.Stop();
        StartButton.IsEnabled = true;
    }

    private void VisualMode_Click(object sender, RoutedEventArgs e)
    {
        _visualMode = true;
        ModeTitle.Text = "VISUAL SCAN";
        InstructionText.Text = "Press START, then quickly identify the different symbol shown in the panel.";
        PlayArea.Content = "PRESS START TO BEGIN";
        PlayArea.Background = Brush("#242B3B");
        StatusText.Text = "READY";
        _waiting = false;
        _ready = false;
        _timer.Stop();
        StartButton.IsEnabled = true;
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _results.Clear();
        _rounds = 0;
        _best = double.MaxValue;
        LastResultText.Text = "—";
        CurrentResultText.Text = "—";
        SaveStats();
        UpdateStats();
    }

    private void UpdateStats()
    {
        BestText.Text = double.IsPositiveInfinity(_best) || _best == double.MaxValue ? "—" : $"{_best:0} ms";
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
            _results.AddRange(data.Results);
            _rounds = data.Rounds;
            _best = data.Best;
            if (_results.Count > 0) LastResultText.Text = $"{_results[^1]:0} ms";
        }
        catch
        {
            // A damaged local statistics file should not prevent the app from opening.
        }
    }

    private void SaveStats()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_statsPath)!);
            File.WriteAllText(_statsPath, JsonSerializer.Serialize(
                new StatsData(_rounds, _best, _results)));
        }
        catch (IOException)
        {
            StatusText.Text = "SAVE UNAVAILABLE";
        }
        catch (UnauthorizedAccessException)
        {
            StatusText.Text = "SAVE UNAVAILABLE";
        }
    }

    private static SolidColorBrush Brush(string color) =>
        new((Color)ColorConverter.ConvertFromString(color));

    private sealed record StatsData(int Rounds, double Best, List<double> Results);
}