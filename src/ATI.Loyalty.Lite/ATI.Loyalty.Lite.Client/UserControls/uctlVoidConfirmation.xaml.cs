using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlVoidConfirmation.xaml
    /// </summary>
    public partial class uctlVoidConfirmation : UserControl
    {
        public delegate void userconfirmed();
        public event userconfirmed UserConfirmed;
        public uctlVoidConfirmation()
        {
            InitializeComponent();
        }
        
        
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserConfirmed != null)
                {
                    UserConfirmed();
                }
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox YesButton_Click -->" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CancelButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (this.Visibility == Visibility.Visible)
                {
                    ClientManager.ConfirmStatus = false;
                }
                else
                {
                    ClientManager.ConfirmStatus = true;
                }
                ClientManager.confirm();
                UpdateMessageTextBlock.Text = ClientManager.ConfirmVoidUpdateMessage;
                UpdateMessageTextBlock1.Text = ClientManager.VoidCompDesc;
                UpdateMessageTextBlock2.Text = ClientManager.VoidCompAmount;
                UpdateMessageTextBlock3.Text = ClientManager.VoidOutletDesc;
                UpdateMessageTextBlock4.Text = ClientManager.VoidTransactionDate;
                
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox UserControl_IsVisibleChanged -->" + ex.Message);
            }
        }
    }
}