# SnapShelf for Windows

A tiny Windows tray screenshot tool. Capture with a hotkey, and the shot pins as a
floating thumbnail in the bottom-left corner until you're done with it — copy it,
drag it into any window, extract its text, or share a link.

This is the Windows sibling of [SnapShelf for macOS](https://github.com/eramolz23/snapshelf).
Separate codebase (C# / WinForms), same workflow.

> **Status: v0.1 — early.** Builds clean in CI, but has not yet been exercised on
> real Windows hardware. Expect rough edges; issues and reports very welcome.

## Features

- **Capture**: `Ctrl+Alt+2` area (screen freezes, drag to select, Esc cancels),
  `Ctrl+Alt+1` full screen, or use the tray icon menu
- **Pinned thumbnails** stack bottom-left and stay until dismissed (✕)
- **Auto-copy** — every capture is on the clipboard immediately
- **Drag** a thumbnail into any window (Slack, Explorer, mail…) to drop the PNG
- **OCR** button — on-device text recognition (built-in Windows OCR) straight to
  the clipboard
- **Link** button — uploads to [litterbox](https://litterbox.catbox.moe) and copies
  a share URL (public link, 72-hour expiry)
- Captures persist in `Pictures\SnapShelf\` (auto-cleaned after 60 days)
- Start at login (toggleable from the tray menu)

Not yet ported from the Mac version: the markup editor (pen/arrow/blur/crop) and
the OCR-searchable history window. Planned once v0.1 is confirmed working.

## Install (prebuilt)

1. Download `SnapShelf-win-x64.zip` from [Releases](../../releases), unzip.
2. Put `SnapShelf.exe` wherever you like and run it.
3. The exe is unsigned, so SmartScreen warns once: click **More info → Run anyway**.
4. Look for the SnapShelf icon in the system tray (it may be in the `^` overflow).

No installer, no runtime to install (self-contained), no admin rights needed.

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows:

```powershell
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
publish\SnapShelf.exe
```

## Configuration

Constants at the top of the source files — hotkeys in `HotkeyWindow.cs`, thumbnail
size in `ThumbnailForm.cs`, cleanup age in `TrayApp.cs`. Edit and rebuild.

## License

MIT — see [LICENSE](LICENSE).
