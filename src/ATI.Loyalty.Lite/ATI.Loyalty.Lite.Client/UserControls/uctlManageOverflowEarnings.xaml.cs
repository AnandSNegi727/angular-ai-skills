using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Global;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Client.Entities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlManageOverflowEarning.xaml
    /// </summary>


    public partial class uctlManageOverflowEarnings : UserControl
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
        public delegate void statusConfirmed();

        #endregion
        public uctlManageOverflowEarnings()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the OnLoaded event of the UctlManageOverflowEarning control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlManageOverflowEarning_OnLoaded(object sender, RoutedEventArgs e)
        {
            BindProperties();
            BindBuckets();
            BindTransactionType();
            BindGrid();
            ADGroupFunctions function;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REINSTATEOVERFLOWRATINGS");
            ReinstateButton.Visibility = function != null ? Visibility.Visible : Visibility.Hidden;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REASSIGNOVERFLOWRATING");
            ReassignButton.Visibility = function != null ? Visibility.Visible : Visibility.Hidden;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
        }

        void BindGrid()
        {
            try
            {
                int bucketViewId = -1;
                int? typeId = null;
                long? propertyid = null;
                DateTime? fromDate = null;
                DateTime? toDate = null;

                if (BucketsComboBox.SelectedIndex != -1)
                {
                    bucketViewId = Convert.ToInt32(BucketsComboBox.SelectedValue);
                }
                if (PropertyComboBox.SelectedIndex != 0)
                {
                    propertyid = Convert.ToInt64(PropertyComboBox.SelectedValue);
                }
                if (cmbTransactionType.SelectedIndex > 0)
                {
                    typeId = Convert.ToInt32(cmbTransactionType.SelectedValue);
                }
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    fromDate = Convert.ToDateTime(txtFromDate.Text);
                }
                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    toDate = Convert.ToDateTime(txtToDate.Text);
                }

                var overflowEarnings = clientManager.OverflowEarningDetail_GetPlayerWise(ClientManager.AccountDetails.PlayerId, propertyid, bucketViewId, typeId, fromDate, toDate);
                ManageOverFlowEarningGrid.ItemsSource = overflowEarnings;
                ManageOverFlowEarningGrid.Visibility = Visibility.Visible;
            }
            catch (Exception e)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManageOverflowEarnings BindGrid -->" + e.ToString());
                throw;
            }
        }

        private void UctlManageOverflowEarning_OnUnloaded(object sender, RoutedEventArgs e)
        {

        }
        private void ManageOverFlowEarningGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("TransactionDateTime"))
            {
                PlayerEarningTransactions selectedDoc = (PlayerEarningTransactions)ManageOverFlowEarningGrid.ActiveCell.Row.Data;
                if (selectedDoc != null)
                {
                    ClientManager.oveflowEarningStatus = selectedDoc;
                    UIHelper.LoadComponent(this.Parent, UIHelper.OverFlowEarnings);
                }
                else
                {
                    MessageBox.Show("Select a  row");
                }
            }

            if (e.Cell.Column.Key.Equals("FormattedAmount"))
            {
                ReinstateButton.IsEnabled = true;
                ReassignButton.IsEnabled = true;
            }
            else
            {

                ReinstateButton.IsEnabled = false;
                ReassignButton.IsEnabled = false;
            }
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManageOverflowEarnings CloseButton_Click -->" + ex.Message);
            }
        }

        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetMessageControl();
            BindGrid();
        }
        private void BucketsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetMessageControl();
            BindGrid();
        }

        private void BindProperties()
        {
            var properties = clientManager.getPropertyList().OrderBy(m => m.PropertyName).ToList();
            var item = new PropertyInfo { PropertyId = -1, PropertyName = "Select Property" };
            properties.Insert(0, item);
            PropertyComboBox.ItemsSource = properties;
            PropertyComboBox.DisplayMemberPath = "PropertyName";
            PropertyComboBox.SelectedValuePath = "PropertyId";
            PropertyComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Binds the buckets.
        /// </summary>
        private void BindBuckets()
        {
            var list = clientManager.GetValidBucketViews(false);
            BucketsComboBox.ItemsSource = list;
            BucketsComboBox.DisplayMemberPath = "DisplayName";
            BucketsComboBox.SelectedValuePath = "Id";
            BucketsComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Handles the OnClick event of the ReassignButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ReassignButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                if (ManageOverFlowEarningGrid.ActiveCell != null)
                {

                    if (ManageOverFlowEarningGrid.ActiveCell.Column.HeaderText == "Earned")
                    {
                        PlayerEarningTransactions selectedDoc =
                        (PlayerEarningTransactions)ManageOverFlowEarningGrid.ActiveCell.Row.Data;
                        if (selectedDoc != null)
                        {
                            if (UIHelper.ValidatePlayerRestriction(
                                    clientManager.ResolveRestrictionFromTransactionInitiator(selectedDoc.TransactionType),
                                    this.Parent))
                            {
                                return;
                            }

                            ClientManager.oveflowEarningStatus = selectedDoc;
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.VerifyReassign);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select an Earned amount");
                    }
                }
                else
                {
                    MessageBox.Show("select a cell");
                }
            }
        }

        /// <summary>
        /// Handles the OnClick event of the ReinstateButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ReinstateButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                if (ManageOverFlowEarningGrid.ActiveCell != null)
                {

                    if (ManageOverFlowEarningGrid.ActiveCell.Column.HeaderText == "Earned")
                    {
                        PlayerEarningTransactions selectedDoc =
                            (PlayerEarningTransactions)ManageOverFlowEarningGrid.ActiveCell.Row.Data;
                        if (selectedDoc != null)
                        {
                            ClientManager.oveflowEarningStatus = selectedDoc;
                            ADGroupFunctions function;
                            function =
                                ClientManager.allowedPermissions.Find(
                                    a => a.ADGroupFunctionDesc.ToUpper() == "SC_REINSTATEOVERFLOWRATINGS");
                            if (function != null)
                            {
                                if (UIHelper.ValidatePlayerRestriction(
                                    clientManager.ResolveRestrictionFromTransactionInitiator(selectedDoc.TransactionType),
                                    this.Parent))
                                {
                                    return;
                                }

                                ClientManager.ConfirmUpdateMessage = "reinstate this earning?";
                                ClientManager.ConfirmTitleMessage = "VERIFY REINSTATE";
                                ConfirmBox.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                MessageBox.Show("User Don't have permission to reinstate this earning.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select an Earned amount");
                    }
                }
                else
                {
                    MessageBox.Show("select a cell");
                }
            }

        }

        private void Completed(IAsyncResult result)
        {
            try
            {
                ClientManager.Insertcompleted();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer Completed -->" + ex.Message);
            }

        }
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.OverflowEarningsReinstate;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                Ati.Buckets.Models.Messages.Request.EarningRequestMessage requestMessage = new Ati.Buckets.Models.Messages.Request.EarningRequestMessage();
                requestMessage.Amount = ClientManager.oveflowEarningStatus.Amount;
                requestMessage.BucketViewId = (int)ClientManager.oveflowEarningStatus.BucketViewId;
                requestMessage.PlayerId = ClientManager.AccountDetails.PlayerId;
                requestMessage.PropertyId = ClientManager.oveflowEarningStatus.PropertyId;
                requestMessage.DefaultPropertyId = ClientManager.PropertyID;
                requestMessage.UserId = ClientManager.LoggedInUserId;
                requestMessage.PropertyGroupList = ClientManager.oveflowEarningStatus.PropertyId.ToString();
                requestMessage.TransactionTypeId = TransactionTypesEnum.Earning;
                requestMessage.InterfaceId = InterfacesEnum.LoyaltyLite;
                requestMessage.RuleID = ClientManager.oveflowEarningStatus.RuleId;
                requestMessage.RatingID = ClientManager.oveflowEarningStatus.RatingID;
                requestMessage.GamingDate = ClientManager.oveflowEarningStatus.GamingDate;
                requestMessage.RatingType = ClientManager.oveflowEarningStatus.TransactionType.ToString();
                requestMessage.TransactionDTO = DateTimeOffset.Parse(ClientManager.oveflowEarningStatus.TransactionDTO.ToString());
                requestMessage.TransactionDateTime = Convert.ToDateTime(ClientManager.oveflowEarningStatus.TransactionDateTime);
                requestMessage.IsReinstateOrReassign = true;
                requestMessage.EarningTypeName = ClientManager.oveflowEarningStatus.EarningTypeName.ToString().Trim();
                requestMessage.UserIp = null;
                requestMessage.Comments = null;
                requestMessage.OverrideTypeId = null;
                requestMessage.PasswordUsed = null;
                requestMessage.ReasonID = null;
                requestMessage.ReasonID = ClientManager.ConfirmReasonCodeId;
                requestMessage.PasswordUsed = ClientManager.ValidatePasswordEntered;
                requestMessage.Comments = ClientManager.ValidateComments;
                requestMessage.OverrideTypeId = (long)ClientManager.OverrideType;
                requestMessage.IsReassign = false;
                string errorMessage = clientManager.EarningOverflow_ReinstateOrReassign(ClientManager.AccountDetails.PlayerId, requestMessage);
                if (string.IsNullOrEmpty(errorMessage))
                {
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ConfirmReinstat);
                    clientManager.UpdateEarningStatus(ClientManager.oveflowEarningStatus.TransactionID, false, null, ClientManager.PropertyID);
                }
                else
                {
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    MessageBox.Show(errorMessage, "ERROR!");
                }
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlLinkPlayer.xaml");
            }
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    //DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEdidPendingEarningStatus ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void ManageOverFlowEarningGrid_OnRowExpansionChanged(object sender, RowExpansionChangedEventArgs e)
        {
            ReinstateButton.IsEnabled = false;
            ReassignButton.IsEnabled = false;

        }

        private void ManageOverFlowEarningGrid_ColumnLayoutAssigned(object sender, ColumnLayoutAssignedEventArgs e)
        {
            if (e.Level != 0)
            {
                var items = e.ColumnLayout.Columns;
                if (items != null)
                {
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
            ResetMessageControl();
            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    ErrorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                    PnlErrorMessage.Visibility = Visibility.Visible;
                    ManageOverFlowEarningGrid.ItemsSource = null;
                    return;
                }
            }

            BindGrid();
        }

        private void BindTransactionType()
        {
            //BindTransactionType
            List<TransactionTypes> lstTransTypes = new List<TransactionTypes>();
            lstTransTypes = ClientManager.GetTransactionInitiators();
            lstTransTypes = lstTransTypes.Where(x => x.IsVisible).ToList();
            lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
            lstTransTypes.Insert(0, new TransactionTypes { TransactionTypeID = -1, Description = "Select Transaction Type" });
            cmbTransactionType.ItemsSource = lstTransTypes;
            cmbTransactionType.DisplayMemberPath = "Description";
            cmbTransactionType.SelectedValuePath = "TransactionTypeID";
            cmbTransactionType.SelectedIndex = 0;
        }

        private void ResetMessageControl()
        {
            ErrorMessage.Content = string.Empty;
            PnlErrorMessage.Visibility = Visibility.Collapsed;
        }

    }
}
