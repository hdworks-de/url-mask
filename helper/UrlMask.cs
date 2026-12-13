using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Automation;
using System.Windows.Forms;

[assembly: AssemblyTitle("URL Mask helper")]
[assembly: AssemblyProduct("URL Mask")]
[assembly: AssemblyCompany("HD Works")]
[assembly: AssemblyCopyright("Copyright © 2026 HD Works")]

static class Native
{
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PROCESSENTRY32
    {
        public uint dwSize, cntUsage, pid; public IntPtr heap; public uint module, threads, parentPid;
        public int pri; public uint flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string exe;
    }
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc e, IntPtr l);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    public delegate void WinEventProc(IntPtr hook, uint ev, IntPtr h, int obj, int child, uint thread, uint time);
    [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr mod, WinEventProc proc, uint pid, uint thread, uint flags);
    [DllImport("user32.dll")] public static extern int SetWindowRgn(IntPtr h, IntPtr rgn, bool redraw);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateRectRgn(int l, int t, int r, int b);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool SetProp(IntPtr h, string name, IntPtr v);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetProp(IntPtr h, string name);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
    [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, uint cmd);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint flags);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT p);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint flags);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int ht, uint f);
    [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint f);
    [DllImport("user32.dll")] public static extern bool RedrawWindow(IntPtr h, IntPtr r, IntPtr rgn, uint flags);
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")] public static extern uint GetPixel(IntPtr dc, int x, int y);
    [DllImport("kernel32.dll")] public static extern IntPtr CreateToolhelp32Snapshot(uint f, uint pid);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32FirstW")] public static extern bool Process32First(IntPtr s, ref PROCESSENTRY32 e);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32NextW")] public static extern bool Process32Next(IntPtr s, ref PROCESSENTRY32 e);
    [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] static extern bool TerminateProcess(IntPtr p, uint code);

    public static void Quit() { TerminateProcess(GetCurrentProcess(), 0); }
}

static class ChromeProfile
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)] struct PropertyKey { public Guid Format; public uint Id; }
    [StructLayout(LayoutKind.Sequential)] struct PropVariant { public ushort Type, R1, R2, R3; public IntPtr Value, Extra; }

    [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyStore
    {
        [PreserveSig] int GetCount(out uint count);
        [PreserveSig] int GetAt(uint index, out PropertyKey key);
        [PreserveSig] int GetValue(ref PropertyKey key, out PropVariant value);
    }

    [DllImport("shell32.dll")] static extern int SHGetPropertyStoreForWindow(IntPtr h, ref Guid type, out IPropertyStore store);
    [DllImport("ole32.dll")] static extern int PropVariantClear(ref PropVariant v);

    public static string IdOf(IntPtr h)
    {
        var type = typeof(IPropertyStore).GUID;
        IPropertyStore store;
        if (SHGetPropertyStoreForWindow(h, ref type, out store) != 0 || store == null) return "";
        try
        {
            var key = new PropertyKey { Format = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), Id = 5 };
            PropVariant v;
            if (store.GetValue(ref key, out v) != 0) return "";
            string id = v.Type == 31 ? Marshal.PtrToStringUni(v.Value) : "";
            PropVariantClear(ref v);
            return id ?? "";
        }
        finally { Marshal.ReleaseComObject(store); }
    }

    public static bool Owns(string profile, string id)
    {
        if (id == profile) return true;
        int dot = profile.IndexOf('.');
        if (dot >= 0) return id.EndsWith(profile.Substring(dot), StringComparison.Ordinal);
        var parts = id.Split('.');
        return parts[0] == profile && (parts.Length < 3 || parts[parts.Length - 2] != "UserData");
    }
}

class Look
{
    public bool Match = true;
    public Color Bar = Color.Black, Text = Color.White;
    public string Caption = "";
    public bool Tabs = true;
    public string[] Names = new string[0];

    public string TabName(int n)
    {
        if (Names.Length > 1 && n < Names.Length && Names[n].Length > 0) return Names[n];
        return (Names.Length == 1 && Names[0].Length > 0 ? Names[0] : "Tab") + " " + (n + 1);
    }
}

class Cover : NativeWindow
{
    const string Mark = "UrlMask.Cover";
    Color back = Color.Black, fore = Color.White;
    string text = "", shortText = "";
    float fontPx = 12;
    Rectangle last;
    bool shown;

    public Cover(IntPtr parent)
    {
        var cp = new CreateParams();
        cp.Parent = parent;
        cp.Style = unchecked((int)0x44000000);
        cp.ExStyle = 0x00080000 | 0x20 | 0x08000000;
        CreateHandle(cp);
        Native.SetProp(Handle, Mark, (IntPtr)1);
        Native.SetLayeredWindowAttributes(Handle, 0, 255, 2);
    }

    public bool Alive { get { return Handle != IntPtr.Zero && Native.IsWindow(Handle); } }

    public void Close()
    {
        if (Alive) DestroyHandle();
    }

