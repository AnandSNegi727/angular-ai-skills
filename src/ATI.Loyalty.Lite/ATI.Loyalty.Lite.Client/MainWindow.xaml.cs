using System;
using System.Windows;
using ATI.Loyalty.Lite.Client.Manager;
using System.Diagnostics;
using System.Timers;
using ATI.Loyalty.Lite.ScreenScraper;
using ATI.Loyalty.Lite.Client.AppCode;
using System.Windows.Forms;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client;

namespace ATI.Loyalty.Lite.Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        System.Timers.Timer ScreenScrapTimer = new System.Timers.Timer();
        private const string EVENT_MANAGEMENT = "Event Management";

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            this.Left = 0;
            this.Top = 0;
            this.Width = System.Windows.SystemParameters.PrimaryScreenWidth;
            this.Height = System.Windows.SystemParameters.PrimaryScreenHeight;
            homeCtrl.ModalPopUpHolder.Width = this.Width - 236;
            homeCtrl.ModalPopUpHolder.Height = this.Height - 118;
            homeCtrl.PatronMatchxamGrid.Width = this.Width - 236 - 2;
            homeCtrl.PatronMatchxamGrid.Height = this.Height - 118 - 21 - 5;
        }

        /// <summary>
        /// Handles the Loaded event of the Window control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                homeCtrl.ModalPopUpHolder.Visibility = Visibility.Visible;
                this.Width = Screen.PrimaryScreen.WorkingArea.Width;
                this.Height = Screen.PrimaryScreen.WorkingArea.Height;
                this.Left = Screen.PrimaryScreen.WorkingArea.Right;
                this.Top = 0;
                this.WindowState = WindowState.Normal;
                App.ApplicationMode = AppMode.Docked;
                this.KeyDown += MainWindow_KeyDown;
                ClientManager.logEvent(LogLevel.INFO, "MainWindow.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in MainWindow.xaml loaded - {ex.ToString()}.");
            }
        }

        /// <summary>
        /// Handles the KeyDown event of the MainWindow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Input.KeyEventArgs"/> instance containing the event data.</param>
        private void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.Q)
            {
                if (!String.IsNullOrWhiteSpace(App.UserName))
                {
                    this.homeCtrl.ModalPopUpHolderInner.Visibility = this.homeCtrl.ModalPopUpHolder.Visibility = Visibility.Visible;
                    App.CardSwipeMode = string.Empty;
                    UIHelper.RemoveAndLoadComponent(this.homeCtrl.ModalPopUpHolderInner, UIHelper.PlayerSearchShortcut);
                }
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E && !String.IsNullOrWhiteSpace(ClientManager.LogedInUser))
            {
                this.homeCtrl.ModalPopUpHolderInner.Visibility = this.homeCtrl.ModalPopUpHolder.Visibility = Visibility.Visible;
                App.CardSwipeMode = EVENT_MANAGEMENT;
                UIHelper.RemoveAndLoadComponent(this.homeCtrl.ModalPopUpHolderInner, UIHelper.PlayerSearchShortcut);
            }
            else if (e.Key == Key.Escape && !String.IsNullOrWhiteSpace(ClientManager.LogedInUser))
            {
                UIHelper.RemoveComponent(this.homeCtrl.ModalPopUpHolderInner);
            }
        }

        /// <summary>
        /// Handles the Loaded event of the UctlHome control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlHome_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.ModeOfOperation == OperationMode.ACSC)
                {
                    SetTimers();
                }
            }
            catch { }
        }

        /// <summary>
        /// Handles the Unloaded event of the Window control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            ClientManager.logEvent(LogLevel.INFO, "MainWindow.xaml unloaded.");
        }

        /// <summary>
        /// Sets the timers.
        /// </summary>
        private void SetTimers()
        {
            try
            {
                //#if DEBUG
                ScreenScrapTimer.Interval = 500;
                ScreenScrapTimer.Elapsed += new System.Timers.ElapsedEventHandler(ScreenScrapTimer_Elapsed);
                ScreenScrapTimer.Enabled = true;
                ScreenScrapTimer.Start();
                //#endif
            }
            catch { }
        }

        /// <summary>
        /// Adjusts the window.
        /// </summary>
        private void AdjustWindow()
        {
            try
            {


                ScreenScraperBL objScreenScrap = new ScreenScraperBL();
                int height = (int)objScreenScrap.getScreenHeight();
                Process[] processes = Process.GetProcessesByName(Win32Native.TARGET_WINDOW_CLASS);
                Process lol = processes[0];
                IntPtr ptr = lol.MainWindowHandle;
                Win32Native.RECT windowRect = new Win32Native.RECT();
                Win32Native.GetWindowRect(ptr, ref windowRect);

                if ((windowRect.Right - windowRect.Left) > 0 && (windowRect.Bottom - windowRect.Top) > 0)
                {
                    if (App.ApplicationMode == AppMode.Floating)
                    {
                        this.Left = windowRect.Left;
                        this.Top = windowRect.Top;

                        //this.Width = (NotepadRect.Right - NotepadRect.Left)+236;
                        //this.Height = (NotepadRect.Bottom - NotepadRect.Top)+50;
                        //MainGrid.Width = NotepadRect.Right - NotepadRect.Left;
                        //MainGrid.Height = NotepadRect.Bottom - NotepadRect.Top;

                        homeCtrl.grdMainControlHolder.Width = windowRect.Right - windowRect.Left;
                        homeCtrl.grdMainControlHolder.Height = windowRect.Bottom - windowRect.Top + 150;
                        homeCtrl.ModalPopUpHolder.Height = windowRect.Bottom - windowRect.Top;
                        homeCtrl.ModalPopUpHolder.Width = windowRect.Right - windowRect.Left;
                        this.Height = windowRect.Bottom - windowRect.Top + 118;
                        this.Width = windowRect.Right - windowRect.Left + 236;
                        homeCtrl.Height = windowRect.Bottom - windowRect.Top + 118;
                        homeCtrl.PatronMatchxamGrid.Width = homeCtrl.ModalPopUpHolder.Width - 2;
                        homeCtrl.PatronMatchxamGrid.Height = homeCtrl.ModalPopUpHolder.Height - 21 - 5;

                        //homeCtrl.BorderSideCar.Height = NotepadRect.Bottom - NotepadRect.Top;
                        // homeCtrl.Height = NotepadRect.Bottom - NotepadRect.Top;


                        //homeCtrl.gridFooter.Width = NotepadRect.Right - NotepadRect.Left;
                        // homeCtrl.gridFooter.Height = 236;
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Handles the Elapsed event of the ScreenScrapTimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs"/> instance containing the event data.</param>
        private void ScreenScrapTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate()
                {
                    try
                    {
                        if (App.AdjustScreenEnabled)
                            AdjustWindow();
                    }
                    catch { }

                }));

            }
            catch { }

        }
    }
}
