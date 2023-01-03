using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlGlobalPreference.xaml
    /// </summary>
    public partial class uctlGlobalPreference : UserControl
    {
        private ClientManager clientManager = new ClientManager();
        private PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
        public uctlGlobalPreference()
        {
            InitializeComponent();
        }
        public void BindData(string control, bool isCreditOrLimited)
        {
            RadioButton rb = new RadioButton();
            if (control == "chkAddress")
            {
                rb = chkAddress;
            }
            else if (control == "chkEmail")
            {
                rb = chkEmail;
            }
            else if (control == "chkTelephone")
            {
                rb = chkTelephone;
            }
            else if (control == "chkSocial")
            {
                rb = chkSocial;
            }
            else if (control == "chkSMS")
            {
                rb = chkSMS;
            }
            rb.IsChecked = true;

            if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && isCreditOrLimited)
            {
                chkAddress.IsEnabled = false;
                chkEmail.IsEnabled = false;
                chkTelephone.IsEnabled = false;
                chkSocial.IsEnabled = false;
                chkSMS.IsEnabled = false;
                chkDoNotContact.IsEnabled = false;
            }
        }
        public bool Save(long playerId, long addressId, long emailId, long telephoneId, long socialId, long smsId)
        {
            bool result = false;
            #region Update Player Flags
            List<FlagType> dsStatus = clientManager.GetPlayerStatusFlagsList(playerId);
            objPlayerStatusFlags.FlagTypeID = dsStatus.AsEnumerable().FirstOrDefault(x => x.FlagTypeName == "Do Not Contact").FlagTypeID;
            objPlayerStatusFlags.Active = Convert.ToBoolean(chkDoNotContact.IsChecked);
            objPlayerStatusFlags.PlayerId = playerId;
            objPlayerStatusFlags.CreatedBy = ClientManager.LogedInUser;
            objPlayerStatusFlags.PropertyId = ClientManager.PropertyID;
            objPlayerStatusFlags.UserID = ClientManager.LogedInUser;
            objPlayerStatusFlags.Source = ClientManager.Source;
            objPlayerStatusFlags.TransactionDate = DateTime.Now;
            objPlayerStatusFlags.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
            clientManager.UpdatePlayerStatusFlags(objPlayerStatusFlags);

            #endregion
            if (Convert.ToBoolean(chkAddress.IsChecked))
            {
                bool Istemp = false;
                var address = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, null).FirstOrDefault(item => item.ID == ClientManager.EnrollmentaddressId);
                if (address != null)
                {
                    if (address.TempAddressEndDateTime > DateTime.MinValue && address.TempAddressStartDateTime > DateTime.MinValue)
                        Istemp = true;
                    else
                        Istemp = false;
                }
                var objPlayerAddress = new PlayerAddress
                {
                    ID = ClientManager.EnrollmentaddressId,
                    Primary = true,
                    GlobalPrefrence = true,
                    Preferred = true,
                    UpdatedBy = ClientManager.LogedInUser,
                    UpdatedDate = DateTime.Now,
                    Active = true,
                    //OptIn = true,
                    PlayerId = playerId,
                    IsTempAddress = Istemp,
                    PropertyId = ClientManager.PropertyID,
                    Source = ClientManager.Source,
                    UserID = ClientManager.LogedInUser,
                    TransactionDate = DateTime.Now,
                    AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null
            };
                result = Convert.ToBoolean(clientManager.UpdateAddress(objPlayerAddress));
            }
            else if (Convert.ToBoolean(chkEmail.IsChecked))
            {
                var objPlayerEmail = new PlayerEmail
                {
                    ID = ClientManager.EnrollmentemailId,
                    Primary = true,
                    GlobalPrefrence = true,
                    Preferred = true,
                    UpdatedBy = ClientManager.LogedInUser,
                    UpdatedDate = DateTime.Now,
                    Active = true,
                    //OptIn = true,
                    PlayerId = playerId,
                    PropertyID = ClientManager.PropertyID,
                    Source = ClientManager.Source,
                    UserID = ClientManager.LogedInUser,
                    TransactionDate = DateTime.Now,
                    AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null
            };
                result = Convert.ToBoolean(clientManager.UpdateEmail(objPlayerEmail));
            }
            else if (Convert.ToBoolean(chkTelephone.IsChecked))
            {
                var objPlayerPhone = new PlayerPhone
                {
                    ID = ClientManager.EnrollmenttelephoneId,
                    Primary = true,
                    GlobalPrefrence = true,
                    Preferred = true,
                    UpdatedBy = ClientManager.LogedInUser,
                    UpdatedDate = DateTime.Now,
                    Active = true,
                   // OptIn = true,
                    PlayerId = playerId,
                    PropertyId = ClientManager.PropertyID,
                    Source = ClientManager.Source,
                    UserID = ClientManager.LogedInUser,
                    TransactionDate = DateTime.Now,
                    AuthorizerId = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null
            };
                result = Convert.ToBoolean(clientManager.UpdatePhone(objPlayerPhone));
            }
            else if (Convert.ToBoolean(chkSocial.IsChecked))
            {
                var objContactSocial = new ContactSocial
                {
                    PlayerSocialID = ClientManager.EnrollmentsocialId,
                    Preferred = true,
                    GlobalPreferences = true,
                    UpdatedBy = ClientManager.LogedInUser,
                    UpdatedDate = DateTime.Now,
                    Status = true,
                   // OptIn = true,
                    PlayerID = playerId
                };
                result = Convert.ToBoolean(clientManager.UpdateSocial(objContactSocial));
            }
            else if (Convert.ToBoolean(chkSMS.IsChecked))
            {
                var objContactSms = new ContactSMS
                {
                    PlayerSMSID = ClientManager.EnrollmentsmsId,
                    Preferred = true,
                    GlobalPreferences = true,
                    UpdatedBy = ClientManager.LogedInUser,
                    UpdatedDate = DateTime.Now,
                    Status = true,
                    //OptIn = true,
                    PlayerID = playerId
                };
                result = Convert.ToBoolean(clientManager.UpdateSms(objContactSms));
            }
            return result;
        }

    }
}