    public void Show(Rectangle r, Color b, Color f, string t, float px, string shorter = "")
    {
        bool dirty = b.ToArgb() != back.ToArgb() || f.ToArgb() != fore.ToArgb() || t != text || shorter != shortText || px != fontPx || r.Size != last.Size;
        bool place = !shown || r != last || !OnTop();
        back = b; fore = f; text = t; shortText = shorter; fontPx = px; last = r; shown = true;
        if (place) Native.SetWindowPos(Handle, IntPtr.Zero, r.X, r.Y, r.Width, r.Height, 0x0010 | 0x0040 | 0x4000);
        if (dirty || place) Native.RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0200 | 0x0100);
    }

    public void Hide()
    {
        if (!shown) return;
        Native.SetWindowPos(Handle, IntPtr.Zero, -32000, -32000, 0, 0, 0x0001 | 0x0004 | 0x0010 | 0x4000);
        shown = false;
    }

    bool OnTop()
    {
        for (var h = Native.GetWindow(Handle, 3); h != IntPtr.Zero; h = Native.GetWindow(h, 3))
            if (Native.GetProp(h, Mark) == IntPtr.Zero) return false;
        return true;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0014)
        {
            Paint(m.WParam);
            m.Result = (IntPtr)1;
            return;
        }
        if (m.Msg == 0x0084) { m.Result = (IntPtr)(-1); return; }
        base.WndProc(ref m);
    }

    void Paint(IntPtr dc)
    {
        var r = new Rectangle(Point.Empty, last.Size);
        if (r.Width < 1 || r.Height < 1) return;
        using (var buf = BufferedGraphicsManager.Current.Allocate(dc, r))
        {
            buf.Graphics.Clear(back);
            if (text.Length > 0)
                using (var font = new Font("Segoe UI", fontPx, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    const TextFormatFlags f = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                        | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
                    bool fits = shortText.Length == 0 || TextRenderer.MeasureText(buf.Graphics, text, font, r.Size, f & ~TextFormatFlags.EndEllipsis).Width <= r.Width;
                    TextRenderer.DrawText(buf.Graphics, fits ? text : shortText, font, r, fore, back, f);
                }
            buf.Render(dc);
        }
    }
}

class Insets { public int Left, Top, Right, Height; public double Scale; }

class TabLayout
{
    public Rectangle[] Tabs;
    public Rectangle[] Inner;
    public int Start;
    public Size Client;

    public bool Vertical { get { return Tabs.Length > 1 && Tabs[0].X == Tabs[1].X; } }

    public bool Same(TabLayout o)
    {
        if (o == null || o.Client != Client || o.Tabs.Length != Tabs.Length) return false;
        for (int i = 0; i < Tabs.Length; i++) if (Tabs[i] != o.Tabs[i] || Inner[i] != o.Inner[i]) return false;
        return true;
    }
}

class Target
{
    public IntPtr Hwnd;
    public readonly DateTime Seen = DateTime.UtcNow;

    public Cover Cover, Block, Spare;
    public readonly List<Cover> TabCovers = new List<Cover>();
    public bool Fullscreen;
    public Size Client;
    public DateTime Resized = DateTime.MinValue, NextPrint = DateTime.MinValue, BlockUntil = DateTime.MinValue;
    public Bitmap Image;
    public readonly Dictionary<int, Color> Colors = new Dictionary<int, Color>();

    public AutomationElement Omnibox, Bar, Strip;
    public DateTime NextSearch = DateTime.MinValue, NextStripSearch = DateTime.MinValue;
    public int Round;

    public volatile Insets Measured;
    public volatile bool NoOmnibox, NoTabs;
    public long BarSeen, TabsSeen;
    public volatile TabLayout Layout;
    public long TabsMoved;

    static bool Fresh(ref long seen) { return DateTime.UtcNow.Ticks - Interlocked.Read(ref seen) < 3 * TimeSpan.TicksPerSecond; }
    public bool Safe(bool tabs) { return Measured != null && Fresh(ref BarSeen) && (!tabs || NoTabs || Layout != null && Fresh(ref TabsSeen)); }

    public IEnumerable<Cover> AllCovers()
    {
        if (Cover != null) yield return Cover;
        if (Block != null) yield return Block;
        if (Spare != null) yield return Spare;
        foreach (var c in TabCovers) yield return c;
    }
}

class Host : Form
{
    readonly uint chromePid;
    readonly Dictionary<IntPtr, Target> targets = new Dictionary<IntPtr, Target>();
    readonly object gate = new object();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly AutoResetEvent measureNow = new AutoResetEvent(false);
    readonly Native.WinEventProc onShow, onMove;
    volatile bool enabled;
    volatile Look look = new Look();
    volatile Insets lastGood;
    int lastMasked = -1, lastTotal = -1, tick;
    DateTime lastStatus = DateTime.MinValue;
    string profile = "";
    readonly Dictionary<IntPtr, string> ids = new Dictionary<IntPtr, string>();
    IntPtr candidate;
    DateTime candidateSince;
    int ownWindows;

