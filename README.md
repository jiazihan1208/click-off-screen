# click-off / hotkey-off

[<kbd>简体中文</kbd>](README.md) | [<kbd>English</kbd>](README_EN.md)

Windows 10/11 熄屏小工具，两个独立程序，可二选一也可同时运行：

- `click-off.exe`：鼠标任意键按一下立即熄屏（`WH_MOUSE_LL` 低级鼠标钩子直接响应）。熄屏瞬间的连击尾巴不会把屏幕点回来；亮屏后点击会再次熄屏；托盘图标右键退出。
- `hotkey-off.exe`：全局快捷键熄屏，默认 `Ctrl+Alt+X`。按键全部松开后才触发，避免松键输入马上把屏幕唤醒；热键被占用时自动回退到 `Ctrl+Alt+Q`、`Ctrl+Alt+F10`、`Ctrl+Shift+F10`。

亮屏：移动鼠标或按键盘。两者都只关显示器，不睡眠、不锁屏，后台任务照常运行；都常驻托盘、单实例。
注意：`click-off.exe` 运行期间任何鼠标点击都会熄屏，正常用电脑前先从托盘退出。

## 设置向导（推荐）

双击 `setup.bat`（需与 `hotkey-off.exe` 同目录）：

1. 选热键：1/2/3 预设，或选 4 自定义（例如 `Ctrl+Alt+F9`，支持 A-Z、0-9、F1-F12 与 Ctrl/Alt/Shift/Win）。
2. 选是否开机自启：`Y` 在启动文件夹写入 `hotkey-off.lnk`，`N` 则删除它。
3. 写入同目录 `hotkey.txt`，重启程序立即生效。

`hotkey.txt` 只有一行组合键，如 `Ctrl+Alt+X`，也可以手动编辑；删除它则回到默认热键与备用序列。若手写的组合被占用或格式不对，程序会自动尝试后续备用组合，实际生效的以托盘提示为准。

## 构建

双击 `build.bat` 一次生成两个 exe（调用 Win10/11 自带的 `csc.exe`）。手动编译：

```
csc /target:winexe /optimize+ /platform:anycpu /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:click-off.exe click-off.cs
csc /target:winexe /optimize+ /platform:anycpu /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:hotkey-off.exe hotkey-off.cs
```

## 兼容性

- Windows 10 / Windows 11，x86 与 x64 均可（AnyCPU）。
- 只依赖系统自带的 .NET Framework 4.x（Win10/11 自带 4.8），免安装、无第三方依赖。
- `setup.bat` 里调用系统自带的 Windows PowerShell 创建/删除启动快捷方式。

## 同类项目（备注）

GitHub 上同路线的项目不少，功能定位相近的有：

- [itsnateai/displayoff](https://github.com/itsnateai/displayoff)：Python 托盘工具，可配置全局热键，只关显示器不睡眠。
- [FaN648512/screen-off](https://github.com/FaN648512/screen-off)：Python 打包 exe，默认 `Ctrl+Alt+Q`，只关屏不断网。
- [kyj634/screen-off-hotkey](https://github.com/kyj634/screen-off-hotkey)：C# / .NET Framework WinForms，支持自定义快捷键与开机自启。
- [Dreamfire78/MonitorOff](https://github.com/Dreamfire78/MonitorOff)：Python 托盘工具，点击或热键关掉所有显示器。
- [Kuatacho/Monitor-Locker-For-Windows-](https://github.com/Kuatacho/Monitor-Locker-For-Windows-)：C#，固定 `Ctrl+Alt+L` 关屏。
- [dvortsis/ctrl-dark](https://github.com/dvortsis/ctrl-dark)：Rust，侧重多显示器 / DisplayLink 下的可靠恢复。
- [12noonLLC/ScreenSleeper](https://github.com/12noonLLC/ScreenSleeper)：C#，按闲置或延时关屏。
- [ricardotejo/MonitorControl](https://github.com/ricardotejo/MonitorControl)：C#，显示器亮度与 DDC 开关。

本项目的区别：零第三方依赖、用系统自带 `csc.exe` 直编、exe 只有几 KB；`click-off` 做了防回弹状态机；`hotkey-off` 松键后触发并带热键占用回退；用 `setup.bat` 的问答式“填表”代替图形设置界面。不足是没有多显示器 DDC 单独控制。
