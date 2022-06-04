using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlMessageBox.xaml
    /// </summary>
    public partial class uctlMessageBox : UserControl
    {
        public delegate void loadMessagedel();
        public uctlMessageBox()
        {
            InitializeComponent();
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.ConfirmStatus = true;
                ClientManager.confirm();
                this.Visibility = Visibility.Hidden;
                //UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlMessageBox CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.ConfirmStatus = true;
                ClientManager.confirm();
                this.Visibility = Visibility.Hidden;
                // UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlMessageBox YesButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                //YesButton.Focus();
                Grid gd = (Grid)this.Parent;
                gd.Visibility = Visibility.Visible;
                MessageTextFunctionNotAllowedBlock.Text = ClientManager.Message;
                DialogTitleLabel.Text = ClientManager.Title;
                if (!string.IsNullOrEmpty(ClientManager.PromotionStatusTitle))
                {
                    DialogTitleLabel.Text = ClientManager.PromotionStatusTitle;
                    ClientManager.PromotionStatusTitle = string.Empty;
                }
                ClientManager.ConfirmStatus = false;
                ClientManager.confirm();
                loadMessagedel objloadMessagedel = new loadMessagedel(loadMessage);
                IAsyncResult AsyncloadMessage = objloadMessagedel.BeginInvoke(new AsyncCallback(Completed), null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlMessageBox UserControl_Loaded -->" + ex.Message);
            }
        }

        private void loadMessage()
        {
            try
            {
                Thread.Sleep(15000);
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate()
                   {
                       ClientManager.ConfirmStatus = true;
                       ClientManager.confirm();
                       this.Visibility = Visibility.Hidden;
                       ClientManager.Message = string.Empty;
                       ClientManager.Title = string.Empty;
                       //UIHelper.RemoveComponent(this.Parent);
                   }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlMessageBox loadMessage -->" + ex.Message);
            }
        }

        void Completed(IAsyncResult result)
        {
        }
    }
}