    public Host(uint pid)
    {
        chromePid = pid;
        ShowInTaskbar = false;
        var force = Handle;
        onShow = delegate(IntPtr hook, uint ev, IntPtr h, int obj, int child, uint thread, uint time) { if (obj == 0) CheckPopup(h); };
        Native.SetWinEventHook(0x8002, 0x8002, IntPtr.Zero, onShow, pid, 0, 0);
        onMove = delegate(IntPtr hook, uint ev, IntPtr h, int obj, int child, uint thread, uint time) { if (obj == 0) WindowChanged(h); };
        Native.SetWinEventHook(0x800B, 0x800B, IntPtr.Zero, onMove, pid, 0, 0);
        timer.Interval = 30;
        timer.Tick += delegate { Tick(); };
        timer.Start();
        Start(ReadLoop);
        Start(MeasureLoop);
    }

    protected override void SetVisibleCore(bool value) { base.SetVisibleCore(false); }

    static void Start(ThreadStart s) { var t = new Thread(s); t.IsBackground = true; t.Start(); }

    List<IntPtr> ChromeWindows(List<IntPtr> popups)
    {
        var list = new List<IntPtr>();
        Native.EnumWindows(delegate(IntPtr h, IntPtr l)
        {
            uint pid;
            Native.GetWindowThreadProcessId(h, out pid);
            if (pid != chromePid || !Native.IsWindowVisible(h)) return true;
            var sb = new StringBuilder(64);
            Native.GetClassName(h, sb, 64);
            if (sb.ToString() == "Chrome_WidgetWin_1") (Native.GetWindow(h, 4) == IntPtr.Zero ? list : popups).Add(h);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    void Tick()
    {
        tick++;
        var popups = new List<IntPtr>();
        var found = enabled ? ChromeWindows(popups) : new List<IntPtr>();
        if (enabled) ConfirmFocused();
        if (enabled && profile == "") GuessProfile(found);
        found.RemoveAll(delegate(IntPtr h) { return !IsOwn(h); });
        if (tick % 30 == 0) foreach (var h in new List<IntPtr>(ids.Keys)) if (!Native.IsWindow(h)) ids.Remove(h);
        lock (gate)
        {
            foreach (var h in new List<IntPtr>(targets.Keys))
                if (!found.Contains(h))
                {
                    foreach (var c in targets[h].AllCovers()) c.Close();
                    if (targets[h].Image != null) targets[h].Image.Dispose();
                    targets.Remove(h);
                }
            foreach (var h in found)
                if (!targets.ContainsKey(h)) targets[h] = new Target { Hwnd = h };
        }
        foreach (var h in popups) CheckPopup(h);
        ForgetClosedPopups();

        int masked = 0, total = 0;
        foreach (var t in targets.Values)
        {
            if (Native.IsIconic(t.Hwnd)) continue;
            UpdateWindow(t);
            if (t.NoOmnibox || t.Fullscreen) continue;
            total++;
            if (t.Safe(look.Tabs)) masked++;
        }
        if (enabled && (masked != lastMasked || total != lastTotal || (DateTime.UtcNow - lastStatus).TotalSeconds > 2))
        {
            lastMasked = masked; lastTotal = total;
            SendStatus();
        }
    }

    public void Fault()
    {
        if ((DateTime.UtcNow - lastStatus).TotalSeconds < 0.5) return;
        lastMasked = 0; lastTotal = 1;
        SendStatus();
    }

    string IdOf(IntPtr h)
    {
        string id;
        if (ids.TryGetValue(h, out id)) return id;
        id = ChromeProfile.IdOf(h);
        if (id != "") ids[h] = id;
        return id;
    }

    bool IsOwn(IntPtr h)
    {
        if (profile == "") return true;
        string id = IdOf(h);
        return id == "" || ChromeProfile.Owns(profile, id);
    }

    IntPtr ForegroundChrome()
    {
        uint pid;
        var h = Native.GetAncestor(Native.GetForegroundWindow(), 3);
        Native.GetWindowThreadProcessId(h, out pid);
        return pid == chromePid ? h : IntPtr.Zero;
    }

    void SetOrigin(string stored, int windows, bool here, bool focused)
    {
        ownWindows = windows;
        if (profile == "" && stored != "" && (windows == 0 || ChromeWindows(new List<IntPtr>()).Exists(delegate(IntPtr h) { return ChromeProfile.Owns(stored, IdOf(h)); })))
            profile = stored;
        if (profile == "" && here)
        {
            var h = ForegroundChrome();
            if (h != IntPtr.Zero) profile = IdOf(h);
        }
        SetFocused(focused);
    }

    void SetFocused(bool focused)
    {
        candidate = focused ? ForegroundChrome() : IntPtr.Zero;
        candidateSince = DateTime.UtcNow;
    }

    void ConfirmFocused()
    {
        if (candidate == IntPtr.Zero) return;
        if (ForegroundChrome() != candidate) { candidate = IntPtr.Zero; return; }
        if ((DateTime.UtcNow - candidateSince).TotalMilliseconds < 200) return;
        string id = IdOf(candidate);
        if (id != "") profile = id;
        candidate = IntPtr.Zero;
    }

    void GuessProfile(List<IntPtr> windows)
    {
        if (ownWindows == 0) return;
        foreach (var h in windows)
        {
            string id = IdOf(h);
            if (id == "" || !windows.TrueForAll(delegate(IntPtr o) { return ChromeProfile.Owns(id, IdOf(o)); })) continue;
            profile = id;
            return;
        }
    }

    void WindowChanged(IntPtr h)
    {
        Target t; Native.RECT c;
        if (targets.TryGetValue(h, out t) && Native.GetClientRect(h, out c) && (c.R != t.Client.Width || c.B != t.Client.Height)) UpdateWindow(t);
    }

    static Cover Ensure(Cover c, IntPtr parent) { return c != null && c.Alive ? c : new Cover(parent); }

    void UpdateWindow(Target t)
    {
        Native.RECT c;
        if (!Native.GetClientRect(t.Hwnd, out c)) return;
        var size = new Size(c.R, c.B);
        if (size != t.Client)
        {
            t.Client = size; t.Resized = DateTime.UtcNow;
            if (t.Measured != null) t.NoOmnibox = false;
            if (t.Layout != null) t.NoTabs = false;
            measureNow.Set();
        }
        t.Fullscreen = (Native.GetWindowLong(t.Hwnd, -16) & 0x00C00000) != 0x00C00000
            && Screen.FromHandle(t.Hwnd).Bounds.Size == size;
        if (t.NoOmnibox || t.Fullscreen) { foreach (var x in t.AllCovers()) if (x.Alive) x.Hide(); return; }

        double scale = Native.GetDpiForWindow(t.Hwnd) / 96.0;
        bool resizing = (DateTime.UtcNow - t.Resized).TotalMilliseconds < 250;
        var k = look;
        UpdateBar(t, k, scale, resizing);
        UpdateTabs(t, k, scale, resizing);
    }

    void UpdateBar(Target t, Look k, double scale, bool resizing)
    {
        t.Cover = Ensure(t.Cover, t.Hwnd);
        var i = t.Measured ?? lastGood ?? new Insets { Left = 115, Top = 40, Right = 60, Height = 40, Scale = 1 };
        double f = scale / i.Scale;
        int left = (int)(i.Left * f), right = (int)(i.Right * f);
        var r = new Rectangle(left, (int)(i.Top * f), Math.Max(t.Client.Width - left - right, 1), (int)Math.Ceiling(i.Height * f));
        var back = k.Match ? Sample(t, -1, new Point(r.Left + r.Width / 4, r.Bottom + 1)) : k.Bar;
        if (resizing) r.Inflate(0, (int)(8 * scale));
        t.Cover.Show(r, back, k.Text, k.Caption, (float)(14 * scale));
    }

    void UpdateTabs(Target t, Look k, double scale, bool resizing)
    {
        if (k.Tabs && t.NoTabs)
        {
            t.Block = Ensure(t.Block, t.Hwnd);
            var title = new Rectangle((int)(8 * scale), (int)(5 * scale), Math.Max(t.Client.Width - (int)(153 * scale), 1), (int)(23 * scale));
            var bar = k.Match ? Sample(t, -2, new Point(title.Right - 4, (int)(2 * scale))) : k.Bar;
            t.Block.Show(title, bar, bar, "", 12);
            if (t.Spare != null && t.Spare.Alive) t.Spare.Hide();
            foreach (var x in t.TabCovers) if (x.Alive) x.Hide();
            return;
        }
        var l = t.Layout;
        bool want = k.Tabs;
        bool moving = resizing || l == null || l.Client != t.Client
            || DateTime.UtcNow.Ticks - Interlocked.Read(ref t.TabsMoved) < 250 * TimeSpan.TicksPerMillisecond;
        int used = 0;
        if (want && moving)
        {
            t.Block = Ensure(t.Block, t.Hwnd);
            int end = t.Client.Width - (resizing ? 0 : (int)(145 * scale));
            int start = (int)(45 * scale);
            var r = new Rectangle(start, (int)(6 * scale), Math.Max(end - start, 1), (int)(30 * scale));
            if (l != null && l.Tabs.Length > 0 && !resizing)
            {
                r = l.Inner[0]; int grow = 0;
                foreach (var x in l.Inner) r = Rectangle.Union(r, x);
                foreach (var x in l.Tabs) grow = Math.Max(grow, x.Width);
                if (l.Vertical) r.Height += 2 * l.Tabs[0].Height;
                else
                {
                    int from = Math.Min(r.Left, l.Start + (int)(12 * scale));
                    r = new Rectangle(from, r.Top, Math.Max(Math.Min(r.Right + grow, end) - from, 1), r.Height);
                }
            }
            var back = k.Match ? Sample(t, -2, new Point(end - 4, (int)(5 * scale))) : k.Bar;
            t.Block.Show(r, back, back, "", 12);
        }

        if (want && !moving)
            for (; used < l.Inner.Length; used++)
            {
                if (used == t.TabCovers.Count) t.TabCovers.Add(null);
                t.TabCovers[used] = Ensure(t.TabCovers[used], t.Hwnd);
                var r = l.Inner[used];
                var at = l.Tabs[used].Width < 80 * scale ? new Point(r.Left + r.Width / 4, r.Bottom + 1) : new Point(r.Left - 2, r.Top + r.Height / 2);
                var back = k.Match ? Sample(t, used, at) : k.Bar;
                var fore = k.Match ? Readable(back) : k.Text;
                string no = (used + 1).ToString();
                t.TabCovers[used].Show(r, back, fore, r.Width < 20 * scale ? "" : k.TabName(used), (float)(12 * scale), no);
            }
        UpdateSpare(t, want && !moving ? l : null, scale);
        if (want && moving) t.BlockUntil = DateTime.UtcNow.AddMilliseconds(120);
        else if (t.Block != null && t.Block.Alive && (!want || DateTime.UtcNow > t.BlockUntil)) t.Block.Hide();
        for (int n = used; n < t.TabCovers.Count; n++) if (t.TabCovers[n].Alive) t.TabCovers[n].Hide();
    }

    void UpdateSpare(Target t, TabLayout l, double scale)
    {
        if (l != null && !l.Vertical)
        {
            int widest = 0, right = 0, end = t.Client.Width - (int)(255 * scale);
            foreach (var x in l.Tabs) { widest = Math.Max(widest, x.Width); right = Math.Max(right, x.Right); }
            int left = right + (int)(24 * scale);
            var r = new Rectangle(left, l.Inner[0].Top, Math.Min(widest, end - left), l.Inner[0].Height);
            if (r.Width > 0)
            {
                var frame = Sample(t, -2, new Point(r.Left + r.Width / 2, r.Top - 2));
                t.Spare = Ensure(t.Spare, t.Hwnd);
                t.Spare.Show(r, frame, frame, "", 12);
                return;
            }
        }
        if (t.Spare != null && t.Spare.Alive) t.Spare.Hide();
    }

    static Color Readable(Color b)
    {
        bool dark = b.R * 0.299 + b.G * 0.587 + b.B * 0.114 < 140;
        return dark ? Color.FromArgb(200, 203, 207) : Color.FromArgb(70, 73, 77);
    }

    Color Sample(Target t, int slot, Point at)
    {
        Color old;
        bool known = t.Colors.TryGetValue(slot, out old);
        if (known && tick % 4 != 0) return old;
        if (!known) old = Color.Black;
        var p = new Native.POINT { X = at.X, Y = at.Y };
        Native.ClientToScreen(t.Hwnd, ref p);
        if (Native.GetAncestor(Native.WindowFromPoint(p), 2) == t.Hwnd)
        {
            IntPtr dc = Native.GetDC(IntPtr.Zero);
            uint v = Native.GetPixel(dc, p.X, p.Y);
            Native.ReleaseDC(IntPtr.Zero, dc);
            if (v == 0xFFFFFFFF) return old;
            return t.Colors[slot] = Color.FromArgb((int)(v & 255), (int)((v >> 8) & 255), (int)((v >> 16) & 255));
        }
        if (t.Image == null || DateTime.UtcNow >= t.NextPrint)
        {
            t.NextPrint = DateTime.UtcNow.AddSeconds(1);
            int h = Math.Min(t.Client.Height, 400);
            if (t.Client.Width < 1 || h < 1) return old;
            if (t.Image != null) t.Image.Dispose();
            t.Image = new Bitmap(t.Client.Width, h);
            using (var g = Graphics.FromImage(t.Image))
            {
                IntPtr dc = g.GetHdc();
                Native.PrintWindow(t.Hwnd, dc, 3);
                g.ReleaseHdc(dc);
            }
        }
        if (at.X < 0 || at.Y < 0 || at.X >= t.Image.Width || at.Y >= t.Image.Height) return old;
        var c = t.Image.GetPixel(at.X, at.Y);
        if (c.A == 0) return old;
        return t.Colors[slot] = Color.FromArgb(c.R, c.G, c.B);
    }

    const int Unknown = 0, Card = 1, Other = 2;
    readonly Dictionary<IntPtr, int> popupKind = new Dictionary<IntPtr, int>();
    readonly Queue<IntPtr> toIdentify = new Queue<IntPtr>();

    void CheckPopup(IntPtr h)
    {
        if (!enabled || !look.Tabs) return;
        int kind;
        if (popupKind.TryGetValue(h, out kind)) { if (kind == Card) Conceal(h, true); return; }
        Target t;
        if (!targets.TryGetValue(Native.GetWindow(h, 4), out t)) return;
        const int passive = 0x08000080;
        if ((Native.GetWindowLong(h, -20) & passive) != passive) return;
        popupKind[h] = Unknown;
        Native.RECT r; var o = new Native.POINT();
        Native.GetWindowRect(h, out r); Native.ClientToScreen(t.Hwnd, ref o);
        double s = Native.GetDpiForWindow(t.Hwnd) / 96.0;
        var l = t.Layout;
        int strip = o.Y + (l != null && l.Tabs.Length > 0 ? l.Tabs[l.Tabs.Length - 1].Bottom : (int)(41 * s));
        if (Math.Abs(r.T - strip) < 16 * s) Conceal(h, true);
        lock (toIdentify) toIdentify.Enqueue(h);
        measureNow.Set();
    }

    static void Conceal(IntPtr h, bool hide)
    {
        IntPtr none = hide ? Native.CreateRectRgn(0, 0, 0, 0) : IntPtr.Zero;
        if (Native.SetWindowRgn(h, none, true) == 0 && hide) Native.DeleteObject(none);
    }

    void ForgetClosedPopups()
    {
        if (tick % 30 != 0) return;
        foreach (var h in new List<IntPtr>(popupKind.Keys)) if (!Native.IsWindow(h)) popupKind.Remove(h);
    }

    void IdentifyPopups()
    {
        while (true)
        {
            IntPtr h;
            lock (toIdentify) { if (toIdentify.Count == 0) return; h = toIdentify.Dequeue(); }
            bool card = false;
            try { card = Find(AutomationElement.FromHandle(h), delegate(AutomationElement.AutomationElementInformation i) { return i.ClassName.Contains("HoverCard"); }, 0) != null; }
            catch (Exception) { }
            OnUi(delegate { popupKind[h] = card ? Card : Other; if (Native.IsWindow(h)) Conceal(h, card); });
        }
    }

    void OnUi(Action a) { try { BeginInvoke(a); } catch (InvalidOperationException) { } }

    void MeasureLoop()
    {
        while (true)
        {
            IdentifyPopups();
            Target[] list;
            lock (gate) { list = new Target[targets.Count]; targets.Values.CopyTo(list, 0); }
            bool busy = false;
            foreach (var t in list)
            {
                if (Native.IsIconic(t.Hwnd)) continue;
                bool moving = t.Layout == null && !t.NoTabs || t.Measured == null && !t.NoOmnibox
                    || DateTime.UtcNow.Ticks - Interlocked.Read(ref t.TabsMoved) < TimeSpan.TicksPerSecond;
                busy |= moving;
                if (look.Tabs)
                    try { MeasureTabs(t); }
                    catch (Exception) { t.Strip = null; }
                if (t.Round++ % 3 == 0 || !moving)
                    try { MeasureBar(t); }
                    catch (Exception) { t.Omnibox = null; }
            }
            measureNow.WaitOne(busy ? 35 : 130);
        }
    }

    static bool Origin(Target t, out Native.POINT o, out Native.RECT c)
    {
        o = new Native.POINT();
        return Native.GetClientRect(t.Hwnd, out c) & Native.ClientToScreen(t.Hwnd, ref o);
    }

    static bool Moved(Target t, Native.POINT o, Native.RECT c)
    {
        Native.POINT o2; Native.RECT c2;
        return !Origin(t, out o2, out c2) || o2.X != o.X || o2.Y != o.Y || c2.R != c.R || c2.B != c.B;
    }

    void MeasureBar(Target t)
    {
        if (t.Omnibox == null)
        {
            if (DateTime.UtcNow < t.NextSearch) return;
            t.Omnibox = Find(AutomationElement.FromHandle(t.Hwnd), delegate(AutomationElement.AutomationElementInformation i) { return i.ClassName == "OmniboxViewViews"; }, 0);
            if (t.Omnibox == null)
            {
                if ((DateTime.UtcNow - t.Seen).TotalSeconds > 1.5) { t.NoOmnibox = HasNoBar(t); t.NextSearch = DateTime.UtcNow.AddSeconds(1); }
                return;
            }
            t.Bar = TreeWalker.RawViewWalker.GetParent(t.Omnibox);
        }
        Native.POINT o; Native.RECT c;
        if (!Origin(t, out o, out c)) return;
        var info = t.Omnibox.Current;
        var b = info.BoundingRectangle;
        if (b.IsEmpty || b.Width < 5 || b.Height < 5 || info.IsOffscreen)
        {
            if (DateTime.UtcNow < t.NextSearch) return;
            t.NextSearch = DateTime.UtcNow.AddSeconds(1);
            t.NoOmnibox = HasNoBar(t);
            return;
        }
        Interlocked.Exchange(ref t.BarSeen, DateTime.UtcNow.Ticks);
        double scale = Native.GetDpiForWindow(t.Hwnd) / 96.0, left = b.Left;
        if (t.Bar != null)
        {
            var bar = t.Bar.Current;
            if (bar.ClassName == "LocationBarView") left = Math.Min(left, bar.BoundingRectangle.Left + 37 * scale);
        }
        if (Moved(t, o, c)) return;
        var m = new Insets { Left = (int)left - o.X, Top = (int)b.Top - o.Y, Right = o.X + c.R - (int)b.Right, Height = (int)b.Height, Scale = scale };
        t.Measured = m; lastGood = m; t.NoOmnibox = false;
    }

    static bool Hidden(AutomationElement e)
    {
        var i = e.Current;
        return i.IsOffscreen || i.BoundingRectangle.IsEmpty || i.BoundingRectangle.Width < 5;
    }

    static AutomationElement FindStrip(Target t)
    {
        return Find(AutomationElement.FromHandle(t.Hwnd), delegate(AutomationElement.AutomationElementInformation i) { return i.ControlType == ControlType.Tab && i.ClassName != "TabbedPane"; }, 0);
    }

    static bool HasNoBar(Target t)
    {
        var strip = FindStrip(t);
        if (strip != null) return Hidden(strip);
        return Find(AutomationElement.FromHandle(t.Hwnd), delegate(AutomationElement.AutomationElementInformation i) { return i.ClassName == "BrowserView"; }, 0) == null;
    }

    static readonly Condition isTab = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem);

    static CacheRequest TabCache()
    {
        var q = new CacheRequest { TreeScope = TreeScope.Element | TreeScope.Children, TreeFilter = Automation.RawViewCondition };
        q.Add(AutomationElement.BoundingRectangleProperty);
        q.Add(AutomationElement.ControlTypeProperty);
        q.Add(AutomationElement.IsOffscreenProperty);
        q.Add(SelectionItemPattern.IsSelectedProperty);
        return q;
    }
    readonly CacheRequest tabCache = TabCache();

    void MeasureTabs(Target t)
    {
        if (t.Strip == null)
        {
            if (DateTime.UtcNow < t.NextStripSearch) return;
            t.Strip = FindStrip(t);
            if (t.Strip == null)
            {
                if ((DateTime.UtcNow - t.Seen).TotalSeconds > 1.5) t.NextStripSearch = DateTime.UtcNow.AddSeconds(1);
                return;
            }
        }
        if (Hidden(t.Strip))
        {
            if ((DateTime.UtcNow - t.Seen).TotalSeconds > 1.5) t.NoTabs = true;
            return;
        }
        Native.POINT o; Native.RECT c;
        if (!Origin(t, out o, out c)) return;
        double s = Native.GetDpiForWindow(t.Hwnd) / 96.0;
        var tabs = new List<Rectangle>(); var inner = new List<Rectangle>();
        using (tabCache.Activate())
            foreach (AutomationElement e in t.Strip.FindAll(TreeScope.Descendants, isTab))
            {
                var b = e.Cached.BoundingRectangle;
                if (b.IsEmpty || e.Cached.IsOffscreen || b.Width < 4) continue;
                var r = new Rectangle((int)b.X - o.X, (int)b.Y - o.Y, (int)b.Width, (int)b.Height);
                int l = r.Left + (int)((r.Width < 80 * s ? 12 : 19) * s), right = r.Right - (int)(13 * s);
                if (r.Width > 90 * s || Equals(e.GetCachedPropertyValue(SelectionItemPattern.IsSelectedProperty), true))
                    foreach (AutomationElement x in e.CachedChildren)
                    {
                        if (x.Cached.ControlType != ControlType.Button || x.Cached.IsOffscreen) continue;
                        int edge = (int)x.Cached.BoundingRectangle.X - o.X;
                        if (edge >= r.Right - 48 * s && edge < r.Right) right = Math.Min(right, edge);
                    }
                int half = (int)Math.Min(r.Height / 2.0, 12.5 * s);
                int mid = r.Top + r.Height / 2;
                tabs.Add(r); inner.Add(Rectangle.FromLTRB(l, mid - half, Math.Max(right, l + 1), mid + half));
            }
        if (tabs.Count == 0)
        {
            t.Strip = null; t.NextStripSearch = DateTime.UtcNow.AddSeconds(0.3);
            return;
        }
        Interlocked.Exchange(ref t.TabsSeen, DateTime.UtcNow.Ticks);
        int start = (int)t.Strip.Current.BoundingRectangle.X - o.X;
        if (Moved(t, o, c)) return;
        var n = new TabLayout { Tabs = tabs.ToArray(), Inner = inner.ToArray(), Start = start, Client = new Size(c.R, c.B) };
        t.NoTabs = false;
        if (n.Same(t.Layout)) return;
        if (t.Layout != null) Interlocked.Exchange(ref t.TabsMoved, DateTime.UtcNow.Ticks);
        t.Layout = n;
        OnUi(Tick);
    }

    delegate bool Wanted(AutomationElement.AutomationElementInformation i);

    static AutomationElement Find(AutomationElement e, Wanted wanted, int depth)
    {
        if (e == null || depth > 14) return null;
        var w = TreeWalker.RawViewWalker;
        for (var c = w.GetFirstChild(e); c != null; c = w.GetNextSibling(c))
        {
            var i = c.Current;
            if (wanted(i)) return c;
            if (i.ControlType == ControlType.Document) continue;
            var r = Find(c, wanted, depth + 1);
            if (r != null) return r;
        }
        return null;
    }

    static Color ParseColor(Dictionary<string, object> m, string key, Color fallback)
    {
        object v; int rgb;
        var s = m.TryGetValue(key, out v) ? v as string : null;
        if (s == null || s.Length != 7 || s[0] != '#' || !int.TryParse(s.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb)) return fallback;
        return Color.FromArgb(255, Color.FromArgb(rgb));
    }

    void ReadLoop()
    {
        var input = Console.OpenStandardInput();
        var json = new JavaScriptSerializer();
        try
        {
            while (true)
            {
                var head = ReadExact(input, 4);
                if (head == null) break;
                int len = BitConverter.ToInt32(head, 0);
                if (len <= 0 || len > 65536) break;
                var body = ReadExact(input, len);
                if (body == null) break;
                var msg = json.Deserialize<Dictionary<string, object>>(Encoding.UTF8.GetString(body));
                object v;
                if (msg.ContainsKey("tabsMoving"))
                {
                    lock (gate) foreach (var t in targets.Values) Interlocked.Exchange(ref t.TabsMoved, DateTime.UtcNow.Ticks);
                    OnUi(Tick);
                    measureNow.Set();
                    continue;
                }
                bool focused = msg.TryGetValue("focused", out v) && Equals(v, true);
                if (!msg.ContainsKey("enabled"))
                {
                    if (msg.ContainsKey("focused")) OnUi(delegate { SetFocused(focused); });
                    continue;
                }
                bool here = msg.TryGetValue("here", out v) && Equals(v, true);
                int windows = msg.TryGetValue("windows", out v) && v is int ? (int)v : 0;
                string stored = msg.TryGetValue("profile", out v) ? v as string ?? "" : "";
                var k = new Look();
                k.Match = !(msg.TryGetValue("match", out v) && Equals(v, false));
                k.Tabs = !(msg.TryGetValue("tabs", out v) && Equals(v, false));
                k.Bar = ParseColor(msg, "bar", Color.Black);
                k.Text = ParseColor(msg, "text", Color.White);
                k.Caption = msg.TryGetValue("caption", out v) && v is string ? ((string)v).Trim() : "";
                var names = msg.TryGetValue("names", out v) ? v as System.Collections.ArrayList : null;
                if (names != null) k.Names = Array.ConvertAll(names.ToArray(), delegate(object x) { return (x as string ?? "").Trim(); });
                look = k;
                bool on = msg.TryGetValue("enabled", out v) && Equals(v, true);
                OnUi(delegate { SetOrigin(stored, windows, here, focused); enabled = on; lastMasked = -1; Tick(); });
            }
        }
        catch (Exception) { }
        enabled = false;
        OnUi(delegate { Tick(); Native.Quit(); });
        Thread.Sleep(1500);
        Native.Quit();
    }

    static byte[] ReadExact(Stream s, int n)
    {
        var b = new byte[n]; int got = 0;
        while (got < n) { int k = s.Read(b, got, n - got); if (k <= 0) return null; got += k; }
        return b;
    }

    void SendStatus()
    {
        lastStatus = DateTime.UtcNow;
        var s = new JavaScriptSerializer().Serialize(new Dictionary<string, object> {
            { "enabled", enabled }, { "masked", Math.Max(lastMasked, 0) }, { "total", Math.Max(lastTotal, 0) }, { "profile", profile } });
        var b = Encoding.UTF8.GetBytes(s);
        var o = Console.OpenStandardOutput();
        try { o.Write(BitConverter.GetBytes(b.Length), 0, 4); o.Write(b, 0, b.Length); o.Flush(); }
        catch (IOException) { Native.Quit(); }
    }
}

static class Program
{
    static uint FindChrome()
    {
        var parent = new Dictionary<uint, uint>(); var exe = new Dictionary<uint, string>();
        IntPtr snap = Native.CreateToolhelp32Snapshot(2, 0);
        var e = new Native.PROCESSENTRY32(); e.dwSize = (uint)Marshal.SizeOf(e);
        for (bool ok = Native.Process32First(snap, ref e); ok; ok = Native.Process32Next(snap, ref e))
        { parent[e.pid] = e.parentPid; exe[e.pid] = e.exe.ToLowerInvariant(); }
        Native.CloseHandle(snap);
        uint p = (uint)Process.GetCurrentProcess().Id;
        for (int n = 0; n < 5 && parent.ContainsKey(p); n++)
        {
            p = parent[p];
            if (exe.ContainsKey(p) && exe[p] == "chrome.exe") return p;
        }
        return 0;
    }

    [STAThread]
    static void Main()
    {
        Native.SetProcessDpiAwarenessContext((IntPtr)(-4));
        uint pid = FindChrome();
        if (pid == 0) return;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        var host = new Host(pid);
        Application.ThreadException += delegate { host.Fault(); };
        Application.Run(host);
        Native.Quit();
    }
}
