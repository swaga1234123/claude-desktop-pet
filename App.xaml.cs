using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;

namespace ClaudeDesktopPet;

public partial class App : System.Windows.Application
{
    private Forms.NotifyIcon? _trayIcon;
    private PetWindow? _petWindow;
    private Icon? _generatedIcon;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            args.Handled = true;
            System.Windows.MessageBox.Show(
                $"Oops! Error:\n{args.Exception.Message}",
                "Claude Desktop Pet",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Fatal error:\n{ex.Message}",
                    "Claude Desktop Pet",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        };

        _petWindow = new PetWindow();
        _petWindow.ExitRequested += ShutdownApp;
        _petWindow.Show();

        SetupTrayIcon();
    }

    private void SetupTrayIcon()
    {
        _generatedIcon = CreateMascotIcon();

        var menu = new Forms.ContextMenuStrip();

        var dropHatItem = new Forms.ToolStripMenuItem(Loc.MenuDropHat);
        dropHatItem.Click += (_, _) => _petWindow?.DropHatNow();
        menu.Items.Add(dropHatItem);

        var randomNoteItem = new Forms.ToolStripMenuItem(Loc.MenuOpenNotepad);
        randomNoteItem.Click += (_, _) => _petWindow?.ShowRandomNoteNow();
        menu.Items.Add(randomNoteItem);

        var snowItem = new Forms.ToolStripMenuItem(Loc.MenuThrowSnowball);
        snowItem.Click += (_, _) => _petWindow?.ThrowSnowballNow();
        menu.Items.Add(snowItem);

        var trollItem = new Forms.ToolStripMenuItem(Loc.MenuTrollCursor);
        trollItem.Click += (_, _) => _petWindow?.StealCursorNow();
        menu.Items.Add(trollItem);

        var sleepItem = new Forms.ToolStripMenuItem(Loc.MenuToggleSleep);
        sleepItem.Click += (_, _) => _petWindow?.ToggleSleepMode();
        menu.Items.Add(sleepItem);

        var hatMenu = new Forms.ToolStripMenuItem(Loc.MenuHatStyle);
        hatMenu.DropDownItems.Add(Loc.HatRed, null, (_, _) => _petWindow?.SetHatStyle("red"));
        hatMenu.DropDownItems.Add(Loc.HatPurple, null, (_, _) => _petWindow?.SetHatStyle("purple"));
        hatMenu.DropDownItems.Add(Loc.HatParty, null, (_, _) => _petWindow?.SetHatStyle("party"));
        hatMenu.DropDownItems.Add(Loc.HatGlasses, null, (_, _) => _petWindow?.SetHatStyle("glasses"));
        menu.Items.Add(hatMenu);

        menu.Items.Add(new Forms.ToolStripSeparator());

        var dcOpenItem = new Forms.ToolStripMenuItem(Loc.MenuTestDiscord);
        dcOpenItem.Click += (_, _) => _petWindow?.ShowDiscordOpenDemo();
        menu.Items.Add(dcOpenItem);

        var dcCallItem = new Forms.ToolStripMenuItem(Loc.MenuTestDiscordCall);
        dcCallItem.Click += (_, _) => _petWindow?.ShowDiscordCallDemo();
        menu.Items.Add(dcCallItem);

        menu.Items.Add(new Forms.ToolStripSeparator());

        var autoItem = new Forms.ToolStripMenuItem(Loc.MenuAutoEvents)
        {
            Checked = true,
            CheckOnClick = true
        };
        autoItem.CheckedChanged += (_, _) =>
        {
            if (_petWindow != null)
                _petWindow.AutoEventsEnabled = autoItem.Checked;
        };
        menu.Items.Add(autoItem);

        var exitItem = new Forms.ToolStripMenuItem(Loc.MenuExit);
        exitItem.Click += (_, _) => ShutdownApp();
        menu.Items.Add(exitItem);

        _trayIcon = new Forms.NotifyIcon
        {
            Icon = _generatedIcon,
            Text = "Claude Desktop Pet",
            ContextMenuStrip = menu,
            Visible = true
        };

        _trayIcon.DoubleClick += (_, _) => _petWindow?.DropHatNow();
    }

    private static Icon CreateMascotIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
        g.Clear(Color.Transparent);

        // Flat pixel Claude body (no outline)
        using var bodyBrush = new SolidBrush(Color.FromArgb(217, 119, 87));
        g.FillRectangle(bodyBrush, 6, 13, 20, 11);
        // Ears/arms
        g.FillRectangle(bodyBrush, 3, 16, 3, 4);
        g.FillRectangle(bodyBrush, 26, 16, 3, 4);
        // 4 staggered pixel legs
        g.FillRectangle(bodyBrush, 8, 24, 3, 6);
        g.FillRectangle(bodyBrush, 12, 24, 3, 4);
        g.FillRectangle(bodyBrush, 17, 24, 3, 6);
        g.FillRectangle(bodyBrush, 21, 24, 3, 4);

        // Square pixel eyes
        using var eyeBrush = new SolidBrush(Color.FromArgb(15, 15, 15));
        g.FillRectangle(eyeBrush, 10, 16, 3, 3);
        g.FillRectangle(eyeBrush, 19, 16, 3, 3);

        // Red pixel Santa hat
        using var hatBrush = new SolidBrush(Color.FromArgb(217, 41, 41));
        g.FillRectangle(hatBrush, 12, 7, 11, 4);
        g.FillRectangle(hatBrush, 15, 4, 8, 4);
        g.FillRectangle(hatBrush, 20, 5, 5, 3);
        // White cuff & pom-pom
        using var whiteBrush = new SolidBrush(Color.White);
        g.FillRectangle(whiteBrush, 10, 10, 15, 3);
        g.FillRectangle(whiteBrush, 24, 6, 4, 4);

        IntPtr hIcon = bmp.GetHicon();
        return Icon.FromHandle(hIcon);
    }

    private void ShutdownApp()
    {
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }
        _generatedIcon?.Dispose();
        _petWindow?.Close();
        Shutdown();
    }
}
