using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace ClaudeDesktopPet;

public partial class PetWindow : Window
{
    private enum HatState
    {
        OnHead,
        Falling,
        OnGroundWaiting,
        JumpingBack
    }

    private enum PullState
    {
        None,
        GoingToEdge,
        DraggingOut
    }

    private readonly HatWindow _hatWindow = new();
    private readonly NotepadWindow _notepadWindow = new();
    private readonly EffectsWindow _effectsWindow = new();
    private readonly ActivityMonitor _monitor = new();
    private readonly DispatcherTimer _loopTimer = new();
    private readonly DispatcherTimer _activityTimer = new();
    private readonly DispatcherTimer _speechTimer = new();
    private readonly DispatcherTimer _moodResetTimer = new();
    private readonly Random _rng = new();

    private bool _autoEventsEnabled = true;

    // Movement & full-screen roaming
    private double _targetX;
    private double _targetY;
    private double _walkSpeed = 78;
    private double _idleCountdown = 1.6;
    private double _animTime;
    private double _blinkTimer = 2.6;
    private bool _isBlinking;
    private int _facing = 1;

    // Dragging Claude
    private bool _isDragging;
    private System.Windows.Point _dragStartMouse;
    private double _dragStartLeft;
    private double _dragStartTop;
    private bool _dragMoved;

    // Hat state & rock-solid physics
    private HatState _hatState = HatState.OnHead;
    private double _hatX, _hatY, _hatVx, _hatVy, _hatRot;
    private double _jumpStartX, _jumpStartY;
    private int _hatBounces;
    private double _hatFallCountdown = 48;
    private double _jumpBackProgress;

    // Cursor grab prank
    private bool _isGrabbingCursor;
    private double _grabProgress;
    private double _grabCooldown;
    private double _grabTargetX, _grabTargetY;
    private double _lastSetCursorX, _lastSetCursorY;
    private double _grabStartCursorX, _grabStartCursorY;
    private bool _grabDoneOnceThisDrop;

    // Pull-out notepad state (Claude physically drags Notepad from screen edge!)
    private PullState _pullState = PullState.None;
    private bool _pullFromLeft;
    private double _pullNoteTopY;
    private string _pullTitle = string.Empty;
    private string _pullMessage = string.Empty;
    private string _pullMood = "sassy";
    private double _visibilityCheckTimer;

    private string _hatStyle = "red";
    private bool _isSleeping;
    private bool _manualSleep;
    private bool _isTrollGrab;
    private double _footprintTimer;
    private double _snowballCountdown = 95;
    private double _trollCursorCountdown = 140;
    private double _sleepBubbleTimer;
    private double _musicJumpTimer;

    // Jump bounce offset
    private double _jumpOffset;
    private double _jumpVelocity;

    public event Action? ExitRequested;

    public bool AutoEventsEnabled
    {
        get => _autoEventsEnabled;
        set => _autoEventsEnabled = value;
    }

    public PetWindow()
    {
        InitializeComponent();

        _hatWindow.HatClicked += (_, _) => StartHatJumpBack();
        _monitor.NotepadRequested += (_, e) => Dispatcher.Invoke(() =>
        {
            if (!_autoEventsEnabled) return;
            ShowNotepad(e.Title, e.Message, e.Mood);
        });

        _speechTimer.Tick += (_, _) =>
        {
            SpeechBubble.Visibility = Visibility.Collapsed;
            _speechTimer.Stop();
        };

        _moodResetTimer.Tick += (_, _) =>
        {
            _moodResetTimer.Stop();
            if (_hatState == HatState.OnHead)
                SetEyes("normal");
        };

        var work = SystemParameters.WorkArea;
        Left = work.Left + work.Width * 0.55;
        Top = GetBottomGroundTop();
        _targetX = Left;
        _targetY = Top;

        _loopTimer.Interval = TimeSpan.FromMilliseconds(16);
        _loopTimer.Tick += OnFrame;
        _loopTimer.Start();

        _activityTimer.Interval = TimeSpan.FromMilliseconds(1200);
        _activityTimer.Tick += (_, _) =>
        {
            if (_autoEventsEnabled)
                _monitor.Tick();
        };
        _activityTimer.Start();

        Loaded += (_, _) =>
        {
            _effectsWindow.Show();
            Say(Loc.SayHi, 2.8);
            Topmost = true;
        };
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.MakeToolWindow(hwnd);
    }

    protected override void OnClosed(EventArgs e)
    {
        _loopTimer.Stop();
        _activityTimer.Stop();
        _speechTimer.Stop();
        _moodResetTimer.Stop();
        _hatWindow.Close();
        _notepadWindow.Close();
        _effectsWindow.Close();
        base.OnClosed(e);
    }

