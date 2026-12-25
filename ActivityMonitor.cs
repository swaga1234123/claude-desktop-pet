using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ClaudeDesktopPet;

internal sealed class NotepadEventArgs(string title, string message, string mood = "sassy") : EventArgs
{
    public string Title { get; } = title;
    public string Message { get; } = message;
    public string Mood { get; } = mood;
}

internal sealed class ActivityMonitor
{
    private readonly Random _rng = new();
    private string _lastProcessName = string.Empty;
    private string _lastTitle = string.Empty;
    private bool _wasInDiscordCall;
    private bool _wasDiscordOpen;
    private bool _initialized;
    private DateTime _lastNoteTime = DateTime.UtcNow;
    private DateTime _nextRandomNoteTime;
    private DateTime _lastCategoryTime = DateTime.MinValue;
    private DateTime _lastMusicNoteTime = DateTime.MinValue;
    private DateTime _lastNightNoteTime = DateTime.MinValue;
    private string _lastCategory = string.Empty;

    public bool IsAudioPlayingNow { get; private set; }

    private static readonly HashSet<string> GameProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "cs2", "csgo", "dota2", "valorant", "valorant-win64-shipping",
        "minecraft", "javaw", "robloxplayerbeta", "steam", "epicgameslauncher",
        "cyberpunk2077", "gta5", "eldenring", "fortniteclient-win64-shipping",
        "league of legends", "overwatch", "apex", "r5apex", "terraria"
    };

    private static readonly HashSet<string> CodeProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "code", "devenv", "rider64", "pycharm64", "idea64", "webstorm64",
        "windowsterminal", "cmd", "powershell", "pwsh", "notepad++"
    };

    private static readonly HashSet<string> BrowserProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "chrome", "msedge", "firefox", "opera", "brave", "yandex"
    };

    private static readonly HashSet<string> ChatProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "telegram", "whatsapp", "slack", "skype", "teams"
    };

    public event EventHandler<NotepadEventArgs>? NotepadRequested;

    public ActivityMonitor()
    {
        // First random pull-out note happens naturally ~28-48s after launch
        _nextRandomNoteTime = DateTime.UtcNow.AddSeconds(28 + _rng.Next(20));
    }

    public void Tick()
    {
        var now = DateTime.UtcNow;

        bool inDiscordCall = IsDiscordUsingMicrophone();
        bool isDiscordRunning = IsProcessRunning("Discord", "DiscordPTB", "DiscordCanary");
        string procName = GetForegroundProcessName();
        string title = NativeMethods.GetForegroundWindowTitle();
        IsAudioPlayingNow = IsOtherAudioPlaying();

        // First tick: record baseline state so we NEVER trigger falsely on startup!
        if (!_initialized)
        {
            _initialized = true;
            _wasInDiscordCall = inDiscordCall;
            _wasDiscordOpen = isDiscordRunning;
            _lastProcessName = procName;
            _lastTitle = title;
            return;
        }

        // 1. Discord call JUST started (false -> true)
        if (inDiscordCall && !_wasInDiscordCall)
        {
            _wasInDiscordCall = true;
            RaiseNote(string.Empty, Pick(Loc.DiscordCallMessages), "jealous", force: true);
            return;
        }
        _wasInDiscordCall = inDiscordCall;

        // 2. Discord JUST opened or user switched TO Discord window
        bool isDiscordFocused = procName.Contains("discord", StringComparison.OrdinalIgnoreCase);
        bool wasDiscordFocused = _lastProcessName.Contains("discord", StringComparison.OrdinalIgnoreCase);
        bool discordJustLaunched = isDiscordRunning && !_wasDiscordOpen;
        bool discordJustFocused = isDiscordFocused && !wasDiscordFocused;

        _wasDiscordOpen = isDiscordRunning;

        if (discordJustLaunched || discordJustFocused)
        {
            _lastProcessName = procName;
            _lastTitle = title;

            if (inDiscordCall)
            {
                RaiseNote(string.Empty, Pick(Loc.DiscordCallMessages), "jealous", force: true);
            }
            else if (CanShowCategory("discord", now, TimeSpan.FromSeconds(45)))
            {
                RaiseNote(string.Empty, Pick(Loc.DiscordOpenMessages), "sassy", force: true);
            }
            return;
        }

        // 3. Other foreground app switches
        bool switchedApp = !string.Equals(procName, _lastProcessName, StringComparison.OrdinalIgnoreCase);
        _lastProcessName = procName;
        _lastTitle = title;

        if (switchedApp && !string.IsNullOrWhiteSpace(procName))
        {
            if (procName.Equals("ClaudeDesktopPet", StringComparison.OrdinalIgnoreCase))
                return;

            if (GameProcesses.Contains(procName) && CanShowCategory("game", now, TimeSpan.FromSeconds(120)))
            {
                RaiseNote(string.Empty, Pick(Loc.GameMessages), "funny");
                return;
            }

            if (CodeProcesses.Contains(procName) && CanShowCategory("code", now, TimeSpan.FromSeconds(120)))
            {
                RaiseNote(string.Empty, Pick(Loc.CodeMessages), "proud");
                return;
            }

            if (ChatProcesses.Contains(procName) && CanShowCategory("chat", now, TimeSpan.FromSeconds(120)))
            {
                RaiseNote(string.Empty, Pick(Loc.ChatMessages), "curious");
                return;
            }

            if (BrowserProcesses.Contains(procName) && CanShowCategory("browser", now, TimeSpan.FromSeconds(150)))
            {
                if (title.Contains("youtube", StringComparison.OrdinalIgnoreCase))
                    RaiseNote(string.Empty, Loc.YouTubeMessage, "sassy");
                else
                    RaiseNote(string.Empty, Pick(Loc.BrowserMessages), "curious");
                return;
            }
        }

        // 4. Idle check (user hasn't touched mouse/keyboard for 2.5 minutes)
        if (NativeMethods.GetIdleTime() > TimeSpan.FromMinutes(2.5) &&
            (now - _lastNoteTime) > TimeSpan.FromMinutes(2.5))
        {
            RaiseNote(string.Empty, Pick(Loc.IdleMessages), "sleepy");
            return;
        }

        // 4.5 Late night sleep reminder (22:00 - 06:59)
        int hour = DateTime.Now.Hour;
        if ((hour >= 22 || hour < 7) && (now - _lastNightNoteTime) > TimeSpan.FromMinutes(15) &&
            (now - _lastNoteTime) > TimeSpan.FromSeconds(50))
        {
            _lastNightNoteTime = now;
            RaiseNote(string.Empty, Pick(Loc.NightSleepMessages), "sleepy");
            return;
        }

        // 4.6 Music reaction note
        if (IsAudioPlayingNow && !inDiscordCall &&
            (now - _lastMusicNoteTime) > TimeSpan.FromMinutes(3) &&
            (now - _lastNoteTime) > TimeSpan.FromSeconds(45) &&
            _rng.NextDouble() < 0.08)
        {
            _lastMusicNoteTime = now;
            RaiseNote(string.Empty, Pick(Loc.MusicMessages), "happy");
            return;
        }

        // 5. Random funny note pull-out (scheduled every ~35-80s!)
        if (now >= _nextRandomNoteTime)
        {
            TriggerRandomNote();
        }
    }

    public void TriggerRandomNote()
    {
        RaiseNote(string.Empty, Pick(Loc.RandomFunnyMessages), "funny", force: true);
    }

    public void TriggerDiscordDemo()
    {
        RaiseNote(string.Empty, Pick(Loc.DiscordOpenMessages), "sassy", force: true);
    }

    public void TriggerDiscordCallDemo()
    {
        RaiseNote(string.Empty, Pick(Loc.DiscordCallMessages), "jealous", force: true);
    }

    private bool CanShowCategory(string category, DateTime now, TimeSpan cooldown)
    {
        if (_lastCategory == category && (now - _lastCategoryTime) < cooldown)
            return false;
        _lastCategory = category;
        _lastCategoryTime = now;
        return true;
    }

    private void RaiseNote(string title, string message, string mood, bool force = false)
    {
        var now = DateTime.UtcNow;
        if (!force && (now - _lastNoteTime) < TimeSpan.FromSeconds(18))
            return;

        _lastNoteTime = now;
        // Schedule next random pull-out note in 35 to 80 seconds
        _nextRandomNoteTime = now.AddSeconds(35 + _rng.Next(46));
        NotepadRequested?.Invoke(this, new NotepadEventArgs(title, message, mood));
    }

    private string Pick(string[] list) => list[_rng.Next(list.Length)];

    private static string GetForegroundProcessName()
    {
        try
        {
            uint pid = NativeMethods.GetForegroundProcessId();
            if (pid == 0) return string.Empty;
            using var p = Process.GetProcessById((int)pid);
            return p.ProcessName;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static bool IsProcessRunning(params string[] names)
    {
        foreach (var name in names)
        {
            try
            {
                var procs = Process.GetProcessesByName(name);
                bool any = procs.Length > 0;
                foreach (var p in procs) p.Dispose();
                if (any) return true;
            }
            catch
            {
            }
        }
        return false;
    }

    private static bool IsOtherAudioPlaying()
    {
        try
        {
            var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            if (enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out var device) != 0 || device == null)
                return false;

            Guid iid = typeof(IAudioSessionManager2).GUID;
            if (device.Activate(ref iid, 0, IntPtr.Zero, out var obj) != 0 || obj is not IAudioSessionManager2 manager)
                return false;

            if (manager.GetSessionEnumerator(out var sessionEnum) != 0 || sessionEnum == null)
                return false;

            sessionEnum.GetCount(out int count);
            for (int i = 0; i < count; i++)
            {
                if (sessionEnum.GetSession(i, out var session) != 0 || session == null)
                    continue;

                try
                {
                    if (session is not IAudioSessionControl2 session2)
                        continue;

                    session2.GetState(out var state);
                    if (state != AudioSessionState.AudioSessionStateActive)
                        continue;

                    session2.GetProcessId(out uint pid);
                    if (pid == 0) continue;

                    using var p = Process.GetProcessById((int)pid);
                    string pn = p.ProcessName;
                    if (pn.Contains("discord", StringComparison.OrdinalIgnoreCase) ||
                        pn.Equals("ClaudeDesktopPet", StringComparison.OrdinalIgnoreCase))
                        continue;

                    return true;
                }
                catch
                {
                }
                finally
                {
                    Marshal.ReleaseComObject(session);
                }
            }
        }
        catch
        {
        }
        return false;
    }

    private static bool IsDiscordUsingMicrophone()
    {
        try
        {
            var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            if (enumerator.GetDefaultAudioEndpoint(EDataFlow.eCapture, ERole.eCommunications, out var device) != 0 || device == null)
            {
                if (enumerator.GetDefaultAudioEndpoint(EDataFlow.eCapture, ERole.eConsole, out device) != 0 || device == null)
                    return false;
            }

            Guid iid = typeof(IAudioSessionManager2).GUID;
            if (device.Activate(ref iid, 0, IntPtr.Zero, out var obj) != 0 || obj is not IAudioSessionManager2 manager)
                return false;

            if (manager.GetSessionEnumerator(out var sessionEnum) != 0 || sessionEnum == null)
                return false;

            sessionEnum.GetCount(out int count);
            for (int i = 0; i < count; i++)
            {
                if (sessionEnum.GetSession(i, out var session) != 0 || session == null)
                    continue;

                try
                {
                    if (session is not IAudioSessionControl2 session2)
                        continue;

                    session2.GetState(out var state);
                    if (state != AudioSessionState.AudioSessionStateActive)
                        continue;

                    session2.GetProcessId(out uint pid);
                    if (pid == 0) continue;

                    using var p = Process.GetProcessById((int)pid);
                    if (p.ProcessName.Contains("discord", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                catch
                {
                    // Process might have exited
                }
                finally
                {
                    Marshal.ReleaseComObject(session);
                }
            }
        }
        catch
        {
            // Ignore audio COM errors on systems without microphone
        }

        return false;
    }
}
