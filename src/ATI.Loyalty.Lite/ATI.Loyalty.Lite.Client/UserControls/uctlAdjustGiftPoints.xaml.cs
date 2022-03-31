using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.Manager;
using System.Reflection;
using HALo.SideCar.Entity;

namespace HALo.SideCar.Client.UserControls
{
    public delegate bool adjustGiftPointsdel(BucketInfo objCredits);
    /// <summary>
    /// Interaction logic for uctlAdjustGiftPoints.xaml
    /// </summary>
    public partial class uctlAdjustGiftPoints : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlAdjustGiftPoints()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool flag = true;
                if (!ClientManager.IsTextNumeric(GiftPointsAdjustmentTextBox.Text.Trim()))
                {
                    GiftPointsAdjustmentTextBox.Background = Brushes.Blue;
                    GiftPointsAdjustmentTextBox.Foreground = Brushes.White;
                    flag = false;

                    //message also shown for uctlAdjustStatusPoints and uctlAdjustMomentumDollars
                    string message = "Adjustment needs to meet following criteria:\n";
                    message += "1. Non-zero number in range from -9999999.99 to 9999999.99\n";
                    message += "2. Up to 2 digits after decimal point";
                    MessageBox.Show(message);
                }

                if (flag)
                {
                    decimal amount = Convert.ToDecimal(GiftPointsAdjustmentTextBox.Text.Trim());
                    ClientManager.ConfirmUpdateMessage = string.Format("Adjust {1} by {0:0.00}", Decimal.Parse(GiftPointsAdjustmentTextBox.Text.Trim()), App.DisplayGiftPoints.BucketName);
                    ConfirmBox.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints YesButton_Click -->" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.AdjustGiftPoints;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Authorization Box for User Confirmed
        /// </summary>
        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADJUSTPROPERTYSELECT");
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                BucketInfo objCredits = new BucketInfo();
                objCredits.CreatedBy = split[0].ToString();
                objCredits.TransactionTypeID = 12;
                objCredits.Amount = Convert.ToDecimal(GiftPointsAdjustmentTextBox.Text.Trim());
                objCredits.BucketID = clientManager.GetBucketIDByBucketTypename("HALo Gift Points");
                if (objCredits.Amount < 0)
                {
                    objCredits.ActionType = "W";
                }
                else
                {
                    objCredits.ActionType = "D";
                }
                objCredits.TransStation = "Oasis Loyalty Lite";
                objCredits.Amount = Math.Abs(objCredits.Amount.Value);
                objCredits.UpdatedBy = split[0] ;

              
                objCredits.PropertyID = function != null ? Convert.ToInt64(PropertyComboBox.SelectedValue) : ClientManager.PropertyID;

                objCredits.PlayerID = ClientManager.AccountDetails.PlayerId;
                objCredits.AdjustmentReason = ClientManager.ConfirmReasonCode;
                objCredits.LoggedInUser = ClientManager.LogedInUser;
                objCredits.ValidateComments = ClientManager.ValidateComments;
                objCredits.PasswordEntered = ClientManager.ValidatePasswordEntered;
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                    objCredits.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);
                AuthorizationBox.Visibility = Visibility.Hidden;

                adjustGiftPointsdel objadjustGiftPointsdel = new adjustGiftPointsdel(clientManager.adjustGiftPoints);
                IAsyncResult AsyncadjustGiftPointsdelResult = objadjustGiftPointsdel.BeginInvoke(objCredits, new AsyncCallback(Completed), null);
                bool b = objadjustGiftPointsdel.EndInvoke(AsyncadjustGiftPointsdelResult);
                if (!b)
                {
                    App.getMessage("SaveFail");
                    if(ClientManager.objPlayerSearch.HasDAPPlan)
                    {
                        clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                    }                  
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, "Choice credits not adjusted for " + objCredits.PlayerID);
                }
                else
                {
                    if (ClientManager.objPlayerSearch.HasDAPPlan)
                        clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", false, "LoyaltyLite_AdjustBucketValue");
                    UIHelper.RemoveComponent(this.Parent);
                    ClientManager.logEvent(LogLevel.INFO, "Choice credits adjusted for " + objCredits.PlayerID);
                }
            }
            catch
            {
                if (ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlAdjustGiftPoints.xaml");
            }
        }
        private void Completed(IAsyncResult result)
        {
            ClientManager.Insertcompleted();

        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = string.Format("Adjust {0}", App.DisplayGiftPoints.BucketName);
                CreditChoiceAdjLabel.Text = string.Format("{0} Adjustment", App.DisplayGiftPoints.BucketName);
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADJUSTPROPERTYSELECT");

                BindProperties();
                if (function != null)
                {
                    PropertyComboBox.IsEnabled = true;
                }

                ClientManager.logEvent(LogLevel.INFO, "uctlAdjustGiftPoints.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints ConfirmBox_IsVisibleChanged -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }


        private void GiftPointsAdjustmentTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                GiftPointsAdjustmentTextBox.Background = Brushes.White;
                GiftPointsAdjustmentTextBox.Foreground = Brushes.Black;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints GiftPointsAdjustmentTextBox_TextChanged -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlAdjustGiftPoints.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAdjustGiftPoints UserControl_Unloaded -->" + ex.Message);
            }
        }
        private void BindProperties()
        {
            var properties = App.AssignedProperty;
            PropertyComboBox.ItemsSource = properties.OrderBy(m => m.PropertyName);
            PropertyComboBox.DisplayMemberPath = "PropertyName";
            PropertyComboBox.SelectedValuePath = "PropertyID";
            PropertyComboBox.SelectedValue = ClientManager.PropertyID;
        }
    }
}
