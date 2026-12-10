using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Animation;
using Avalonia.Animation.Easings;

namespace SpirtStrike.CrossPlatform;

public partial class MainWindow : Window
{
    private readonly LocalAccounts _accounts = new();
    private readonly Grid _root;
    private int _intro;
    private bool _register;
    private TextBox _login = null!;
    private TextBox _nickname = null!;
    private TextBox _password = null!;
    private TextBox _repeat = null!;
    private TextBlock _error = null!;
    private StackPanel _authFields = null!;

    private static readonly IBrush Panel = new SolidColorBrush(Color.Parse("#191F2B"));
    private static readonly IBrush Accent = new SolidColorBrush(Color.Parse("#8065FF"));
    private static readonly IBrush Muted = new SolidColorBrush(Color.Parse("#AEB3C5"));

    public MainWindow()
    {
        InitializeComponent();
        _root = this.FindControl<Grid>("Root")!;
        ShowIntro();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private TextBlock Text(string value, double size, bool bold = false, IBrush? color = null) =>
        new() { Text = value, FontSize = size, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
            Foreground = color ?? Brushes.White, TextWrapping = TextWrapping.Wrap };

    private Border Card(Control child, double padding = 28) =>
        new() { Background = Panel, CornerRadius = new CornerRadius(18), Padding = new Thickness(padding), Child = child };

    private Button MakeButton(string label, Action click)
    {
        var b = new Button { Content = label, Height = 48, Background = Accent, Foreground = Brushes.White,
            FontWeight = FontWeight.Bold, HorizontalContentAlignment = HorizontalAlignment.Center };
        b.Click += (_, _) => click();
        return b;
    }

    private async Task FadeSwap(Control next)
    {
        _root.Children.Clear();
        next.Opacity = 0;
        _root.Children.Add(next);
        await Task.Delay(35);
        for (var i = 1; i <= 10; i++)
        {
            next.Opacity = i / 10.0;
            await Task.Delay(22);
        }
    }

    private StackPanel Centered(params Control[] controls)
    {
        var stack = new StackPanel { Spacing = 16, VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Stretch, MaxWidth = 440 };
        foreach (var c in controls) stack.Children.Add(c);
        return stack;
    }

    private void ShowIntro()
    {
        var title = Text("Привет.", 42, true);
        var body = Text("Рады видеть тебя в SpirtStrike.", 16, color: Muted);
        var next = MakeButton("ПРОДОЛЖИТЬ  →", async () =>
        {
            _intro++;
            if (_intro == 1) { title.Text = "Новый Counter-Strike — от другого создателя."; body.Text = "Собственный стиль, тренировки и соревновательный дух SpirtStrike."; }
            else if (_intro == 2) { title.Text = "Зарегистрируйся или войди в аккаунт."; body.Text = "Твой профиль и прогресс будут сохранены."; next.Content = "К АККАУНТУ  →"; }
            else { await ShowAuth(); return; }
            await FadeSwap(Card(Centered(Text("SPIRTSTRIKE", 12, true, Accent), title, body, next), 36));
        });
        _ = FadeSwap(Card(Centered(Text("SPIRTSTRIKE", 12, true, Accent), title, body, next), 36));
    }

    private async Task ShowAuth()
    {
        _login = new TextBox { Watermark = "Логин", Height = 44 };
        _nickname = new TextBox { Watermark = "Никнейм в игре (необязательно)", Height = 44 };
        _password = new TextBox { Watermark = "Пароль", PasswordChar = '●', Height = 44 };
        _repeat = new TextBox { Watermark = "Повтори пароль", PasswordChar = '●', Height = 44 };
        _error = Text("", 12, color: new SolidColorBrush(Color.Parse("#FF879B")));
        _authFields = new StackPanel { Spacing = 12 };
        var tabs = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        var loginTab = MakeButton("ВХОД", () => SetMode(false));
        var registerTab = MakeButton("РЕГИСТРАЦИЯ", () => SetMode(true));
        tabs.Children.Add(loginTab); tabs.Children.Add(registerTab);
        var submit = MakeButton("ВОЙТИ В SPIRTSTRIKE", () =>
        {
            var result = _register
                ? _accounts.Register(_login.Text ?? "", _nickname.Text ?? "", _password.Text ?? "", _repeat.Text ?? "")
                : _accounts.Login(_login.Text ?? "", _password.Text ?? "");
            if (!result.Ok) { _error.Text = result.Message; return; }
            _ = ShowDashboard(result.Nickname, result.Rank);
        });
        _authFields.Children.Add(_login);
        _authFields.Children.Add(_nickname);
        _authFields.Children.Add(_password);
        _authFields.Children.Add(_repeat);
        _authFields.Children.Add(_error);
        _authFields.Children.Add(submit);
        SetMode(false);
        await FadeSwap(Card(Centered(Text("SPIRTLOG ACCOUNT", 12, true, Accent),
            Text("Добро пожаловать", 32, true),
            Text("Создай аккаунт или войди в существующий.", 14, color: Muted),
            tabs, _authFields,
            Text("Аккаунт сохраняется локально на этом устройстве.", 11, color: Muted)), 32));
    }

    private void SetMode(bool register)
    {
        _register = register;
        if (_nickname is null) return;
        _nickname.IsVisible = register;
        _repeat.IsVisible = register;
        _error.Text = "";
    }

    private async Task ShowDashboard(string nickname, string rank)
    {
        var welcome = Centered(Text("SPIRTSTRIKE", 13, true, Accent),
            Text("Привет, " + nickname + "!", 36, true),
            Text("Ранг: " + rank, 16, color: Muted),
            Text("Тренировочный центр", 22, true),
            Text("Твой профиль создан. Здесь будут тренировки, друзья и рейтинги.", 14, color: Muted),
            MakeButton("НАЧАТЬ ТРЕНИРОВКУ", () => { }));
        await FadeSwap(Card(welcome, 38));
    }
}