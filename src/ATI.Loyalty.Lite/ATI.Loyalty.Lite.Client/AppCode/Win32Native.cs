using System;
using System.Runtime.InteropServices;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.AppCode
{
    public class Win32Native
    {

        public static IntPtr childHandle { get; set; }

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, ref RECT rectangle);

        [DllImport("user32.dll", EntryPoint = "SetWindowPos")]
        public static extern IntPtr SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern UInt32 GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, UInt32 dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll")]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetWindowInfo(IntPtr hwnd, ref WINDOWINFO pwi);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("User32.dll", SetLastError = true)]
        static extern bool MoveWindow(IntPtr handle, int x, int y, int width, int height, bool redraw);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        public static readonly string TARGET_WINDOW_CLASS = "pcsws"; //"pcsws"

        public const int SW_HIDE = 0;
        public const int SW_SHOWNORMAL = 1;
        public const int SW_SHOWMINIMIZED = 2;
        public const int SW_SHOWMAXIMIZED = 3;
        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_RESTORE = 9;
        public const int SW_SHOWDEFAULT = 10;

        public const int SWP_NOZORDER = 0x0004;
        public const int SWP_NOSIZE = 0x0001;
        public const int SWP_SHOWWINDOW = 0x0040;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left { get; set; }
            public int Top { get; set; }
            public int Right { get; set; }
            public int Bottom { get; set; }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WINDOWINFO
        {
            public uint cbSize;
            public RECT rcWindow;
            public RECT rcClient;
            public uint dwStyle;
            public uint dwExStyle;
            public uint dwWindowStatus;
            public uint cxWindowBorders;
            public uint cyWindowBorders;
            public ushort atomWindowType;
            public ushort wCreatorVersion;

            public WINDOWINFO(Boolean? filler)
                : this()
            {
                cbSize = (UInt32)(Marshal.SizeOf(typeof(WINDOWINFO)));
            }

        }

        public const int GWL_STYLE = (-16);
        private static readonly UInt32 WS_MINIMIZE = 0x20000000;
        private static readonly UInt32 WS_VISIBLE = 0x10000000;

        public const int WS_CHILD = 0x40000000;

        private static Win32Native instance = null;

        private static readonly string lockObj = "_WindowControllerLock_";

        public static Win32Native INSTANCE()
        {
            if (instance == null)
            {
                lock (lockObj)
                {
                    if (instance == null)
                    {
                        instance = new Win32Native();
                    }
                }
            }
            return instance;
        }

        public void NotifyNewWindowPos(System.IntPtr ptr, int invisibleWindowWidth)
        {
            if (!ClientManager.IsAppLocked)
                return;


            if (ptr.ToInt32() > 0)
            {
                //Get the Window state
                UInt32 windowState = GetWindowLong(ptr, GWL_STYLE);

                //If target window is minimized or not visible then don't move the target window
                if ((windowState & WS_MINIMIZE) > 0 || (windowState & WS_VISIBLE) == 0)
                    return;

                //Move target window to new position
                RECT winRect = new RECT();
                GetWindowRect(ptr, ref winRect);

                //in maximized mode
                if (winRect.Left <= 0 && winRect.Top <= 0)
                    MoveWindow(ptr, 0, 0, invisibleWindowWidth - winRect.Left - 1, winRect.Bottom, true);
                else if (winRect.Right > invisibleWindowWidth)
                {
                    int width = (int)winRect.Right - winRect.Left;
                    int height = (int)winRect.Bottom - winRect.Top;
                    MoveWindow(ptr, invisibleWindowWidth - width, winRect.Top, width, height, true);
                }

            }

        }

        public bool IsMinimized(System.IntPtr ptr)
        {
            if (ptr.ToInt32() > 0)
            {
                //Get the Window state
                UInt32 windowState = GetWindowLong(ptr, GWL_STYLE);

                //If target window is minimized or not visible then don't move the target window
                if ((windowState & WS_MINIMIZE) > 0 || (windowState & WS_VISIBLE) == 0)
                    return true;
            }
            return false;
        }
    }
}
