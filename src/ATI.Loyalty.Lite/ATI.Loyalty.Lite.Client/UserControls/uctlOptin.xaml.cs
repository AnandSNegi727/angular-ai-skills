using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System.Collections.ObjectModel;

namespace ATI.Loyalty.Lite.Client.UserControls
{

    /// <summary>
    /// Interaction logic for uctlOptin.xaml
    /// </summary>
    public partial class uctlOptin : UserControl
    {
        public ObservableCollection<CheckedListItem<PlayerOptin>> Optins { get; set; }

        ClientManager clientManager = new ClientManager();
        public uctlOptin()
        {
            var function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_UPDATEPLAYEROPTIN");
            bool hasPermission = function != null ? true : false;

            InitializeComponent();

            Optins = new ObservableCollection<CheckedListItem<PlayerOptin>>();

            List<PlayerOptin> optinTypes = ClientManager.GetPlayerOptinTypes(ClientManager.AccountDetails.PlayerId);
            foreach (PlayerOptin type in optinTypes)
            {
                Optins.Add(new CheckedListItem<PlayerOptin>(type, type.Active, hasPermission));
            }
            
            DataContext = this;

            if(!hasPermission)
                YesButton.Visibility = Visibility.Collapsed;
        }

        private void SavePlayerOptins()
        {
            foreach (CheckedListItem<PlayerOptin> type in Optins)
            {
                ClientManager.InsertPlayerOptins(ClientManager.AccountDetails.UniversalId, type.Item.OptinTypeId, type.IsChecked);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //SavePlayerOptins();
                UIHelper.RemoveComponent(this.Parent);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOptin CloseButton_Click");
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SavePlayerOptins();
                UIHelper.RemoveComponent(this.Parent);
                
            }
            catch 
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOptin YesButton_Click");
            }

        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //SavePlayerOptins();
                UIHelper.RemoveComponent(this.Parent);
            }
            catch 
            {
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {                
                ClientManager.logEvent(LogLevel.INFO, "uctlOptin.xaml loaded.");
            }
            catch 
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOptin UserControl_Loaded");
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlOptin.xaml unloaded.");
            }
            catch 
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOptin UserControl_Unloaded");
            }
        }
    }
}