    private double GetBottomGroundTop()
    {
        return SystemParameters.WorkArea.Bottom - Height + 4;
    }

    private double GetHatGroundTop()
    {
        return SystemParameters.WorkArea.Bottom - _hatWindow.Height + 8;
    }

    private System.Windows.Point GetHeadHatWindowPos()
    {
        double hatCenterX = Left + Width * 0.5 + (_facing >= 0 ? 4 : -4);
        double hatTopY = Top + Height - 66 + _jumpOffset;
        return new System.Windows.Point(hatCenterX - _hatWindow.Width * 0.5, hatTopY);
    }

    #region Public Actions

    public void SetHatStyle(string style)
    {
        _hatStyle = style;
        _hatWindow.SetHatStyle(style);

        HeadHat.Visibility = Visibility.Collapsed;
        HeadGlasses.Visibility = Visibility.Collapsed;
        HeadWinterHatGroup.Visibility = Visibility.Collapsed;
        HeadPartyHatGroup.Visibility = Visibility.Collapsed;

        if (_hatState != HatState.OnHead)
            return;

        switch (style)
        {
            case "purple":
                HeadHat.Visibility = Visibility.Visible;
                HeadWinterHatGroup.Visibility = Visibility.Visible;
                ColorHeadWinterHat(
                    System.Windows.Media.Color.FromRgb(139, 92, 246),
                    System.Windows.Media.Color.FromRgb(155, 115, 250),
                    System.Windows.Media.Color.FromRgb(196, 181, 253));
                break;
            case "party":
                HeadHat.Visibility = Visibility.Visible;
                HeadPartyHatGroup.Visibility = Visibility.Visible;
                break;
            case "glasses":
                HeadGlasses.Visibility = Visibility.Visible;
                break;
            default:
                HeadHat.Visibility = Visibility.Visible;
                HeadWinterHatGroup.Visibility = Visibility.Visible;
                ColorHeadWinterHat(
                    System.Windows.Media.Color.FromRgb(217, 41, 41),
                    System.Windows.Media.Color.FromRgb(229, 57, 53),
                    System.Windows.Media.Color.FromRgb(235, 83, 83));
                break;
        }
    }

    private void ColorHeadWinterHat(System.Windows.Media.Color main, System.Windows.Media.Color tip, System.Windows.Media.Color hi)
    {
        var bMain = new System.Windows.Media.SolidColorBrush(main);
        var bTip = new System.Windows.Media.SolidColorBrush(tip);
        var bHi = new System.Windows.Media.SolidColorBrush(hi);
        HeadHatPart1.Fill = bMain;
        HeadHatPart2.Fill = bMain;
        HeadHatPart3.Fill = bMain;
        HeadHatPart4.Fill = bMain;
        HeadHatPart5.Fill = bTip;
        HeadHatPart6.Fill = bMain;
        HeadHatHi1.Fill = bHi;
        HeadHatHi2.Fill = bHi;
    }

    public void ThrowSnowballNow()
    {
        if (_isSleeping) return;
        var work = SystemParameters.WorkArea;
        double startX = Left + Width * 0.5;
        double startY = Top + Height * 0.5;
        double targetX = work.Left + 80 + _rng.NextDouble() * (work.Width - 160);
        double targetY = work.Top + 80 + _rng.NextDouble() * (work.Height - 160);

        _facing = targetX >= startX ? 1 : -1;
        BodyScale.ScaleX = _facing;
        _effectsWindow.LaunchSnowball(startX, startY, targetX, targetY);
        Say(Loc.SaySnowball, 1.5);
        TriggerJump(140);
    }

    public void StealCursorNow()
    {
        if (_isSleeping || !NativeMethods.GetCursorPos(out var pt)) return;

        var work = SystemParameters.WorkArea;
        _isTrollGrab = true;
        _isGrabbingCursor = true;
        _grabProgress = 0;

        _grabStartCursorX = pt.X;
        _grabStartCursorY = pt.Y;
        _lastSetCursorX = pt.X;
        _lastSetCursorY = pt.Y;

        var source = PresentationSource.FromVisual(this);
        double dpiX = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
        double dpiY = source?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;

        double targetDipX = pt.X / dpiX < work.Left + work.Width * 0.5
            ? work.Right - 140
            : work.Left + 140;
        double targetDipY = work.Top + 120 + _rng.NextDouble() * Math.Max(100, work.Height - 240);

        _grabTargetX = targetDipX * dpiX;
        _grabTargetY = targetDipY * dpiY;
        Say(Loc.SayCatchMe, 2.2);
        SetEyes("sassy");
        _moodResetTimer.Stop();
        _moodResetTimer.Interval = TimeSpan.FromSeconds(2.6);
        _moodResetTimer.Start();
    }

