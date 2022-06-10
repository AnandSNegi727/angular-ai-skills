using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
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

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPendingEarning.xaml
    /// </summary>
    public partial class uctlPendingEarning : UserControl
    {

        #region Variable Declaration
        readonly ClientManager _clientmanger = new ClientManager();

        #endregion

        #region Constructor
        public uctlPendingEarning()
        {
            InitializeComponent();
        }
        #endregion

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindProperties();
            BindBucketType();
            BindTransactionType();
            PendingEarning_OnSelectionChanged();
            DialogPlayerIDLabel.Text = $"{ClientManager.AccountDetails.PlayerName} - ({ ClientManager.AccountDetails.UniversalId})";
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }

        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetMessageControl();
            PendingEarning_OnSelectionChanged();
        }
        private void BindProperties()
        {
            var properties = _clientmanger.getPropertyList()?.OrderBy(m => m.PropertyName).ToList();
            var item = new PropertyInfo { PropertyId = -1, PropertyName = "Select Property" };
            properties.Insert(0, item);
            PropertyComboBox.ItemsSource = properties;
            PropertyComboBox.DisplayMemberPath = "PropertyName";
            PropertyComboBox.SelectedValuePath = "PropertyId";
            PropertyComboBox.SelectedValue = -1;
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

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRunningBalances CloseButton_Click -->" + ex.Message);
            }
        }

        private void CmbBucketType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetMessageControl();
            PendingEarning_OnSelectionChanged();
        }

        private void PendingEarningxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("Status"))
            {
                MouseLeftButtonDown();
            }
        }

        private System.Windows.Style CellBaseStyle = null;

        private void PendingEarningxamGrid_ColumnLayoutAssigned(object sender, Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs e)
        {
            if (e.ColumnLayout.Columns.Count > 0 && e.DataType == typeof(PendingEarningTransaction))
            {
                Style s = new Style();
                s.TargetType = typeof(CellControl);
                if (this.CellBaseStyle != null)
                {
                    s.BasedOn = this.CellBaseStyle;
                }

                s.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(5 + (e.Level * 20), 0, 0, 0)));

                e.ColumnLayout.Columns[5].CellStyle = s;
            }
        }

        /// <summary>
        /// Binds the type of the bucket.
        /// </summary>
        public void BindBucketType()
        {
            var list = _clientmanger.GetValidBucketViews(false);
            CmbBucketType.ItemsSource = list;
            CmbBucketType.DisplayMemberPath = "DisplayName";
            CmbBucketType.SelectedValuePath = "Id";
            CmbBucketType.SelectedIndex = 0;
        }

        public void PendingEarning_OnSelectionChanged()
        {
            long? propertyid = null;
            int? typeId = null;
            DateTime? startDate = null;
            DateTime? endDate = null;
            var bucketViewId = Convert.ToInt16(CmbBucketType.SelectedValue);
            if (PropertyComboBox.SelectedIndex != 0)
            {
                propertyid = Convert.ToInt64(PropertyComboBox.SelectedValue);
            }
            if (cmbTransactionType.SelectedIndex != 0)
            {
                typeId = Convert.ToInt32(cmbTransactionType.SelectedValue);
            }

            if (!string.IsNullOrEmpty(txtFromDate.Text))
            {
                startDate = Convert.ToDateTime(txtFromDate.Text);
            }

            if (!string.IsNullOrEmpty(txtToDate.Text))
            {
                endDate = Convert.ToDateTime(txtToDate.Text);
            }

            List<PendingEarning> runningBalances = _clientmanger.GetPlayerPendingEarning(ClientManager.AccountDetails.PlayerId, propertyid, bucketViewId, typeId, startDate, endDate);

            PendingEarningxamGrid.ItemsSource = runningBalances;
            PendingEarningxamGrid.Visibility = Visibility.Visible;
            NoRunningBalances.Content = runningBalances.IsNullOrEmpty() ? "No Pending Earnings available" : string.Empty;
        }

        /// <summary>
        /// Mouses the left button down.
        /// </summary>
        public new void MouseLeftButtonDown()
        {
            if (PendingEarningxamGrid.ActiveCell != null)
            {
                PlayerEarningTransactions selectedDoc = (PlayerEarningTransactions)PendingEarningxamGrid.ActiveCell.Row.Data;
                if (selectedDoc != null && selectedDoc.Status != "Inactive")
                {
                    ClientManager.earningStatus.Amount = selectedDoc.Amount;
                    ClientManager.earningStatus.PropertyId = selectedDoc.PropertyId;
                    ClientManager.earningStatus.TransactionInitiator = selectedDoc.TransactionInitiator;
                    ClientManager.earningStatus.RatingID = selectedDoc.RatingID;
                    ClientManager.earningStatus.RuleId = selectedDoc.RuleId;
                    ClientManager.earningStatus.GamingDate = selectedDoc.GamingDate;
                    ClientManager.earningStatus.TransactionID = selectedDoc.TransactionID;
                    ClientManager.earningStatus.Property = selectedDoc.Property;
                    ClientManager.earningStatus.TransactionDTO = selectedDoc.TransactionDTO;
                    ClientManager.earningStatus.FormattedAmount = selectedDoc.FormattedAmount;
                    ClientManager.earningStatus.Status = selectedDoc.Status;
                    ClientManager.earningStatus.TransactionType = selectedDoc.TransactionType;
                    ClientManager.earningStatus.CurrencySymbol = selectedDoc.CurrencySymbol;
                    ClientManager.earningStatus.BucketViewId = selectedDoc.BucketViewId;
                    ClientManager.earningStatus.TransactionDateTime = selectedDoc.TransactionDateTime;
                    EditPendingEarningStatus.Visibility = Visibility.Visible;
                }


            }
        }

        private void EditPendingEarningStatus_StatusConfirmed()
        {
            ClientManager clientManager = new ClientManager();
            if (ClientManager.IsPendingEarningActivated)
            {
                MessageBox.Show("Status Updated Successfully");
                PendingEarning_OnSelectionChanged();
            }
        }
        public void EditPendingEarningStatus_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (EditPendingEarningStatus.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus ConfirmBox_IsVisibleChanged -->" + ex.Message);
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
                    PendingEarningxamGrid.ItemsSource = null;
                    return;
                }
            }
            PendingEarning_OnSelectionChanged();
        }

        private void ResetMessageControl()
        {
            ErrorMessage.Content = string.Empty;
            PnlErrorMessage.Visibility = Visibility.Collapsed;
        }
    }
}
