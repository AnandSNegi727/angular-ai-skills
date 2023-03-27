using System;
using System.Data;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;

namespace QuickMerge.Controls
{
    /// <summary>
    /// Interaction logic for uctlHeader.xaml
    /// </summary>
    public partial class uctlHeader : UserControl
    {
        //readonly HistorySideBar _hSideBar = new HistorySideBar();
        //readonly DispatcherTimer _timer = new DispatcherTimer();
        //double _originPoint = 0;
        //double _finalPoint = 0;

        #region Variable Declaration
        private IUniMergeWebService _serviceClient = null;
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string UNIMERGE = "UniMerge";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFUL = "Successful";
        #endregion
        public uctlHeader()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();
            this.Loaded += uctlHeader_Loaded;
        }

        void uctlHeader_Loaded(object sender, RoutedEventArgs e)
        {
            WillHideMenu();

            //DependencyObject myPopupPlacementTarget = this;
            //Window w = Window.GetWindow(myPopupPlacementTarget);
            //if (null != w)
            //{
            //    w.LocationChanged += delegate(object senders, System.EventArgs args)
            //    {
            //        var offset = pup.HorizontalOffset;
            //        pup.HorizontalOffset = offset + 1;
            //        pup.HorizontalOffset = offset;
            //    };
            //}

            //_timer.Interval = TimeSpan.FromMilliseconds(1);
            //_timer.Tick += timer_Tick;
        }

        public void WillShowMenu()
        {
            bdrLogin.Visibility = Visibility.Visible;
            LoggedInUser.Text = App.CurrentUserId;
            imgtopnotch.Visibility = Visibility.Visible;
            btnLogoutBorder.Visibility = Visibility.Visible;
            string uriString = App.IsRestrictTransaction ? @"/Images/redbadge.png" : @"/Images/greenbadge.png";
            UserVerificationBadge.Visibility = Visibility.Visible;
            UserVerificationBadge.Source = new BitmapImage(new Uri(uriString, UriKind.Relative));
            DataSet ds = _serviceClient.GetPropertyByPropID(App.UserDefaultPropId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                UserVerificationBadge.ToolTip = ds.Tables[0].Rows[0]["PropertyName"].ToString();
            }
            
        }

        public void WillHideMenu()
        {
            bdrLogin.Visibility = Visibility.Collapsed;           
            LoggedInUser.Text = "";
            UserVerificationBadge.Visibility = Visibility.Collapsed;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(App.CurrentUserId))
                    _serviceClient.OverrideLogLoginResult(App.CurrentUserId, UNIMERGE, SUCCESSFUL, App.UserDefaultPropId, App.IpAddress, true);
                App.CurrentUserId = null;
                App.Current.Shutdown();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occured during CloseButton Click. Error --> {ex.ToString()}");
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        private void BtnLogOut_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(App.CurrentUserId))
                    _serviceClient.OverrideLogLoginResult(App.CurrentUserId, UNIMERGE, SUCCESSFUL, App.UserDefaultPropId, App.IpAddress, true);
                App.CurrentUserId = null;
                WillHideMenu();
                imgtopnotch.Visibility = Visibility.Collapsed;
                btnLogoutBorder.Visibility = Visibility.Collapsed;
                //pup.IsOpen = false;
                MergeUtlity.Redirect(Constants.UcLogin);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occured during Logout Button Click. Error --> {ex.ToString()}");
            }
        }

        private void BtnHistoryToggle_OnClick(object sender, RoutedEventArgs e)
        {
            //var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
            //if (window != null && window.Visibility != Visibility.Visible)
            //{
            //    var mainWindow = Application.Current.MainWindow;
            //    _originPoint = (mainWindow.Left + mainWindow.Width) - (_hSideBar.Width);
            //    _finalPoint = (mainWindow.Left + mainWindow.Width);
            //    _hSideBar.Left = _originPoint;
            //    _hSideBar.Top = mainWindow.Top + 20;                
            //    _hSideBar.ShowInTaskbar = false;
            //    _hSideBar.ShowActivated = false;
            //    _hSideBar.Show();
            //    _timer.Start();
            //}
        }

        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Application.Current.MainWindow.DragMove();
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("Window_MouseDown", "QuickMerge.MainWindow", ex.ToString());
            }
        }

        //void timer_Tick(object sender, EventArgs e)
        //{
        //    if (_hSideBar.Left < _finalPoint)
        //        _hSideBar.Left = _hSideBar.Left + 10;
        //    else
        //    {
        //        _hSideBar.Topmost = true;
        //        _timer.Stop();
        //    }
        //}
    }
}
