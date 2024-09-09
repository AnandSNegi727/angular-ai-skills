using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Client.Manager;
using Infragistics.Controls.Grids;
using System.Linq;
using System.Globalization;
using Ati.Buckets.Models.BO.BucketView;
using Infragistics.Windows.DataPresenter;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Lite.Entity.Enums;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Collections.Concurrent;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlChoiceCompTransactions.xaml
    /// </summary>
    public partial class uctlRunningBalances : UserControl
    {

        ClientManager _clientmanger = new ClientManager();
        CommonBusiness _common = new CommonBusiness();
        private const string NOT_APPLICABLE = "N/A";
        ConcurrentDictionary<long, string> _transactionTypeMapping = new ConcurrentDictionary<long, string>();
        public uctlRunningBalances()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRunningBalances CloseButton_Click");
            }

        }
        private void BindBuckets()
        {
            var list = _clientmanger.GetValidBucketViews(isFilterOutPointInTime: true);
            BucketsComboBox.ItemsSource = list;
            BucketsComboBox.DisplayMemberPath = "DisplayName";
            BucketsComboBox.SelectedValuePath = "Id";
            BucketsComboBox.SelectedIndex = 0;
        }

        void BindGrid()
        {
            try
            {
                int bucketViewId = -1;
                if (BucketsComboBox.SelectedIndex != -1)
                {
                    bucketViewId = Convert.ToInt32(BucketsComboBox.SelectedValue);
                }

                DateTime? startDate = null;
                DateTime? endDate = null;

                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    startDate = Convert.ToDateTime(txtFromDate.Text);
                }

                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    endDate = Convert.ToDateTime(txtToDate.Text);
                }
                var runningBalances = _clientmanger.GetPlayerRunningBalances((short)bucketViewId, ClientManager.AccountDetails.PlayerId, startDate, endDate);
                foreach (var balance in runningBalances)
                {
                    balance.FormattedBucketBalance = GetFormattedAmount(balance.BucketBalance, balance.DataPrecision, balance.CurrencySymbol);
                    balance.FormattedBucketNetChange = GetFormattedAmount(balance.BucketNetChange, balance.DataPrecision, balance.CurrencySymbol);
                    balance.FormattedTierPointBalance = GetFormattedAmount(balance.TierPointBalance, 0, string.Empty);
                    balance.FormattedTierPointNetChange = GetFormattedAmount(balance.TierPointNetChange, 0, string.Empty);
                    if (balance.RunningBalanceDetails != null && balance.RunningBalanceDetails.Any())
                    {
                        foreach (var runningBalanceDetail in balance.RunningBalanceDetails)
                        {
                            _transactionTypeMapping.TryAdd(runningBalanceDetail.TransactionId, runningBalanceDetail.TransactionType);
                            runningBalanceDetail.TransactionTypeName = runningBalanceDetail.TransactionType;
                            runningBalanceDetail.GamingDate = balance.GamingDate;
                            runningBalanceDetail.TransactionDateTime = runningBalanceDetail.TransactionDTO.LocalDateTime;
                            runningBalanceDetail.FormattedBucketAmount = GetFormattedAmount(runningBalanceDetail.BucketAmount, runningBalanceDetail.DataPrecision, runningBalanceDetail.CurrencySymbol);
                            runningBalanceDetail.FormattedBucketRunningTotal = GetFormattedAmount(runningBalanceDetail.BucketRunningTotal, runningBalanceDetail.DataPrecision, runningBalanceDetail.CurrencySymbol);
                            runningBalanceDetail.FormattedTierPointAmount = GetFormattedAmount(runningBalanceDetail.TierPointAmount, 0, string.Empty);
                            runningBalanceDetail.FormattedTierPointRunningTotal = GetFormattedAmount(runningBalanceDetail.TierPointRunningTotal, 0, string.Empty);
                            var transactionType = GetTransactionTypeValue(runningBalanceDetail);
                            var action = GetActionValue(runningBalanceDetail);
                            runningBalanceDetail.TransactionInitiator = transactionType;
                            runningBalanceDetail.TransactionType = action;
                            runningBalanceDetail.Originator = GetOriginatorValue(runningBalanceDetail);
                            if (transactionType.HasValue() && transactionType.Equals(TransactionInitiatorsEnum.TierBonus.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                runningBalanceDetail.TransactionTypeName = TransactionInitiatorsEnum.TierBonus.GetDescription();
                            }
                        }

                        ModifyTransaction(balance.RunningBalanceDetails);
                    }
                }

                RunningBalancesxamGrid.ItemsSource = runningBalances;
                NoRunningBalances.Visibility = runningBalances.IsNullOrEmpty() ? Visibility.Visible : Visibility.Collapsed;
                RunningBalancesxamGrid.Visibility = Visibility.Visible;
            }
            catch (Exception e)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManageOverflowEarnings BindGrid -->" + e.ToString());
                throw;
            }
        }

        //Right now this is handling here,
        //will do in DB if required
        private void ModifyTransaction(List<RunningBalanceDetail> lstRunningBalanceDetail)
        {
            List<decimal> amoutList = new List<decimal>();
            foreach (var item in lstRunningBalanceDetail.Where(x => x.TransactionTypeName.Equals(TransactionType.Reward.ToString())
                && x.Originator.Equals(InterfacesEnum.Mobility.ToString())))
            {
                amoutList.Add(item.BucketAmount);
            }

            foreach (var item in lstRunningBalanceDetail.Where(x => x.TransactionType.Equals(TransactionType.Void.ToString()) && x.Originator.Equals(InterfacesEnum.Mobility.ToString())))
            {
                ModifyTransactionInitiator(item, amoutList);
            }
        }

        private void ModifyTransactionInitiator(RunningBalanceDetail item, List<decimal> amoutList)
        {
            if (amoutList.Any(x => x == item.BucketAmount * -1))
            {
                item.TransactionInitiator = TransactionType.Reward.ToString();
            }
        }
        private string GetTransactionTypeValue(RunningBalanceDetail runningBalanceDetail)
        {
            string transactionType;
            //For TransactionType=Reward, show Reward on Transaction Type Column in plance of Adjustment
            if (runningBalanceDetail.TransactionType.HasValue() && runningBalanceDetail.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                transactionType = runningBalanceDetail.TransactionType;
            }
            //For Initiator=Slot and Interface = EGM, show Transaction Type as Download
            else if (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(TransactionInitiatorsEnum.Slots.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.Originator.HasValue() && runningBalanceDetail.Originator.Equals(InterfacesEnum.EGM.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
            {
                transactionType = TransactionType.CEPIn.GetDisplayName();
            }
            else
            {
                //Existing logic for Transaction Type
                transactionType = runningBalanceDetail.TransactionInitiator;
            }

            return transactionType;
        }

        private string GetActionValue(RunningBalanceDetail runningBalanceDetail)
        {
            string action;            
            //For Transaction Type Earning and Reward, Show Action as NA. Also If Transaction Type = Initiator, Show Action NA.
            if ((runningBalanceDetail.TransactionType.HasValue() && runningBalanceDetail.TransactionType.IsIn(TransactionTypesEnum.Earning.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName()))
                || (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(runningBalanceDetail.TransactionType, StringComparison.InvariantCultureIgnoreCase)))
            {
                action = NOT_APPLICABLE;
            }
            //Although below else if is setting same value as above but still keeping in two parts as merging them together will be less readable
            //For Transaction Type = Redeem and Interface= EGM and Initiator as Slot, Show Action as Download in place of Slot
            else if (runningBalanceDetail.TransactionInitiator.HasValue() && runningBalanceDetail.TransactionInitiator.Equals(TransactionInitiatorsEnum.Slots.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.Originator.HasValue() && runningBalanceDetail.Originator.Equals(InterfacesEnum.EGM.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                && runningBalanceDetail.TransactionType.HasValue() && runningBalanceDetail.TransactionType.Equals(TransactionType.Redeem.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase))
            {
                action = NOT_APPLICABLE;
            }
            else
            {
                //Existing logic for Action
                action = runningBalanceDetail.TransactionType;
            }

            return action;
        }

        private string GetOriginatorValue(RunningBalanceDetail runningBalanceDetail)
        {
            string originator;

            originator = runningBalanceDetail.Originator ?? NOT_APPLICABLE;

            return originator;
        }

        private string GetFormattedAmount(decimal amount, short precision, string currencySymbol)
        {
            string formattedAmount = string.Empty;
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            if (amount >= 0)
            {
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            else
            {
                amount = -amount;
                formattedAmount = string.Format("({0}{1})", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            return formattedAmount;
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindBuckets();
                BindGrid();
                ClientManager.logEvent(LogLevel.INFO, "uctlRunningBalances.xaml loaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRunningBalances UserControl_Loaded");
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlRunningBalances.xaml unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRunningBalances UserControl_Unloaded");
            }

        }


        /// <summary>
        /// Handles the ColumnLayoutAssigned event of the RunningBalancesxamGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs"/> instance containing the event data.</param>
        private void RunningBalancesxamGrid_ColumnLayoutAssigned(object sender, Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs e)
        {
            string bucketViewName = string.Empty;
            if (BucketsComboBox.SelectedIndex != -1)
            {
                bucketViewName = ((BucketViewInfo)BucketsComboBox.SelectedItem).DisplayName;
            }
            if (e.Level == 0)
            {
                var items = e.ColumnLayout.Columns;
                if (items != null)
                {
                    items["FormattedBucketNetChange"].HeaderText = bucketViewName + " Net Change";
                    items["FormattedBucketBalance"].HeaderText = bucketViewName + " Balance";

                }
            }
            else
            {
                var childItems = e.ColumnLayout.Columns;
                if (childItems != null)
                {
                    childItems["FormattedBucketAmount"].HeaderText = bucketViewName;
                }
            }
        }
        /// <summary>
        /// Handles the SelectionChanged event of the BucketTypeComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void BucketTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ErrorMessage.Content = string.Empty;
            PnlErrorMessage.Visibility = Visibility.Collapsed;
            BindGrid();
        }

        private void RunningBalancesxamGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("TransactionDateTime"))
            {
                RunningBalanceDetail selectedDoc = (RunningBalanceDetail)RunningBalancesxamGrid.ActiveCell.Row.Data;
                if (selectedDoc != null)
                {
                    string transactionType;
                    _transactionTypeMapping.TryGetValue(selectedDoc.TransactionId, out transactionType);

                    if (transactionType.IsIn(TransactionTypesEnum.Earning.GetDisplayName(), TransactionTypesEnum.Adjustment.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName())
                        || selectedDoc.TransactionInitiator == TransactionInitiatorsEnum.TierBonus.GetDescription())
                    {
                        int bucketViewId = Convert.ToInt32(BucketsComboBox.SelectedValue);
                        //Calculate the display name for Tier points and hence the bucketviewid
                        int bucketId = ClientManager.BucketInfoCollection.FirstOrDefault(x => x.IsTierPoints).ID;
                        string displayName = ClientManager.BucketViewInfoCollection.FirstOrDefault(x => x.BucketInfo.Any(y => y.Id == bucketId)).DisplayName;
                        if (displayName == selectedDoc.BucketName)
                        {
                            bucketViewId = ClientManager.BucketViewInfoCollection.FirstOrDefault(x => x.BucketInfo.Any(y => y.Id == bucketId)).Id;
                        }
                        List<PlayerEarningTransactions> lstPlayerEarningTransactions = _clientmanger.GetPlayerEarningTransactions(ClientManager.AccountDetails.PlayerId, bucketViewId, selectedDoc.GamingDate);
                        PlayerEarningTransactions playerEarningTransaction = lstPlayerEarningTransactions?.FirstOrDefault(x => x.TransactionID == selectedDoc.TransactionId);
                        if (playerEarningTransaction != null)
                        {
                            playerEarningTransaction.RuleName = selectedDoc.Originator;
                            ClientManager.oveflowEarningStatus = playerEarningTransaction;
                            if (transactionType.IsIn(TransactionTypesEnum.Adjustment.GetDisplayName(), TransactionTypesEnum.Reward.GetDisplayName())
                                || selectedDoc.TransactionInitiator == TransactionInitiatorsEnum.TierBonus.GetDescription())
                            {
                                ClientManager.showAdjustmentDetailsOnly = true;

                            }
                            UIHelper.LoadComponent(this.Parent, UIHelper.OverFlowEarnings);
                        }
                        else
                        {
                            MessageBox.Show("No earning details corresponding to selected row.", "MESSAGE");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a  row");
            }
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            ErrorMessage.Content = string.Empty;
            PnlErrorMessage.Visibility = Visibility.Collapsed;

            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    ErrorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                    PnlErrorMessage.Visibility = Visibility.Visible;
                    RunningBalancesxamGrid.ItemsSource = null;
                    NoRunningBalances.Visibility = Visibility.Visible;
                    return;
                }
            }

            BindGrid();
        }
    }
}
