using ATI.Loyalty.Lite.Client.Manager;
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

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEnrollPlayerNotificationSpyder_Popup.xaml
    /// </summary>
    public partial class uctlEnrollPlayerNotificationSpyder_Popup : UserControl
    {
        public uctlEnrollPlayerNotificationSpyder_Popup()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.EnrollmentErrorMessages != "")
                {
                    txtError.Text = ClientManager.EnrollmentErrorMessages;
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayerNotificationSpyder_Popup UserControl_Loaded");
            }

        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ClientManager.EnrollmentErrorMessages != "")
                {
                    txtError.Text = ClientManager.EnrollmentErrorMessages;
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayerNotificationSpyder_Popup UserControl_IsVisibleChanged");
            }
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayerNotificationSpyder_Popup CloseButton_Click");
            }
        }

        private void LblOK_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayerNotificationSpyder_Popup LblOK_OnMouseLeftButtonUp");
            }
        }
    }
}