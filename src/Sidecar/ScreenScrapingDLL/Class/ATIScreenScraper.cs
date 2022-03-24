using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace ScreenScrapingDLL.Class
{
    public class ATIScreenScraper
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr GetWindow(IntPtr hWnd, eWindowLevel uCmd);

        [DllImport("user32.dll")]
        static extern int SendMessage(IntPtr hwnd, int msg, int wParam, StringBuilder sb);

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private static extern IntPtr SendMessageGetText(IntPtr hWnd, uint msg, UIntPtr wParam, StringBuilder lParam);

        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        private extern static int SendMessageGetTextLength(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public static bool IsPlayerFound { get; set; }

        const int WM_GETTEXT_LENGTH = 0x000E;
        const int WM_GETTEXT = 0x000D;

        enum eWindowLevel : uint
        {
            GW_HWNDFIRST = 0,
            GW_HWNDLAST = 1,
            GW_HWNDNEXT = 2,
            GW_HWNDPREV = 3,
            GW_OWNER = 4,
            GW_CHILD = 5,
            GW_ENABLEDPOPUP = 6
        }

        public static readonly string _obj = "lock";
        private List<ATIScreenData> _lstScreens = null;
        private string _previousUniversePlayerID = null;
        private static ATIScreenScraper _instance = null;

        public delegate void PlayerUpdateHandler(object sender, PlayerUpdateEventArgs e);
        public event PlayerUpdateHandler OnPlayerUpdate;


        private ATIScreenScraper()
        {
            _lstScreens = new List<ATIScreenData>();
        }


        public static ATIScreenScraper GetInstance()
        {
            if (_instance == null)
            {
                lock (_obj)
                {
                    if (_instance == null)
                    {
                        _instance = new ATIScreenScraper();
                    }
                }
            }

            return _instance;
        }

        public void AddNewMonitor(string processName, string windowName, string className, string parentWindowTitle, string playerIDRegEx)
        {
            ATIScreenData data = new ATIScreenData(processName, windowName, className, parentWindowTitle, playerIDRegEx);
            _lstScreens.Add(data);
        }

        public void ClearALLMonitor()
        {
            _lstScreens.Clear();
        }

        public void ClearPlayerID()
        {
            _previousUniversePlayerID = string.Empty;
        }

        /// <summary>
        /// Performs the monitor.
        /// </summary>
        /// <returns></returns>
        public bool PerformMonitor()
        {
            ATIScreenData topProcess = null;

            //Out of all configured processes, find the top process
            foreach (ATIScreenData screen in _lstScreens)
            {
                screen.ZOrder = 0;
                Process[] procs = Process.GetProcessesByName(screen.ProcessName);
                if (procs == null || procs.Length == 0)
                    continue;

                IntPtr pMainHandle = procs[0].MainWindowHandle;

                //find the order using previous windows
                int zOrder = 1;
                IntPtr pPrevHandle = GetWindow(pMainHandle, eWindowLevel.GW_HWNDPREV);
                while (pPrevHandle != IntPtr.Zero)
                {
                    pPrevHandle = GetWindow(pPrevHandle, eWindowLevel.GW_HWNDPREV);
                    zOrder++;
                }

                screen.ZOrder = zOrder;
            }

            topProcess = _lstScreens.Where(s => s.ZOrder != 0).OrderBy(s => s.ZOrder).FirstOrDefault<ATIScreenData>();

            if (topProcess == null)
                return false;

            Process[] processes = Process.GetProcessesByName(topProcess.ProcessName);
            if (processes == null || processes.Length == 0)
                return false;

            IntPtr pParentHandle = processes[0].MainWindowHandle;

            IntPtr pChildHandle = pParentHandle;

            if (!String.IsNullOrEmpty(topProcess.ClassName))
                pChildHandle = FindWindowEx(pParentHandle, IntPtr.Zero, topProcess.ClassName, null);

            if (!String.IsNullOrEmpty(topProcess.WindowRoute))
            {
                foreach (string route in topProcess.WindowRoute.Split(','))
                {
                    switch (route)
                    {
                        case "C":
                            pChildHandle = GetWindow(pChildHandle, eWindowLevel.GW_CHILD);
                            break;
                        case "N":
                            pChildHandle = GetWindow(pChildHandle, eWindowLevel.GW_HWNDNEXT);
                            break;
                    }

                    if (pChildHandle == IntPtr.Zero)
                        break;
                }
            }

            if (pChildHandle != IntPtr.Zero)
            {
                int length = SendMessageGetTextLength(pChildHandle, WM_GETTEXT_LENGTH, IntPtr.Zero, IntPtr.Zero);
                StringBuilder sb = new StringBuilder(length + 2);
                SendMessageGetText(pChildHandle, WM_GETTEXT, new UIntPtr((uint)length + 1), sb);
                string windowText = sb.ToString();

                //Check if Regular Expression is defined
                if (!String.IsNullOrEmpty(topProcess.PlayerIDRegEx))
                {
                    string[] result = Regex.Split(windowText, topProcess.PlayerIDRegEx, RegexOptions.IgnoreCase);

                    if (result != null)
                    {
                        if (result.Length == 3)
                        {
                            windowText = result[1];
                        }
                        else
                        {
                            windowText = result[0];
                        }
                    }
                }

                SendPlayerUpdate(pParentHandle, windowText);
            }

            return true;
        }

        private void SendPlayerUpdate(IntPtr mainWindowHandle, string universePlayerID)
        {
            if (OnPlayerUpdate == null)
                return;

            if (String.IsNullOrEmpty(universePlayerID))
                return;

            if (!String.IsNullOrEmpty(_previousUniversePlayerID) && _previousUniversePlayerID == universePlayerID && IsPlayerFound)
                return;

            PlayerUpdateEventArgs args = new PlayerUpdateEventArgs(mainWindowHandle, universePlayerID);
            _previousUniversePlayerID = universePlayerID;
            OnPlayerUpdate(this, args);
        }

    }

    public class PlayerUpdateEventArgs : EventArgs
    {
        public IntPtr MainWindowHandle { get; private set; }
        public string UniversePlayerID { get; private set; }

        public PlayerUpdateEventArgs(IntPtr mainWindowHandle, string universePlayerID)
        {
            MainWindowHandle = mainWindowHandle;
            UniversePlayerID = universePlayerID;
        }
    }

    public class ATIScreenData
    {
        public string ProcessName { get; set; }
        public string PlayerIDRegEx { get; set; }
        public string ClassName { get; set; }
        public string ParentWindowTitle { get; set; }
        public string WindowRoute { get; set; }
        public int ZOrder { get; set; }

        public ATIScreenData(string processName, string className, string windowRoute, string parentWindowTitle, string playerIDRegEx)
        {
            ProcessName = processName;
            WindowRoute = windowRoute;
            ClassName = className;
            ParentWindowTitle = parentWindowTitle;
            PlayerIDRegEx = playerIDRegEx;
            ZOrder = 0;
        }
    }
}