    public void ToggleSleepMode()
    {
        _manualSleep = !_manualSleep;
        _isSleeping = _manualSleep;
        if (_isSleeping)
        {
            SetEyes("sleep");
            Say(Loc.SaySleep, 3.0);
        }
        else
        {
            SetEyes("normal");
            BodyTilt.Angle = 0;
            TriggerJump(160);
        }
    }

    public void DropHatNow()
    {
        if (_hatState != HatState.OnHead)
            return;

        _isSleeping = false;
        _manualSleep = false;
        _hatState = HatState.Falling;
        _hatBounces = 0;
        _grabDoneOnceThisDrop = false;
        _grabCooldown = 1.2;

        HeadHat.Visibility = Visibility.Collapsed;
        HeadGlasses.Visibility = Visibility.Collapsed;
        _hatWindow.SetHatStyle(_hatStyle);

        var work = SystemParameters.WorkArea;
        var startPos = GetHeadHatWindowPos();

        _hatX = Math.Clamp(startPos.X, work.Left + 8, work.Right - _hatWindow.Width - 8);
        _hatY = Math.Clamp(startPos.Y, work.Top + 8, GetHatGroundTop());

        double dir = _rng.Next(2) == 0 ? -1 : 1;
        if (_hatX < work.Left + 240) dir = 1;
        if (_hatX > work.Right - 240) dir = -1;

        _hatVx = dir * (120 + _rng.NextDouble() * 110);
        _hatVy = -(210 + _rng.NextDouble() * 75);
        _hatRot = 0;

        _hatWindow.IsClickable = false;
        _hatWindow.SetPulseVisible(false);
        _hatWindow.SetScale(1, 1);
        _hatWindow.SetRotation(0);
        _hatWindow.Left = _hatX;
        _hatWindow.Top = _hatY;
        _hatWindow.Topmost = true;
        _hatWindow.Show();

        SetEyes("sad");
        Say(Loc.SayOhHat, 2.8);
        TriggerJump(150);
    }

    public void ShowRandomNoteNow()
    {
        var msg = Loc.RandomFunnyMessages[_rng.Next(Loc.RandomFunnyMessages.Length)];
        ShowNotepad(string.Empty, msg, "funny");
    }

    public void ShowDiscordOpenDemo() => _monitor.TriggerDiscordDemo();
    public void ShowDiscordCallDemo() => _monitor.TriggerDiscordCallDemo();

    public void ShowNotepad(string title, string message, string mood = "sassy")
    {
        // Don't start another pull if Claude is already fetching a note
        if (_pullState != PullState.None)
            return;

        // If hat is on ground, don't distract from grabbing it — just say briefly
        if (_hatState != HatState.OnHead)
            return;

        var work = SystemParameters.WorkArea;
        double petCenterX = Left + Width * 0.5;
        _pullFromLeft = petCenterX < work.Left + work.Width * 0.5;

        double minY = work.Top + work.Height * 0.22;
        double maxY = Math.Max(minY, work.Bottom - _notepadWindow.Height - 75);
        _pullNoteTopY = minY + _rng.NextDouble() * (maxY - minY);

        _pullTitle = title;
        _pullMessage = message;
        _pullMood = mood;
        _pullState = PullState.GoingToEdge;

        Say(Loc.SayWait, 1.8);
    }

    #endregion

    #region Main 60 FPS Loop

    private void OnFrame(object? sender, EventArgs e)
    {
        double dt = 0.016;
        _animTime += dt;

        // Ensure Claude never vanishes behind fullscreen/other windows or loses visibility
        _visibilityCheckTimer += dt;
        if (_visibilityCheckTimer >= 1.0)
        {
            _visibilityCheckTimer = 0;
            if (!IsVisible) Show();
            Topmost = true;
            if (_hatState is HatState.Falling or HatState.OnGroundWaiting or HatState.JumpingBack)
            {
                if (!_hatWindow.IsVisible) _hatWindow.Show();
                _hatWindow.Topmost = true;
            }
        }

        UpdateJumpPhysics(dt);
        UpdateBlinking(dt);
        _effectsWindow.Step(dt);

        bool nightHour = DateTime.Now.Hour >= 22 || DateTime.Now.Hour < 7;
        bool shouldAutoSleep = nightHour && NativeMethods.GetIdleTime() > TimeSpan.FromMinutes(2) && _hatState == HatState.OnHead && _pullState == PullState.None;
        _isSleeping = _manualSleep || shouldAutoSleep;

        if (!_isDragging)
        {
            if (_isSleeping)
                UpdateSleeping(dt);
            else if (_pullState != PullState.None)
                UpdatePullingNotepad(dt);
            else
                UpdateRoaming(dt);
        }

        UpdateHatPhysics(dt);
        UpdateCursorGrab(dt);
        UpdateAutoHatDrop(dt);
        UpdateRandomFun(dt);
    }

