using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlCancelCurrentEnrollment_NotificationPopup.xaml
    /// </summary>
    public partial class uctlCancelCurrentEnrollment_NotificationPopup : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlCancelCurrentEnrollment_NotificationPopup()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
        private void lblYes_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                var info = new PlayerInfo();
                info.UniversalPlayerId = App.UniversalId;
                var searchPlayer = clientManager.searchPlayer(info);
                ClientManager.objPlayerSearch = searchPlayer[0];
                if (searchPlayer != null && searchPlayer.Count > 0)
                {
                    ClientManager.EnrollmentPlayerSearch = "enroll";
                    var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                    home.DashBoardLoading(searchPlayer[0]);
                }
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCancelCurrentEnrollment_NotificationPopup lblYes_MouseLeftButtonUp -->" + ex.Message);
            }
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        private void lblNo_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                UIHelper.RemoveCommentComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCancelCurrentEnrollment_NotificationPopup lblNo_MouseLeftButtonUp -->" + ex.Message);
            }
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCancelCurrentEnrollment_NotificationPopup CloseButton_Click -->" + ex.Message);
            }
        }

        private void HomeControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
    }
}
