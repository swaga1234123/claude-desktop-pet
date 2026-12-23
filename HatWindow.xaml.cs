using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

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

    public void SetRotation(double angle)
    {
        HatRotate.Angle = angle;
    }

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

    /// <summary>
    /// Visual center of the hat on screen in WPF DIP coordinates.
    /// </summary>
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
