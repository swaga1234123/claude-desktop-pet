using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace ClaudeDesktopPet;

internal sealed class EffectsSurface : FrameworkElement
{
    private struct Footprint
    {
        public double X;
        public double Y;
        public double Life;
        public double MaxLife;
    }

    private struct Snowball
    {
        public double X;
        public double Y;
        public double Vx;
        public double Vy;
        public double Life;
    }

    private struct Splash
    {
        public double X;
        public double Y;
        public double Vx;
        public double Vy;
        public double Size;
        public double Life;
        public double MaxLife;
    }

    private readonly List<Footprint> _footprints = new();
    private readonly List<Snowball> _snowballs = new();
    private readonly List<Splash> _splashes = new();
    private readonly Random _rng = new();

    private static readonly SolidColorBrush PrintBrush = Freeze(Color.FromArgb(145, 226, 236, 255));
    private static readonly SolidColorBrush BallBrush = Freeze(Color.FromRgb(248, 251, 255));
    private static readonly SolidColorBrush BallShade = Freeze(Color.FromArgb(120, 175, 200, 235));

    private static SolidColorBrush Freeze(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    public bool HasActiveEffects => _footprints.Count > 0 || _snowballs.Count > 0 || _splashes.Count > 0;

    public void AddFootprint(double x, double y)
    {
        if (_footprints.Count > 45)
            _footprints.RemoveAt(0);
        _footprints.Add(new Footprint { X = x, Y = y, Life = 2.8, MaxLife = 2.8 });
    }

    public void LaunchSnowball(double startX, double startY, double targetX, double targetY)
    {
        double flightTime = 0.72;
        double g = 620;
        double vx = (targetX - startX) / flightTime;
        double vy = (targetY - startY - 0.5 * g * flightTime * flightTime) / flightTime;
        _snowballs.Add(new Snowball { X = startX, Y = startY, Vx = vx, Vy = vy, Life = flightTime });
    }

    public void Step(double dt)
    {
        bool dirty = HasActiveEffects;

        for (int i = _footprints.Count - 1; i >= 0; i--)
        {
            var f = _footprints[i];
            f.Life -= dt;
            if (f.Life <= 0) _footprints.RemoveAt(i);
            else _footprints[i] = f;
        }

        for (int i = _snowballs.Count - 1; i >= 0; i--)
        {
            var b = _snowballs[i];
            b.Life -= dt;
            b.Vy += 620 * dt;
            b.X += b.Vx * dt;
            b.Y += b.Vy * dt;

            if (b.Life <= 0)
            {
                SpawnSplash(b.X, b.Y);
                _snowballs.RemoveAt(i);
            }
            else
            {
                _snowballs[i] = b;
            }
        }

        for (int i = _splashes.Count - 1; i >= 0; i--)
        {
            var s = _splashes[i];
            s.Life -= dt;
            s.Vy += 420 * dt;
            s.X += s.Vx * dt;
            s.Y += s.Vy * dt;
            if (s.Life <= 0) _splashes.RemoveAt(i);
            else _splashes[i] = s;
        }

        if (dirty) InvalidateVisual();
    }

    private void SpawnSplash(double x, double y)
    {
        for (int i = 0; i < 10; i++)
        {
            double ang = _rng.NextDouble() * Math.PI * 2;
            double spd = 45 + _rng.NextDouble() * 115;
            _splashes.Add(new Splash
            {
                X = x,
                Y = y,
                Vx = Math.Cos(ang) * spd,
                Vy = Math.Sin(ang) * spd - 45,
                Size = 2.0 + _rng.NextDouble() * 2.5,
                Life = 0.55 + _rng.NextDouble() * 0.25,
                MaxLife = 0.8
            });
        }
    }

    protected override void OnRender(DrawingContext dc)
    {
        for (int i = 0; i < _footprints.Count; i++)
        {
            var f = _footprints[i];
            double op = Math.Clamp(f.Life / f.MaxLife, 0, 1);
            dc.PushOpacity(op * 0.55);
            dc.DrawRectangle(PrintBrush, null, new Rect(f.X - 3, f.Y - 1, 6, 3));
            dc.Pop();
        }

        for (int i = 0; i < _snowballs.Count; i++)
        {
            var b = _snowballs[i];
            dc.DrawEllipse(BallBrush, null, new System.Windows.Point(b.X, b.Y), 5.5, 5.5);
            dc.DrawEllipse(BallShade, null, new System.Windows.Point(b.X + 1.5, b.Y + 1.8), 2.5, 2.0);
        }

        for (int i = 0; i < _splashes.Count; i++)
        {
            var s = _splashes[i];
            dc.PushOpacity(Math.Clamp(s.Life / s.MaxLife, 0, 1));
            dc.DrawRectangle(BallBrush, null, new Rect(s.X, s.Y, s.Size, s.Size));
            dc.Pop();
        }
    }
}

public partial class EffectsWindow : Window
{
    public EffectsWindow()
    {
        InitializeComponent();
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.MakeClickThroughOverlay(hwnd);
    }

    public void AddFootprint(double screenX, double screenY)
    {
        Surface.AddFootprint(screenX - Left, screenY - Top);
    }

    public void LaunchSnowball(double fromX, double fromY, double toX, double toY)
    {
        Surface.LaunchSnowball(fromX - Left, fromY - Top, toX - Left, toY - Top);
    }

    public void Step(double dt)
    {
        Surface.Step(dt);
    }
}
