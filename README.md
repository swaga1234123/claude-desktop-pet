<div align="center">

# Claude Desktop Pet

**A tiny pixel Claude Code in a winter hat living on your Windows desktop.**
<br/>
Inspired by Desktop Goose — roams your screen, drops his hat onto the taskbar, grabs your cursor to get it back, and physically drags Windows Notepad out from the edge of your screen to roast you.

<p>
  <a href="https://github.com/swaga1234123/claude-desktop-pet/releases/latest">
    <img src="https://img.shields.io/github/v/release/swaga1234123/claude-desktop-pet?label=Download&color=D97757&style=for-the-badge&logo=windows&logoColor=white" alt="Download Latest Release" />
  </a>
  <a href="https://github.com/swaga1234123/claude-desktop-pet/releases">
    <img src="https://img.shields.io/github/downloads/swaga1234123/claude-desktop-pet/total?color=2EA043&style=for-the-badge" alt="Total Downloads" />
  </a>
  <a href="https://github.com/swaga1234123/claude-desktop-pet/stargazers">
    <img src="https://img.shields.io/github/stars/swaga1234123/claude-desktop-pet?color=E3B341&style=for-the-badge" alt="GitHub Stars" />
  </a>
</p>

<p>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?logo=windows&logoColor=white" alt="Windows 10/11" />
  <img src="https://img.shields.io/badge/Single%20File-~72%20MB-D97757" alt="Single File ~72 MB" />
  <img src="https://img.shields.io/badge/Lang-EN%20%7C%20RU-orange" alt="EN | RU" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="MIT License" />
</p>

**English** • [Русский](#-русский)

<br/>

<img src="assets/demo.gif" alt="Claude Desktop Pet demo" width="720" />

</div>

---

## Features

| Feature | What happens |
| :--- | :--- |
| **Pixel Claude Code** | Compact Desktop Goose-sized (~43 px) flat pixel character in a red Santa/winter hat. |
| **Full-Screen Roaming** | Walks across the taskbar and anywhere on your desktop, blinks, hops, and reacts when poked or dragged. |
| **Falling Hat & Cursor Grab** | His hat occasionally falls onto the taskbar. He panics, **grabs your mouse cursor**, and pulls it next to the hat. Click the hat and it jumps right back onto his head! |
| **Drag-Out Windows Notepad** | Runs to the left or right edge of your screen and physically drags out a classic **Windows Notepad** window, typing messages live. |
| **Discord Reactions** | Open Discord → *"gonna play with your friends again?"*<br/>Join a voice call → *"not gonna talk to ME?!"* *(detected via Windows Core Audio — works even when minimized!)* |
| **Random & App Notes** | Reacts to games, code editors, browsers/YouTube, chats, idle time, and pops in with notes like *"you're a loser"* or *"I'm cool"*. |
| **Auto Language** | Automatically switches between **Russian** (RU/CIS Windows) and **English** (everywhere else). |

## Download & Run

1. Download **`ClaudeDesktopPet.exe`** from **[Releases → Latest](https://github.com/swaga1234123/claude-desktop-pet/releases/latest)**.
2. Run it — it's a single standalone file (~72 MB) with everything bundled inside. **No .NET install or extra DLLs needed.**

> **Windows SmartScreen note:** Since this is a free, unsigned indie app, Windows may show a blue *"Windows protected your PC"* popup. Click **More info → Run anyway**.

## Controls

| Action | Result |
| :--- | :--- |
| **Left-click Claude** | Makes him hop and say something funny |
| **Drag Claude** | Move him anywhere on the screen |
| **Click the fallen hat** | Sends the hat flying back onto his head |
| **Press `Esc` / jerk mouse** | Immediately releases the cursor if he grabbed it |
| **Right-click / Tray icon** | Drop hat, pull a random Notepad, test Discord, toggle auto-events, exit |

## Build from Source

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows:

```powershell
dotnet publish -c Release -r win-x64 -o ./dist
```

All single-file, self-contained, native library extraction, and compression flags are already configured in `ClaudeDesktopPet.csproj`.

---

## Русский

**Маленький пиксельный Claude Code в зимней шапочке, который живёт на рабочем столе Windows.**
Вдохновлён Desktop Goose: гуляет по экрану, роняет шапку на панель задач, хватает курсор и вытаскивает настоящий **Блокнот Windows**, чтобы потроллить тебя.

### Что умеет

- **Пиксельный стиль Claude Code** — компактный размер как у Desktop Goose (~43 px), красная зимняя шапочка с помпоном.
- **Гуляет по всему экрану** — ходит по панели задач и по любому месту рабочего стола, моргает, прыгает, реагирует на клики и перетаскивание.
- **Падающая шапочка и захват курсора** — шапка падает на панель задач, Клаудик паникует, **хватает твой курсор** и подводит его к шапке. Нажми на шапочку — она прыгнет обратно на голову! *(Нажми `Esc` или резко дёрни мышь, чтобы сразу отпустил.)*
- **Вытаскивает настоящий Windows Блокнот** — подбегает к левому или правому краю экрана и вытаскивает окно Блокнота, печатая текст вживую:
  - **Открыл Discord:** *«опять с друзьями играть будешь?»*
  - **Зашёл в звонок Discord:** *«а со мной не общаешься?!»* *(определяется через микрофон Windows Core Audio — работает даже в свёрнутом виде!)*
  - **Игры, код, YouTube, чаты, бездействие и рандом:** *«ты лошара»*, *«я крут»* и др.
- **Автоопределение языка системы** — русский на RU/СНГ локалях, английский на всех остальных.
- **Меню в трее и по правому клику** — уронить шапку, вытащить блокнот, протестировать Discord, выключить авто-события или выйти.

### Скачать и запустить

1. Скачай **`ClaudeDesktopPet.exe`** со страницы **[Releases → Latest](https://github.com/swaga1234123/claude-desktop-pet/releases/latest)**.
2. Просто запусти — это один автономный файл (~72 МБ). **Никаких DLL рядом и установки .NET не нужно.**

> **Если Windows покажет синее окно SmartScreen** («Windows защитила ваш компьютер») — это нормально для бесплатных программ без платной подписи. Нажми **«Подробнее» → «Выполнить в любом случае»**.

### Сборка из исходников

Нужен [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) на Windows:

```powershell
dotnet publish -c Release -r win-x64 -o ./dist
```

---

<div align="center">

**If this tiny guy made you smile, drop a ⭐ on the repo!**

Licensed under the [MIT License](LICENSE).

</div>
