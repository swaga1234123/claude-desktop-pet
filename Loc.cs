using System.Globalization;

namespace ClaudeDesktopPet;

internal static class Loc
{
    public static bool IsRussian { get; } = DetectRussian();

    private static bool DetectRussian()
    {
        try
        {
            string lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            return lang is "ru" or "uk" or "be" or "kk";
        }
        catch
        {
            return false;
        }
    }

    public static string T(string ru, string en) => IsRussian ? ru : en;

    // Menu items
    public static string MenuDropHat => T("Уронить шапочку", "Drop hat");
    public static string MenuOpenNotepad => T("Открыть блокнот (рандом)", "Pull out Notepad (random)");
    public static string MenuThrowSnowball => T("Кинуть снежок", "Throw snowball");
    public static string MenuTrollCursor => T("Украсть курсор", "Steal cursor");
    public static string MenuToggleSleep => T("Сонный режим (вкл/выкл)", "Toggle sleep mode");
    public static string MenuHatStyle => T("Гардероб", "Wardrobe");
    public static string HatRed => T("Красная шапка", "Red Santa hat");
    public static string HatPurple => T("Фиолетовая шапка", "Purple winter hat");
    public static string HatParty => T("Праздничный колпак", "Party cone hat");
    public static string HatGlasses => T("Крутые очки 😎", "Cool sunglasses 😎");
    public static string MenuTestDiscord => T("Тест: открыл Discord", "Test: opened Discord");
    public static string MenuTestDiscordCall => T("Тест: звонок в Discord", "Test: Discord call");
    public static string MenuAutoEvents => T("Авто-события", "Auto events");
    public static string MenuExit => T("Выход", "Exit");

    // Notepad chrome
    public static string NotepadDefaultTitle => T("Безымянный — Блокнот", "Untitled — Notepad");
    public static string NotepadSuffix => T(" — Блокнот", " — Notepad");
    public static string MenuFile => T("Файл", "File");
    public static string MenuEdit => T("Правка", "Edit");
    public static string MenuFormat => T("Формат", "Format");
    public static string MenuView => T("Вид", "View");
    public static string MenuHelp => T("Справка", "Help");
    public static string StatusLineCol => T("Стр 1, стлб 1", "Ln 1, Col 1");

    // Short speech bubbles
    public static string SayHi => T("привет", "hi!");
    public static string SayOhHat => T("ой! шапка!", "oh! my hat!");
    public static string SayClickHat => T("нажми на шапку", "click the hat!");
    public static string SayCursorHere => T("сюда курсор!", "cursor here!");
    public static string SayWarm => T("ура! тепло!", "yay! warm!");
    public static string SayWait => T("погоди...", "hold on...");
    public static string SayHop => T("оп!", "yoink!");
    public static string SayCatchMe => T("догони!", "catch me!");
    public static string SaySnowball => T("лови!", "incoming!");
    public static string SayVibing => T("качаю!", "vibing!");
    public static string SaySleep => T("zZz", "zZz");

    public static string[] MusicMessages => IsRussian
        ? [
            "норм трек!",
            "что за кринж играет?",
            "добавляй в плейлист",
            "я тут вообще-то\nтанцую, смотри!"
          ]
        : [
            "nice track!",
            "what is this banger?",
            "add this to the playlist",
            "look at me dancing!"
          ];

    public static string[] NightSleepMessages => IsRussian
        ? [
            "иди спать уже",
            "поздно уже,\nдавай на боковую",
            "я устал...\nа ты ещё сидишь?"
          ]
        : [
            "go to sleep already",
            "it's late,\ntime for bed",
            "I'm sleepy...\nwhy are you still up?"
          ];

    public static string[] PetClickPhrases => IsRussian
        ? ["я крут", "ты лошара", "не тыкай", "хе-хе"]
        : ["I'm cool", "you're a loser", "don't poke me", "he-he"];

