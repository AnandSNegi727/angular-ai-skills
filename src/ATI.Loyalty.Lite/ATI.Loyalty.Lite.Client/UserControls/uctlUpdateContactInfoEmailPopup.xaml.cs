using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlUpdateContactInfoEmailPopup.xaml
    /// </summary>
    public partial class uctlUpdateContactInfoEmailPopup : UserControl
    {
        private const string YES = "Y";
        private const string ADD = "Add";
        ClientManager clientmanager = new ClientManager();
        static PlayerEmail _email = new PlayerEmail();
        private static string Action;

        public uctlUpdateContactInfoEmailPopup()
        {
            InitializeComponent();
            bindEmail(ClientManager.PropertyID, null);
            bindStatus();
            if (Action == ADD)
            {
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-EMAIL";
            }
            else
            {
                bindEmail(null, _email.EmailTypeID);
                EmailTypeComboBox.SelectedValue = _email.EmailTypeID;
                txtEmailAddress.Text = _email.EmailAddress;
                StatusComboBox.SelectedValue = Convert.ToString(Convert.ToInt16(_email.ContactStatusTypeID));
                chkOptin.IsChecked = _email.OptIn;
                chkPreferred.IsChecked = _email.Preferred;
                chkGlobalPreference.IsChecked = _email.GlobalPrefrence;

                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-EMAIL";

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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoEmailPopup CloseButton_Click -->" + ex.Message);
            }
        }

        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == ADD)
                _email = new PlayerEmail();
            _email.PlayerId = ClientManager.AccountDetails.PlayerId;
            _email.EmailTypeID = Convert.ToInt64(EmailTypeComboBox.SelectedValue);
            _email.EmailTypeDesc = ((Entity.EmailType)EmailTypeComboBox.SelectedItem).EmailTypeDesc;
            _email.EmailAddress = txtEmailAddress.Text;
            _email.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
            _email.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _email.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _email.GlobalPrefrence = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _email.PropertyID = ClientManager.PropertyID;
            _email.Source = ClientManager.Source;
            _email.UserID = ClientManager.LogedInUser;
            _email.AuthorizerID = null;
            _email.TransactionDate = DateTime.Now;
            _email.Active = true;
            _email.BadEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            _email.ExcludeEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);

            if (validate())
            {
                if ((_email.ContactVerificationStatusID != (byte)ContactVerificationStatusEnum.VERIFIED || IsChangeDetected())
                    && IsContactVerificationEnabled()) return;

                long ID = 0;
                if (Action == ADD)
                {
                    _email.ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                    _email.CreatedBy = split[0].ToString();
                    _email.CreatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientmanager.InsertContactInformationEmail(_email);
                }
                else
                {
                    _email.UpdatedBy = split[0].ToString();
                    _email.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientmanager.UpdateContactInformationEmail(_email);
                }
                if (ID > 0)
                {
                    var properties = new List<propertyIdDet>();
                    properties.Add(new propertyIdDet { PropertyID = ClientManager.PropertyID });
                    clientmanager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);
                }
                uctlManagePlayerContactInformation.ManageSetAction("EmailAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);

            }

        }
        private bool validate()
        {
            bool retVal = true;
            if (EmailTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Email Type Required");
                retVal = false;
            }

            else if (txtEmailAddress.Text == String.Empty && !(StatusComboBox.SelectedValue.ToString() == "4"))
            {
                MessageBox.Show("Email Address Required");
                retVal = false;
            }
            else if ((!string.IsNullOrEmpty(txtEmailAddress.Text) || StatusComboBox.SelectedValue.ToString() != "4") && !System.Text.RegularExpressions.Regex.IsMatch(txtEmailAddress.Text, @"^\w+([-+.']\w+)*@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                MessageBox.Show("Please Enter valid Email Address");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1 || StatusComboBox.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Status required");
                retVal = false;
            }
            if (IsPreferredRequired(_email.ID)
                && Action.Equals(ADD, StringComparison.InvariantCultureIgnoreCase)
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

            var lstEmail = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId).ToList();

            if ((Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !chkPreferred.IsChecked.GetValueOrDefault(false)
                                    && IsPreferredRequired(_email.ID))
                || (Action.Equals(ADD, StringComparison.InvariantCultureIgnoreCase)
                                    && !Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !lstEmail.Any(x => x.Preferred)))
            {
                MessageBox.Show("1 preferred email is required.");
                retVal = false;
            }

            bool res = ValidateType(ClientManager.AccountDetails.PlayerId, _email.ID, EmailTypeComboBox.Text);
            if (!res)
            {
                MessageBox.Show("Email Type cannot be duplicate.");
                retVal = false;
            }

            return retVal;
        }

        private void bindEmail(long? propertyId = null, long? emailTypeId = null)
        {
            // var item = clientmanager.GetEmailTypeList();
            //item.add()
            var ds = clientmanager.GetEmailTypeList(propertyId, emailTypeId);
            if (ds != null && ds.Count > 0)
            {
                EmailTypeComboBox.ItemsSource = ds;
                EmailTypeComboBox.DisplayMemberPath = "EmailTypeName";
                EmailTypeComboBox.SelectedValuePath = "EmailTypeID";
                EmailTypeComboBox.SelectedIndex = 0;
            }
        }

        private void bindStatus()
        {
            List<TelephoneStatus> lst = clientmanager.GetContactTypeStatus().OrderBy(x => x.ID).ToList();
            if (lst.Count > 0)
            {
                lst.Insert(0, new TelephoneStatus { Description = "-- Select One --" });
                StatusComboBox.ItemsSource = lst;
                StatusComboBox.DisplayMemberPath = "Description";
                StatusComboBox.SelectedValuePath = "ID";

                if (Action == ADD)
                {
                    if (lst.Exists(X => X.Description == "None Provided"))
                        StatusComboBox.SelectedItem = lst.Where(X => X.Description == "None Provided").First();
                    else
                        StatusComboBox.SelectedIndex = 0;
                }
            }
        }

        public static void SetAction(string action, PlayerEmail email = null)
        {
            Action = action;
            _email = email;
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uctlManagePlayerContactInformation.ManageSetAction("EmailAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoEmailPopup Cancelbutton_Click -->" + ex.Message);
            }
        }

        private bool ValidateType(long playerID, long playerEmailID, string emailType)
        {
            bool result = false;

            List<PlayerEmail> lstPlayerAddressCI = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
            if (playerEmailID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerEmailID && x.EmailTypeDesc == emailType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.EmailTypeDesc == emailType).Count() < 1;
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

        private void txtEmailAddress_LostFocus(object sender, RoutedEventArgs e)
        {
            const string regexEmail = @"^[_+A-Za-z0-9-]+(\.[_+A-Za-z0-9-]+)*@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*([a-zA-Z]{1,4})$";

            if (!string.IsNullOrEmpty(txtEmailAddress.Text) && System.Text.RegularExpressions.Regex.IsMatch(txtEmailAddress.Text, regexEmail))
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
        /// <param name="playerEmailId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerEmailId)
        {
            bool result = true;
            List<PlayerEmail> lstPlayerEmail = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId).Where(x => x.Preferred).ToList();
            if (lstPlayerEmail != null && lstPlayerEmail.Count > 0 && lstPlayerEmail[0].ID != playerEmailId)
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
            txtEmailAddress.Text = string.Empty;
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

        private bool IsContactVerificationEnabled()
        {
            bool isEnabled = false;
            var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
            if (enableContactVerification != null
                && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase)
                && _email.EmailTypeID != 0 && _email.ContactVerificationStatusID != (byte)ContactVerificationStatusEnum.VERIFIED)
            {
                ClientManager.PlayerAddresses = new List<PlayerAddress>();
                ClientManager.PlayerEmails = new List<PlayerEmail>() { _email };

                ContactVerificationPopUp.Source = Constants.ContactVerificationConstant.EMAIL;
                ContactVerificationPopUp.BindContactVerificationGrid();
                if (ContactVerificationPopUp.ContactVerificationDataGrid.Items.Count > 0)
                {
                    ContactVerificationPopUp.Visibility = Visibility.Visible;
                    isEnabled = true;
                    btnCancel.IsEnabled = false;
                    btnSave.IsEnabled = false;
                }                    
            }

            return isEnabled;
        }

        public void IgnoreAndSave(PlayerEmail playerEmail = null, byte? contactVerificationStatusID = null)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == ADD)
                _email = new PlayerEmail();
            _email.PlayerId = ClientManager.AccountDetails.PlayerId;
            _email.EmailTypeID = Convert.ToInt64(EmailTypeComboBox.SelectedValue);

            if (contactVerificationStatusID != null)
            {
                _email.ContactVerificationStatusID = contactVerificationStatusID.GetValueOrDefault();
            }

            _email.EmailAddress = (playerEmail != null && !string.IsNullOrWhiteSpace(playerEmail.EmailAddress))
                        ? playerEmail.EmailAddress
                        : txtEmailAddress.Text;

            _email.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
            _email.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _email.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _email.GlobalPrefrence = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _email.PropertyID = ClientManager.PropertyID;
            _email.Source = ClientManager.Source;
            _email.UserID = ClientManager.LogedInUser;
            _email.AuthorizerID = null;
            _email.TransactionDate = DateTime.Now;
            _email.Active = true;
            _email.BadEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            _email.ExcludeEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);

            if (validate())
            {
                long ID = 0;
                if (Action == ADD)
                {
                    //_email.Primary = _email.OptIn = true;
                    _email.CreatedBy = split[0].ToString();
                    _email.CreatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientmanager.InsertContactInformationEmail(_email);
                }
                else
                {
                    _email.UpdatedBy = split[0].ToString();
                    _email.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientmanager.UpdateContactInformationEmail(_email);
                }
                if (ID > 0)
                {
                    var properties = new List<propertyIdDet>();
                    properties.Add(new propertyIdDet { PropertyID = ClientManager.PropertyID });
                    clientmanager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);
                }
                uctlManagePlayerContactInformation.ManageSetAction("EmailAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
        }

        private bool IsChangeDetected()
        {
            bool isChanged = false;
            if (Action == "ADD")
            {
                isChanged = true;
            }
            else
            {
                var playerEmail = clientmanager.GetEmail(ClientManager.AccountDetails.PlayerId, _email.ID);
                foreach (PlayerEmail email in playerEmail)
                {
                    if (email.EmailAddress != txtEmailAddress.Text)
                    {
                        isChanged = true;
                        _email.ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                    }
                    else
                    {
                        isChanged = false;
                    }
                }
            }
            return isChanged;
        }
    }
}
