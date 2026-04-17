// By Sam Afshari (x.com/samafshari)

using System.Runtime.InteropServices;

namespace AppBarExample;

internal static class AppBar
{
    public enum Edge : uint { Left = 0, Top = 1, Right = 2, Bottom = 3 }

    public static void Register(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return;
        var data = new APPBARDATA { cbSize = Marshal.SizeOf<APPBARDATA>(), hWnd = hwnd };
        SHAppBarMessage(ABM_NEW, ref data);
    }

    public static void Unregister(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return;
        var data = new APPBARDATA { cbSize = Marshal.SizeOf<APPBARDATA>(), hWnd = hwnd };
        SHAppBarMessage(ABM_REMOVE, ref data);
    }

    public static void SetPosition(IntPtr hwnd, Edge edge, int thickness, bool reserveSpace)
    {
        if (hwnd == IntPtr.Zero) return;

        int sw = GetSystemMetrics(SM_CXSCREEN);
        int sh = GetSystemMetrics(SM_CYSCREEN);
        var rect = edge switch
        {
            Edge.Left   => new RECT(0,              0,              thickness,  sh),
            Edge.Top    => new RECT(0,              0,              sw,         thickness),
            Edge.Right  => new RECT(sw - thickness, 0,              sw,         sh),
            Edge.Bottom => new RECT(0,              sh - thickness, sw,         sh),
            _ => default
        };

        if (reserveSpace)
        {
            var data = new APPBARDATA
            {
                cbSize = Marshal.SizeOf<APPBARDATA>(),
                hWnd = hwnd,
                uEdge = (uint)edge,
                rc = rect
            };

            SHAppBarMessage(ABM_QUERYPOS, ref data);
            switch (edge)
            {
                case Edge.Left:   data.rc.Right  = data.rc.Left + thickness; break;
                case Edge.Top:    data.rc.Bottom = data.rc.Top + thickness; break;
                case Edge.Right:  data.rc.Left   = data.rc.Right - thickness; break;
                case Edge.Bottom: data.rc.Top    = data.rc.Bottom - thickness; break;
            }

            SHAppBarMessage(ABM_SETPOS, ref data);
            rect = data.rc;
        }

        MoveWindow(hwnd, rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top, true);
    }

    public static void RestoreFloating(IntPtr hwnd, int width, int height)
    {
        if (hwnd == IntPtr.Zero) return;
        int sw = GetSystemMetrics(SM_CXSCREEN);
        int sh = GetSystemMetrics(SM_CYSCREEN);
        MoveWindow(hwnd, (sw - width) / 2, (sh - height) / 2, width, height, true);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RECT
    {
        public int Left, Top, Right, Bottom;
        public RECT(int l, int t, int r, int b) { Left = l; Top = t; Right = r; Bottom = b; }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct APPBARDATA
    {
        public int cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public IntPtr lParam;
    }

    const uint ABM_NEW      = 0x00;
    const uint ABM_REMOVE   = 0x01;
    const uint ABM_QUERYPOS = 0x02;
    const uint ABM_SETPOS   = 0x03;

    const int SM_CXSCREEN = 0;
    const int SM_CYSCREEN = 1;

    [DllImport("shell32.dll")]
    static extern uint SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);

    [DllImport("user32.dll")]
    static extern int GetSystemMetrics(int nIndex);

    [DllImport("user32.dll")]
    static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
}
