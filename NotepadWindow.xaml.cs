using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace ClaudeDesktopPet;

public partial class NotepadWindow : Window
{
    private readonly DispatcherTimer _hideTimer = new();
    private readonly DispatcherTimer _typeTimer = new();
    private readonly Random _rng = new();
    private bool _fromLeft;
    private bool _isClosing;
    private string _fullMessage = string.Empty;
    private int _typedLength;
    private bool _cursorBlink = true;
    private int _blinkTicks;

    public NotepadWindow()
    {
        InitializeComponent();
        Title = Loc.NotepadDefaultTitle;
        TitleText.Text = Loc.NotepadDefaultTitle;
        MenuFileText.Text = Loc.MenuFile;
        MenuEditText.Text = Loc.MenuEdit;
        MenuFormatText.Text = Loc.MenuFormat;
        MenuViewText.Text = Loc.MenuView;
        MenuHelpText.Text = Loc.MenuHelp;
        StatusLineColText.Text = Loc.StatusLineCol;

        _hideTimer.Tick += (_, _) => SlideOut();
        _typeTimer.Interval = TimeSpan.FromMilliseconds(42);
        _typeTimer.Tick += OnTypeTick;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.MakeToolWindow(hwnd);
    }

    public void PrepareForPull(string title, string message, bool fromLeft, double topY)
    {
        _hideTimer.Stop();
        _typeTimer.Stop();
        _isClosing = false;
        _fromLeft = fromLeft;

        TitleText.Text = string.IsNullOrWhiteSpace(title)
            ? Loc.NotepadDefaultTitle
            : $"{title}{Loc.NotepadSuffix}";

        _fullMessage = message;
        _typedLength = 0;
        _cursorBlink = true;
        _blinkTicks = 0;
        MessageText.Text = "|";

        var work = SystemParameters.WorkArea;
        BeginAnimation(LeftProperty, null);

        double minY = work.Top + 24;
        double maxY = Math.Max(minY, work.Bottom - Height - 32);
        Top = Math.Clamp(topY, minY, maxY);

        Left = _fromLeft ? work.Left - Width + 12 : work.Right - 12;
        Topmost = true;
        Show();
    }

    public void SetPullLeft(double left)
    {
        BeginAnimation(LeftProperty, null);
        Left = left;
    }

    public void FinishPull(TimeSpan? duration = null)
    {
        _typeTimer.Start();
        double totalMs = Math.Max(5500, _fullMessage.Length * 55 + 3800);
        _hideTimer.Interval = duration ?? TimeSpan.FromMilliseconds(totalMs);
        _hideTimer.Start();
    }

    public void ShowNote(string title, string message, TimeSpan? duration = null)
    {
        var work = SystemParameters.WorkArea;
        bool fromLeft = _rng.Next(2) == 0;
        double minY = work.Top + work.Height * 0.22;
        double maxY = Math.Max(minY, work.Bottom - Height - 85);
        double topY = minY + _rng.NextDouble() * (maxY - minY);

        PrepareForPull(title, message, fromLeft, topY);

        double startX = Left;
        double targetX = fromLeft ? work.Left + 10 : work.Right - Width - 10;

        var slideIn = new DoubleAnimation(startX, targetX, TimeSpan.FromMilliseconds(420))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        slideIn.Completed += (_, _) => FinishPull(duration);
        BeginAnimation(LeftProperty, slideIn);
    }

    private void OnTypeTick(object? sender, EventArgs e)
    {
        if (_typedLength < _fullMessage.Length)
        {
            _typedLength++;
            MessageText.Text = _fullMessage[.._typedLength] + "|";
        }
        else
        {
            _blinkTicks++;
            if (_blinkTicks % 10 == 0)
            {
                _cursorBlink = !_cursorBlink;
                MessageText.Text = _fullMessage + (_cursorBlink ? "|" : "");
            }
        }
    }

    public void SlideOut()
    {
        if (_isClosing || !IsVisible) return;
        _isClosing = true;
        _hideTimer.Stop();
        _typeTimer.Stop();

        var work = SystemParameters.WorkArea;
        double targetX = _fromLeft ? work.Left - Width - 30 : work.Right + 30;

        var slideOut = new DoubleAnimation(Left, targetX, TimeSpan.FromMilliseconds(320))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };
        slideOut.Completed += (_, _) =>
        {
            Hide();
            _isClosing = false;
        };
        BeginAnimation(LeftProperty, slideOut);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        SlideOut();
    }

    private void Note_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        SlideOut();
    }
}
