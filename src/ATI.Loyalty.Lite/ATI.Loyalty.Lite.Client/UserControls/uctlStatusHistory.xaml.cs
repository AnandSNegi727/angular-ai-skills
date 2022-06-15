using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlStatusHistory.xaml
    /// </summary>
    public partial class uctlStatusHistory : UserControl
    {

        #region Private Constants
        private const string TITLE_BACKGROUND_COLOR = "TitleBackGroundColor";
        #endregion

        #region Private Fields
        ClientManager clientmanger = new ClientManager();
        StatusHistoryInfo _selectedRow; 
        #endregion

        public uctlStatusHistory()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusHistory CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = string.Format("{0} HISTORY", App.TierDisplayName.ToUpper());
                List<StatusHistoryInfo> lstStatusHistoryInfoList = clientmanger.getStatusHistory(ClientManager.AccountDetails.PlayerId);
                if (lstStatusHistoryInfoList.IsNullOrEmpty())
                {
                    App.getMessage("NoStatHist");
                    StatusHistoryxamGrid.Visibility = Visibility.Hidden;
                    ClientManager.Message = string.Format(ClientManager.Message, App.TierDisplayName);
                    NoStatusHistory.Content = ClientManager.Message;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else
                {
                    lstStatusHistoryInfoList = lstStatusHistoryInfoList.OrderByDescending(x => x.PlayerTierHistID).ToList();
                    StatusHistoryxamGrid.ItemsSource = lstStatusHistoryInfoList;
                    StatusHistoryxamGrid.Visibility = Visibility.Visible;
                    NoStatusHistory.Content = "";
                }
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusHistory.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusHistory UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusHistory.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusHistory UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the StatusHistoryxamGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CellClickedEventArgs"/> instance containing the event data.</param>
        private void StatusHistoryxamGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            _selectedRow = (StatusHistoryInfo)this.StatusHistoryxamGrid.ActiveItem;
            if (_selectedRow != null && _selectedRow is StatusHistoryInfo)
            {
                this.EnableViewTierHistoryDetail();
            }
            else
            {
                _selectedRow = null;
            }
        }

        /// <summary>
        /// Enables the view tier history detail.
        /// </summary>
        private void EnableViewTierHistoryDetail()
        {
            btnViewComment.IsEnabled = true;
            btnViewComment.Background = Application.Current.Resources[TITLE_BACKGROUND_COLOR] as SolidColorBrush;
            btnViewComment.Foreground = Brushes.White;
        }

        /// <summary>
        /// Handles the OnClick event of the btnViewComment control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnViewComment_OnClick(object sender, RoutedEventArgs e)
        {
            if (_selectedRow != null)
            {
                PlayerTierHistoryDetailVM playerTierHistoryDetailViewModel = new PlayerTierHistoryDetailVM
                        ((TierHistoryDetailPanel.Content != null && TierHistoryDetailPanel.Content is IPlayerTierHistoryDetailView) ? TierHistoryDetailPanel.Content as IPlayerTierHistoryDetailView : new uctlPlayerTierHistDetail(),
                        null,
                        null,
                        ClientManager.logEvent)
                {
                    ViewVisible = true,
                    TransactionDetailData = _selectedRow
                };

                TierHistoryDetailPanel.Content = playerTierHistoryDetailViewModel.MyView;
            }
            else
            {
                TierHistoryDetailPanel.Content = null;
            }
        }
    }
}
