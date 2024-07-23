using System;
using System.Collections.Generic;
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
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using static ATI.Loyalty.Lite.Entity.Constants;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerEmail.xaml
    /// </summary>
    public partial class uctlPlayerEmail : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private long hdnEmailPrimaryID = 0;
        /// <summary>
        /// The is credit or limited
        /// </summary>
        private bool IsCreditOrLimited = false;
        private const string YES = "Y";

        public byte VerificationStatusId { get; set; }
        public long HdnEmailPrimaryID { get => hdnEmailPrimaryID; }

        public uctlPlayerEmail()
        {
            InitializeComponent();
        }

        private void UctlPlayerEmail_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    stkpnl.IsEnabled = false;
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblEmailTypeRequired.Visibility = Visibility.Collapsed;
                    lblStatusRequired.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerEmail UctlPlayerEmail_OnLoaded -->" + ex.Message);
            }
        }

        private void UctlPlayerEmail_OnUnloaded(object sender, RoutedEventArgs e)
        {

        }
        public void BindData()
        {
            PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if ((objEnrollmentInfo.IsCredit) || (objEnrollmentInfo.IsLimited))
            {
                IsCreditOrLimited = true;
            }
            BindEmailType(ClientManager.PropertyID, null);
            bindStatus();
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                SetDefaultEmailType();
            }
            RequiredLabelAndIsOptInPerferredVisiblity();
        }
        public void ResetControl()
        {
            //chkOptin.IsChecked = false;
            Preferred.IsChecked = false;
            labelDelete.Visibility = Visibility.Visible;
        }
        private void BindEmailType(long? propertyId = null, long? emailTypeId = null)
        {
            try
            {
                List<ATI.Loyalty.Lite.Entity.EmailType> lst = clientManager.GetEmailTypeList(propertyId, emailTypeId);
                if (lst.Count > 0)
                {
                    lst.Insert(0, new ATI.Loyalty.Lite.Entity.EmailType { EmailTypeName = "-- Select One --" });
                    TypeComboBox.ItemsSource = lst;
                    TypeComboBox.DisplayMemberPath = "EmailTypeName";
                    TypeComboBox.SelectedValuePath = "EmailTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerEmail BindEmailType -->" + ex.Message);
            }
        }

        public void SetDefaultEmailType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.EmailType:
                            if (enrollmentDefault.Active && TypeComboBox.ItemsSource != null)
                            {
                                List<ATI.Loyalty.Lite.Entity.EmailType> emailTypeList = (List<ATI.Loyalty.Lite.Entity.EmailType>)TypeComboBox.ItemsSource;
                                if (!emailTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = emailTypeList.Where(x => x.EmailTypeMasterID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        TypeComboBox.SelectedValue = SelectedItem.EmailTypeID;
                                    }
                                }
                            }
                            break;

                        default: break;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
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

                if (lst.Exists(X => X.Description == "None Provided"))
                    StatusComboBox.SelectedItem = lst.Where(X => X.Description == "None Provided").First();
                else
                    StatusComboBox.SelectedIndex = 0;
            }
        }
        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Email address").IsRequired;
                bool IsOptInPerferredVisible = App.OtherCriteria.EnableContactPreference;
                if (!isRequired)
                {
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblEmailTypeRequired.Visibility = Visibility.Collapsed;
                    // lblStatusRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblTypeRequired.Visibility = Visibility.Visible;
                    lblEmailTypeRequired.Visibility = Visibility.Visible;
                    // lblStatusRequired.Visibility = Visibility.Visible;
                }
                if (!IsOptInPerferredVisible)
                {
                    stkOptPreferred.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkOptPreferred.Visibility = Visibility.Visible;
                }

                chkOptin.IsChecked = App.OtherCriteria.DefaultOptIn;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  RequiredLabelAndIsOptInPerferredVisiblity -->" + ex.Message);
            }

        }
        public string Validate()
        {
            var _out = "";
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool IsRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Email address").IsRequired;
                if (IsRequiredCheck)
                {
                    sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Email Type") ? ",Email Type" : string.Empty));
                    sb.Append(string.Format("{0}", !(StatusComboBox.Text.ToLower() == "refused" || StatusComboBox.Text.ToLower() == "none provided") && FormValidator.IsRequired(txtEmailAddress, lbl, "Email Address") ? ",Email Address" : string.Empty));
                    sb.Append(string.Format("{0}", !string.IsNullOrEmpty(txtEmailAddress.Text) && FormValidator.IsValidRFC5322Email(txtEmailAddress.Text, lbl, "Invalid Email Address") ? ",Invalid Email Address" : string.Empty));
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtEmailAddress.Text))
                    {
                        if (FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Email Type"))
                        {
                            sb.Append(string.Format("{0}", ",Email Type"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                        if (FormValidator.IsValidRFC5322Email(txtEmailAddress.Text, lbl, "Email Address"))
                        {
                            sb.Append(string.Format("{0}", ",Invalid Email Address"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }

                        if (FormValidator.IsDropdownSelected(StatusComboBox, lbl, "Email Status"))
                        {
                            sb.Append(string.Format("{0}", ",Email Status"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                    }
                }
            }

            if (StatusComboBox.SelectedItem != null
                && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4", "5")
                && (Preferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
            {
                var msg = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, StatusComboBox.Text);
                sb.Append(string.Format("{0}", msg));
            }
            if (StatusComboBox.SelectedItem != null
                && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4")
                && !string.IsNullOrEmpty(txtEmailAddress.Text))
            {
                sb.Append(string.Format("{0}", $",{StatusComboBox.Text} status cannot have Email account."));
            }

            _out = sb.ToString();
            return _out;
        }

        #region Vlidate Email Controls Border Color
        public void ValidateControlsToRed()
        {
            if (string.IsNullOrEmpty(txtEmailAddress.Text) && lblEmailTypeRequired.Visibility == Visibility.Visible)
            {
                txtEmailAddress.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtEmailAddress.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (TypeComboBox.SelectedIndex == 0 && lblTypeRequired.Visibility == Visibility.Visible)
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (StatusComboBox.SelectedIndex == 0 && lblStatusRequired.Visibility == Visibility.Visible)
            {
                StatusComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                StatusComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
        }
        #endregion

        public void BindEmail(PlayerEmail objEmail)
        {
            try
            {
                BindEmailType(null, objEmail.EmailTypeID);
                hdnEmailPrimaryID = objEmail.ID;
                labelDelete.Tag = objEmail.ID;
                TypeComboBox.SelectedValue = objEmail.EmailTypeID.ToString();
                txtEmailAddress.Text = Convert.ToString(objEmail.EmailAddress);
                StatusComboBox.SelectedValue = Convert.ToString(objEmail.ContactStatusTypeID);
                chkOptin.IsChecked = Convert.ToBoolean(objEmail.OptIn);
                Preferred.IsChecked = Convert.ToBoolean(objEmail.Preferred);
                if (ClientManager.EnrollmentMode == "edit")
                {
                    var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
                    if (enableContactVerification != null && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                    {
                        List<ContactVerificationStatus> contactVerificationStatus = clientManager.GetContactVerificationStatus();
                        var status = contactVerificationStatus.Where(x => x.ContactVerificationStatusID == objEmail.ContactVerificationStatusID)?.FirstOrDefault();

                        if (status != null)
                        {
                            if (status.ContactVerificationStatusID == (int)ContactVerificationStatusEnum.VERIFIED)
                            {
                                NotVerifiedImg.Visibility = Visibility.Hidden;
                                VerifiedImg.Visibility = Visibility.Visible;
                                VerifiedLbl.Visibility = Visibility.Visible;
                                VerifiedImg.ToolTip = VerifiedLbl.ToolTip = ContactVerificationConstant.VerifedToolTip;
                            }
                            else
                            {
                                VerifiedImg.Visibility = Visibility.Hidden;
                                NotVerifiedImg.Visibility = Visibility.Visible;
                                NotVerifiedLbl.Visibility = Visibility.Visible;
                                NotVerifiedImg.ToolTip = NotVerifiedLbl.ToolTip = ContactVerificationConstant.UnVerifiedToolTip;
                            }
                            VerificationStatusId = status.ContactVerificationStatusID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in BindEmail. -->" + ex.Message);
            }
        }

        public void BindVerifiedEmail(PlayerEmail objEmail)
        {
            try
            {
                VerificationStatusId = objEmail.ContactVerificationStatusID;
                if (VerificationStatusId == (byte)ContactVerificationStatusEnum.VERIFIED)
                {
                    txtEmailAddress.Text = Convert.ToString(objEmail.EmailAddress);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in BindVerifiedEmail. -->" + ex.Message);
            }
        }


        /// <summary>
        /// Saves the specified player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public bool Save(long playerId, byte verificationStatusId = (byte)ContactVerificationStatusEnum.NOTVERIFIED)
        {
            bool result = false;
            long EnrollmentemailId = 0;
            verificationStatusId = verificationStatusId == 0 ? (byte)ContactVerificationStatusEnum.NOTVERIFIED : verificationStatusId;

            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    PlayerEmail playerEmail = new PlayerEmail();
                    playerEmail.PlayerId = playerId;
                    playerEmail.EmailAddress = Convert.ToString(txtEmailAddress.Text);
                    playerEmail.EmailTypeID = Convert.ToInt64(TypeComboBox.SelectedValue);
                    playerEmail.Active = true;
                    playerEmail.Primary = true;
                    playerEmail.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
                    playerEmail.PropertyID = ClientManager.PropertyID;
                    playerEmail.Source = ClientManager.Source;
                    playerEmail.UserID = ClientManager.LogedInUser;
                    playerEmail.AuthorizerID = null;
                    playerEmail.TransactionDate = DateTime.Now;
                    playerEmail.BadEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                    playerEmail.ExcludeEmail = StatusComboBox.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                    playerEmail.ContactVerificationStatusID = verificationStatusId;
                    if (stkOptPreferred.IsVisible)
                    {
                        playerEmail.Preferred = Convert.ToBoolean(Preferred.IsChecked);
                        playerEmail.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
                    }
                    if (hdnEmailPrimaryID > 0)
                    {
                        playerEmail.UpdatedBy = App.UserName;
                        playerEmail.UpdatedDate = DateTime.Now;
                        playerEmail.ID = hdnEmailPrimaryID;
                        EnrollmentemailId = clientManager.UpdateEmail(playerEmail);
                        if (EnrollmentemailId > 0)
                        {
                            if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentemailId = EnrollmentemailId; }
                            result = true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((ATI.Loyalty.Lite.Entity.EmailType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).EmailTypeID) > 0)
                        {
                            playerEmail.CreatedBy = App.UserName;
                            playerEmail.CreatedDate = DateTime.Now;
                            EnrollmentemailId = clientManager.InsertEmail(playerEmail);
                            if (EnrollmentemailId > 0)
                            {
                                if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentemailId = EnrollmentemailId; }
                                result = true;
                            }
                        }
                        else
                        {
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in Save. -->" + ex.Message);
            }
            return result;
        }

        public PlayerEmail GetPlayerEmail(string controlName = "")
        {
            PlayerEmail objPlayerEmail = new PlayerEmail();

            if (!controlName.IsNullOrEmpty()) objPlayerEmail.ControlName = controlName;
            objPlayerEmail.EmailTypeDesc = ((Entity.EmailType)TypeComboBox.SelectedItem).EmailTypeDesc;
            objPlayerEmail.EmailAddress = txtEmailAddress.Text;

            objPlayerEmail.ContactVerificationStatusID = VerificationStatusId;
            objPlayerEmail.ID = hdnEmailPrimaryID;
            return objPlayerEmail;
        }

        public bool IsEmailChanged(long playerId)
        {
            var playerEmail = clientManager.GetEmail(playerId, hdnEmailPrimaryID)?.FirstOrDefault();
            if (playerEmail == null) return false;
            return (playerEmail.EmailAddress != txtEmailAddress.Text);
        }

        private void Preferred_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var radioButton = sender as RadioButton;
            if (radioButton.IsChecked.GetValueOrDefault())
            {
                rbEmpty.IsChecked = true;
                e.Handled = true;
            }
            else
            {
                radioButton.IsChecked = true;

            }
        }

        private void txtEmailAddress_LostFocus(object sender, RoutedEventArgs e)
        {
            const string regexEmail = @"^[_+A-Za-z0-9-]+(\.[_+A-Za-z0-9-]+)*@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*([a-zA-Z]{1,4})$";

            if (!string.IsNullOrEmpty(txtEmailAddress.Text) && System.Text.RegularExpressions.Regex.IsMatch(txtEmailAddress.Text, regexEmail))
            {
                switch (Convert.ToInt32(StatusComboBox.SelectedValue))
                {
                    case 2:
                        {
                            StatusComboBox.SelectedValue = "2";
                            chkOptin.IsChecked = true;
                        }
                        break;
                    case 4:
                        {
                            StatusComboBox.SelectedValue = "0";
                            chkOptin.IsChecked = false;
                        }
                        break;
                    case 5:
                        {
                            StatusComboBox.SelectedValue = "5";
                            chkOptin.IsChecked = false;
                        }
                        break;
                }
            }
        }
        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtEmailAddress.Text = string.Empty;
            StatusComboBox.SelectedIndex = 0;
        }
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelEmailCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null)
                {
                    var lstObjPlayerInfo = clientManager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
                    Tag = tagvalue.ToString();
                    PlayerEmail ide = new PlayerEmail();
                    ide.ID = Convert.ToInt64(Tag);
                    ide.Active = false;
                    ide.PropertyID = ClientManager.PropertyID;
                    ide.Source = ClientManager.Source;
                    ide.UserID = ClientManager.LogedInUser;
                    ide.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                    ide.TransactionDate = DateTime.Now;

                    var isPreferred = lstObjPlayerInfo.Any(x => x.ID == ide.ID && x.Preferred == true);

                    clientManager.DeleteEmail(ide);

                    if (isPreferred)
                    {
                        var newPreferredInfo = lstObjPlayerInfo.Where(p => p.ID != ide.ID && !p.BadEmail && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()))?.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                        if (newPreferredInfo != null)
                        {

                            var parentObj = (uctlEnrollPlayer)UIHelper.GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                            parentObj.updatePreferredEmail (newPreferredInfo.ID);

                            newPreferredInfo.Preferred = true;
                            newPreferredInfo.TransactionDate = DateTime.Now;
                            newPreferredInfo.UpdatedDate = DateTime.Now;
                            clientManager.UpdateEmail(newPreferredInfo);
                        }
                    }
                }
                if (ClientManager.EnrollmentMode == "edit")
                {
                    if (ClientManager.DelEmailCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelEmailCount = count;
                }
                else
                {
                    lblhidnvalue.Content = "delete";
                    this.Visibility = Visibility.Collapsed;
                }
            }
        }


        private void StatusComboBox_DropDownClosed(object sender, EventArgs e)
        {
            if (StatusComboBox.SelectedItem != null)
            {
                if (Convert.ToString(StatusComboBox.SelectedValue) == "4")
                {
                    txtEmailAddress.Text = string.Empty;
                    chkOptin.IsChecked = false;
                    Preferred.IsChecked = false;
                }
                else if (Convert.ToString(StatusComboBox.SelectedValue) == "5")
                {
                    chkOptin.IsChecked = false;
                    Preferred.IsChecked = false;
                }
            }
        }

        private void chkPreferred_Click(object sender, RoutedEventArgs e)
        {
            if (!chkOptin.IsChecked.GetValueOrDefault(false) && !Preferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 0;
            }
            else if (chkOptin.IsChecked.GetValueOrDefault(false) || Preferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 2;
            }
        }
    }
}