    private void UpdateSleeping(double dt)
    {
        SetEyes("sleep");
        BodyTilt.Angle = 7 + Math.Sin(_animTime * 1.4) * 1.5;
        AnimateLegs(walking: false, fast: false);
        _sleepBubbleTimer -= dt;
        if (_sleepBubbleTimer <= 0)
        {
            _sleepBubbleTimer = 4.2;
            Say(Loc.SaySleep, 2.2);
        }
    }

    private void UpdateRandomFun(double dt)
    {
        if (!_autoEventsEnabled || _isSleeping || _isDragging || _hatState != HatState.OnHead || _pullState != PullState.None)
            return;

        _snowballCountdown -= dt;
        if (_snowballCountdown <= 0)
        {
            _snowballCountdown = 85 + _rng.NextDouble() * 75;
            ThrowSnowballNow();
        }

        _trollCursorCountdown -= dt;
        if (_trollCursorCountdown <= 0)
        {
            _trollCursorCountdown = 150 + _rng.NextDouble() * 110;
            StealCursorNow();
        }
    }

    private void UpdatePullingNotepad(double dt)
    {
        var work = SystemParameters.WorkArea;
        double edgePetX = _pullFromLeft ? work.Left - 8 : work.Right - Width + 8;
        double edgePetY = _pullNoteTopY + _notepadWindow.Height * 0.5 - Height * 0.65;
        edgePetY = Math.Clamp(edgePetY, work.Top + 20, GetBottomGroundTop());

        if (_pullState == PullState.GoingToEdge)
        {
            double dx = edgePetX - Left;
            double dy = edgePetY - Top;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double sprintSpeed = 290;

            if (dist > 6)
            {
                double step = Math.Min(dist, sprintSpeed * dt);
                Left += (dx / dist) * step;
                Top += (dy / dist) * step;
                _facing = dx >= 0 ? 1 : -1;
                BodyScale.ScaleX = _facing;
                BodyTilt.Angle = Math.Sin(_animTime * 16) * 3.0;
                AnimateLegs(walking: true, fast: true);
            }
            else
            {
                // Arrived at edge — grab Notepad and start pulling it out!
                Left = edgePetX;
                Top = edgePetY;
                _notepadWindow.PrepareForPull(_pullTitle, _pullMessage, _pullFromLeft, _pullNoteTopY);
                _pullState = PullState.DraggingOut;
                _facing = _pullFromLeft ? 1 : -1;
                BodyScale.ScaleX = _facing;
                Say(Loc.SayHop, 1.2);
            }
        }
        else if (_pullState == PullState.DraggingOut)
        {
            double targetNoteLeft = _pullFromLeft
                ? work.Left + 14
                : work.Right - _notepadWindow.Width - 14;
            double pullSpeed = 340;
            double dx = targetNoteLeft - _notepadWindow.Left;

            if (Math.Abs(dx) > 4)
            {
                double step = Math.Sign(dx) * Math.Min(Math.Abs(dx), pullSpeed * dt);
                double nextNoteLeft = _notepadWindow.Left + step;
                _notepadWindow.SetPullLeft(nextNoteLeft);

                // Keep Claude attached to the leading edge of Notepad while pulling it out!
                double gripX = _pullFromLeft
                    ? nextNoteLeft + _notepadWindow.Width - 18
                    : nextNoteLeft - Width + 18;
                Left = Math.Clamp(gripX, work.Left - 10, work.Right - Width + 10);
                Top = Math.Clamp(edgePetY, work.Top + 20, GetBottomGroundTop());

                BodyTilt.Angle = _pullFromLeft ? -5 : 5;
                AnimateLegs(walking: true, fast: true);
            }
            else
            {
                // Finished pulling out Notepad — release and type message!
                _notepadWindow.SetPullLeft(targetNoteLeft);
                _notepadWindow.FinishPull();

                _pullState = PullState.None;
                BodyTilt.Angle = 0;
                _targetX = Left;
                _targetY = Top;
                _idleCountdown = 2.6;

                SetEyes(_pullMood);
                _moodResetTimer.Stop();
                _moodResetTimer.Interval = TimeSpan.FromSeconds(4.5);
                _moodResetTimer.Start();
                TriggerJump(170);
            }
        }
    }

