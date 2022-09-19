using Ati.Buckets.Models.BO.Earnings;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SEntity = ATI.Loyalty.Common.Shared.Entity;


namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerEarnings.xaml
    /// </summary>
    public partial class uctlPlayerEarnings : UserControl
    {
        #region Constants
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        #endregion

        #region Variable Declaration
        /// <summary>
        /// The deceased
        /// </summary>
        bool _Deceased = false;
        /// <summary>
        /// The victim
        /// </summary>
        bool _Victim = false;
        /// <summary>
        /// The archived
        /// </summary>
        bool _Archived = false;
        ClientManager clientManager = new ClientManager();
        bool canViewEarningDetail = false;
        #endregion
        public uctlPlayerEarnings()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWEARNINGDETAIL");
            if (function != null)
            {
                canViewEarningDetail = true;
            }
            BindProperties();
            BindBuckets();
            BindTransactionType();
            BindRewardRule();
            BindGrid();
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
        }
        void BindGrid()
        {
            try
            {
                if (!IsValidFilter()) return;

                int bucketViewId = -1;
                if (BucketsComboBox.SelectedIndex != -1)
                {
                    bucketViewId = Convert.ToInt32(BucketsComboBox.SelectedValue);
                }
                if (bucketViewId < 0) return;
                
                long? propertyid = null;
                if (PropertyComboBox.SelectedIndex != 0)
                {
                    propertyid = Convert.ToInt64(PropertyComboBox.SelectedValue);
                }

                long? ruleId = null;
                if (cmbRewardRule.SelectedIndex != 0)
                {
                    ruleId = Convert.ToInt64(cmbRewardRule.SelectedValue);
                }
                int? transactionInitiatorId = null;
                if (cmbTransactionType.SelectedIndex != 0)
                {
                    transactionInitiatorId = Convert.ToInt32(cmbTransactionType.SelectedValue);
                }
                
                DateTime? fromGamingDate = null;
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    fromGamingDate = Convert.ToDateTime(txtFromDate.Text);
                }

                DateTime? toGamingDate = null;
                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    toGamingDate = Convert.ToDateTime(txtToDate.Text);
                }

                var playerEarnings = clientManager.PlayerEarnings_GetPlayerWise(ClientManager.AccountDetails.PlayerId, propertyid, bucketViewId, ruleId, transactionInitiatorId, fromGamingDate, toGamingDate);
                PlayerEarningsGrid.ItemsSource = playerEarnings;
                PlayerEarningsGrid.Visibility = Visibility.Visible;

                msgNoRecordFound.Content = string.Empty;
                if (playerEarnings.IsNullOrEmpty())
                {
                    msgNoRecordFound.Content = "No Earnings Available";
                }
            }
            catch (Exception e)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerEarnings BindGrid -->" + e.ToString());
                throw;
            }
        }


        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }
        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerEarnings CloseButton_Click -->" + ex.Message);
            }
        }

        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BindGrid();
        }
        private void BucketsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BindGrid();
        }
        private void BindProperties()
        {
            var properties = clientManager.getPropertyList()?.OrderBy(m => m.PropertyName)?.ToList();
            var item = new PropertyInfo { PropertyId = -1, PropertyName = "-Select Property-" };
            properties.Insert(0, item);
            PropertyComboBox.ItemsSource = properties;
            PropertyComboBox.DisplayMemberPath = "PropertyName";
            PropertyComboBox.SelectedValuePath = "PropertyId";
            PropertyComboBox.SelectedIndex = 0;
        }

        private void BindBuckets()
        {
            var list = clientManager.GetValidBucketViews();
            BucketsComboBox.ItemsSource = list;
            BucketsComboBox.DisplayMemberPath = "DisplayName";
            BucketsComboBox.SelectedValuePath = "Id";
            BucketsComboBox.SelectedIndex = 0;
        }

        private void BindTransactionType()
        {
            List<TransactionTypes> lstTransTypes = new List<TransactionTypes>();
            lstTransTypes = ClientManager.GetTransactionInitiators();

            int expiredTransactionInitiatorId = (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).HasValue ? (lstTransTypes?.Where(x => x.Name.ToUpper() == "BUCKETBALANCEEXPIRATIONJOB").FirstOrDefault().TransactionTypeID).Value : 0;
            lstTransTypes = lstTransTypes?.Where(x => x.IsVisible || x.Name.ToUpper().IsIn(GlobalConstants.TYPEADJUSTMENT, GlobalConstants.TYPETIERBONUS, GlobalConstants.TYPEARCHIVE, GlobalConstants.TYPEUNARCHIVE)).ToList();
            lstTransTypes.Add(new TransactionTypes { Description = "Expired", TransactionTypeID = expiredTransactionInitiatorId });
            lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
            lstTransTypes.Insert(0, new TransactionTypes { TransactionTypeID = -1, Description = "-Select Transaction Type-" });

            cmbTransactionType.ItemsSource = lstTransTypes;
            cmbTransactionType.DisplayMemberPath = "Description";
            cmbTransactionType.SelectedValuePath = "TransactionTypeID";
            cmbTransactionType.SelectedIndex = 0;
        }

        private void BindRewardRule()
        {
            var rules = ClientManager.GetRules(null, null, null, Int32.MaxValue, 1);
            rules = rules?.OrderBy(x => x.RuleName).ToList();
            rules.Insert(0, new SEntity.Rule { RuleID = -1, RuleName = "-Select Reward Rule-" });
            cmbRewardRule.ItemsSource = rules;
            cmbRewardRule.DisplayMemberPath = "RuleName";
            cmbRewardRule.SelectedValuePath = "RuleID";
            cmbRewardRule.SelectedIndex = 0;
        }

        private void PlayerEarningsGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("TransactionDateTime"))
            {
                PlayerEarningTransactions selectedDoc = (PlayerEarningTransactions)PlayerEarningsGrid.ActiveCell.Row.Data;
                if (selectedDoc != null)
                {
                    ClientManager.oveflowEarningStatus = selectedDoc;
                    UIHelper.LoadComponent(this.Parent, UIHelper.OverFlowEarnings);

                    try
                    {
                        var grid = (XamGrid)sender;
                        var row = grid.Rows.FirstOrDefault(x => Convert.ToDateTime(x.Cells[0].Value) == selectedDoc.GamingDate);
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

        private void PlayerEarningsGrid_ColumnLayoutAssigned(object sender, Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs e)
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
                    if (Convert.ToInt32(BucketsComboBox.SelectedValue) != 0)
                    {
                        var bucket = ClientManager.BucketViewInfoCollection.Where(x => x.Id == Convert.ToInt32(BucketsComboBox.SelectedValue)).FirstOrDefault();
                        if (bucket != null && bucket.IsConsolidatedBucketView)
                        {
                            items["Bucket"].Visibility = System.Windows.Visibility.Visible;
                        }
                    }
                }
            }
        }


        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            BindGrid();
        }

        private bool IsValidFilter()
        {
            errorMessage.Content = string.Empty;
            DateTime? startDate = null;
            DateTime? endDate = null;

            try
            {
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    startDate = Convert.ToDateTime(txtFromDate.Text);
                }
                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    endDate = Convert.ToDateTime(txtToDate.Text);
                }
                if (startDate != null && endDate != null)
                {
                    if (startDate > endDate)
                    {
                        errorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                errorMessage.Content = GlobalConstants.INVALID_DATE;
                return false;
            }
        }

    }
}