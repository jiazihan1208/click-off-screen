using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class P {
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll")]
    public static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
    public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
}

class HotkeyForm : Form {
    const int WM_HOTKEY = 0x0312;
    const int HOTKEY_ID = 1;
    const uint MOD_ALT = 0x0001, MOD_CONTROL = 0x0002, MOD_SHIFT = 0x0004, MOD_WIN = 0x0008;
    const uint WM_SYSCOMMAND = 0x0112;
    const int VK_SHIFT = 0x10, VK_CONTROL = 0x11, VK_MENU = 0x12, VK_LWIN = 0x5B, VK_RWIN = 0x5C;

    public string HotkeyName = "";
    NotifyIcon tray;
    System.Windows.Forms.Timer poll;
    bool waiting;
    uint curMods, curVK;

    public HotkeyForm() {
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-10000, -10000);
        Size = new Size(1, 1);
        poll = new System.Windows.Forms.Timer();
        poll.Interval = 20;
        poll.Tick += delegate { CheckReleased(); };
    }

    protected override void SetVisibleCore(bool value) {
        if (!IsHandleCreated) CreateHandle();
        base.SetVisibleCore(false);
    }

    static bool ParseHotkey(string text, out uint mods, out uint vk) {
        mods = 0; vk = 0;
        string[] parts = text.Split(new char[] { '+' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return false;
        for (int i = 0; i < parts.Length; ++i) {
            string p = parts[i].Trim().ToLowerInvariant();
            if (p.Length == 0) return false;
            if (p == "ctrl" || p == "control") mods |= MOD_CONTROL;
            else if (p == "alt") mods |= MOD_ALT;
            else if (p == "shift") mods |= MOD_SHIFT;
            else if (p == "win") mods |= MOD_WIN;
            else {
                if (i != parts.Length - 1) return false;
                if (p.Length == 1 && p[0] >= 'a' && p[0] <= 'z') vk = (uint)(p[0] - 'a' + 0x41);
                else if (p.Length == 1 && p[0] >= '0' && p[0] <= '9') vk = (uint)p[0];
                else if (p.Length >= 2 && p[0] == 'f') {
                    int n;
                    if (!int.TryParse(p.Substring(1), out n) || n < 1 || n > 12) return false;
                    vk = (uint)(0x6F + n);
                } else return false;
            }
        }
        return vk != 0 && mods != 0;
    }

    static void BuildCandidates(List<string> names, List<uint> mods, List<uint> vks) {
        names.Clear(); mods.Clear(); vks.Clear();
        try {
            string cfg = Path.Combine(Application.StartupPath, "hotkey.txt");
            if (File.Exists(cfg)) {
                foreach (string raw in File.ReadAllLines(cfg)) {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    uint m, k;
                    if (ParseHotkey(line, out m, out k)) { names.Add(line); mods.Add(m); vks.Add(k); }
                    break;
                }
            }
        } catch { }
        AddCandidate(names, mods, vks, "Ctrl+Alt+X", MOD_CONTROL | MOD_ALT, 0x58);
        AddCandidate(names, mods, vks, "Ctrl+Alt+Q", MOD_CONTROL | MOD_ALT, 0x51);
        AddCandidate(names, mods, vks, "Ctrl+Alt+F10", MOD_CONTROL | MOD_ALT, 0x79);
        AddCandidate(names, mods, vks, "Ctrl+Shift+F10", MOD_CONTROL | MOD_SHIFT, 0x79);
    }

    static void AddCandidate(List<string> names, List<uint> mods, List<uint> vks, string name, uint m, uint k) {
        for (int i = 0; i < mods.Count; ++i) if (mods[i] == m && vks[i] == k) return;
        names.Add(name); mods.Add(m); vks.Add(k);
    }

    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        List<string> names = new List<string>();
        List<uint> mods = new List<uint>();
        List<uint> vks = new List<uint>();
        BuildCandidates(names, mods, vks);
        bool ok = false;
        for (int i = 0; i < names.Count; ++i) {
            if (P.RegisterHotKey(Handle, HOTKEY_ID, mods[i], vks[i])) {
                HotkeyName = names[i];
                curMods = mods[i];
                curVK = vks[i];
                ok = true;
                break;
            }
        }
        if (!ok) {
            MessageBox.Show("快捷键注册失败：候选组合都已被其他程序占用。", "快捷键熄屏");
            Application.Exit();
            return;
        }
        tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "快捷键熄屏：" + HotkeyName + "（右键退出）";
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("退出", null, delegate { Application.Exit(); });
        tray.ContextMenuStrip = menu;
        tray.Visible = true;
        tray.ShowBalloonTip(3000, "快捷键熄屏已启动", "按 " + HotkeyName + " 立即熄屏；移动鼠标或按键盘唤醒。", ToolTipIcon.Info);
    }

    void CheckReleased() {
        bool down = (P.GetAsyncKeyState((int)curVK) & 0x8000) != 0;
        if ((curMods & MOD_CONTROL) != 0 && (P.GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0) down = true;
        if ((curMods & MOD_ALT) != 0 && (P.GetAsyncKeyState(VK_MENU) & 0x8000) != 0) down = true;
        if ((curMods & MOD_SHIFT) != 0 && (P.GetAsyncKeyState(VK_SHIFT) & 0x8000) != 0) down = true;
        if ((curMods & MOD_WIN) != 0 && ((P.GetAsyncKeyState(VK_LWIN) & 0x8000) != 0 || (P.GetAsyncKeyState(VK_RWIN) & 0x8000) != 0)) down = true;
        if (down) return;
        poll.Stop();
        waiting = false;
        IntPtr res;
        P.SendMessageTimeout((IntPtr)0xFFFF, WM_SYSCOMMAND, (IntPtr)0xF170, (IntPtr)2, 0x0002, 200, out res);
    }

    protected override void WndProc(ref Message m) {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID) {
            if (!waiting) {
                waiting = true;
                poll.Start();
            }
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e) {
        P.UnregisterHotKey(Handle, HOTKEY_ID);
        if (tray != null) { tray.Visible = false; tray.Dispose(); }
        base.OnFormClosed(e);
    }
}

static class Program {
    [STAThread]
    static void Main() {
        bool created;
        using (Mutex m = new Mutex(true, "HotkeyOffScreenTool", out created)) {
            if (!created) return;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new HotkeyForm());
        }
    }
}