    private void UpdateJumpPhysics(double dt)
    {
        if (_jumpOffset < 0 || _jumpVelocity != 0)
        {
            _jumpOffset += _jumpVelocity * dt;
            _jumpVelocity += 980 * dt;
            if (_jumpOffset >= 0)
            {
                _jumpOffset = 0;
                _jumpVelocity = 0;
            }
            BodyBounce.Y = _jumpOffset;
            double shadowScale = Math.Clamp(1.0 + _jumpOffset / 120.0, 0.5, 1.0);
            GroundShadow.Opacity = 0.25 * shadowScale;
        }
    }

    private void TriggerJump(double strength = 210)
    {
        if (_jumpOffset == 0)
            _jumpVelocity = -strength;
    }

    private void UpdateBlinking(double dt)
    {
        if (EyesNormal.Visibility != Visibility.Visible) return;

        _blinkTimer -= dt;
        if (_blinkTimer <= 0)
        {
            _isBlinking = !_isBlinking;
            LeftEye.Height = _isBlinking ? 2 : 9;
            RightEye.Height = _isBlinking ? 2 : 9;
            Canvas.SetTop(LeftEye, _isBlinking ? 52 : 48);
            Canvas.SetTop(RightEye, _isBlinking ? 52 : 48);
            _blinkTimer = _isBlinking ? 0.1 : 2.3 + _rng.NextDouble() * 3.0;
        }
    }

    /// <summary>
    /// Walks freely across the entire screen (taskbar + anywhere on the desktop!).
    /// </summary>
    private void UpdateRoaming(double dt)
    {
        var work = SystemParameters.WorkArea;
        double minX = work.Left + 8;
        double maxX = work.Right - Width - 8;
        double minY = work.Top + 40;
        double maxY = GetBottomGroundTop();

        if (_hatState == HatState.OnGroundWaiting)
        {
            // Look toward fallen hat and pace slightly
            double hatCenter = _hatWindow.Left + _hatWindow.Width * 0.5;
            double petCenter = Left + Width * 0.5;
            _facing = hatCenter >= petCenter ? 1 : -1;
            BodyScale.ScaleX = _facing;

            BodyBounce.X = Math.Sin(_animTime * 9.5) * 1.4;
            Canvas.SetTop(LeftArm, 45 + Math.Sin(_animTime * 15) * 3);
            Canvas.SetTop(RightArm, 45 - Math.Sin(_animTime * 15) * 3);
            AnimateLegs(walking: true, fast: true);
            return;
        }

        BodyBounce.X = 0;

        double dx = _targetX - Left;
        double dy = _targetY - Top;
        double dist = Math.Sqrt(dx * dx + dy * dy);

        if (dist > 4)
        {
            double step = Math.Min(dist, _walkSpeed * dt);
            Left = Math.Clamp(Left + (dx / dist) * step, minX, maxX);
            Top = Math.Clamp(Top + (dy / dist) * step, minY, maxY);

            if (Math.Abs(dx) > 2)
            {
                _facing = dx >= 0 ? 1 : -1;
                BodyScale.ScaleX = _facing;
            }

            // Leave subtle pixel footprints while walking!
            _footprintTimer += dt;
            if (_footprintTimer >= 0.24)
            {
                _footprintTimer = 0;
                _effectsWindow.AddFootprint(Left + Width * 0.5, Top + Height - 7);
            }

            // Show shadow fainter when roaming higher above taskbar
            double heightRatio = Math.Clamp((Top - minY) / Math.Max(1, maxY - minY), 0, 1);
            GroundShadow.Opacity = 0.08 + 0.17 * heightRatio;

            BodyTilt.Angle = Math.Sin(_animTime * 10) * 2.0;
            Canvas.SetTop(LeftArm, 48 + Math.Sin(_animTime * 12) * 2.0);
            Canvas.SetTop(RightArm, 48 - Math.Sin(_animTime * 12) * 2.0);
            AnimateLegs(walking: true, fast: false);
        }
        else if (_monitor.IsAudioPlayingNow && _hatState == HatState.OnHead)
        {
            // Dance to music / YouTube!
            BodyTilt.Angle = Math.Sin(_animTime * 11.5) * 6.5;
            Canvas.SetTop(LeftArm, 45 + Math.Sin(_animTime * 11.5) * 5);
            Canvas.SetTop(RightArm, 45 - Math.Sin(_animTime * 11.5) * 5);
            AnimateLegs(walking: true, fast: true);
            _musicJumpTimer -= dt;
            if (_musicJumpTimer <= 0)
            {
                _musicJumpTimer = 1.6 + _rng.NextDouble() * 1.4;
                TriggerJump(115);
                if (_rng.NextDouble() < 0.25)
                    Say(Loc.SayVibing, 1.6);
            }
        }
        else
        {
            BodyTilt.Angle = 0;
            Canvas.SetTop(LeftArm, 48);
            Canvas.SetTop(RightArm, 48);
            AnimateLegs(walking: false, fast: false);

            _idleCountdown -= dt;
            if (_idleCountdown <= 0)
            {
                // 45% chance to stay on/near taskbar, 55% chance to roam anywhere on screen!
                if (_rng.NextDouble() < 0.45)
                {
                    _targetX = minX + _rng.NextDouble() * (maxX - minX);
                    _targetY = maxY;
                }
                else
                {
                    _targetX = minX + _rng.NextDouble() * (maxX - minX);
                    _targetY = minY + _rng.NextDouble() * (maxY - minY);
                }

                _walkSpeed = 62 + _rng.NextDouble() * 58;
                _idleCountdown = 1.8 + _rng.NextDouble() * 3.8;

                if (_hatState == HatState.OnHead && _rng.NextDouble() < 0.25)
                    TriggerJump(155);
            }
        }
    }

