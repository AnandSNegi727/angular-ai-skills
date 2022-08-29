using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Common;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlStatusPointEarnings.xaml
    /// </summary>
    public partial class uctlStatusPointEarnings : UserControl
    {
        ClientManager clientManager = new ClientManager();
        bool canViewEarningDetail = false;

        public uctlStatusPointEarnings()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarnings CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindProperties();
            BindFilterData();
            BindTierPointGrid();
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWEARNINGDETAIL");
            if (function != null)
            {
                canViewEarningDetail = true;
            }
        }

        private void StatusPointEarningsxamGrid_ColumnLayoutAssigned(object sender, Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs e)
        {
            if (e.Level != 0)
            {
                var items = e.ColumnLayout.Columns;
                if (items != null)
                {
                    if (canViewEarningDetail == true)
                    {
                        items["RuleName"].Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
        }

        private void BindTierPointGrid()
        {
            try
            {
                DialogTitleLabel.Text = string.Format("{0} EARNINGS", App.DisplayTierPoint.BucketName.ToUpper());
                
                var tierPointEarnings = GetPlayerEarnings();
                if (tierPointEarnings.IsNullOrEmpty())
                {
                    App.getMessage("NoStatPnt");
                    StatusPointEarningsxamGrid.ItemsSource = null;
                    StatusPointEarningsxamGrid.Visibility = Visibility.Visible;
                    ClientManager.Message = string.Format(ClientManager.Message, App.DisplayTierPoint.BucketName);
                    NoStatusPointEarnings.Content = "No Earnings Available";
                }
                else
                {
                    StatusPointEarningsxamGrid.ItemsSource = tierPointEarnings;
                    StatusPointEarningsxamGrid.Visibility = Visibility.Visible;
                    //StatusPointEarningsxamGrid.Columns[1].HeaderText = App.DisplayTierPoint.BucketName;
                    //StatusPointEarningsxamGrid.Columns[2].ColumnLayout.Columns.ColumnLayouts[0].Columns[3].HeaderText = App.DisplayTierPoint.BucketName;
                    NoStatusPointEarnings.Content = "";
                }
                ClientManager.logEvent(LogLevel.INFO, "BindStatusPointEarningsGrid.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarnings BindTierPointGrid -->" + ex.Message);
            }
        }

        private void BindProperties()
        {
            var properties = clientManager.GetProperties(App.AssignedPropertyIDs, true)?.OrderBy(m => m.PropertyName).ToList();
            var item = new PropertyInfo { PropertyId = -1, PropertyName = "Select Property" };
            properties.Insert(0, item);
            PropertyComboBox.ItemsSource = properties;
            PropertyComboBox.DisplayMemberPath = "PropertyName";
            PropertyComboBox.SelectedValuePath = "PropertyId";
            PropertyComboBox.SelectedValue = -1;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusPointEarnings.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarnings UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void StatusPointEarningsxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            try
            {
                var cell = e.Cell as Infragistics.Controls.Grids.Cell;
                if (cell.Row.Level == 1 && cell.Column.Key == "TransactionDateTime")
                {
                    var transaction = cell.Row.Data as PlayerEarningTransactions;
                    var selectedTransaction = (PlayerEarningTransactions)StatusPointEarningsxamGrid.ActiveCell.Row.Data;
                    if (selectedTransaction != null)
                    {
                        ClientManager.oveflowEarningStatus = selectedTransaction;
                        UIHelper.LoadComponent(this.Parent, UIHelper.OverFlowEarnings);
                        try
                        {
                            var grid = (XamGrid)sender;
                            var row = grid.Rows.FirstOrDefault(x => Convert.ToDateTime(x.Cells[0].Value) == selectedTransaction.GamingDate);
                            if (row != null)
                            {
                                row.IsSelected = true;
                                row.Cells[0].IsSelected = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            ClientManager.logEvent(LogLevel.ERROR, ex.ToString());
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select a  row");
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCashbackEarningHistory CashbackEarningHistoryxamGrid_CellClicked -->" + ex.Message);
            }
        }

        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BindTierPointGrid();
        }

        private void BindFilterData()
        {
            // Bind Transaction Type
            List<TransactionTypes> lstTransTypes = new List<TransactionTypes>();
            lstTransTypes = ClientManager.GetTransactionInitiators();
            int expiredTransactionInitiatorId = (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).HasValue
                ? (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).Value
                : 0;

            lstTransTypes = lstTransTypes?.Where(x => x.IsVisible || x.Name.ToUpper().IsIn(GlobalConstants.TYPEADJUSTMENT, GlobalConstants.TYPETIERBONUS, GlobalConstants.TYPEARCHIVE, GlobalConstants.TYPEUNARCHIVE)).ToList();
            lstTransTypes.Add(new TransactionTypes { Description = "Expired", TransactionTypeID = expiredTransactionInitiatorId });
            lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
            lstTransTypes.Insert(0, new TransactionTypes { TransactionTypeID = -1, Description = "Select Transaction Type" });

            TransactionTypeComboBox.ItemsSource = lstTransTypes;
            TransactionTypeComboBox.DisplayMemberPath = "Description";
            TransactionTypeComboBox.SelectedIndex = 0;

            //BindRewardRule
            var rules = ClientManager.GetRules(null, null, null, Int32.MaxValue, 1);
            rules = rules?.OrderBy(x => x.RuleName).ToList();
            rules.Insert(0, new SharedEntity.Rule { RuleID = -1, RuleName = "Select Reward Rule" });
            RewardRuleComboBox.ItemsSource = rules;
            RewardRuleComboBox.DisplayMemberPath = "RuleName";
            RewardRuleComboBox.SelectedIndex = 0;

            //GamingDate
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            ErrorMessage.Content = string.Empty;
            pnlErrorMessage.Visibility = Visibility.Collapsed;
            NoStatusPointEarnings.Content = string.Empty;

            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    NoStatusPointEarnings.Content = "No Earnings Available";
                    ErrorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                    pnlErrorMessage.Visibility = Visibility.Visible;
                    StatusPointEarningsxamGrid.ItemsSource = null;
                    return;
                }
            }

            BindTierPointGrid();
        }

        private List<TierPointEarning> GetPlayerEarnings()
        {
            var lstPlayerEarnings = new List<TierPointEarning>();
            try
            {
                long playerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);

                var tierPointBucketView = ClientManager.AllBucketViews.Where(bv => bv.Name.Equals(GlobalConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture)).ToList();
                List<EbBucketView.BucketViewInfo> extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(tierPointBucketView, ClientManager.BucketInfoCollection);
                extendedBucketViewList = clientManager.ValidateBucketViews(extendedBucketViewList);

                long? propertyID = null;
                int? typeID = null;
                long? ruleID = null;
                DateTime? startDate = null;
                DateTime? endDate = null;

                var selectedTransactionType = ((TransactionTypes)TransactionTypeComboBox.SelectedValue);
                var selectedRewardRule = ((Rule)RewardRuleComboBox.SelectedValue);

                if (PropertyComboBox.SelectedValue != null && Convert.ToInt64(PropertyComboBox.SelectedValue) > 0)
                {
                    propertyID = Convert.ToInt64(PropertyComboBox.SelectedValue);
                }

                if (TransactionTypeComboBox?.SelectedValue != null && selectedTransactionType.TransactionTypeID > 0)
                {
                    typeID = selectedTransactionType.TransactionTypeID;
                }

                if (RewardRuleComboBox?.SelectedValue != null && selectedRewardRule.RuleID > 0)
                {
                    ruleID = selectedRewardRule.RuleID;
                }

                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    startDate = Convert.ToDateTime(txtFromDate.Text);
                }

                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    endDate = Convert.ToDateTime(txtToDate.Text);
                }

                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = extendedBucketViewList.FirstOrDefault().Id,
                    PropertyID = propertyID,
                    TransactionInitiatorID = typeID,
                    RuleID = ruleID,
                    FromGamingDate = startDate,
                    ToGamingDate = endDate
                };
                lstPlayerEarnings = clientManager.GetPlayerTierPointEarnings(playerID, filters);

                return lstPlayerEarnings;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarnings GetPlayerEarnings -->" + ex.Message);

            }
            return lstPlayerEarnings;
        }

    }
}
