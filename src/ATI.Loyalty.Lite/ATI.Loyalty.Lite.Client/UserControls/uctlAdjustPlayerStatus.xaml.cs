using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System.Reflection;
using System.Data;
using System.Windows.Input;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    public delegate bool AdjustPlayerStatusdel(StatusInfo objstatus);
    /// <summary>
    /// Interaction logic for UctlAdjustPlayerStatus.xaml
    /// </summary>
    public partial class UctlAdjustPlayerStatus : UserControl
    {

        ClientManager clientManager = new ClientManager();
        StatusInfo objstatus = new StatusInfo();

        /// <summary>
        /// Initializes a new instance of the <see cref="UctlAdjustPlayerStatus"/> class.
        /// </summary>
        public UctlAdjustPlayerStatus()
        {
            InitializeComponent();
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
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the YesButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool flag = true;
                if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
                || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId)
                || ClientManager.objPlayerSearch.IsPlayerMerged
                || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                {                    
                    flag = false;
                    App.getMessage("DAPPlDeny");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                if (ToStatusComboBox.SelectedIndex == -1)
                {
                    ToStatusComboBox.Background = Brushes.Blue;
                    flag = false;
                }

                if (LockTypeComboBox.SelectedIndex == -1)
                {
                    LockTypeComboBox.Background = Brushes.Blue;
                    flag = false;
                }
                else if ((long)LockTypeComboBox.SelectedValue != 1)
                {
                    if (LockUntilDateEditor.Text == "" || LockUntilDateEditor.Text == null)
                    {
                        LockUntilDateEditor.Background = Brushes.Blue;
                        LockUntilDateEditor.Foreground = Brushes.White;
                        flag = false;
                    }
                    if (Convert.ToDateTime(LockUntilDateEditor.Text) < DateTime.Now || Convert.ToDateTime(LockUntilDateEditor.Text).Year > (DateTime.Now.Year + 50))
                    {
                        LockUntilDateEditor.Background = Brushes.Blue;
                        LockUntilDateEditor.Foreground = Brushes.White;
                        flag = false;
                    }
                }
                if (flag)
                {
                    ClientManager.ConfirmUpdateMessage = "Change Tier From " + FromStatusComboBox.Text + " to " + ToStatusComboBox.Text;
                    ConfirmBox.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus YesButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the CancelButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus CancelButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                FromStatusComboBox.ItemsSource = App.TierInfoList;
                FromStatusComboBox.DisplayMemberPath = "TierName";
                FromStatusComboBox.SelectedValuePath = "TierId";
                ToStatusComboBox.ItemsSource = ClientManager.AdGroupAvailableTierInfoList.OrderBy(o=> o.TierName);
                ToStatusComboBox.DisplayMemberPath = "TierName";
                ToStatusComboBox.SelectedValuePath = "TierId";
                LockTypeComboBox.ItemsSource = App.LockTypeInfoList;
                LockTypeComboBox.DisplayMemberPath = "TierLockType";
                LockTypeComboBox.SelectedValuePath = "TierLockTypeID";
                FromStatusComboBox.Text = ClientManager.AccountDetails.CurrentTier;
                ClientManager.logEvent(LogLevel.INFO, "UctlAdjustPlayerStatus.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus UserControl_Loaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.Adjustplayertier;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Authorizations the box user confirmed.
        /// </summary>
        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                objstatus.ExpireDate = null;
                objstatus.CreatedBy = split[0].ToString();
                objstatus.UpdatedBy = split[0].ToString();
                if (Convert.ToInt32(LockTypeComboBox.SelectedValue) != -1)
                {
                    objstatus.TierLockTypeId = Convert.ToInt32(LockTypeComboBox.SelectedValue);
                }

                objstatus.UnivPlayerID = ClientManager.objPlayerSearch.UniversalPlayerId.ToString();
                if (Convert.ToInt32(LockTypeComboBox.SelectedValue) != 1)
                {
                    objstatus.GiftExpireDate = Convert.ToDateTime(LockUntilDateEditor.Text);
                    objstatus.ExpireDate = Convert.ToDateTime(LockUntilDateEditor.Text);
                }
                else
                {
                    DateTime SDate;
                    DateTime.TryParse("12/31/2100", out SDate);
                    objstatus.GiftExpireDate = SDate;
                }
                objstatus.TierGiftUser = split[0].ToString();


                var property = App.PropertyInfoList.FirstOrDefault(s => s.PropertyId == ClientManager.PropertyID);
                objstatus.PropertyCode = property == null ? string.Empty : property.CorpProp;

                objstatus.TierID = Convert.ToInt64(ToStatusComboBox.SelectedValue);
                objstatus.OriginalValue = Convert.ToInt64(FromStatusComboBox.SelectedValue);
                objstatus.NewValue = Convert.ToInt64(ToStatusComboBox.SelectedValue);
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                {
                    objstatus.TierReasonId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);
                    objstatus.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);
                }
                objstatus.Comment = ClientManager.ValidateComments;
                objstatus.PlayerId = ClientManager.AccountDetails.PlayerId;
                objstatus.AdjustmentReason = ClientManager.ConfirmReasonCode;
                objstatus.LoggedInUser = ClientManager.LogedInUser;
                objstatus.PropertyId = ClientManager.PropertyID;
                objstatus.PasswordEntered = ClientManager.ValidatePasswordEntered;
                objstatus.Source = ClientManager.Source;
                objstatus.UserID = ClientManager.LogedInUser;
                objstatus.AuthorizerID = ClientManager.LogedInUser;
                objstatus.TransactionDate = DateTime.Now;              
                AuthorizationBox.Visibility = Visibility.Hidden;
                DataSet dsPlayersToForward = clientManager.adjustPlayerStatus(objstatus);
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
                        ClientManager.logEvent(LogLevel.INFO, "Player Tier adjusted for " + objstatus.UnivPlayerID);                       
                    }
                    else
                    {
                        App.getMessage("SaveFail");
                        if (ClientManager.objPlayerSearch.HasDAPPlan)
                            clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        ClientManager.logEvent(LogLevel.WARN, "Player Tier not adjusted for " + objstatus.UnivPlayerID);
                    }
                }
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
            catch
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                if (ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function uctlAdjustPlayerStatus.xaml");
            }
        }

        /// <summary>
        /// Completeds the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        private void Completed(IAsyncResult result)
        {
            try
            {
                ClientManager.Insertcompleted();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus Completed -->" + ex.Message);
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
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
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
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the ToStatusComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void ToStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ToStatusComboBox.Background = Brushes.White;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus ToStatusComboBox_SelectionChanged -->" + ex.Message);
            }
        }
        /// <summary>
        /// Handles the TextChanged event of the LockUntilDateEditor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedPropertyChangedEventArgs{System.String}"/> instance containing the event data.</param>
        private void LockUntilDateEditor_TextChanged(object sender, RoutedPropertyChangedEventArgs<string> e)
        {
            try
            {
                LockUntilDateEditor.Background = Brushes.White;
                LockUntilDateEditor.Foreground = Brushes.Black;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus LockUntilDateEditor_TextChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the LockTypeComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void LockTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                LockTypeComboBox.Background = Brushes.White;
                if ((long)LockTypeComboBox.SelectedValue == 1)
                {
                    LockUntilTextBlock.Visibility = Visibility.Hidden;
                    LockUntilDateEditor.Visibility = Visibility.Hidden;
                }
                else
                {
                    LockUntilTextBlock.Visibility = Visibility.Visible;
                    LockUntilDateEditor.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus LockTypeComboBox_SelectionChanged -->" + ex.Message);
            }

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
                ClientManager.logEvent(LogLevel.INFO, "UctlAdjustPlayerStatus.xaml Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlAdjustPlayerStatus UserControl_Unloaded -->" + ex.Message);
            }
        }


    }
}