    private void AnimateLegs(bool walking, bool fast)
    {
        if (walking)
        {
            double phase = _animTime * (fast ? 18 : 13);
            double a = Math.Sin(phase) > 0 ? 16 : 11;
            double b = Math.Sin(phase) > 0 ? 11 : 16;
            Leg1.Height = a;
            Leg2.Height = b;
            Leg3.Height = a;
            Leg4.Height = b;
        }
        else
        {
            // Signature Claude Code staggered pixel legs
            Leg1.Height = 16;
            Leg2.Height = 12;
            Leg3.Height = 16;
            Leg4.Height = 12;
        }
    }

    private void UpdateAutoHatDrop(double dt)
    {
        if (!_autoEventsEnabled || _hatState != HatState.OnHead || _isDragging)
            return;

        _hatFallCountdown -= dt;
        if (_hatFallCountdown <= 0)
        {
            _hatFallCountdown = 60 + _rng.NextDouble() * 55;
            DropHatNow();
        }
    }

    #endregion

    #region Rock-Solid Hat Physics & Cursor Grab

    private void UpdateHatPhysics(double dt)
    {
        var work = SystemParameters.WorkArea;
        double minX = work.Left + 8;
        double maxX = work.Right - _hatWindow.Width - 8;
        double ground = GetHatGroundTop();

        if (_hatState == HatState.Falling)
        {
            // Keep visible & topmost every frame during fall
            if (!_hatWindow.IsVisible)
                _hatWindow.Show();
            _hatWindow.Topmost = true;

            _hatVy += 820 * dt;
            _hatX += _hatVx * dt;
            _hatY += _hatVy * dt;
            _hatRot += (_hatVx >= 0 ? 210 : -210) * dt;

            if (_hatX < minX)
            {
                _hatX = minX;
                _hatVx = Math.Abs(_hatVx) * 0.65;
            }
            else if (_hatX > maxX)
            {
                _hatX = maxX;
                _hatVx = -Math.Abs(_hatVx) * 0.65;
            }

            // Never let hat disappear above screen
            if (_hatY < work.Top + 4)
            {
                _hatY = work.Top + 4;
                _hatVy = Math.Abs(_hatVy) * 0.4;
            }

            if (_hatY >= ground)
            {
                _hatY = ground;
                if (_hatBounces < 2 && Math.Abs(_hatVy) > 95)
                {
                    _hatVy = -Math.Abs(_hatVy) * 0.42;
                    _hatVx *= 0.65;
                    _hatBounces++;
                }
                else
                {
                    _hatVy = 0;
                    _hatVx = 0;
                    _hatRot = _rng.Next(2) == 0 ? -12 : 12;
                    _hatState = HatState.OnGroundWaiting;
                    _hatWindow.IsClickable = true;
                    _hatWindow.SetPulseVisible(true);
                    Say(Loc.SayClickHat, 4.5);
                }
            }

            _hatWindow.Left = _hatX;
            _hatWindow.Top = _hatY;
            _hatWindow.SetRotation(_hatRot);
        }
        else if (_hatState == HatState.OnGroundWaiting)
        {
            if (!_hatWindow.IsVisible)
                _hatWindow.Show();

            double wobble = Math.Sin(_animTime * 4.2) * 3.0;
            _hatWindow.SetRotation(_hatRot + wobble);
            _hatWindow.Left = Math.Clamp(_hatX, minX, maxX);
            _hatWindow.Top = ground;

            if (!_grabDoneOnceThisDrop && !_isGrabbingCursor)
            {
                _grabCooldown -= dt;
                if (_grabCooldown <= 0)
                {
                    StartCursorGrab();
                }
            }
        }
        else if (_hatState == HatState.JumpingBack)
        {
            _hatWindow.Topmost = true;
            _jumpBackProgress += dt * 1.95;
            double t = Math.Clamp(_jumpBackProgress, 0, 1);

            var target = GetHeadHatWindowPos();
            double x = _jumpStartX + (target.X - _jumpStartX) * t;
            double y = _jumpStartY + (target.Y - _jumpStartY) * t - Math.Sin(t * Math.PI) * 140;
            double rot = _hatRot + (360 - _hatRot) * t;

            _hatWindow.Left = Math.Clamp(x, minX, maxX);
            _hatWindow.Top = Math.Clamp(y, work.Top + 2, work.Bottom - 20);
            _hatWindow.SetRotation(rot);

            if (t >= 1.0)
            {
                _hatWindow.Hide();
                _hatState = HatState.OnHead;
                SetHatStyle(_hatStyle);
                _hatFallCountdown = 65 + _rng.NextDouble() * 55;
                SetEyes("happy");
                _moodResetTimer.Stop();
                _moodResetTimer.Interval = TimeSpan.FromSeconds(3.0);
                _moodResetTimer.Start();
                TriggerJump(220);
                Say(Loc.SayWarm, 2.5);
            }
        }
    }

