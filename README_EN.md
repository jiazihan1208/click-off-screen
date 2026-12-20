# click-off / hotkey-off

[<kbd>简体中文</kbd>](README.md) | [<kbd>English</kbd>](README_EN.md)

Two small tools for turning the display off on Windows 10/11. They are separate programs: use either one or both.

- `click-off.exe`: click any mouse button to turn the display off instantly (`WH_MOUSE_LL` low-level mouse hook). Trailing clicks from the same click burst will not light the screen back up; after waking, the next click turns it off again. Right-click the tray icon to exit.
- `hotkey-off.exe`: global hotkey to turn the display off, default `Ctrl+Alt+X`. It fires only after all keys are released, so key-up input does not wake the screen right away. If the hotkey is already taken, it falls back to `Ctrl+Alt+Q`, `Ctrl+Alt+F10`, `Ctrl+Shift+F10`.

To wake the screen: move the mouse or press any key. Both tools only turn off the display. They do not sleep or lock the PC, and background tasks keep running. Both stay in the notification area and are single-instance.

Note: while `click-off.exe` is running, any mouse click turns the screen off. Exit it from the tray before normal use.

## Setup wizard (recommended)

Double-click `setup.bat` (keep it in the same folder as `hotkey-off.exe`):

1. Pick a hotkey: 1/2/3 are presets, or choose 4 for a custom combo (e.g. `Ctrl+Alt+F9`; supports A-Z, 0-9, F1-F12 with Ctrl/Alt/Shift/Win).
2. Choose whether to start on login: `Y` writes `hotkey-off.lnk` into the Startup folder, `N` removes it.
3. Writes `hotkey.txt` in the same folder and restarts the program so the change takes effect.

`hotkey.txt` holds a single line with the key combo, such as `Ctrl+Alt+X`, and can also be edited by hand. Delete it to return to the default hotkey and fallback list. If a hand-written combo is taken or malformed, the program tries the fallback combos in order; the tray tip shows the combo actually in effect.

## Build

Double-click `build.bat` to build both exes (it calls the `csc.exe` shipped with Windows 10/11). Manual build:

```
csc /target:winexe /optimize+ /platform:anycpu /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:click-off.exe click-off.cs
csc /target:winexe /optimize+ /platform:anycpu /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:hotkey-off.exe hotkey-off.cs
```

## Compatibility

- Windows 10 / Windows 11, both x86 and x64 (AnyCPU).
- Requires only the built-in .NET Framework 4.x (Windows 10/11 ship 4.8). No installer, no third-party dependencies.
- `setup.bat` uses the built-in Windows PowerShell to create or remove the Startup shortcut.

## Similar projects (notes)

There are quite a few projects on GitHub along the same lines. Closest in purpose:

- [itsnateai/displayoff](https://github.com/itsnateai/displayoff): Python tray tool with a configurable global hotkey; turns displays off without sleeping.
- [FaN648512/screen-off](https://github.com/FaN648512/screen-off): Python packaged as an exe, default `Ctrl+Alt+Q`; screen off without sleeping or dropping the network.
- [kyj634/screen-off-hotkey](https://github.com/kyj634/screen-off-hotkey): C# / .NET Framework WinForms; custom hotkey and start-on-login.
- [Dreamfire78/MonitorOff](https://github.com/Dreamfire78/MonitorOff): Python tray tool; click or hotkey to turn all monitors off.
- [Kuatacho/Monitor-Locker-For-Windows-](https://github.com/Kuatacho/Monitor-Locker-For-Windows-): C#; fixed `Ctrl+Alt+L` screen off.
- [dvortsis/ctrl-dark](https://github.com/dvortsis/ctrl-dark): Rust; focuses on reliable recovery with multi-monitor and DisplayLink setups.
- [12noonLLC/ScreenSleeper](https://github.com/12noonLLC/ScreenSleeper): C#; turns monitors off on idle or after a delay.
- [ricardotejo/MonitorControl](https://github.com/ricardotejo/MonitorControl): C#; monitor brightness and DDC on/off.

How this project differs: zero third-party dependencies, compiled straight with the built-in `csc.exe`, exes are only a few KB; `click-off` has an anti-bounce state machine; `hotkey-off` fires after key release and falls back when the hotkey is taken; `setup.bat` uses a Q&A wizard instead of a GUI settings window. Missing: per-monitor DDC control.
