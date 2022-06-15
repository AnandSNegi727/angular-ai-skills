using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlUserTransactionLog_Popup.xaml
    /// </summary>
    public partial class uctlUserTransactionLog_Popup : UserControl
    {
        // N.B.: This enum is directly bound to the the Date Range dropdown
        // To get the display value the text is split at upper case letters
        // So make sure the names match the text required to be displayed
        private enum DateFilter
        {
            Select = 0,
            All = 1,
            Today = 2,
            PastWeek = 3,
            PastMonth = 4,
            PastTwoMonths = 5,
            PastSixMonths = 6,
            PastYear = 7,
            Custom = 8
        }

        string DropdownDefaultPrompt = DateFilter.Select.ToString();
        string DropdownAllPrompt = DateFilter.All.ToString();
        ClientManager clientManager = new ClientManager();

        public uctlUserTransactionLog_Popup()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindComboBoxes();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUserTransactionLog_Popup CloseButton_Click: " + ex.Message);
            }
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxDateRange.SelectedIndex = 0;
            ComboBoxUserId.SelectedIndex = 0;
            ComboBoxCropProp.SelectedIndex = 0;
            DialogLabelFromDate.Visibility = Visibility.Collapsed;
            DialogLabelToDate.Visibility = Visibility.Collapsed;
            txtFromDate.Visibility = Visibility.Collapsed;
            txtToDate.Visibility = Visibility.Collapsed;
            UserTransactionGrid.ItemsSource = null;
            UserTransactionGrid.Visibility = Visibility.Visible;
            txtFromDate.Text = txtToDate.Text = string.Empty;
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            if (ComboBoxUserId.SelectedIndex == 0)
            {
                ClientManager.Message = "Please select User ID";
                NoStatusPointEarnings.Content = ClientManager.Message;

            }
            else
            {
                GetTransactions();
            }
        }

        private void ComboBoxDateRange_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((int)ComboBoxDateRange.SelectedValue == (int)DateFilter.Custom)
            {
                DialogLabelFromDate.Visibility = DialogLabelToDate.Visibility = txtFromDate.Visibility = txtToDate.Visibility = Visibility.Visible;
            }
            else
            {
                DialogLabelFromDate.Visibility = DialogLabelToDate.Visibility = txtFromDate.Visibility = txtToDate.Visibility = Visibility.Collapsed;
            }
        }

        private void BindComboBoxes()
        {
            try
            {
                // Bind User ID
                List<PlayerTransactionLogs> lstUserID = new List<PlayerTransactionLogs>();
                lstUserID = clientManager.getTransactionLogUserID().OrderBy(x => x.UserId).ToList();
                if (lstUserID != null && lstUserID.Count > 0)
                {
                    lstUserID.Insert(0, new PlayerTransactionLogs { UserId = DropdownDefaultPrompt });
                    lstUserID.Insert(1, new PlayerTransactionLogs { UserId = DropdownAllPrompt });
                    ComboBoxUserId.DisplayMemberPath = "UserId";
                    ComboBoxUserId.SelectedValuePath = "UserId";
                    ComboBoxUserId.ItemsSource = lstUserID;
                    ComboBoxUserId.SelectedIndex = 0;
                }

                // Bind Corp Prop Code (Property)
                List<PropertyInfo> lstProperty = new List<PropertyInfo>();
                lstProperty = clientManager.GetProperties(App.AssignedPropertyIDs, true).OrderBy(x => x.PropertyName).ToList();
                lstProperty.ForEach(x => x.PropertyName = x.PropertyName + "(" + x.CorpProp + ")");
                if (lstProperty != null && lstProperty.Count > 0)
                {
                    lstProperty.Insert(0, new PropertyInfo { PropertyName = DropdownDefaultPrompt });
                    //lstProperty.Insert(1, new PreferenceProperty { PropertyName = DropdownAllPrompt });
                    ComboBoxCropProp.DisplayMemberPath = "PropertyName";
                    ComboBoxCropProp.SelectedValuePath = "PropertyId";
                    ComboBoxCropProp.ItemsSource = lstProperty;
                    ComboBoxCropProp.SelectedIndex = 0;
                }

                // Bind DateFilter to the date range combo box by converting it into a Dictionay<int,string>
                // To get the value, it takes the string representation of the enum and splits it at every capital letter
                ComboBoxDateRange.ItemsSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));

                ComboBoxDateRange.DisplayMemberPath = "Value";
                ComboBoxDateRange.SelectedValuePath = "Key";
                ComboBoxDateRange.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUserTransactionLog_Popup BindcomboBox(): " + ex.Message);
            }
        }

        private void GetTransactions()
        {
            try
            {
                if (!Validate()) { return; }

                string userID = (ComboBoxUserId.SelectedIndex != 0 && ComboBoxUserId.SelectedIndex != 1) ? ComboBoxUserId.SelectedValue.ToString() : null;
                string CorpPropCode = (ComboBoxCropProp.SelectedIndex != 0 && ComboBoxCropProp.SelectedIndex != -1) ? ComboBoxCropProp.SelectedValue.ToString() : null;

                DateTime? fromDate = null, toDate = DateTime.Now;

                switch ((int)ComboBoxDateRange.SelectedValue)
                {
                    case (int)DateFilter.Today:
                        fromDate = DateTime.Now;
                        break;
                    case (int)DateFilter.PastWeek:
                        fromDate = DateTime.Now.AddDays(-7);
                        break;
                    case (int)DateFilter.PastMonth:
                        fromDate = DateTime.Now.AddMonths(-1);
                        break;
                    case (int)DateFilter.PastTwoMonths:
                        fromDate = DateTime.Now.AddMonths(-2);
                        break;
                    case (int)DateFilter.PastSixMonths:
                        fromDate = DateTime.Now.AddMonths(-6);
                        break;
                    case (int)DateFilter.PastYear:
                        fromDate = DateTime.Now.AddYears(-1);
                        break;
                    case (int)DateFilter.Custom:
                        fromDate = Convert.ToDateTime(txtFromDate.Text);
                        toDate = Convert.ToDateTime(txtToDate.Text);
                        break;
                    default:
                        fromDate = null;
                        toDate = null;
                        break;
                }

                var userTransactionLogList = clientManager.getUserTransactionLog(userID, CorpPropCode, fromDate, toDate, null);

                if (userTransactionLogList.Count == 0)
                {
                    App.getMessage("NoStatPnt");
                    UserTransactionGrid.ItemsSource = null;
                    UserTransactionGrid.Visibility = Visibility.Visible;
                    ClientManager.Message = "No data available for User Transaction Log";
                    NoStatusPointEarnings.Content = ClientManager.Message;
                }
                else
                {
                    UserTransactionGrid.ItemsSource = userTransactionLogList;
                    UserTransactionGrid.Visibility = Visibility.Visible;
                    NoStatusPointEarnings.Content = "";
                }

                ClientManager.logEvent(LogLevel.INFO, "BindUserTransactionGrid.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Exception in  BindUserTransactionGrid uctlUserTransactionLog_Popup: " + ex.Message);
            }
        }

        private bool Validate()
        {
            if ((int)ComboBoxDateRange.SelectedValue == (int)DateFilter.Custom)
            {
                DateTime fromDate, toDate;

                if (!DateTime.TryParse(txtFromDate.Text, out fromDate) ||
                    !DateTime.TryParse(txtToDate.Text, out toDate))
                {
                    ClientManager.Message = "Please select valid From & To dates";
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return false;
                }

                if (fromDate > toDate)
                {
                    ClientManager.Message = "From date cannot be greater than the To date ";
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return false;
                }
            }

            return true;
        }

        private void UserTransactionGrid_RowExpansionChanging(object sender, Infragistics.Controls.Grids.CancellableRowExpansionChangedEventArgs e)
        {
            if (e.Row.IsExpanded == false)
            {
                ObservableCollection<PlayerTransactionLogs> objTransactionLogsUser = new ObservableCollection<PlayerTransactionLogs>();
                objTransactionLogsUser = (ObservableCollection<PlayerTransactionLogs>)UserTransactionGrid.ItemsSource;
                long ID = ((PlayerTransactionLogs)e.Row.Data).UserTransactionLogId;
                string transactionType = ((PlayerTransactionLogs)e.Row.Data).Transaction;
                ObservableCollection<PlayerTransactionLogDetails> objUserTransList = clientManager.getUserTransactionLog(null, null, null, null, ID)[0].Transactions;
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