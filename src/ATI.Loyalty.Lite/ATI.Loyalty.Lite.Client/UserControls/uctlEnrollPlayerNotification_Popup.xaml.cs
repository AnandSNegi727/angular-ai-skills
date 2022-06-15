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

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for EnrollPlayerNotification_Popup.xaml
    /// </summary>
    public partial class uctlEnrollPlayerNotification_Popup : UserControl
    {
        public uctlEnrollPlayerNotification_Popup()
        {
            InitializeComponent();
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  EnrollPlayerNotification_Popup CloseButton_Click -->" + ex.Message);
            }
        }

        private void LblOK_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  EnrollPlayerNotification_Popup LblOK_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
           
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
             try 
            {
                if (ClientManager.EnrollmentErrorMessages != "")
                {
                    var lstMessage = new List<String>();
                    string enrollmentErrorMessages = ClientManager.EnrollmentErrorMessages;
                    string[] prp = enrollmentErrorMessages.TrimStart(',').Split(',').Distinct().ToArray();
                    foreach (var item in prp)
                    {
                        lstMessage.Add("-"+ item);
                    }
                    lstError.ItemsSource = lstMessage;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  EnrollPlayerNotification_Popup UserControl_IsVisibleChanged -->" + ex.Message);
            }        

        }
    }
}
