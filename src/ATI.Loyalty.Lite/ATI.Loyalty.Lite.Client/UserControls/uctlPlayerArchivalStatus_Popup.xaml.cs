using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.ViewModel;
using HALo.SideCar.Entity;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for PlayerArchivalStatus_Popup.xaml
    /// </summary>
    public partial class PlayerArchivalStatus_Popup : UserControl
    {
        #region const string
        private const string Error_Msg = "Player Archival Failed.";
        private const string InProgress_Msg = "This operation is not allowed as the player has a pending Archived request.";
        private const string Sucess_Msg = "Player Archival Successful.";
        private const string ErrorUniverse_Msg = "Error while archiving the player in the Universe.It will be retried later.";
        private const string SC_ARCHIVEPLAYER = "SC_ARCHIVEPLAYER";
        private const string SC_DONOTARCHIVE = "SC_DONOTARCHIVE";
        private const string Remove_DoNotArchive = "Remove Do Not Archive";
        private const string Add_DoNotArchive = "Do Not Archive";
        private const string SuccessMessage = "Player Successfully marked for Non Archival.";
        private const string RemoveDoNotArchiveMessage = "Player Successfully removed from Non Archival.";
        private const string ErrorMessage = "Player Not marked for Non Archival.";
        private const string RemoveDoNotFailure = "Player Not removed from Non Archival.";
        private const string CloseButtonClickError = "Error in  PlayerArchivalStatus_Popup CloseButton_Click -->";
        private const string ArchiveButtonClickError = "Error in  uctlPlayerArchivalStatus_Popup ArchiveButton_Click -->";
        private const string NotArchiveButtonClickError = "Error in  uctlPlayerArchivalStatus_Popup btnNotArchivePlayer_Click -->";
        private const string PopupLoadError = "Error in  uctlPlayerArchivalStatus_Popup UserControl_Loaded -->";
        private const string UserControlLoadError = "Error in  uctlPlayerArchivalStatus_Popup UserControl_Unloaded -->";
        private const string PopupLogEventMsg = "uctlPlayerArchivalStatus_Popup.xaml loaded.";
        private const string UserControlUnloadLogEventMsg = "uctlPlayerArchivalStatus_Popup.xaml unloaded.";
        private const string PlayerLastUpdatedDate = "PlayerLastUpdatedDate";
        private const string Archived = "Archived";
        private const string DoNotArchived = "DoNotArchived";
        private const string OperationType = "OperationType"; 
        #endregion

        PlayerInfo Player = new PlayerInfo();
        List<PlayerSearch> PlayerSearchList = new List<PlayerSearch>();
        PlayerSearch objPlayerSearch = new PlayerSearch();
        ClientManager clientManager = new ClientManager();
        PlayerArchivalStatusVM _playerArchivalStatusVM = new PlayerArchivalStatusVM();
        List<ADGroupFunctions> objFunctions = new List<ADGroupFunctions>();
        DataTable dtPlayerArchivalStatus = new DataTable();
      
        public PlayerArchivalStatus_Popup()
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
                ClientManager.logEvent(LogLevel.ERROR, CloseButtonClickError + ex.ToString());
            }
        }
        
        protected void ArchiveButton_Click(object sender, RoutedEventArgs e)
        {            
            string operationType = "Archive";            
            int userID = 0;           
            int value = 1;
            string source = ((CoreCommonEnums.ApplicationType)value).ToString();           
            string authorizerID = App.UserName; 
            string stopCodeStatus = "P";
            string fromStopCodeStatus = "O";
            int isUniverse = 1;           
            int archiveFlag = 1;
            PlayerAchiveData playerArchive = new PlayerAchiveData();
            bool result = false;
            List<PlayerAchiveData> lstPlayerArchive = new List<PlayerAchiveData>();
            DataTable playerArchiveData = new DataTable();           
            bool archived = false;
            try
            {               
                UserLoginDataStore objLogin = _playerArchivalStatusVM.GetLoginDetails(App.DomainName, ClientManager.LogedInUser);
                userID = objLogin.UserId;
                dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                bool flagArchive = dtPlayerArchivalStatus.Rows[0][OperationType].ToString() == "Archive" ? true : false;
                bool flagUnArchive = dtPlayerArchivalStatus.Rows[0][OperationType].ToString() == "UnArchive" ? true : false;
                playerArchive.UniversalPlayerID = ClientManager.objPlayerSearch.UniversalPlayerId;
                lstPlayerArchive.Add(playerArchive);
                playerArchiveData = DBUtil.ListToDataTable(lstPlayerArchive);
                if (flagArchive)
                {
                    lbl_Message.Content = InProgress_Msg;
                    lbl_Message.Visibility = Visibility.Visible;
                    lbl_Message.Foreground = Brushes.Red;
                }
                else
                {
                    result = _playerArchivalStatusVM.SetPlayerArchive(playerArchiveData, operationType, userID, source, authorizerID, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, ClientManager.PropertyID);
                    if (result)
                    {
                        _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                        dtPlayerArchivalStatus = _playerArchivalStatusVM.GetArchivalActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                        if (dtPlayerArchivalStatus.Rows.Count > 0)
                        {
                            archived = dtPlayerArchivalStatus.Rows[0][Archived].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0][Archived]) : false;
                        }
                        if (archived)
                        {
                            ArchiveButton.Visibility = Visibility.Hidden;
                            RecoverButton.IsEnabled = true;
                            RecoverButton.Visibility = Visibility.Visible;
                            DoNotArchiveButton.IsEnabled = false;
                            lbl_Message.Content = Sucess_Msg;
                            lbl_Message.Visibility = Visibility.Visible;
                            lbl_Message.Foreground = Brushes.Green;
                        }
                        else
                        {
                            lbl_Message.Content = ErrorUniverse_Msg;
                            lbl_Message.Visibility = Visibility.Visible;
                            lbl_Message.Foreground = Brushes.Red;
                        }
                    }
                    else
                    {
                        lbl_Message.Content = Error_Msg;
                        lbl_Message.Visibility = Visibility.Visible;
                        lbl_Message.Foreground = Brushes.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lbl_Message.Content = Error_Msg;
                lbl_Message.Visibility = Visibility.Visible;
                lbl_Message.Foreground = Brushes.Red;
                ClientManager.logEvent(LogLevel.ERROR, ArchiveButtonClickError + ex.ToString());
            }
                       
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
                List<FlagType> dsFlagTypeStatus = clientManager.GetPlayerStatusFlagsList(unarchiveObj.PlayerID, true);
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
                    lbl_Message.Content = InProgress_Msg;
                    lbl_Message.Visibility = Visibility.Visible;
                    lbl_Message.Foreground = Brushes.Red;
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
                            RemoveDoNotArchiveButton.Visibility = Visibility.Visible;
                            RemoveDoNotArchiveButton.IsEnabled = true;
                            ArchiveButton.IsEnabled = false;
                            lbl_Message.Content = SuccessMessage;
                            lbl_Message.Visibility = Visibility.Visible;
                            lbl_Message.Foreground = Brushes.Green;
                        }
                        else
                        {

                            if (RemoveDoNotArchiveButton.Visibility == Visibility.Hidden)                          
                            {
                                    lbl_Message.Content = ErrorMessage;
                                    lbl_Message.Visibility = Visibility.Visible;
                                    lbl_Message.Foreground = Brushes.Red;
                            }
                            else
                            {
                                    lbl_Message.Content = RemoveDoNotArchiveMessage;
                                    lbl_Message.Visibility = Visibility.Visible;
                                    lbl_Message.Foreground = Brushes.Green;
                                    RemoveDoNotArchiveButton.Visibility = Visibility.Hidden;
                                    DoNotArchiveButton.Visibility = Visibility.Visible;
                                    DoNotArchiveButton.IsEnabled = true;
                            }
                        }
                    }
                    else
                    {
                        if (RemoveDoNotArchiveButton.Visibility == Visibility.Hidden)                       
                        {
                                lbl_Message.Content = ErrorMessage;
                                lbl_Message.Visibility = Visibility.Visible;
                                lbl_Message.Foreground = Brushes.Red;
                        
                        }
                         else
                         {
                            lbl_Message.Content = RemoveDoNotFailure;
                            lbl_Message.Visibility = Visibility.Visible;
                            lbl_Message.Foreground = Brushes.Red;                           
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                lbl_Message.Content = ErrorMessage;
                lbl_Message.Visibility = Visibility.Visible;
                lbl_Message.Foreground = Brushes.Red;
                ClientManager.logEvent(LogLevel.ERROR, NotArchiveButtonClickError + ex.ToString());
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                long defaultPropertyId = Convert.ToInt64(ClientManager.PropertyID);
                lbl_Message.Content = "";
                DataTable dt = new DataTable();
                dt = _playerArchivalStatusVM.GetArchivalLastActivity(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), defaultPropertyId);
                if (Convert.ToString(dt.Rows[0][PlayerLastUpdatedDate]) == "")
                {
                    PlayerActivityTextBox.Text = "";
                }
                else
                {
                    var datePlayer = Convert.ToString(dt.Rows[0][PlayerLastUpdatedDate]);
                    DateTime dTime = DateTime.Parse(datePlayer, System.Globalization.CultureInfo.InvariantCulture);
                    PlayerActivityTextBox.Text = dTime.ToString("MM/dd/yyyy");
                }                            
                bool archived = false;
                bool notArchived = false;
                archived = dt.Rows[0][Archived].ToString() != "" ? Convert.ToBoolean(dt.Rows[0][Archived]) : false;
                notArchived = Convert.ToBoolean(dt.Rows[0][DoNotArchived]);
                ArchiveButton.IsEnabled = archived == true ? false : true;
                DoNotArchiveButton.IsEnabled = notArchived == true ? false : true;
                if (archived)
                {
                    ArchiveButton.Visibility = Visibility.Hidden;
                    RecoverButton.Visibility = Visibility.Visible;
                    DoNotArchiveButton.IsEnabled = false;
                }
                else if(notArchived)
                {
                    ArchiveButton.IsEnabled = false;                   
                    DoNotArchiveButton.Visibility = Visibility.Hidden;
                    RemoveDoNotArchiveButton.Visibility = Visibility.Visible;
                    RemoveDoNotArchiveButton.IsEnabled = true;
                }
                else if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged)
                {
                    DoNotArchiveButton.IsEnabled = false;
                }
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ARCHIVEPLAYER);
                ArchiveButton.IsEnabled = function != null ? (notArchived ? false: true) : false;

                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_DONOTARCHIVE);              
                DoNotArchiveButton.IsEnabled = function != null ? (archived || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) ||
                    ClientManager.objPlayerSearch.IsPlayerMerged ? false : true) : false;
                ClientManager.logEvent(LogLevel.INFO, PopupLogEventMsg);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, PopupLoadError + ex.ToString());
            }
        }


        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, UserControlUnloadLogEventMsg);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, UserControlLoadError + ex.Message);
            }
        }

    }
}