    private void StartHatJumpBack()
    {
        if (_hatState != HatState.OnGroundWaiting) return;

        _isGrabbingCursor = false;
        _hatWindow.IsClickable = false;
        _hatWindow.SetPulseVisible(false);

        _jumpStartX = _hatWindow.Left;
        _jumpStartY = _hatWindow.Top;
        _jumpBackProgress = 0;
        _hatState = HatState.JumpingBack;
    }

    private void StartCursorGrab()
    {
        if (!NativeMethods.GetCursorPos(out var pt))
            return;

        _grabDoneOnceThisDrop = true;
        _isGrabbingCursor = true;
        _grabProgress = 0;

        _grabStartCursorX = pt.X;
        _grabStartCursorY = pt.Y;
        _lastSetCursorX = pt.X;
        _lastSetCursorY = pt.Y;

        var hatCenter = _hatWindow.CenterScreenPoint();
        var work = SystemParameters.WorkArea;
        double offsetX = hatCenter.X < work.Left + work.Width * 0.5 ? 58 : -58;

        var source = PresentationSource.FromVisual(this);
        double dpiX = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
        double dpiY = source?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;

        _grabTargetX = (hatCenter.X + offsetX) * dpiX;
        _grabTargetY = (hatCenter.Y + 4) * dpiY;

        Say(Loc.SayCursorHere, 3.0);
    }

    private void UpdateCursorGrab(double dt)
    {
        if (!_isGrabbingCursor) return;

        if (NativeMethods.IsEscapePressed() || NativeMethods.IsLeftMouseDown())
        {
            _isGrabbingCursor = false;
            return;
        }

        if (NativeMethods.GetCursorPos(out var current))
        {
            double driftX = current.X - _lastSetCursorX;
            double driftY = current.Y - _lastSetCursorY;
            if (Math.Sqrt(driftX * driftX + driftY * driftY) > 95)
            {
                _isGrabbingCursor = false;
                return;
            }
        }

        _grabProgress += dt * 1.15;
        double t = Math.Clamp(_grabProgress, 0, 1);
        double ease = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;

        double nx = _grabStartCursorX + (_grabTargetX - _grabStartCursorX) * ease;
        double ny = _grabStartCursorY + (_grabTargetY - _grabStartCursorY) * ease;

        _lastSetCursorX = nx;
        _lastSetCursorY = ny;
        NativeMethods.SetCursorPos((int)Math.Round(nx), (int)Math.Round(ny));

        if (t >= 1.0)
        {
            _isGrabbingCursor = false;
            _isTrollGrab = false;
        }
    }

    #endregion

    #region Expressions & Speech

    private void SetEyes(string mood)
    {
        EyesNormal.Visibility = Visibility.Collapsed;
        EyesHappy.Visibility = Visibility.Collapsed;
        EyesSad.Visibility = Visibility.Collapsed;
        EyesSassy.Visibility = Visibility.Collapsed;
        EyesSleep.Visibility = Visibility.Collapsed;

        switch (mood)
        {
            case "happy":
            case "proud":
                EyesHappy.Visibility = Visibility.Visible;
                break;
            case "sad":
                EyesSad.Visibility = Visibility.Visible;
                break;
            case "sassy":
            case "jealous":
            case "funny":
                EyesSassy.Visibility = Visibility.Visible;
                break;
            case "sleep":
            case "sleepy":
                EyesSleep.Visibility = Visibility.Visible;
                break;
            default:
                EyesNormal.Visibility = Visibility.Visible;
                break;
        }
    }

