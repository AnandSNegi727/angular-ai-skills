using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlMessageBox.xaml
    /// </summary>
    public partial class uctlConfirmReassign : UserControl
    {

        public uctlConfirmReassign()
        {
            InitializeComponent();
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManageOverFlowEarnings);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CancelButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManageOverFlowEarnings);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CancelButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageTextBlock.Text = ClientManager.oveflowEarningStatus.FormattedAmount +" of earnings has been reassigned to "+ClientManager.oveflowEarningStatus.Bucket;
              
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlMessageBox UserControl_Loaded -->" + ex.Message);
            }
        }


    }
}
