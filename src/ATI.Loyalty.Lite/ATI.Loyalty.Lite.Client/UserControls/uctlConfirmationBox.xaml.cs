using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.UserControls
{

    /// <summary>
    /// Interaction logic for uctlConfirmationBox.xaml
    /// </summary>
    public partial class uctlConfirmationBox : UserControl
    {
        public delegate void userconfirmed();
        public event userconfirmed UserConfirmed;
        public uctlConfirmationBox()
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
                UpdateMessageTextBlock.Text = string.Format("Are you sure you want to {0}?", ClientManager.ConfirmUpdateMessage);
                DialogTitleLabel.Text = ClientManager.ConfirmTitleMessage;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox UserControl_IsVisibleChanged -->" + ex.Message);
            }
        }
    }
}