    private void Say(string text, double seconds = 2.6)
    {
        SpeechText.Text = text;
        SpeechBubble.Visibility = Visibility.Visible;
        _speechTimer.Stop();
        _speechTimer.Interval = TimeSpan.FromSeconds(seconds);
        _speechTimer.Start();
    }

    #endregion

    #region Mouse Interactions on Claude

    private void Pet_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_pullState == PullState.DraggingOut)
        {
            _notepadWindow.FinishPull();
            _pullState = PullState.None;
        }
        else if (_pullState == PullState.GoingToEdge)
        {
            _pullState = PullState.None;
        }

        _isDragging = true;
        _dragMoved = false;
        _dragStartMouse = PointToScreen(e.GetPosition(this));
        _dragStartLeft = Left;
        _dragStartTop = Top;
        CaptureMouse();
    }

    private void Pet_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_isDragging) return;
        var current = PointToScreen(e.GetPosition(this));
        double dx = current.X - _dragStartMouse.X;
        double dy = current.Y - _dragStartMouse.Y;
        if (Math.Abs(dx) > 4 || Math.Abs(dy) > 4)
            _dragMoved = true;

        var source = PresentationSource.FromVisual(this);
        double dpiX = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
        double dpiY = source?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;

        Left = _dragStartLeft + dx / dpiX;
        Top = _dragStartTop + dy / dpiY;
        _targetX = Left;
        _targetY = Top;
    }

    private void Pet_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging) return;
        _isDragging = false;
        ReleaseMouseCapture();

        if (!_dragMoved)
        {
            if (_hatState == HatState.OnGroundWaiting)
            {
                Say(Loc.SayClickHat, 2.4);
                TriggerJump(150);
            }
            else
            {
                var petPhrases = Loc.PetClickPhrases;
                Say(petPhrases[_rng.Next(petPhrases.Length)], 2.2);
                SetEyes("happy");
                _moodResetTimer.Stop();
                _moodResetTimer.Interval = TimeSpan.FromSeconds(2.2);
                _moodResetTimer.Start();
                TriggerJump(200);
            }
        }
    }

    private void Pet_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        var menu = new System.Windows.Controls.ContextMenu();

        var dropItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuDropHat };
        dropItem.Click += (_, _) => DropHatNow();
        menu.Items.Add(dropItem);

        var noteItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuOpenNotepad };
        noteItem.Click += (_, _) => ShowRandomNoteNow();
        menu.Items.Add(noteItem);

        var snowItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuThrowSnowball };
        snowItem.Click += (_, _) => ThrowSnowballNow();
        menu.Items.Add(snowItem);

        var trollItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuTrollCursor };
        trollItem.Click += (_, _) => StealCursorNow();
        menu.Items.Add(trollItem);

        var sleepItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuToggleSleep };
        sleepItem.Click += (_, _) => ToggleSleepMode();
        menu.Items.Add(sleepItem);

        var hatMenu = new System.Windows.Controls.MenuItem { Header = Loc.MenuHatStyle };
        var hatRed = new System.Windows.Controls.MenuItem { Header = Loc.HatRed };
        hatRed.Click += (_, _) => SetHatStyle("red");
        var hatPurple = new System.Windows.Controls.MenuItem { Header = Loc.HatPurple };
        hatPurple.Click += (_, _) => SetHatStyle("purple");
        var hatParty = new System.Windows.Controls.MenuItem { Header = Loc.HatParty };
        hatParty.Click += (_, _) => SetHatStyle("party");
        var hatGlasses = new System.Windows.Controls.MenuItem { Header = Loc.HatGlasses };
        hatGlasses.Click += (_, _) => SetHatStyle("glasses");
        hatMenu.Items.Add(hatRed);
        hatMenu.Items.Add(hatPurple);
        hatMenu.Items.Add(hatParty);
        hatMenu.Items.Add(hatGlasses);
        menu.Items.Add(hatMenu);

        menu.Items.Add(new Separator());

        var dcItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuTestDiscord };
        dcItem.Click += (_, _) => ShowDiscordOpenDemo();
        menu.Items.Add(dcItem);

        var callItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuTestDiscordCall };
        callItem.Click += (_, _) => ShowDiscordCallDemo();
        menu.Items.Add(callItem);

        menu.Items.Add(new Separator());

        var exitItem = new System.Windows.Controls.MenuItem { Header = Loc.MenuExit };
        exitItem.Click += (_, _) => ExitRequested?.Invoke();
        menu.Items.Add(exitItem);

        menu.IsOpen = true;
    }

    #endregion
}
