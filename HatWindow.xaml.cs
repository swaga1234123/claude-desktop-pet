using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace ClaudeDesktopPet;

public partial class HatWindow : Window
{
    public event EventHandler? HatClicked;

    public bool IsClickable { get; set; }

    public HatWindow()
    {
        InitializeComponent();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.MakeToolWindow(hwnd);
    }

    public void SetHatStyle(string style)
    {
        WinterHatGroup.Visibility = Visibility.Collapsed;
        PartyHatGroup.Visibility = Visibility.Collapsed;
        GlassesGroup.Visibility = Visibility.Collapsed;

        switch (style)
        {
            case "purple":
                WinterHatGroup.Visibility = Visibility.Visible;
                ColorWinterHat(
                    Color.FromRgb(139, 92, 246),
                    Color.FromRgb(155, 115, 250),
                    Color.FromRgb(196, 181, 253));
                break;
            case "party":
                PartyHatGroup.Visibility = Visibility.Visible;
                break;
            case "glasses":
                GlassesGroup.Visibility = Visibility.Visible;
                break;
            default:
                WinterHatGroup.Visibility = Visibility.Visible;
                ColorWinterHat(
                    Color.FromRgb(217, 41, 41),
                    Color.FromRgb(229, 57, 53),
                    Color.FromRgb(235, 83, 83));
                break;
        }
    }

    private void ColorWinterHat(Color main, Color tip, Color hi)
    {
        var bMain = new SolidColorBrush(main);
        var bTip = new SolidColorBrush(tip);
        var bHi = new SolidColorBrush(hi);
        HatPart1.Fill = bMain;
        HatPart2.Fill = bMain;
        HatPart3.Fill = bMain;
        HatPart4.Fill = bMain;
        HatPart5.Fill = bTip;
        HatPart6.Fill = bMain;
        HatHi1.Fill = bHi;
        HatHi2.Fill = bHi;
    }

    public void SetRotation(double angle) => HatRotate.Angle = angle;

    public void SetScale(double scaleX, double scaleY)
    {
        HatScale.ScaleX = scaleX;
        HatScale.ScaleY = scaleY;
    }

    public void SetPulseVisible(bool visible)
    {
        PulseRing.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        HatShadow.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public System.Windows.Point CenterScreenPoint()
    {
        return new System.Windows.Point(Left + Width * 0.5, Top + Height - 18);
    }

    private void Hat_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!IsClickable) return;
        e.Handled = true;
        HatClicked?.Invoke(this, EventArgs.Empty);
    }
}
