using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Interaction logic for uctlUpdateContactInfoSocialPopup.xaml
    /// </summary>
    public partial class uctlUpdateContactInfoSocialPopup : UserControl
    {
        ClientManager clientManager = new ClientManager();
        static ContactSocial _social = new ContactSocial();
        private static string Action;
        public uctlUpdateContactInfoSocialPopup()
        {
            InitializeComponent();
            bindSocial();
            bindStatus();
            if (Action == "Add")
            {
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-SOCIAL";
            }
            else
            {
                SocialTypeComboBox.SelectedValue = _social.SocialTypeID;
                txtAccountName.Text = _social.AccountIdentifier;
                StatusComboBox.SelectedValue = Convert.ToString(Convert.ToInt16(_social.ContactStatusTypeID));
                chkOptin.IsChecked = _social.OptIn;
                chkPreferred.IsChecked = _social.Preferred;
                chkGlobalPreference.IsChecked = _social.GlobalPreferences;
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-SOCIAL";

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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoSocialPopup CloseButton_Click -->" + ex.Message);
            }
        }

        private void bindSocial()
        {
            var ds = clientManager.GetSocialTypeList();
            if (ds != null && ds.Count > 0)
            {
                SocialTypeComboBox.ItemsSource = ds;
                SocialTypeComboBox.DisplayMemberPath = "SocialTypeName";
                SocialTypeComboBox.SelectedValuePath = "SocialTypeID";
                SocialTypeComboBox.SelectedIndex = 0;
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

        public static void SetAction(string action, ContactSocial social = null)
        {
            Action = action;
            _social = social;

        }

        private bool Validate()
        {
            bool retVal = true;
            if (SocialTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Social Type required");
                retVal = false;
            }
            else if (txtAccountName.Text == String.Empty && !(StatusComboBox.SelectedValue.ToString() == "4"))
            {
                MessageBox.Show("Account Name Required");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1 || StatusComboBox.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Status required");
                retVal = false;
            }
            if (IsPreferredRequired(_social.PlayerSocialID)
                && Action.Equals("Add", StringComparison.InvariantCultureIgnoreCase)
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

            var lstPlayerSocial = clientManager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);

            if ((Convert.ToString(StatusComboBox.SelectedValue).IsIn("2") 
                    && !chkPreferred.IsChecked.GetValueOrDefault(false)
                    && IsPreferredRequired(_social.PlayerSocialID))
                || (Action.Equals("Add", StringComparison.InvariantCultureIgnoreCase)
                                    && !Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !lstPlayerSocial.Any(x => x.Preferred)))
            {
                MessageBox.Show("1 preferred social is required.");
                retVal = false;
            }

            bool res = ValidateType(ClientManager.AccountDetails.PlayerId, _social.PlayerSocialID, SocialTypeComboBox.Text);
            if (!res)
            {
                MessageBox.Show("Social Type cannot be duplicate.");
                retVal = false;
            }
            
            return retVal;
        }

        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == "Add")
                _social = new ContactSocial();
            _social.PlayerID = ClientManager.AccountDetails.PlayerId;
            _social.SocialTypeID = Convert.ToInt64(SocialTypeComboBox.SelectedValue);
            _social.AccountIdentifier = txtAccountName.Text;
            _social.Status = true;
            _social.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
            _social.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _social.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _social.GlobalPreferences = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _social.BadSocial = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);

            if (Validate())
            {
                if (Action == "Add")
                {
                    //_social.Preferred = _social.OptIn = true;
                    _social.CreatedBy = split[0].ToString();
                    _social.CreatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.InsertContactInfoSocial(_social);
                }
                else
                {
                    _social.UpdatedBy = split[0].ToString();
                    _social.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.UpdateContactInfoSocial(_social);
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
                uctlManagePlayerContactInformation.ManageSetAction("SocialNetworkAccountstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }

        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uctlManagePlayerContactInformation.ManageSetAction("SocialNetworkAccountstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoSocialPopup Cancelbutton_Click -->" + ex.Message);
            }
        }

        private bool ValidateType(long playerID, long playerSocialID, string socialType)
        {
            bool result = false;

            List<ContactSocial> lstPlayerAddressCI = clientManager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
            if (playerSocialID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.PlayerSocialID == playerSocialID && x.Type == socialType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.Type == socialType).Count() < 1;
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
                else if (Convert.ToInt16(StatusComboBox.SelectedValue) == 5)
                {
                    chkOptin.IsChecked = false;
                    chkPreferred.IsChecked = false;
                    chkGlobalPreference.IsChecked = false;
                }
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void txtAccountName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAccountName.Text))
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
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);

        }

        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerSocialId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerSocialId)
        {
            bool result = true;
            List<ContactSocial> lstContactSocial = clientManager.getPlayerSocial(ClientManager.AccountDetails.PlayerId).Where(x=>x.Preferred).ToList();
            if (lstContactSocial != null && lstContactSocial.Count > 0 && lstContactSocial[0].PlayerSocialID != playerSocialId)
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
            txtAccountName.Text = string.Empty;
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