    // Activity messages
    public static string[] DiscordOpenMessages => IsRussian
        ? [
            "опять с друзьями\nиграть будешь?",
            "о, дискорд открыл.\nа я тут один сижу...",
            "друзья важнее меня?\nну ладно, я запомнил.",
            "снова мемчики\nв дискорде листаешь?"
          ]
        : [
            "gonna play with\nyour friends again?",
            "oh, Discord is open.\nI'm just sitting here...",
            "friends > me?\nokay, I'll remember that.",
            "scrolling memes\nin Discord again?"
          ];

    public static string[] DiscordCallMessages => IsRussian
        ? [
            "а со мной\nне общаешься?!",
            "ого, звонок!\nа мне позвонить?",
            "опять без меня\nв войсе сидишь...",
            "передай им привет,\nя обиделся."
          ]
        : [
            "not gonna talk\nto ME?!",
            "oh, a call!\nwhy didn't you call me?",
            "in voice chat\nwithout me again...",
            "tell them hi,\nI'm offended."
          ];

    public static string[] GameMessages => IsRussian
        ? [
            "работать кто будет,\nкиберспортсмен?",
            "удачи в катке!\n(ты всё равно сольёшь)",
            "не забудь моргать\nи пить воду.",
            "я болею за тебя!\nно чуть-чуть ржу."
          ]
        : [
            "who's gonna work,\npro gamer?",
            "good luck!\n(you'll still lose)",
            "remember to blink\nand drink water.",
            "cheering for you!\n(secretly laughing)"
          ];

    public static string[] CodeMessages => IsRussian
        ? [
            "о, умный вид\nв редакторе кода!",
            "не забудь точку\nс запятой, гений.",
            "если сломается —\nэто не я!",
            "я крут, а ты\nпросто пишешь баги."
          ]
        : [
            "ooh, looking smart\nin your code editor!",
            "don't forget the\nsemicolon, genius.",
            "if it breaks —\nwasn't me!",
            "I'm cool, you just\nwrite bugs."
          ];

    public static string[] BrowserMessages => IsRussian
        ? [
            "что гуглим?\nопять смешные коты?",
            "ютуб вместо дел?\nклассика.",
            "я всё вижу.\nвкладки тоже.",
            "осторожно, не залей\nклаву чаем!"
          ]
        : [
            "what are we googling?\nfunny cats again?",
            "YouTube instead of work?\nclassic.",
            "I see everything.\nyour tabs too.",
            "careful, don't spill\nyour drink!"
          ];

    public static string YouTubeMessage => T(
        "опять ютуб смотришь?\nа я думал работаем...",
        "watching YouTube again?\nI thought we were working..."
    );

    public static string[] ChatMessages => IsRussian
        ? [
            "кто там написал?\nрассказывай давай!",
            "пиши быстрее,\nинтрига же!",
            "надеюсь, это про\nто какой я крут."
          ]
        : [
            "who texted you?\nspill the tea!",
            "type faster,\nthe suspense!",
            "hope it's about\nhow cool I am."
          ];

    public static string[] IdleMessages => IsRussian
        ? [
            "ты там уснул\nили думаешь?",
            "эй! шевели мышкой,\nмне скучно!",
            "погладь меня или\nшапку проверь."
          ]
        : [
            "did you fall asleep\nor are you thinking?",
            "hey! move the mouse,\nI'm bored!",
            "pet me or check\nmy hat."
          ];

    public static string[] RandomFunnyMessages => IsRussian
        ? [
            "ты лошара",
            "я крут",
            "я маленький клауд\nи я тут главный",
            "шапка сегодня\nкакая-то скользкая...",
            "я крут, а ты\nнажимай на шапку",
            "кто хороший код?\nя хороший код",
            "просто напомню:\nя круче твоего ПК",
            "бу! испугался?",
            "если я упаду —\nэто тактический приём"
          ]
        : [
            "you're a loser",
            "I'm cool",
            "I'm tiny Claude\nand I run this PC",
            "my hat feels\nslippery today...",
            "I'm cool, now go\nclick my hat",
            "who's a good code?\nI am",
            "friendly reminder:\nI'm cooler than your PC",
            "boo! scared you?",
            "if I fall —\nit's a tactical move"
          ];
}
