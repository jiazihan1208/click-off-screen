# click-off

鼠标点一下就让显示器熄屏的 Windows 小工具。用低级鼠标钩子直接响应，不做轮询。

## 用法

1. 运行 `click-off.exe`（没有窗口，右下角托盘出现图标，启动时弹一条气泡提示）。
2. 鼠标任意键按一下，立即熄屏。
3. 移动鼠标或按键盘亮屏。
4. 亮屏后下一次点击会再次熄屏；如果亮屏那一下就是点击，那么该次只负责亮屏，再点一下才熄。
5. 熄屏后的快速连击不会把屏幕重新点亮，保持熄灭。
6. 退出：托盘图标右键 → 退出。程序单实例，重复启动不会起第二个。

注意：程序运行时，任何一次鼠标点击都会熄屏。正常用电脑前先从托盘退出。

## 兼容性

- Windows 10 / Windows 11，x86 与 x64 均可（AnyCPU）。
- 只依赖系统自带的 .NET Framework 4.x，免安装、无第三方依赖。
- 构建：Windows 10/11 自带的 `csc.exe`（`%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`）。

## 构建

双击 `build.bat`，产物为同目录下的 `click-off.exe`。

手动编译：

```
csc /target:winexe /optimize+ /platform:anycpu /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:click-off.exe click-off.cs
```

## 实现

- `WH_MOUSE_LL` 低级鼠标钩子拦截按键按下事件。
- `SendMessageTimeout(HWND_BROADCAST, WM_SYSCOMMAND, SC_MONITORPOWER, 2)` 熄屏。
- 状态机区分“刚熄屏后的连击尾巴”和“用于唤醒的那次点击”：
  熄屏后 900ms 内的点击继续熄屏；更晚的无动作点击视为唤醒，300ms 后恢复“点击即熄屏”。
