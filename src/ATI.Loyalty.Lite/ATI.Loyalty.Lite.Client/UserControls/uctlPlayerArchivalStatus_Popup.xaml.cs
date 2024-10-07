using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for PlayerArchivalStatus_Popup.xaml
    /// </summary>
    public partial class PlayerArchivalStatus_Popup : UserControl
    {
        #region const string
        private const string ArchiveGenericError = "Player Archival Failed.";
        private const string PendingArchiveMessage = "This operation is not allowed as the player has a pending Archived request.";
        private const string PendingUnArchiveMessage = "This operation is not allowed as the player has a pending Unarchive request.";
        private const string ArchiveSuccessMessage = "Player Archival Successful.";
        private const string ArchiveErrorMessage = "Error while archiving the player in the Universe.It will be retried later.";
        private const string UnArchiveErrorMessage = "Player account not recovered.";
        private const string SC_ARCHIVEPLAYER = "SC_ARCHIVEPLAYER";
        private const string SC_DONOTARCHIVE = "SC_DONOTARCHIVE";
        private const string SC_RECOVERARCHIVEDPLAYER = "SC_RECOVERARCHIVEDPLAYER";
        private const string Add_DoNotArchive = "Do Not Archive";
        private const string SuccessMessage = "Player Successfully marked for Non Archival.";
        private const string RemoveDoNotArchiveMessage = "Player Successfully removed from Non Archival.";
        private const string ErrorMessage = "Player Not marked for Non Archival.";
        private const string RemoveDoNotFailure = "Player Not removed from Non Archival.";
        private const string PopupLogEventMsg = "uctlPlayerArchivalStatus_Popup.xaml loaded.";
        private const string UserControlUnloadLogEventMsg = "uctlPlayerArchivalStatus_Popup.xaml unloaded.";
        private const string PlayerLastUpdatedDate = "PlayerLastUpdatedDate";
        private const string Archived = "Archived";
        private const string DoNotArchived = "DoNotArchived";
        private const string OperationType = "OperationType";
        private const string ReasonDescriptionKey = "ReasonDesc";
        private const string Archive = "Archive";
        private const string UnArchive = "UnArchive";
        /// <summary>
        /// The reasoncode identifier
        /// </summary>
        private const string ReasonCodeKey = "ReasoncodeID";
        private const string PlayerArchivalErrorMessage = "ErrorMessage";
        private const string NoOfErrorRecords = "NoOfErrorRecords";
        #endregion
        #region Integer Constant

        private const int ErrorTable = 1;

        #endregion

        private readonly ClientManager _clientManager;
        PlayerArchivalStatusVM _playerArchivalStatusVM = new PlayerArchivalStatusVM();
        DataTable dtPlayerArchivalStatus = new DataTable();

        public PlayerArchivalStatus_Popup()
        {
            InitializeComponent();
            _clientManager = new ClientManager();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }


        protected void ArchiveButton_Click(object sender, RoutedEventArgs e)
        {            
            string operationType = ArchiveButton.Visibility == Visibility.Visible && ArchiveButton.IsEnabled ? Archive : UnArchive;
            int value = 1;
            string source = ((CoreCommonEnums.ApplicationType)value).ToString();
            string authorizerID = App.UserName;
            string stopCodeStatus = "P";
            string fromStopCodeStatus = "O";
            int isUniverse = 1;
            int archiveFlag = ArchiveButton.Visibility == Visibility.Visible && ArchiveButton.IsEnabled ? 1 : 0;
            PlayerAchiveData playerArchive = new PlayerAchiveData();
            List<PlayerAchiveData> lstPlayerArchive = new List<PlayerAchiveData>();
            DataTable playerArchiveData = new DataTable();
            bool operationSuccess = false;
            bool archiveStatus = false;
            try
            {
                if (CheckAuthorization())
                {

                    dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                    bool flagArchive = dtPlayerArchivalStatus.Rows[0][OperationType].ToString() == "Archive" ? true : false;
                    bool flagUnArchive = dtPlayerArchivalStatus.Rows[0][OperationType].ToString() == "UnArchive" ? true : false;
                    playerArchive.UniversalPlayerID = ClientManager.objPlayerSearch.UniversalPlayerId;
                    lstPlayerArchive.Add(playerArchive);
                    playerArchiveData = DBUtil.ListToDataTable(lstPlayerArchive);
                    if (flagArchive)
                    {
                        SetUIErrorMessage(PendingArchiveMessage, Visibility.Visible, Brushes.Red);
                    }
                    else if (flagUnArchive)
                    {
                        SetUIErrorMessage(PendingUnArchiveMessage, Visibility.Visible, Brushes.Red);
                    }
                    else
                    {
                        var properties = _clientManager.GetUniversePropCode(true);
                        var universeProperty = properties.FirstOrDefault();
                        DataSet dsPlayerMassUploadIns = new DataSet();
                        dsPlayerMassUploadIns = _playerArchivalStatusVM.InsertIntoPlayerArchivingDetailsMassUpload(playerArchiveData, operationType, ClientManager.LoggedInUserId, source, authorizerID, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, universeProperty.ln_Value);

                        if (dsPlayerMassUploadIns.HasData())
                        {
                            var noOfError = Convert.ToInt32(dsPlayerMassUploadIns.Tables[0].Rows[0][NoOfErrorRecords]);
                            if (noOfError > 0)
                            {
                                var playerArchivalErrorMessage = Convert.ToString(dsPlayerMassUploadIns.Tables[ErrorTable].Rows[0][PlayerArchivalErrorMessage]);
                                SetUIErrorMessage(playerArchivalErrorMessage, Visibility.Visible, Brushes.Red);
                            }
                            else
                            {
                                var dtPropertiesGamingDates = _clientManager.GetAllNonUniversePropertiesGamingDate(excludeChildAndNonCasino: true);
                                operationSuccess = _playerArchivalStatusVM.UpdatePlayerArchivingDetailsStopStatusCode(playerArchiveData, operationType, ClientManager.LoggedInUserId, source, authorizerID, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, universeProperty.ln_Value, dtPropertiesGamingDates);
                                if (operationSuccess)
                                {
                                    dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                                    if (dtPlayerArchivalStatus.Rows.Count > 0)
                                    {
                                        archiveStatus = dtPlayerArchivalStatus.Rows[0][Archived].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0][Archived]) : false;
                                    }
                                    if (archiveStatus && operationType == Archive)
                                    {
                                        lblMessage.Text = ArchiveSuccessMessage;
                                        lblMessage.Visibility = Visibility.Visible;
                                        lblMessage.Foreground = Brushes.Green;
                                        UserControl_Loaded(sender, e);
                                        var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                                        home.DashBoardLoading(ClientManager.objPlayerSearch);
                                    }
                                    else if (!archiveStatus && operationType == UnArchive)
                                    {
                                        var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                                        home.DashBoardLoading(ClientManager.objPlayerSearch);
                                        UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.IdVerification);
                                    }
                                    else
                                    {
                                        lblMessage.Text = operationType == Archive ? ArchiveErrorMessage : UnArchiveErrorMessage;
                                        lblMessage.Visibility = Visibility.Visible;
                                        lblMessage.Foreground = Brushes.Red;
                                    }
                                }
                                else
                                {
                                    var errorMsg = operationType == Archive ? ArchiveGenericError : UnArchiveErrorMessage;
                                    SetUIErrorMessage(errorMsg, Visibility.Visible, Brushes.Red);
                                }
                            }
                        }
                        else
                        {
                            var errorMsg = operationType == Archive ? ArchiveGenericError : UnArchiveErrorMessage;
                            SetUIErrorMessage(errorMsg, Visibility.Visible, Brushes.Red);
                        }
                    }
                }
                else
                {
                    lblMessage.Visibility = Visibility.Visible;
                    lblMessage.Foreground = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = operationType == Archive ? ArchiveGenericError : UnArchiveErrorMessage;
                lblMessage.Visibility = Visibility.Visible;
                lblMessage.Foreground = Brushes.Red;
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void SetUIErrorMessage(string errorMsg, Visibility visibility, SolidColorBrush colorBrush)
        {
            lblMessage.Text = errorMsg;
            lblMessage.Visibility = visibility;
            lblMessage.Foreground = colorBrush;
        }

        protected void btnNotArchivePlayer_Click(object sender, EventArgs e)
        {
            bool result = false;
            bool notarchived = false;
            int value = 1;
            PlayerUnArchive unarchiveObj = new PlayerUnArchive();
            try
            {
                dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                bool flagDoNotArchive = dtPlayerArchivalStatus.Rows[0][OperationType].ToString() == "Archive" ? true : false;
                unarchiveObj.PlayerID = (Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                List<FlagType> dsFlagTypeStatus = _clientManager.GetPlayerStatusFlagsList(unarchiveObj.PlayerID, true);
                if (dsFlagTypeStatus.Count > 0)
                {
                    unarchiveObj.FlagTypeId = dsFlagTypeStatus.AsEnumerable().FirstOrDefault(x => x.FlagTypeName == Add_DoNotArchive).FlagTypeID;
                }
                if (RemoveDoNotArchiveButton.Visibility == Visibility.Visible)
                {
                    unarchiveObj.Active = 0;
                }
                else
                {
                    unarchiveObj.Active = 1;
                }
                unarchiveObj.CreatedBy = App.UserName;
                unarchiveObj.Source = ((CoreCommonEnums.ApplicationType)value).ToString();
                unarchiveObj.SourcePropertyID = ClientManager.PropertyID;
                unarchiveObj.UserId = App.UserName;
                unarchiveObj.AuthorizerID = App.UserName;
                unarchiveObj.TransactionDate = DateTime.Now;

                if (flagDoNotArchive)
                {
                    lblMessage.Text = PendingArchiveMessage;
                    lblMessage.Visibility = Visibility.Visible;
                    lblMessage.Foreground = Brushes.Red;
                }
                else
                {
                    result = _playerArchivalStatusVM.UpdateNotArchivePlayer(unarchiveObj);
                    if (result)
                    {
                        _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                        dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                        if (dtPlayerArchivalStatus.Rows.Count > 0)
                        {
                            notarchived = dtPlayerArchivalStatus.Rows[0][DoNotArchived].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0][DoNotArchived]) : false;
                        }
                        if (notarchived)
                        {
                            lblMessage.Text = SuccessMessage;
                            lblMessage.Visibility = Visibility.Visible;
                            lblMessage.Foreground = Brushes.Green;
                            UserControl_Loaded(sender, null);
                            var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                            home.DashBoardLoading(ClientManager.objPlayerSearch);
                        }
                        else
                        {

                            if (RemoveDoNotArchiveButton.Visibility == Visibility.Hidden)
                            {
                                lblMessage.Text = ErrorMessage;
                                lblMessage.Visibility = Visibility.Visible;
                                lblMessage.Foreground = Brushes.Red;
                            }
                            else
                            {
                                lblMessage.Text = RemoveDoNotArchiveMessage;
                                lblMessage.Visibility = Visibility.Visible;
                                lblMessage.Foreground = Brushes.Green;
                                UserControl_Loaded(sender, null);
                                var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                                home.DashBoardLoading(ClientManager.objPlayerSearch);
                            }
                        }
                    }
                    else
                    {
                        if (RemoveDoNotArchiveButton.Visibility == Visibility.Hidden)
                        {
                            lblMessage.Text = ErrorMessage;
                            lblMessage.Visibility = Visibility.Visible;
                            lblMessage.Foreground = Brushes.Red;

                        }
                        else
                        {
                            lblMessage.Text = RemoveDoNotFailure;
                            lblMessage.Visibility = Visibility.Visible;
                            lblMessage.Foreground = Brushes.Red;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                lblMessage.Text = ErrorMessage;
                lblMessage.Visibility = Visibility.Visible;
                lblMessage.Foreground = Brushes.Red;
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            bool archived = false;
            bool doNotArchive = false;
            DataTable dtArchive = new DataTable();
            lblMessage.Text = sender.GetType().Name == this.GetType().Name ? string.Empty : lblMessage.Text;
            lblPlayerActivity.Content = string.Empty;
            try
            {
                long defaultPropertyId = Convert.ToInt64(ClientManager.PropertyID);
                dtArchive = _playerArchivalStatusVM.GetArchivalLastActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), defaultPropertyId);

                if (dtArchive != null && dtArchive.Rows.Count > 0)
                {
                    if (dtArchive.Rows[0][Archived] != DBNull.Value && dtArchive.Rows[0][Archived].ToString() != string.Empty)
                        bool.TryParse(dtArchive.Rows[0][Archived].ToString(), out archived);

                    if (dtArchive.Rows[0][DoNotArchived] != DBNull.Value && dtArchive.Rows[0][DoNotArchived].ToString() != string.Empty)
                        bool.TryParse(dtArchive.Rows[0][DoNotArchived].ToString(), out doNotArchive);

                    if (dtArchive.Rows[0][PlayerLastUpdatedDate] != DBNull.Value && dtArchive.Rows[0][PlayerLastUpdatedDate].ToString() != string.Empty)
                    {
                        var datePlayer = Convert.ToString(dtArchive.Rows[0][PlayerLastUpdatedDate]);
                        DateTime dTime = DateTime.Parse(datePlayer, System.Globalization.CultureInfo.InvariantCulture);
                        lblPlayerActivity.Content = dTime.ToString("MM/dd/yyyy");
                    }
                }

                ArchiveButton.Visibility = archived ? Visibility.Hidden : Visibility.Visible;
                ArchiveButton.IsEnabled = archived || doNotArchive ? false : true;

                RecoverButton.Visibility = archived ? Visibility.Visible : Visibility.Hidden;

                DoNotArchiveButton.IsEnabled = doNotArchive ? false : archived ? false : true;
                DoNotArchiveButton.Visibility = doNotArchive ? Visibility.Hidden : Visibility.Visible;

                RemoveDoNotArchiveButton.Visibility = doNotArchive ? Visibility.Visible : Visibility.Hidden;
                RemoveDoNotArchiveButton.IsEnabled = doNotArchive && !(ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged);

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ARCHIVEPLAYER);
                if (function == null)
                    ArchiveButton.IsEnabled = false;

                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_DONOTARCHIVE);
                if (function == null)
                    DoNotArchiveButton.IsEnabled = false;

                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_RECOVERARCHIVEDPLAYER);
                if (function == null)
                    RecoverButton.IsEnabled = false;

                ResetAuthorizationBox();

                if ((RecoverButton.IsEnabled && RecoverButton.Visibility == Visibility.Visible) 
                    || (ArchiveButton.IsEnabled && ArchiveButton.Visibility == Visibility.Visible)
                    || (DoNotArchiveButton.IsEnabled && DoNotArchiveButton.Visibility == Visibility.Visible))
                    LoadAuthorizationBox(archived);

                ClientManager.logEvent(LogLevel.INFO, PopupLogEventMsg);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private void ResetAuthorizationBox()
        {
            lblPassword.Visibility =
            PasswordTextBox.Visibility =
            PasswordRequiredTextBlock.Visibility =
            lblReason.Visibility =
            AuthReasonCodeComboBox.Visibility =
            AuthReasonCodeRequiredTextBlock.Visibility =
            lblComment.Visibility =
            CommentTextBox.Visibility =
            CommentRequiredTextBlock.Visibility = Visibility.Collapsed;

            PasswordTextBox.Password = string.Empty;
            CommentTextBox.Text = string.Empty;
        }

        private void LoadAuthorizationBox(bool archived)
        {
            OverrideTypeInfo auth;
            try
            {
                ClientManager.OverrideType = archived ? ClientManager.OverRideType.ManualPlayerRecovery : ClientManager.OverRideType.ManualPlayerArchive;

                var overrideTypes = _clientManager.getOverrideTypes();
                App.OverrideTypeInfoList = (overrideTypes != null && overrideTypes.Count > 0) ? overrideTypes : App.OverrideTypeInfoList;
                auth = App.OverrideTypeInfoList.FirstOrDefault(t => t.OverrideTypeId == Convert.ToInt64(ClientManager.OverrideType));

                if (auth.ShowComment || auth.ShowPassword || auth.ShowReason)
                {
                    AuthReasonCodeComboBox.ItemsSource = archived ? App.ReasonCodePlayerRecover : App.ReasonCodePlayerArchive;
                    AuthReasonCodeComboBox.DisplayMemberPath = ReasonDescriptionKey;
                    AuthReasonCodeComboBox.SelectedValuePath = ReasonCodeKey;

                    lblPassword.Visibility = auth.ShowPassword ? Visibility.Visible : Visibility.Collapsed;
                    PasswordTextBox.Visibility = auth.ShowPassword ? Visibility.Visible : Visibility.Collapsed;
                    PasswordRequiredTextBlock.Visibility = auth.RequirePassword ? Visibility.Visible : Visibility.Collapsed;

                    lblReason.Visibility = auth.ShowReason ? Visibility.Visible : Visibility.Collapsed;
                    AuthReasonCodeComboBox.Visibility = auth.ShowReason ? Visibility.Visible : Visibility.Collapsed;
                    AuthReasonCodeRequiredTextBlock.Visibility = auth.RequireReason ? Visibility.Visible : Visibility.Collapsed;

                    lblComment.Visibility = auth.ShowComment ? Visibility.Visible : Visibility.Collapsed;
                    CommentTextBox.Visibility = auth.ShowComment ? Visibility.Visible : Visibility.Collapsed;
                    CommentRequiredTextBlock.Visibility = auth.RequireComment ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

        private bool CheckAuthorization()
        {
            bool success = true;
            bool validated = false;
            try
            {
                // password required but nothing entered
                if (PasswordRequiredTextBlock.Visibility == Visibility.Visible && PasswordTextBox.Password.Trim() == string.Empty)
                {
                    lblMessage.Text = "Password required.";
                    success = false;
                }
                // reason required but nothing chosen
                else if (AuthReasonCodeRequiredTextBlock.Visibility == Visibility.Visible && AuthReasonCodeComboBox.SelectedIndex == -1)
                {
                    lblMessage.Text = "Reason required.";
                    success = false;
                }
                else if (CommentRequiredTextBlock.Visibility == Visibility.Visible && CommentTextBox.Text.Trim() == string.Empty)
                {
                    lblMessage.Text = "Comment required.";
                    success = false;
                }

                ClientManager.ConfirmReasonCode = string.Empty;
                ClientManager.ConfirmReasonCodeId = null;
                if (success && AuthReasonCodeComboBox.Visibility == Visibility.Visible)
                {
                    if (AuthReasonCodeComboBox.SelectedIndex != -1)
                    {
                        ClientManager.ConfirmReasonCode = AuthReasonCodeComboBox.Text;
                        ClientManager.ConfirmReasonCodeId = Convert.ToInt64(AuthReasonCodeComboBox.SelectedValue);
                    }
                }

                ClientManager.ValidateComments = null;
                if (CommentTextBox.Visibility == Visibility.Visible)
                {
                    ClientManager.ValidateComments = CommentTextBox.Text;
                }

                if (success && (PasswordRequiredTextBlock.Visibility == Visibility.Visible || (PasswordTextBox.Visibility == Visibility.Visible && PasswordTextBox.Password.Trim() != string.Empty)))
                {
                    validated = _clientManager.validateUser(App.UserName, PasswordTextBox.Password.Trim(), App.DomainName);
                    if (!validated)
                    {
                        lblMessage.Text = "Invalid password.";
                        success = false;
                    }
                    else
                    {
                        ClientManager.ValidatePasswordEntered = true;
                    }
                }
                // password visible not required nothing entered (no need to validate)
                else if (PasswordTextBox.Visibility == Visibility.Visible)
                {
                    ClientManager.ValidatePasswordEntered = false;
                }
                // password not visible
                else
                {
                    ClientManager.ValidatePasswordEntered = null;
                }
            }
            catch (Exception ex)
            {
                success = false;
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
            return success;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, UserControlUnloadLogEventMsg);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{MethodBase.GetCurrentMethod().Name}:{ex.ToString()}");
            }
        }

    }
}

