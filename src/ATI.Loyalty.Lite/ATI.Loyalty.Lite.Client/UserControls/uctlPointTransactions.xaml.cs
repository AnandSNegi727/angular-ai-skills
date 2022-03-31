using ATI.Loyalty.Common.Shared.Entity;
using HALo.SideCar.Client.BusinessLogics;
using HALo.SideCar.Client.Interfaces;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.ViewModel;
using HALo.SideCar.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPointTransactions.xaml
    /// </summary>
    public partial class uctlPointTransactions : UserControl
    {
        #region Constant
        private const string NO_POINT_TRANSACTION = "No Point Transactions found.";
        private const string INFORMATION = "Information";
        private const string VOID_TRANSACTION_PERMISSION = "SC_VOIDPOINTCOMP";
        private const string USER_CONTROL_LOADED_MESSAGE = "uctlHACompTransaction.xaml loaded.";
        private const string USER_CONTROL_LOADED_ERROR_MESSAGE = "Error in  uctlPointTransactions UserControl_Loaded.";
        private const string TITLE_BACKGROUND_COLOR = "TitleBackGroundColor";
        private const string USER_CONTROL_UNLOADED_MESSAGE = "uctlPointTransactions.xaml unloaded.";
        private const string USER_CONTROL_UNLOADED_ERROR_MESSAGE = "Error in  uctlPointTransactions UserControl_Unloaded.";
        private const string CLOSE_BUTTON_CLICK_ERROR_MESSAGE = "Error in  uctlPointTransactions CloseButton_Click.";
        private const string VOID_BUTTON_CLICK_ERROR_MESSAGE = "Error in  uctlPointTransactions BtnPointVoid_OnClick.";
        private const string CONFIRM_BOX_VISIBLE_CHANGED_ERROR_MESSAGE = "Error in  uctlPointTransactions ConfirmBox_IsVisibleChanged.";
        private const string AUTORIZATION_BOX_VISIBLE_CHANGED_ERROR_MESSAGE = "Error in  uctlPointTransactions AuthorizationBox_IsVisibleChanged.";
        private const string REMOVE_BOX_VISIBLE_CHANGED_ERROR_MESSAGE = "Voided Point Transaction for player ";
        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        #endregion

        #region Variable/Property Declaration
        /// <summary>
        /// The selected row
        /// </summary>
        PointDetailInfo _selectedRow;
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

        CommonBusiness _common = new CommonBusiness();
        ClientManager _clientManager = new ClientManager();
        /// <summary>
        /// The client manager wrapper
        /// </summary>
        private IClientManagerWrapper _clientManagerWrapper;
        /// <summary>
        /// Gets or sets the client manager wrapper.
        /// </summary>
        /// <value>
        /// The client manager wrapper.
        /// </value>
        public IClientManagerWrapper ClientManagerWrapper
        {
            get { return _clientManagerWrapper; }
            set { _clientManagerWrapper = value; }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPointTransactions"/> class.
        /// </summary>
        public uctlPointTransactions()
        {
            InitializeComponent();
            _clientManagerWrapper = new ClientManagerWrapper();
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived= ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
        }
        #endregion

        #region MyRegion
        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = string.Format("{0}                    {1}", _clientManagerWrapper.AccountDetailInfo.PlayerName, _clientManagerWrapper.AccountDetailInfo.UniversalId);
                BindingPoints();
                _clientManagerWrapper.LogEvent(LogLevel.INFO, USER_CONTROL_LOADED_MESSAGE);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, USER_CONTROL_LOADED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Bindings the points.
        /// </summary>
        private void BindingPoints()
        {
            List<PointDetailInfo> playerAssignedPoints = _clientManagerWrapper.GetPointTransactionDetails(_clientManagerWrapper.AccountDetailInfo.PlayerId);
            var bucketType = _clientManager.GetBucketType(2);
            foreach (var item in playerAssignedPoints)
            {
                item.Amount = _common.RoundAmount(item.Amount, bucketType.Rounding, bucketType.Precision ?? 0);
            }

            if (playerAssignedPoints != null && playerAssignedPoints.Count > 0)
                playerAssignedPoints = playerAssignedPoints.OrderByDescending(x => x.TransactionDate).ToList();

            if (playerAssignedPoints == null || playerAssignedPoints.Count == 0)
            {
                NoPlayerPoints.Content = NO_POINT_TRANSACTION;
                playerPointXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerPointXamlGrid.ItemsSource = playerAssignedPoints;
                playerPointXamlGrid.Visibility = Visibility.Visible;
                NoPlayerPoints.Content = string.Empty;
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the playerPointXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CellClickedEventArgs"/> instance containing the event data.</param>
        private void PlayerPointXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            _selectedRow = (PointDetailInfo)this.playerPointXamlGrid.ActiveItem;
            if (_selectedRow != null && _selectedRow is PointDetailInfo)
            {
                this.EnableViewPointDetail();
                ADGroupFunctions function = function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VOID_TRANSACTION_PERMISSION);
                if (function != null)
                {
                    if (_selectedRow.Voidable)
                    {
                        this.EnablePointVoid();
                    }
                    else
                    {
                        this.DisablePointVoid();
                    }
                }
                else
                {
                    this.DisablePointVoid();
                }
            }
            else
            {
                _selectedRow = null;
            }
        }

        /// <summary>
        /// Disables the point void.
        /// </summary>
        private void DisablePointVoid()
        {
            btnPointVoid.IsEnabled = false;
            btnPointVoid.Background = Brushes.Silver;
            btnPointVoid.Foreground = Brushes.Black;
        }

        /// <summary>
        /// Enables the point void.
        /// </summary>
        private void EnablePointVoid()
        {
            btnPointVoid.IsEnabled = true;
            btnPointVoid.Background = System.Windows.Application.Current.Resources[TITLE_BACKGROUND_COLOR] as SolidColorBrush;
            btnPointVoid.Foreground = Brushes.White;
        }

        /// <summary>
        /// Enables the view point detail.
        /// </summary>
        private void EnableViewPointDetail()
        {
            btnPointViewDetail.IsEnabled = true;
            btnPointViewDetail.Background = System.Windows.Application.Current.Resources[TITLE_BACKGROUND_COLOR] as SolidColorBrush;
            btnPointViewDetail.Foreground = Brushes.White;
        }

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _clientManagerWrapper.LogEvent(LogLevel.INFO, USER_CONTROL_UNLOADED_MESSAGE);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, USER_CONTROL_UNLOADED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, CLOSE_BUTTON_CLICK_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the BtnPointVoid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnPointVoid_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_Victim || _Deceased || _Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    ClientManager.Message = HALo.SideCar.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.VoidBucketTransaction, this.Parent))
                {
                    return;
                }

                PointDetailInfo selectedPoint = (PointDetailInfo)this.playerPointXamlGrid.ActiveItem;
                ClientManager.ConfirmUpdateMessage = string.Format("Void points, {0} redeemed at {1} on {2}?"
                    , Decimal.Round(selectedPoint.Amount, 2)
                    , selectedPoint.Outlet
                    , selectedPoint.TransactionDate);
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, VOID_BUTTON_CLICK_ERROR_MESSAGE + ex.Message);
            }
        }

        /// <summary>
        /// Authorizations the box authorization confirmed.
        /// </summary>
        private void AuthorizationBox_AuthorizationConfirmed()
        {
            long ReasonCodeId = 0;
            if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
            {
                ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);
            }

            PointDetailInfo selectedPoints = (PointDetailInfo)this.playerPointXamlGrid.ActiveItem;
            if (selectedPoints != null)
            {
                if (selectedPoints.Voidable)
                {
                    ClientManagerWrapper.VoidPointTransactions(selectedPoints.TransactionID, _clientManagerWrapper.AccountDetailInfo.PlayerId, selectedPoints.PropertyID, selectedPoints.Amount, DateTime.Now, "", "", "", ClientManager.LogedInUser, ClientManager.ValidateComments, ReasonCodeId, Convert.ToBoolean(ClientManager.ValidatePasswordEntered), selectedPoints.TransactionID);
                }
                ConfirmBoxRemove.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, CONFIRM_BOX_VISIBLE_CHANGED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.VoidPointComp;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the AuthorizationBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = true;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, AUTORIZATION_BOX_VISIBLE_CHANGED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBoxRemove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.PointTransactions);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = INFORMATION;
                ConfirmBoxRemove.MessageTextBlock.Text = REMOVE_BOX_VISIBLE_CHANGED_ERROR_MESSAGE + _clientManagerWrapper.AccountDetailInfo.PlayerName;
            }
        }
        #endregion

        /// <summary>
        /// Handles the OnClick event of the BtnViewPointTransaction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnViewPointTransaction_OnClick(object sender, RoutedEventArgs e)
        {
            //if (_selectedRow != null)
            //{
            //    PointTransactionDetail tranDetail = new PointTransactionDetail(); //_clientManager.GetPointTransactionDetail(_selectedRow.TransactionID, _selectedRow.Type, _selectedRow.PropertyID);
            //    var bucketDetail = _clientManager.GetBucketType((long)BucketType.Points);
            //    tranDetail.Amount = _common.RoundAmount(tranDetail.Amount, bucketDetail.Rounding, bucketDetail.Precision ?? 0);
            //    PointTransactionDetailVM pointTransactionDetailViewModel = new PointTransactionDetailVM
            //        ((PointTransactionDetailPanel.Content != null && PointTransactionDetailPanel.Content is IPointTransactionDetailView) ? PointTransactionDetailPanel.Content as IPointTransactionDetailView : new uctlPointTransactionDetail(),
            //        null,
            //        null,
            //        ClientManager.logEvent)
            //    {
            //        ViewVisible = true,
            //        TransactionDetailData = tranDetail
            //    };

            //    PointTransactionDetailPanel.Content = pointTransactionDetailViewModel.MyView;
            //}
            //else
            //{
            //    PointTransactionDetailPanel.Content = null;
            //}
        }
    }
}
