using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerTransactionLog_Popup.xaml
    /// </summary>
    public partial class uctlPlayerTransactionLog_Popup : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlPlayerTransactionLog_Popup()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindPlayerTransactionGrid();
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTransactionLog_Popup CloseButton_Click");
            }
        }
        private void BindPlayerTransactionGrid()
        {
            try
            {
                PlayerIDLabel.Text = ClientManager.AccountDetails.UniversalId;
                ObservableCollection<PlayerTransactionLogs> getUserTransactionLogList = clientManager.getPlayerTransactionLog(ClientManager.AccountDetails.PlayerId,null);
                if (getUserTransactionLogList.Count == 0)
                {
                    UserTransactionGrid.ItemsSource = null;
                    UserTransactionGrid.Visibility = Visibility.Visible;
                    ClientManager.Message = "No Data Available for Player Transaction Log";
                    NoStatusPointEarnings.Content = ClientManager.Message;
                }
                else
                {
                    UserTransactionGrid.ItemsSource = getUserTransactionLogList;
                    UserTransactionGrid.Visibility = Visibility.Visible;
                    NoStatusPointEarnings.Content = ""; 
                }
                ClientManager.logEvent(LogLevel.INFO, "BindUserTransactionGrid.xaml loaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  BindUserTransactionGrid UserControl_Loaded");
            }
        }

        private void UserTransactionGrid_RowExpansionChanging(object sender, Infragistics.Controls.Grids.CancellableRowExpansionChangedEventArgs e)
        {
            if (e.Row.IsExpanded == false)
            {
                ObservableCollection<PlayerTransactionLogs> objTransactionLogsUser = new ObservableCollection<PlayerTransactionLogs>();
                objTransactionLogsUser = (ObservableCollection<PlayerTransactionLogs>)UserTransactionGrid.ItemsSource;
                long ID = ((PlayerTransactionLogs)e.Row.Data).UserTransactionLogId;
                string transactionType = ((PlayerTransactionLogs)e.Row.Data).Transaction;
                ObservableCollection<PlayerTransactionLogDetails> objUserTransList = clientManager.getPlayerTransactionLog(ClientManager.AccountDetails.PlayerId, ID)[0].Transactions;
                if (objUserTransList.Count > 0)
                {

                    var TransactionLogsUser = objTransactionLogsUser.First(x => x.UserTransactionLogId == ID);
                    if (TransactionLogsUser.Transactions == null)
                    {
                        TransactionLogsUser.Transactions = new ObservableCollection<PlayerTransactionLogDetails>();
                    }
                    else
                    {
                        TransactionLogsUser.Transactions.RemoveAt(0);
                    }

                    if (GlobalConstants.PLAYER_IDENTIFICATION_ADD.Equals(transactionType) || GlobalConstants.PLAYER_IDENTIFICATION_UPDATE.Equals(transactionType) || GlobalConstants.PLAYER_IDENTIFICATION_DELETE.Equals(transactionType))
                    {
                        string decryptionKey = ClientManager.EncryptionKey;
                        if (objUserTransList[0].To != GlobalConstants.NONE)
                        {
                            objUserTransList[0].To = EncryptionUtil.DecryptIdentificationNumber(objUserTransList[0].To, decryptionKey);
                        }
                        if (objUserTransList[0].From != GlobalConstants.NONE)
                        {
                            objUserTransList[0].From = EncryptionUtil.DecryptIdentificationNumber(objUserTransList[0].From, decryptionKey);
                        }
                    }

                    TransactionLogsUser.Transactions.Add(objUserTransList[0]);
                }
            }

        }
    }
}
