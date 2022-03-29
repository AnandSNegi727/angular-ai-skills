using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Entity;
using Infragistics.Controls.Grids;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlStatusPointEarnings.xaml
    /// </summary>
    public partial class uctlGiftsPointEarnings : UserControl
    {

        #region Private constants
        private const string VIEW_EARNING_DETAIL = "SC_VIEWEARNINGDETAIL";
        private const string NO_INVENTORY_CASH_EARNING_FOUND = "No Inventory Cash earnings found.";
        #endregion

        ClientManager clientmanger = new ClientManager();
        bool canViewEarningDetail = false;

        public uctlGiftsPointEarnings()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarning CloseButton_Click -->" + ex.Message);
            }

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEW_EARNING_DETAIL);
                if (function != null)
                {
                    canViewEarningDetail = true;
                }

                DialogTitleLabel.Text = string.Format("{0} EARNINGS", App.DisplayGiftPoints.BucketName.ToUpper());

                List<GiftPointInfo> giftPointEarnings = clientmanger.GetGiftPointEarning(ClientManager.AccountDetails.PlayerId);

                if (giftPointEarnings != null && giftPointEarnings.Count > 0)
                {
                    GiftPointEarningxamGrid.ItemsSource = giftPointEarnings;
                    GiftPointEarningxamGrid.Visibility = Visibility.Visible;
                    NoGiftPointHistory.Content = string.Empty;
                    GiftPointEarningxamGrid.Columns[1].HeaderText = App.DisplayGiftPoints.BucketName;
                    GiftPointEarningxamGrid.Columns[2].ColumnLayout.Columns.ColumnLayouts[0].Columns[3].HeaderText = App.DisplayGiftPoints.BucketName;
                }
                else
                {
                    ClientManager.Message = NO_INVENTORY_CASH_EARNING_FOUND;
                    GiftPointEarningxamGrid.Visibility = Visibility.Hidden;
                    ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                    NoGiftPointHistory.Content = ClientManager.Message;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }

                ClientManager.logEvent(LogLevel.INFO, "uctlGiftPointEarning.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarning UserControl_Loaded -->" + ex.Message);
            }
        }

        private void GiftPointEarningsxamGrid_ColumnLayoutAssigned(object sender, Infragistics.Controls.Grids.ColumnLayoutAssignedEventArgs e)
        {
            if (e.Level != 0)
            {
                var items = e.ColumnLayout.Columns;
                if (items != null)
                {
                    if (canViewEarningDetail == true)
                    {
                        items["FlexRuleName"].Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlGiftPointEarning.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarning UserControl_Unloaded -->" + ex.Message);
            }

        }


        private void GiftPointEarningxamGrid_OnCellClicked(object sender, CellClickedEventArgs e)
        {
            try
            {
                long count = 0;
                var cell = e.Cell as Infragistics.Controls.Grids.Cell;
                if (cell.Row.Level == 1 && cell.Column.Key == "TransDate")
                {
                    var transaction = cell.Row.Data as GiftPointEarningTransactions;
                    count = ratingDetails.ShowDetail(transaction.DetailID, transaction.IsAdjusted, transaction.FlexRuleName);
                    if (count > 0)
                        ratingDetails.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarning CashbackEarningHistoryxamGrid_CellClicked -->" + ex.Message);
            }
        }
    }
}
