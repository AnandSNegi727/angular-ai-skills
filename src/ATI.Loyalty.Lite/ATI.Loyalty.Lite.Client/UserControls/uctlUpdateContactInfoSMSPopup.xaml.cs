using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Business;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlUpdateContactInfoSMSPopup.xaml
    /// </summary>
    public partial class uctlUpdateContactInfoSMSPopup : UserControl
    {
        ClientManager clientManager = new ClientManager();
        static ContactSMS _sms = new ContactSMS();
        private static string Action;
        public uctlUpdateContactInfoSMSPopup()
        {
            InitializeComponent();
            bindSMS();
            bindStatus();
            if (Action == "Add")
            {
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-SMS";
            }
            else
            {
                SMSTypeComboBox.SelectedValue = _sms.SmsTypeID;
                txtSMSNumber.Text = _sms.Number;
                StatusComboBox.SelectedValue = Convert.ToString(Convert.ToInt16(_sms.ContactStatusTypeID));
                chkOptin.IsChecked = _sms.OptIn;
                chkPreferred.IsChecked = _sms.Preferred;
                chkGlobalPreference.IsChecked = _sms.GlobalPreferences;
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-SMS";

            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoSMSPopup CloseButton_Click -->" + ex.Message);
            }
        }
        private void bindSMS()
        {
            var ds = clientManager.GetSMSTypeList();
            if (ds != null && ds.Count > 0)
            {
                SMSTypeComboBox.ItemsSource = ds;
                SMSTypeComboBox.DisplayMemberPath = "SmsTypeName";
                SMSTypeComboBox.SelectedValuePath = "SmsTypeID";
                SMSTypeComboBox.SelectedIndex = 0;
            }
        }
        private void bindStatus()
        {
            List<TelephoneStatus> lst = clientManager.GetContactTypeStatus().OrderBy(x => x.ID).ToList();
            if (lst.Count > 0)
            {
                lst.Insert(0, new TelephoneStatus { Description = "-- Select One --" });
                StatusComboBox.ItemsSource = lst;
                StatusComboBox.DisplayMemberPath = "Description";
                StatusComboBox.SelectedValuePath = "ID";
                if (Action == "Add")
                {
                    if (lst.Exists(X => X.Description == "None Provided"))
                        StatusComboBox.SelectedItem = lst.Where(X => X.Description == "None Provided").First();
                    else
                        StatusComboBox.SelectedIndex = 0;
                }
            }
        }
        public static void SetAction(string action,ContactSMS sms=null)
        {
            Action = action;
            _sms = sms;
        }
        private bool validate()
        {
            bool retVal=true;
            if (SMSTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("SMS Type Required");
                retVal = false;
            }
            else if (string.IsNullOrEmpty(txtSMSNumber.Text) && (StatusComboBox.SelectedValue.ToString() != "4"))
            {
                MessageBox.Show("SMS Number required");
                retVal = false;
            }
            else if ((!string.IsNullOrEmpty(txtSMSNumber.Text) || StatusComboBox.SelectedValue.ToString() != "4") && !Regex.IsMatch(txtSMSNumber.Text, @"^[0-9]{1,15}$"))
            {
                MessageBox.Show("Please Enter Valid SMS Number");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1 || StatusComboBox.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Status Required");
                retVal = false;
            }
            if (IsPreferredRequired(_sms.PlayerSMSID)
                && Action.Equals("Add",StringComparison.InvariantCultureIgnoreCase)
                && !Convert.ToBoolean(chkPreferred.IsChecked))
            {
                MessageBox.Show(GlobalConstants.PlayerPreferredRequired);
                retVal = false;
            }

            if (Convert.ToBoolean(chkGlobalPreference.IsChecked))
            {
                if (!Convert.ToBoolean(chkPreferred.IsChecked))
                {
                    MessageBox.Show("Preferred is required, if globalpreference is selected.");
                    retVal = false;
                }
            }

            if (Convert.ToString(StatusComboBox.SelectedValue).IsIn("4", "5") && (chkPreferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
            {
                var msg = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, StatusComboBox.Text);
                MessageBox.Show(msg);
                retVal = false;
            }

            var lstContactSMS = clientManager.getPlayerSMS(ClientManager.AccountDetails.PlayerId).ToList();

            if ((Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                    && !chkPreferred.IsChecked.GetValueOrDefault(false)
                    && IsPreferredRequired(_sms.PlayerSMSID))
                || (Action.Equals("Add", StringComparison.InvariantCultureIgnoreCase)
                                    && !Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !lstContactSMS.Any(x => x.Preferred)))
            {
                MessageBox.Show("1 preferred SMS is required.");
                retVal = false;
            }

            bool res = ValidateType(ClientManager.AccountDetails.PlayerId, _sms.PlayerSMSID, SMSTypeComboBox.Text);
            if (!res)
            {
                MessageBox.Show("SMS Type cannot be duplicate.");
                retVal = false;
            }
            
            return retVal;
        }
        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == "Add")
                _sms = new ContactSMS();
            _sms.PlayerID = ClientManager.AccountDetails.PlayerId;
            _sms.SmsTypeID = Convert.ToInt64(SMSTypeComboBox.SelectedValue);
            _sms.Number = txtSMSNumber.Text;
            _sms.Status = true;
            _sms.ContactStatusTypeID = Convert.ToInt64(Convert.ToInt16(StatusComboBox.SelectedValue));
            _sms.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _sms.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _sms.GlobalPreferences = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _sms.BadSMS = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            if (validate())
            {
                if (Action == "Add")
                {
                    //_sms.Preferred = _sms.OptIn = true;
                    _sms.CreatedBy = split[0].ToString();
                    _sms.CreatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.InsertContactInfoSMS(_sms);
                }
                else
                {
                    _sms.UpdatedBy = split[0].ToString();
                    _sms.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.UpdateContactInfoSMS(_sms);
                    List<string> cacheKeys = new List<string>() { ClientManager.AccountDetails.UniversalId.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo };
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
                        objErr.LogType = "UpdateContactInfoSMSPopup";
                        objErr.SourceType = "LoyaltyLiteClient";
                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
                uctlManagePlayerContactInformation.ManageSetAction("SMStxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
           
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uctlManagePlayerContactInformation.ManageSetAction("SMStxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoSMSPopup Cancelbutton_Click -->" + ex.Message);
            }
        }

        private bool ValidateType(long playerID, long playerSmsID, string smsType)
        {
            bool result = false;

            List<ContactSMS> lstPlayerAddressCI = clientManager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);
            if (playerSmsID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.PlayerSMSID == playerSmsID && x.Type == smsType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == smsType).Count() < 1;
                }
            }
            return result;
        }

        private void StatusComboBox_DropDownClosed(object sender, EventArgs e)
        {
            if (StatusComboBox.SelectedItem != null)
            {
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 4)
                {
                    ResetAll();
                }
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 5)
                {
                    chkOptin.IsChecked = false;
                    chkPreferred.IsChecked = false;
                    chkGlobalPreference.IsChecked = false;
                }
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void txtSMSNumber_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSMSNumber.Text))
            {
                Label lbl = new Label();
                if (!FormValidator.IsValidLong(txtSMSNumber.Text, lbl, "SMS Number"))
                {
                    switch (Convert.ToInt64(StatusComboBox.SelectedValue))
                    {
                        case 2:
                            {
                                StatusComboBox.SelectedValue = 2;
                            }
                            break;
                        case 4:
                            {
                                StatusComboBox.SelectedValue = 0;
                            }
                            break;
                        case 5:
                            {
                                StatusComboBox.SelectedValue = 5;
                            }
                            break;
                    }
                }
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }


        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerSmsId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerSmsId)
        {
            bool result = true;
            List<ContactSMS> lstContactSMS = clientManager.getPlayerSMS(ClientManager.AccountDetails.PlayerId).Where(x => x.Preferred).ToList();
            if (lstContactSMS != null && lstContactSMS.Count > 0 && lstContactSMS[0].PlayerSMSID != playerSmsId)
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        private void ResetAll()
        {
            chkOptin.IsChecked = false;
            chkPreferred.IsChecked = false;
            txtSMSNumber.Text = string.Empty;
            chkGlobalPreference.IsChecked = false;
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void chkPreferred_Click(object sender, RoutedEventArgs e)
        {
            if (!chkOptin.IsChecked.GetValueOrDefault(false) && !chkPreferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 0;
            }
            else if (chkOptin.IsChecked.GetValueOrDefault(false) || chkPreferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 2;
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }
    }
}
