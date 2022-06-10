using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerDAPPlans.xaml
    /// </summary>
    public partial class uctlPlayerDAPPlans : UserControl
    {
        ClientManager clientManager = new ClientManager();
        delegate void LoadDataDel();

        public uctlPlayerDAPPlans()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerDAPPlans CloseButton_Click -->" + ex.Message);
            }

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
                objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerDAPPlans.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerDAPPlans UserControl_Loaded -->" + ex.Message);
            }

        }

        public void LoadData()
        {
            Dispatcher.Invoke(new Action(() =>
            {
                try
                {
                    long playerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
                    PlayerDAPPlansXamGrid.Visibility = System.Windows.Visibility.Visible;
                }
                catch (Exception ex)
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
                }

            }), null);
        }

        void LoadComplete(IAsyncResult result)
        {
            try
            {
                App.PageLoading = false;
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    ClientManager.IsTopPriority = false;
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerDAPPlans LoadData :: " + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerDAPPlans.xaml Unloaded.");
            }
            catch (Exception ex) 
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerDAPPlans UserControl_Unloaded -->" + ex.Message);
            }

        }
    }
}
