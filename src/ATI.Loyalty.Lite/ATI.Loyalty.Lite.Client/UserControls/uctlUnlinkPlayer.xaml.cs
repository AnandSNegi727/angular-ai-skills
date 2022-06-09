using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.Enum;
using dataAccess = ATI.Loyalty.Lite.Business.ATILoyaltyLiteDataAccess;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    public delegate bool UnLinkPlayerdel(LinkInfo objLinkinfo, ATI.Loyalty.Lite.Client.Manager.ClientManager.OverRideType overRideType);
    /// <summary>
    /// Interaction logic for uctlUnlinkPlayer.xaml
    /// </summary>
    public partial class uctlUnlinkPlayer : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlUnlinkPlayer()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool flag = true;
                if (SelectLinkedplayerComboBox.SelectedIndex == -1)
                {
                    SelectLinkedplayerComboBox.Background = Brushes.Blue;
                    flag = false;
                }
                //if (ReasonCodeComboBox.SelectedIndex == -1)
                //{
                //    ReasonCodeComboBox.Background = Brushes.Blue;
                //    flag = false;

                //}
                if (flag)
                {

                    ClientManager.ConfirmUpdateMessage = "UnLink " + SelectLinkedplayerComboBox.Text + " from " + ClientManager.AccountDetails.PlayerName;
                    //ClientManager.ConfirmReasonCode = ReasonCodeComboBox.Text;
                    ConfirmBox.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer YesButton_Click -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer CancelButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                AccountDetailsInfo objAccountDetailsInfo = clientManager.getAccountDetails(ClientManager.objPlayerSearch.PlayerId, ClientManager.objPlayerSearch.UniversalPlayerId);
                //ReasonCodeComboBox.ItemsSource = App.ReasonCodeLinkList;
                //ReasonCodeComboBox.DisplayMemberPath = "ReasonDesc";
                //ReasonCodeComboBox.SelectedValuePath = "ReasoncodeID";
                
                SelectLinkedplayerComboBox.ItemsSource = objAccountDetailsInfo.Linkplayers;
                SelectLinkedplayerComboBox.DisplayMemberPath = "FullName";
                SelectLinkedplayerComboBox.SelectedValuePath = "PlayerId";
                SelectLinkedplayerComboBox.SelectedIndex = 0;
                ClientManager.logEvent(LogLevel.INFO, "uctlUnlinkPlayer.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer UserControl_Loaded -->" + ex.Message);
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.Unlinkplayer;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                LinkInfo objLinkinfo = new LinkInfo();
                objLinkinfo.PlayerId = ClientManager.AccountDetails.PlayerId;
                string[] Id = SelectLinkedplayerComboBox.SelectedValue.ToString().Split(new Char[] { ',' });
                objLinkinfo.LinkedPlayerID = Convert.ToInt64(Id[0].Trim());
                objLinkinfo.CreatedBy = split[0].ToString();
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                    objLinkinfo.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);
                objLinkinfo.Comment = ClientManager.ValidateComments;
                objLinkinfo.PropertyID = ClientManager.PropertyID;
                objLinkinfo.LoggedInUser = ClientManager.LogedInUser;
                objLinkinfo.PasswordEntered = ClientManager.ValidatePasswordEntered;
                objLinkinfo.Source = ClientManager.Source;
                objLinkinfo.AuthorizerID = ClientManager.OverRideType.Unlinkplayer.ToString();
                objLinkinfo.TransactionDate = DateTime.Now;
                AuthorizationBox.Visibility = Visibility.Hidden;

                DataSet dsPlayersToForward = clientManager.AdjustPlayerLinking(objLinkinfo, ClientManager.OverRideType.Linkplayer);
                var bucketInfo = ClientManager.BucketInfoCollection;
                int pointBucketId = bucketInfo.SingleOrDefault(x => x.IsTierPoints).ID;
                //This need to be removed in future version if required
                clientManager.ProcessTierEvaluation(objLinkinfo.LinkedPlayerID, objLinkinfo.PropertyID, pointBucketId, true);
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
                        ClientManager.logEvent(LogLevel.WARN, "Player " + objLinkinfo.LinkedPlayerID + " unlinking successful");
                    }
                    else
                    {
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        App.getMessage("SaveFail");
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        ClientManager.logEvent(LogLevel.WARN, "Player " + objLinkinfo.LinkedPlayerID + " unlinking unsuccessful");
                    }
                }
                else
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    App.getMessage("SaveFail");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, "Player " + objLinkinfo.LinkedPlayerID + " unlinking unsuccessful");
                }
            }
            catch
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlUnlinkPlayer.xaml");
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer Completed -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer ConfirmBox_IsVisibleChanged -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void SelectLinkedplayerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                SelectLinkedplayerComboBox.Background = Brushes.White;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer SelectLinkedplayerComboBox_SelectionChanged -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlUnlinkPlayer.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUnlinkPlayer UserControl_Unloaded -->" + ex.Message);
            }
        }
    }
}
