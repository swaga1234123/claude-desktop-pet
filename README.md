<div align="center">

# Claude Desktop Pet

**A tiny pixel Claude Code in a winter hat living on your Windows desktop.**
<br/>
Roams your screen, drops his hat onto the taskbar, grabs your cursor to get it back, and physically drags Windows Notepad out from the edge of your screen to roast you.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)](#)
[![Languages](https://img.shields.io/badge/Lang-RU%20%7C%20EN-orange)](#)
[![License](https://img.shields.io/badge/License-MIT-green)](#)

</div>

---

> **English** | [Русский](#-русский)

## Features

- **Pixel Claude Code Mascot** — compact Desktop Goose-sized (~43 px) flat pixel character in a red Santa/winter hat.
- **Full-Screen Roaming** — walks across the taskbar and anywhere else on your desktop, blinks, hops, and reacts when poked or dragged.
- **Falling Hat & Cursor Grab** — his winter hat occasionally falls onto the taskbar. He panics, **grabs your mouse cursor**, and gently pulls it next to the hat. Click the hat and it jumps right back onto his head! *(Press `Esc` or pull your mouse away to release immediately.)*
- **Drag-Out Windows Notepad** — runs to the left or right edge of the screen and physically pulls out a classic **Windows Notepad** window, typing messages live:
  - **Open Discord:** *"gonna play with your friends again?"*
  - **Join a Discord voice call:** *"not gonna talk to ME?!"* (detected via Windows Core Audio microphone sessions — works even when minimized!)
  - **Apps & Random:** reacts to games, code editors, browsers/YouTube, chats, idle time, and pops in with random notes like *"you're a loser"* or *"I'm cool"*.
- **Auto Language Detection** — automatically uses **Russian** on RU/CIS Windows locales and **English** everywhere else.
- **System Tray & Right-Click Menu** — drop the hat on demand, pull a random note, test Discord reactions, toggle auto-events, or exit.

## Download

Grab the latest standalone `ClaudeDesktopPet.exe` from the **[Releases](../../releases)** page and run it — no extra runtime installation required.

## Build from Source

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./dist
```

---

## Русский

**Маленький пиксельный Claude Code в зимней шапочке, который живёт на рабочем столе Windows.**

### Что умеет

- **Пиксельный стиль Claude Code** — компактный размер как у Desktop Goose (~43 px), красная шапочка Санты с помпоном.
- **Гуляет по всему экрану** — ходит по панели задач и по любому месту рабочего стола, моргает, прыгает, его можно потыкать и перетащить.
- **Падение шапочки и захват курсора** — шапочка может упасть на панель задач. Клаудик паникует, **хватает твой курсор** и подводит его к шапке. Нажми на шапочку — она прыгнет обратно на голову! *(Нажми `Esc` или резко дёрни мышь, чтобы сразу отпустил.)*
- **Вытаскивает настоящий Windows Блокнот** — подбегает к левому или правому краю экрана и вытаскивает окно Блокнота, печатая текст вживую:
  - **Открыл Discord:** *«опять с друзьями играть будешь?»*
  - **Зашёл в звонок Discord:** *«а со мной не общаешься?!»* (определяется через микрофон Windows Core Audio — работает даже в свёрнутом виде!)
  - **Реакции и рандом:** игры, код, браузер/YouTube, чаты, бездействие и случайные фразы (*«ты лошара»*, *«я крут»* и др.).
- **Автоопределение языка системы** — русский на RU/СНГ локалях, английский на всех остальных.
- **Меню в трее и по правому клику** — уронить шапочку, достать блокнот, протестировать Discord, выключить авто-события или выйти.

### Запуск

Скачай готовый `ClaudeDesktopPet.exe` со страницы **[Releases](../../releases)** и запусти — ничего доустанавливать не нужно.

### Сборка из исходников

Нужен [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) на Windows:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./dist
```

---

## License

MIT — do whatever you want with it and have fun!
