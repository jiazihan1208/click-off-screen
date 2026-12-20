using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class P {
    [StructLayout(LayoutKind.Sequential)]
    public struct MSLLHOOKSTRUCT { public int x, y; public uint time; public IntPtr dwExtraInfo; }
    public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true, EntryPoint = "SetWindowsHookExW")]
    public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
    [DllImport("user32.dll")]
    public static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")]
    public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
    public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
    [DllImport("kernel32.dll")]
    public static extern ulong GetTickCount64();
}

static class Program {
    const int WH_MOUSE_LL = 14;
    const int WM_MOUSEMOVE = 0x0200;
    const int WM_LBUTTONDOWN = 0x0201;
    const int WM_RBUTTONDOWN = 0x0204;
    const int WM_MBUTTONDOWN = 0x0207;
    const int WM_XBUTTONDOWN = 0x020B;
    const uint WM_SYSCOMMAND = 0x0112;
    const long BURST_GAP = 900;   // 熄屏后这段时间内的连击尾巴：继续熄屏
    const long REARM_GAP = 300;   // 被当成"唤醒点击"放过之后，多久重新生效
    const int MOVE_DIST = 4;      // 判定"动了鼠标"的位移阈值（像素）

    static P.HookProc proc;
    static IntPtr hook;
    static bool armed = true;
    static long offAt, wakeClickAt, offX, offY;
    static bool hasOffPos;
    static NotifyIcon tray;

    static long Now() { return (long)P.GetTickCount64(); }

    static void KillScreen(long now) {
        offAt = now;
        wakeClickAt = 0;
        Point c = Cursor.Position;
        offX = c.X; offY = c.Y; hasOffPos = true;
        IntPtr res;
        P.SendMessageTimeout((IntPtr)0xFFFF, WM_SYSCOMMAND, (IntPtr)0xF170, (IntPtr)2, 0x0002, 200, out res);
    }

    static IntPtr Hook(int nCode, IntPtr wParam, IntPtr lParam) {
        if (nCode >= 0) {
            int msg = (int)wParam;
            if (msg == WM_MOUSEMOVE) {
                if (!armed && hasOffPos) {
                    P.MSLLHOOKSTRUCT s = (P.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(P.MSLLHOOKSTRUCT));
                    if (Math.Abs(s.x - offX) > MOVE_DIST || Math.Abs(s.y - offY) > MOVE_DIST) {
                        long now = Now();
                        if (now - offAt > 200) { armed = true; wakeClickAt = 0; hasOffPos = false; }
                    }
                }
            } else if (msg == WM_LBUTTONDOWN || msg == WM_RBUTTONDOWN || msg == WM_MBUTTONDOWN || msg == WM_XBUTTONDOWN) {
                long now = Now();
                if (!armed && wakeClickAt != 0 && now - wakeClickAt >= REARM_GAP) {
                    armed = true; wakeClickAt = 0;
                }
                if (armed) {
                    armed = false;
                    KillScreen(now);
                } else if (wakeClickAt == 0) {
                    if (now - offAt < BURST_GAP) KillScreen(now);
                    else wakeClickAt = now;
                }
            }
        }
        return P.CallNextHookEx(hook, nCode, wParam, lParam);
    }

    [STAThread]
    static void Main() {
        bool created;
        using (Mutex m = new Mutex(true, "ClickOffScreenTool", out created)) {
            if (!created) return;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            proc = Hook;
            hook = P.SetWindowsHookEx(WH_MOUSE_LL, proc, Marshal.GetHINSTANCE(typeof(Program).Module), 0);
            if (hook == IntPtr.Zero) {
                MessageBox.Show("鼠标钩子安装失败，错误码 " + Marshal.GetLastWin32Error(), "一点熄屏");
                return;
            }
            tray = new NotifyIcon();
            tray.Icon = SystemIcons.Application;
            tray.Text = "一点熄屏：鼠标点一下即熄屏，右键退出";
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("退出", null, delegate { Application.Exit(); });
            tray.ContextMenuStrip = menu;
            tray.Visible = true;
            tray.ShowBalloonTip(3000, "一点熄屏已启动", "鼠标任意键点一下即熄屏；移动鼠标或按键盘唤醒，托盘图标右键可退出。", ToolTipIcon.Info);
            Application.Run(new ApplicationContext());
            tray.Visible = false;
            tray.Dispose();
            P.UnhookWindowsHookEx(hook);
        }
    }
}
