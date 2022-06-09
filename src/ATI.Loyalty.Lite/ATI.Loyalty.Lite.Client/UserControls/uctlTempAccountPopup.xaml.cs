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
    /// Interaction logic for uctlTempAccountPopup.xaml
    /// </summary>
    public partial class uctlTempAccountPopup : UserControl
    {
        public uctlTempAccountPopup()
        {
            InitializeComponent();
        }
        private void LblIgnore_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup LblIgnore_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }
        private void LblEdit_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ClientManager.EnrollmentMode = "edit";
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.EnrollPlayer);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup LblEdit_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup CloseButton_OnClick -->" + ex.Message);
            }
        }
    }
}
