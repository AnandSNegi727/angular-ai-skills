using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.Enum;
using ATI.Loyalty.Common.Shared.Enum;
using dataAccess = ATI.Loyalty.Lite.Business.ATILoyaltyLiteDataAccess;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    public delegate bool LinkPlayerdel(LinkInfo objLinkinfo, ATI.Loyalty.Lite.Client.Manager.ClientManager.OverRideType overRideType);
    public delegate List<PlayerSearch> PlayerSearchListdel(PlayerInfo Player);
    public delegate PlayerInf PlayerInfdel(string universalplayerid);
    /// <summary>
    /// Interaction logic for uctlLinkPlayer.xaml
    /// </summary>
    public partial class uctlLinkPlayer : UserControl
    {
        PlayerInfo Player = new PlayerInfo();
        PlayerInf PlayerInfo = new PlayerInf();
        List<PlayerSearch> PlayerSearchList = new List<PlayerSearch>();
        PlayerSearch objPlayerSearch = new PlayerSearch();
        ClientManager clientManager = new ClientManager();


        public uctlLinkPlayer()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool flag = true;
                long linkTypeId = Convert.ToInt64(LinkTypeComboBox.SelectedValue);
                if (ClientManager.AccountDetails.PlayerId != Convert.ToInt64(objPlayerSearch.PlayerId))
                {
                    if (UIHelper.ValidatePlayerRestriction(Restrictions.LinkUnlinkAccounts, objPlayerSearch.UniversalPlayerId, this.Parent))
                    {
                        flag = false;
                        return;
                    }

                    List<string> lstLinkRule = clientManager.VerifyPlayerLinking(ClientManager.AccountDetails.PlayerId, Convert.ToInt64(objPlayerSearch.PlayerId), linkTypeId);

                    if (lstLinkRule != null && linkTypeId != 0 && LinkTypeComboBox.SelectedValue != null)
                    {
                        if (Convert.ToBoolean(lstLinkRule.Count == 0))
                        {
                            if (EnterPlayerIdToLinkTextBox.Text == null || EnterPlayerIdToLinkTextBox.Text == "" )
                            {
                                EnterPlayerIdToLinkTextBox.Background = Brushes.Blue;
                                flag = false;
                            }
                            if (flag)
                            {
                                ClientManager.ConfirmUpdateMessage = "Link " + (ClientManager.AccountDetails.FirstName == null ? string.Empty : ClientManager.AccountDetails.FirstName).Trim() + " " +
                                (ClientManager.AccountDetails.MiddleName == null ? string.Empty : ClientManager.AccountDetails.MiddleName).Trim() + " " +
                                (ClientManager.AccountDetails.LastName == null ? string.Empty : ClientManager.AccountDetails.LastName).Trim() + " to " +
                                (objPlayerSearch.FirstName == null ? string.Empty : objPlayerSearch.FirstName).Trim() + " " +
                                (objPlayerSearch.MiddleName == null ? string.Empty : objPlayerSearch.MiddleName).Trim() + " " +
                                (objPlayerSearch.LastName == null ? string.Empty : objPlayerSearch.LastName).Trim();
                                ConfirmBox.Visibility = Visibility.Visible;
                            }
                        }
                        else
                        {
                            App.getMessage("PlyLkdFail");
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.AccountDetails.PlayerId + " Linking to " + objPlayerSearch.PlayerId + "Failed.");
                        }
                    }
                }
                else
                {
                    ClearControls();
                    App.getMessage("PLLnkSelf");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);


                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer YesButton_Click -->" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer CancelButton_Click -->" + ex.Message);
            }
        }

        private void LookupButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GetDetailsOfLinkingPlayer();

                if (PlayerSearchList.Count > 0)
                {
                    objPlayerSearch = PlayerSearchList.First();
                    PlayerNameTextBox.Text = PlayerInfo.Title.Trim() + " "+ objPlayerSearch.LastName.Trim()+", " + objPlayerSearch.FirstName.Trim();
                    PlayerStatusTextBox.Text = objPlayerSearch.TierName;
                }
                else
                {
                    PlayerNameTextBox.Clear();
                    PlayerStatusTextBox.Clear();
                    App.getMessage("PlyrNotFnd");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer LookupButton_Click -->" + ex.Message);
            }
        }
        private void ClearControls()
        {
            EnterPlayerIdToLinkTextBox.Clear();
            PlayerNameTextBox.Clear();
            PlayerStatusTextBox.Clear();
            BindLinkTypeComboBox();
        }
        private void BindLinkTypeComboBox()
        {
            LinkTypeComboBox.ItemsSource = App.LinkTypeList;
            LinkTypeComboBox.DisplayMemberPath = "Name";
            LinkTypeComboBox.SelectedValuePath = "ID";
            LinkTypeComboBox.SelectedItem = App.LinkTypeList.FirstOrDefault(x => x.Name != null);
        }
        private void GetDetailsOfLinkingPlayer()
        {
            try
            {
                Player.UniversalPlayerId = EnterPlayerIdToLinkTextBox.Text;
                string externalPlayerID = string.Empty;
                if (!string.IsNullOrEmpty(Player.UniversalPlayerId))
                    Player.UniversalPlayerId = StringModifier.AdjustUniversalPlayerIdLength(Player.UniversalPlayerId, out externalPlayerID);

                PlayerSearchList = clientManager.searchPlayer(Player);
                PlayerInfo = clientManager.GetPlayerName(Player.UniversalPlayerId);
                PlayerSearchListdel objPlayerSearchListdel = new PlayerSearchListdel(clientManager.searchPlayer);
                IAsyncResult AsyncPlayerSearchListdelResult = objPlayerSearchListdel.BeginInvoke(Player, null, null);
                PlayerInfdel objPlayerInfdel = new PlayerInfdel(clientManager.GetPlayerName);
                IAsyncResult AsyncPlayerInfdelResult = objPlayerInfdel.BeginInvoke(Player.UniversalPlayerId, null, null);
                PlayerSearchList = objPlayerSearchListdel.EndInvoke(AsyncPlayerInfdelResult);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer GetDetailsOfLinkingPlayer -->" + ex.Message);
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
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindLinkTypeComboBox();
                ClientManager.logEvent(LogLevel.INFO, "uctlLinkPlayer.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer UserControl_Loaded -->" + ex.Message);
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.Linkplayer;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                GetDetailsOfLinkingPlayer();
                if (PlayerSearchList.Count > 0)
                {
                    bool flag = true;
                    string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                    string[] split = cookie.Split(new Char[] { ',' });
                    LinkInfo objLinkinfo = new LinkInfo();
                    objLinkinfo.PlayerId = ClientManager.AccountDetails.PlayerId;
                    objLinkinfo.LinkedPlayerID = Convert.ToInt64(objPlayerSearch.PlayerId);
                    objLinkinfo.Active = true;
                    objLinkinfo.CreatedBy = split[0].ToString();
                    if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                        objLinkinfo.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);

                    objLinkinfo.Comment = ClientManager.ValidateComments;
                    objLinkinfo.LoggedInUser = ClientManager.LogedInUser;
                    objLinkinfo.PropertyID = ClientManager.PropertyID;
                    objLinkinfo.PasswordEntered = ClientManager.ValidatePasswordEntered;
                    objLinkinfo.LinkTypeID = Convert.ToInt64(LinkTypeComboBox.SelectedValue);
                    objLinkinfo.Source = ClientManager.Source;
                    objLinkinfo.AuthorizerID = ClientManager.OverRideType.Linkplayer.ToString();
                    objLinkinfo.TransactionDate = DateTime.Now;
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    if (objLinkinfo.LinkedPlayerID == objLinkinfo.PlayerId)
                    {
                        App.getMessage("SamePlySld");
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    }
                    else
                    {
                        foreach (LinkPlayerinfo objLinkPlayerinfo in ClientManager.AccountDetails.Linkplayers)
                        {
                            string[] Id = objLinkPlayerinfo.PlayerId.ToString().Split(new Char[] { ',' });
                            if (Id[0] == objLinkinfo.LinkedPlayerID.ToString())
                                flag = false;
                        }
                        if (flag)
                        {
                            DataSet dsPlayersToForward = clientManager.AdjustPlayerLinking(objLinkinfo, ClientManager.OverRideType.Linkplayer);
                            if (dsPlayersToForward != null && dsPlayersToForward.Tables.Count > 0)
                            {
                                long transactionid = Convert.ToInt64(dsPlayersToForward.Tables[0].Rows[0][0]);
                                if (transactionid > 0)
                                {
                                    if (dsPlayersToForward.Tables[1] != null && dsPlayersToForward.Tables[1].Rows.Count > 0)
                                    {
                                        DataSet dsNew = new DataSet();
                                        dsNew.Tables.Add(dsPlayersToForward.Tables[1].Copy());
                                        clientManager.PublishMessageToOutbound(dsNew);
                                    }
                                    if (ClientManager.objPlayerSearch.HasDAPPlan)
                                        clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", false, "LoyaltyLite_AdjustBucketValue");
                                    UIHelper.RemoveComponent(this.Parent);
                                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                                    ClientManager.logEvent(LogLevel.INFO, "Player linking from " + objLinkinfo.PlayerId + " to " + objLinkinfo.LinkedPlayerID + " successful");
                                }
                                else
                                {
                                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                                    App.getMessage("SaveFail");
                                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                    ClientManager.logEvent(LogLevel.WARN, "Player linking from " + objLinkinfo.PlayerId + " to " + objLinkinfo.LinkedPlayerID + " unsuccessful");
                                }

                            }
                            else
                            {
                                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                                App.getMessage("SaveFail");
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                ClientManager.logEvent(LogLevel.WARN, "Player linking from " + objLinkinfo.PlayerId + " to " + objLinkinfo.LinkedPlayerID + " unsuccessful");
                            }
                        }
                        else
                        {
                            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                            App.getMessage("PlyAldyLkd");
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            ClientManager.logEvent(LogLevel.WARN, "Player " + objLinkinfo.LinkedPlayerID + " already to " + objLinkinfo.PlayerId);
                        }
                    }
                }
                else
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    PlayerNameTextBox.Clear();
                    PlayerStatusTextBox.Clear();
                    App.getMessage("PlyrNotFnd");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);

                }
            }
            catch
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlLinkPlayer.xaml");
            }
        }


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
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer ConfirmBox_IsVisibleChanged -->" + ex.Message);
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
        private void EnterPlayerIdToLinkTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                EnterPlayerIdToLinkTextBox.Background = Brushes.White;
                EnterPlayerIdToLinkTextBox.Foreground = Brushes.Black;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer EnterPlayerIdToLinkTextBox_TextChanged -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlLinkPlayer.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void LinkTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                LinkTypeComboBox.Background = Brushes.White;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer LinkTypeComboBox_SelectionChanged -->" + ex.Message);
            }

        }
    }
}
