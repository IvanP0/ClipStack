<div align="center">

# 📋 ClipStack

**A lightweight clipboard history manager for macOS — lives in your menu bar, opens with a hotkey.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white)
![Avalonia](https://img.shields.io/badge/Avalonia_UI-12-8B44AC)
![Platform](https://img.shields.io/badge/platform-macOS-000000?logo=apple&logoColor=white)
![Status](https://img.shields.io/badge/status-v1.0-brightgreen)

<!-- Add a screenshot: save it as docs/screenshot.png -->
<img src="docs/screenshot.png" alt="ClipStack screenshot" width="380"/>

</div>

---

## ✨ Features

| | |
|---|---|
| ⌨️ **Global hotkey** | Press <kbd>⌘</kbd> + <kbd>⇧</kbd> + <kbd>V</kbd> from any app to open your history |
| 📝 **Text history** | Keeps your last 20 copied items, newest on top, no duplicates |
| 🖼️ **Screenshots & images** | Copied images show as thumbnails and can be pasted again |
| 💾 **Persistent** | Text history survives restarts |
| 🧹 **No leftovers** | Images are stored temporarily and deleted when the app quits |
| 🪟 **Native feel** | Frosted-glass popup in the top-right corner, hides on click-away or <kbd>Esc</kbd> |
| 🎯 **Menu bar only** | No Dock icon, no window clutter |

## 🚀 Usage

1. Copy things as usual — ClipStack records them in the background.
2. Press <kbd>⌘</kbd> + <kbd>⇧</kbd> + <kbd>V</kbd> (or click the menu bar icon → **Show history**).
3. **Double-click** an item to put it back on the clipboard.
4. Paste with <kbd>⌘</kbd> + <kbd>V</kbd> as normal.

> **Tip:** to copy a screenshot straight to the clipboard, use <kbd>⌘</kbd> + <kbd>⌃</kbd> + <kbd>⇧</kbd> + <kbd>4</kbd>.

## 🛠️ Build from source

**Requirements:** macOS (Apple Silicon), [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/IvanP0/ClipStack.git
cd ClipStack/ClipboardApp
dotnet run
```

<details>
<summary><b>📦 Build and install as a macOS app</b></summary>

```bash
# 1. Self-contained release build
dotnet publish -c Release -r osx-arm64 --self-contained true -o publish

# 2. Create the app bundle
mkdir -p ClipApp.app/Contents/MacOS
cp -R publish/* ClipApp.app/Contents/MacOS/
cp ../macos/Info.plist ClipApp.app/Contents/

# 3. Install
mv ClipApp.app /Applications/
open /Applications/ClipApp.app
```

To start it automatically: **System Settings → General → Login Items → +**

</details>

<details>
<summary><b>🔐 Permissions</b></summary>

The global hotkey needs **Accessibility** access:

**System Settings → Privacy & Security → Accessibility** → enable **ClipApp** (or Rider / Terminal when running from source), then restart the app.

</details>

## 🧩 How it works

```mermaid
flowchart LR
    CB[(macOS Clipboard)] -->|polled every 500 ms| W[ClipboardWatcher]
    W -->|images| IS[ImageStore<br/>temp PNGs]
    W -->|ClipItem| H[ClipboardHistory]
    H -->|text only| S[HistoryStorage<br/>history.json]
    H --> UI[HistoryWindow]
    HK[HotkeyService<br/>⌘⇧V] -->|show| UI
    UI -->|double-click| CB
```

- **`ClipboardWatcher`** polls the clipboard; text is compared directly, images by their **SHA-256 hash**.
- **`ClipboardHistory`** holds items in an `ObservableCollection`, so the UI updates automatically.
- **`ClipItem`** is a `record` — value equality makes duplicate detection simple.
- **`HotkeyService`** uses [SharpHook](https://github.com/TolikPylypchuk/SharpHook) for a system-wide keyboard hook, and hands work to the UI thread via `Dispatcher.UIThread.Post`.

## 📁 Project structure

```
ClipboardApp/
├── Models/
│   └── ClipItem.cs              # text or image item (record)
├── Services/
│   ├── ClipboardWatcher.cs      # detects clipboard changes
│   ├── ClipboardHistory.cs      # the list: add, dedupe, trim
│   ├── HistoryStorage.cs        # saves/loads text history (JSON)
│   ├── ImageStore.cs            # temp image files + hashing
│   └── HotkeyServices.cs        # global ⌘⇧V hotkey
├── Converters/
│   └── PathToBitmapConverter.cs # image path → thumbnail
├── Views/
│   └── HistoryWindow.axaml(.cs) # the popup UI
├── App.axaml(.cs)               # tray icon + wiring
└── Program.cs                   # entry point
```

## 🔒 Privacy

- Everything stays **on your Mac** — no network access.
- Text history is saved to `~/Library/Application Support/ClipboardApp/history.json` **as plain text**. Avoid copying secrets, or clear the history if you do.
- Images live in a temp folder and are **deleted on quit**.

## 🗺️ Roadmap

- [ ] 🔍 Search / filter the history
- [ ] 🔑 Skip items copied from password managers
- [ ] 📌 Pin favourite items
- [ ] ⚙️ Settings (history size, hotkey, disable saving)
- [ ] 🤖 GitHub Actions build + release

## 🧰 Built with

[C#](https://learn.microsoft.com/dotnet/csharp/) · [.NET 10](https://dotnet.microsoft.com/) · [Avalonia UI 12](https://avaloniaui.net/) · [SharpHook](https://github.com/TolikPylypchuk/SharpHook) · [JetBrains Rider](https://www.jetbrains.com/rider/)

---

<div align="center">
Made by <a href="https://github.com/IvanP0">Ivan Pogozhev</a> · built to learn C#
</div>
