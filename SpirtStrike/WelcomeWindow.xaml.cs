using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using SpirtStrike.Models;
using SpirtStrike.Services;

namespace SpirtStrike;

public partial class WelcomeWindow : Window
{
    private readonly LocalAccountService _accounts = new();
    private int _introStep;
    private bool _registerMode;

    public WelcomeWindow()
    {
        InitializeComponent();
    }

    private async void IntroNext_Click(object sender, RoutedEventArgs e)
    {
        if (_introStep == 0)
        {
            IntroTitle.Text = "Новый Counter-Strike — от другого создателя.";
            IntroBody.Text = "Знакомая соревновательная атмосфера, собственный стиль SpirtStrike и новые возможности.";
            _introStep++;
            await AnimateIntro();
            return;
        }
        if (_introStep == 1)
        {
            IntroTitle.Text = "Зарегистрируйся или войди в аккаунт.";
            IntroBody.Text = "Твой никнейм, статистика и игровой профиль будут сохранены.";
            IntroNextButton.Content = "К АККАУНТУ  →";
            _introStep++;
            await AnimateIntro();
            return;
        }

        await AnimateOut(IntroPanel);
        IntroPanel.Visibility = Visibility.Collapsed;
        AuthPanel.Visibility = Visibility.Visible;
        await AnimateIn(AuthPanel);
        UsernameBox.Focus();
    }

    private async Task AnimateIntro()
    {
        var titleTransform = new System.Windows.Media.TranslateTransform(28, 0);
        var bodyTransform = new System.Windows.Media.TranslateTransform(28, 0);
        IntroTitle.RenderTransform = titleTransform;
        IntroBody.RenderTransform = bodyTransform;
        var animation = new DoubleAnimation(28, 0, TimeSpan.FromMilliseconds(360))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
        titleTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
        bodyTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
        IntroTitle.BeginAnimation(OpacityProperty, new DoubleAnimation(0.25, 1, TimeSpan.FromMilliseconds(360)));
        IntroBody.BeginAnimation(OpacityProperty, new DoubleAnimation(0.25, 1, TimeSpan.FromMilliseconds(420)));
        await Task.Delay(430);
    }

    private static async Task AnimateOut(UIElement element)
    {
        var transform = new System.Windows.Media.TranslateTransform(0, 0);
        element.RenderTransform = transform;
        var move = new DoubleAnimation(0, -55, TimeSpan.FromMilliseconds(360));
        var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(360));
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, move);
        element.BeginAnimation(OpacityProperty, fade);
        await Task.Delay(380);
    }

    private static async Task AnimateIn(UIElement element)
    {
        var transform = new System.Windows.Media.TranslateTransform(55, 0);
        element.RenderTransform = transform;
        var move = new DoubleAnimation(55, 0, TimeSpan.FromMilliseconds(420))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, move);
        element.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(420)));
        await Task.Delay(440);
    }

    private void LoginTab_Click(object sender, RoutedEventArgs e) => SetMode(false);
    private void RegisterTab_Click(object sender, RoutedEventArgs e) => SetMode(true);

    private void SetMode(bool register)
    {
        _registerMode = register;
        ErrorText.Text = "";
        NicknamePanel.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
        RepeatPasswordPanel.Visibility = register ? Visibility.Visible : Visibility.Collapsed;
        LoginTab.Background = register ? System.Windows.Media.Brushes.Transparent : Brush("#665C45B8");
        RegisterTab.Background = register ? Brush("#665C45B8") : System.Windows.Media.Brushes.Transparent;
        LoginTab.Foreground = register ? Brush("#AEB3C5") : System.Windows.Media.Brushes.White;
        RegisterTab.Foreground = register ? System.Windows.Media.Brushes.White : Brush("#AEB3C5");
        SubmitButton.Content = register ? "СОЗДАТЬ АККАУНТ" : "ВОЙТИ В SPIRTSTRIKE";
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        (bool Success, string Message, LocalAccount? Account) result = _registerMode
            ? _accounts.Register(UsernameBox.Text, NicknameBox.Text, PasswordBox.Password, RepeatPasswordBox.Password)
            : _accounts.Login(UsernameBox.Text, PasswordBox.Password);

        if (!result.Success || result.Account is null)
        {
            ErrorText.Text = result.Message;
            return;
        }

        var main = new MainWindow(result.Account.DisplayName, result.Account.Username, result.Account.Rank);
        main.Show();
        Close();
    }

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private static System.Windows.Media.Brush Brush(string value) =>
        new System.Windows.Media.BrushConverter().ConvertFromString(value) as System.Windows.Media.Brush
        ?? System.Windows.Media.Brushes.White;
}
