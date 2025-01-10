using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Business;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    public partial class UctlPlayerHosts : UserControl
    {
        #region Private Variables
        private ClientManager clientManager = null;
        private const string SAVEDMESSAGE = "Record updated successfully";
        private const string FAILUREDMESSAGE = "Host not updated. Please try again";
        #endregion

        #region Constructor
        public UctlPlayerHosts()
        {
            InitializeComponent();
            clientManager = new ClientManager();

            DialogTitleLabel.Text = string.Format("Host for {0} {1} - {2}",
              ClientManager.objPlayerSearch.FirstName, ClientManager.objPlayerSearch.LastName, ClientManager.objPlayerSearch.UniversalPlayerId);
        }

        #endregion

        #region Control and Form events
        private void OnHyperlinkClick(object sender, RoutedEventArgs e)
        {
            var rowData = ((Hyperlink)e.OriginalSource).DataContext as PlayerHost;

            App.HostId = rowData.HostId;

            this.Width = Double.NaN;
            this.Height = Double.NaN;

            Show_UserControl(UIHelper.PLAYERHOSTDETAIL);
        }

        private void Show_UserControl(string UserControl)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent((Grid)ModalPopUpHolderInner, UserControl);

                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerHosts Show_UserControl");
            }

        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
                ClientManager.ConfirmStatus = true;
                ClientManager.confirm();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerHosts CloseButton_Click :: " + ex.Message);
            }
        }
        private void UctlPlayerHosts_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindHostsByPlayerId(true, false);
                this.Height = 450;
                this.Width = 500;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerHosts UctlPlayerHosts_OnLoaded :: " + ex.Message);
            }

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Hidden;
        }

        private void btnPlayerHostsUsersLocation_Click(object sender, RoutedEventArgs e)
        {
            BindHostsByPlayerId(true, false);
        }

        private void btnPlayerHostsAll_Click(object sender, RoutedEventArgs e)
        {
            BindHostsByPlayerId(true, true);
        }

        private void btnSavePrimary_Click(object sender, RoutedEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
            {
                BindHostsByPlayerId(true, true);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.AssignPrimaryHost, this.Parent) || UIHelper.ValidatePlayerRestriction(Restrictions.AssignHost, this.Parent))
            {
                return;
            }
            else
            {
                var checkedList = ((List<PlayerHost>)PlayerHostXamGrid.ItemsSource).Where(x => x.IsPrimary == true && x.CurrentStatus == false).ToList();
                if (checkedList.Count > 0)
                {
                    IClientManagerWrapper configWrapper = new ClientManagerWrapper();
                    long result = configWrapper.PlayerHostDetailPrimaryUpdate(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.LogedInUser, ClientManager.PropertyID, checkedList);
                    if (result > 0)
                    {
                        BindHostsByPlayerId(true, true);
                        lblSaveMessage.Content = GlobalConstants.SuccessMessage;
                        List<string> cacheKeys = new List<string>() { ClientManager.objPlayerSearch.UniversalPlayerId.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo };
                        try
                        {
                            AtiBackendApiHelper.AccessApi(ClientManager.LoggedInUserId).InvalidateCache(cacheKeys, ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo);
                        }
                        catch (Exception ex)
                        {
                            ErrorLogInfo objErr = new ErrorLogInfo();
                            objErr.Active = true;
                            objErr.LogDate = DateTime.Now;
                            objErr.LogMessage = ex.Message;
                            objErr.LogType = "PlayerPrimaryHostUpdate";
                            objErr.SourceType = "LoyaltyLiteClient";
                            ATILoyaltyLiteDataAccess.LogError(objErr);
                        }
                    }
                    else
                    {
                        lblSaveMessage.Content = GlobalConstants.PrimaryHostFailureMessage;
                    }
                }
                else
                {
                    lblSaveMessage.Content = GlobalConstants.SuccessMessage; ;
                }
            }
        }
        private void btnResetPrimary_Click(object sender, RoutedEventArgs e)
        {
            BindHostsByPlayerId(true, true);
        }

        #endregion

        #region Private Methods
        private void BindHostsByPlayerId(bool IsRebind, bool IsAllHost)
        {
            if(IsRebind)
            {
                IClientManagerWrapper configWrapper = new ClientManagerWrapper();
                App.PlayersHostCollection = configWrapper.GetPlayerHostsByPlayerId(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                App.PlayersHostUserLocationCollection = App.PlayersHostCollection.Where(x => x.HostPropertyId == ClientManager.PropertyID).ToList();
            }
            UpdatePlayerHostGroupByLocation();
            if (App.PlayersHostUserLocationCollection.Count > 0 && !IsAllHost)
            {
                BindPropertyHosts();
            }
            else
            {
                BindAllHosts();
            }
            BindPrimaryHostGrid();
        }

        private void UpdatePlayerHostGroupByLocation()
        {
            App.PlayersHostCollection = App.PlayersHostCollection
                    .GroupBy(x => new
                    {
                        x.HostId,
                        x.HostFirstName,
                        x.HostType,
                        x.HostTypeId,
                        x.IsPrimary,
                        x.CurrentStatus,
                    })
                    .Select(ph => new PlayerHost()
                    {
                        HostId = ph.Key.HostId,
                        HostFirstName = ph.Key.HostFirstName,
                        HostType = ph.Key.HostType,
                        HostTypeId = ph.Key.HostTypeId,
                        IsPrimary = ph.Key.IsPrimary,
                        CurrentStatus = ph.Key.CurrentStatus,
                        HostLocation = string.Join(", ", ph.Select(z => z.HostLocation))
                    }).ToList();
        }
        private void BindPropertyHosts()
        {
            PlayerHostXamGrid.ItemsSource = App.PlayersHostUserLocationCollection;
            btnPlayerHostsUsersLocation.Foreground = Brushes.Red;
            btnPlayerHostsAll.Foreground = Brushes.White;

            PlayerHostXamGrid.Columns[3].Visibility = Visibility.Hidden;
            PlayerHostXamGrid.Columns[0].Width = 165;
            PlayerHostXamGrid.Columns[1].Width = 110;
            PlayerHostXamGrid.Columns[2].Width = 200;
            StackPrimaryHostAction.Visibility = Visibility.Hidden;
            lblSaveMessage.Content = "";
        }
        private void BindAllHosts()
        {
            btnPlayerHostsUsersLocation.Foreground = Brushes.White;
            btnPlayerHostsAll.Foreground = Brushes.Red;
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ASSIGNPRIMARYHOST");
            if (function != null)
            {
                btnSavePrimary.IsEnabled = true;
                btnResetPrimary.IsEnabled = true;
                btnSavePrimary.Foreground = Brushes.White;
                btnResetPrimary.Foreground = Brushes.White;
                App.PlayersHostCollection.ForEach(x => x.IsEnabled = true);
            }
            PlayerHostXamGrid.ItemsSource = App.PlayersHostCollection.Count > 0 ? App.PlayersHostCollection : new List<PlayerHost>();
            PlayerHostXamGrid.Columns[3].Visibility = Visibility.Visible;
            PlayerHostXamGrid.Columns[0].Width = 135;
            PlayerHostXamGrid.Columns[1].Width = 100;
            PlayerHostXamGrid.Columns[2].Width = 160;
            PlayerHostXamGrid.Columns[3].Width = 80;

            StackPrimaryHostAction.Visibility = Visibility.Visible;
            lblSaveMessage.Content = "";
            
        }
        private void BindPrimaryHostGrid()
        {
            if (App.PlayersHostCollection.Count > 0)
            {
                App.PlayersPrimaryHostCollection = App.PlayersHostCollection.Where(x => x.IsPrimary == true).ToList();
                if (App.PlayersPrimaryHostCollection.Count > 0)
                {
                    StackPlayerPrimaryHostXamGrid.Visibility = Visibility.Visible;
                    PlayerPrimaryHostXamGrid.ItemsSource = App.PlayersPrimaryHostCollection;
                    StackPlayerHostXamGrid.Margin = new Thickness(0, 150, 0, 0);
                }
                else
                {
                    StackPlayerPrimaryHostXamGrid.Visibility = Visibility.Hidden;
                    StackPlayerHostXamGrid.Margin = new Thickness(0, 0, 0, 0);

                }
            }
            
        }
        #endregion


    }
}