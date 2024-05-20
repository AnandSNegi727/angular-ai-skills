using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerTelephone.xaml
    /// </summary>
    public partial class uctlPlayerTelephone : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private long hdnTelephonePrimaryID = 0;

        public long TelephonePrimaryID { get { return hdnTelephonePrimaryID; } }
        /// <summary>
        /// The is credit or limited
        /// </summary>
        private bool IsCreditOrLimited = false;

        public uctlPlayerTelephone()
        {
            InitializeComponent();
        }

        private void UctlPlayerTelephone_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    stkpnl.IsEnabled = false;
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblTelephoneRequired.Visibility = Visibility.Collapsed;
                    lblStatusRequired.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTelephone UctlPlayerTelephone_OnLoaded -->" + ex.Message);
            }
        }

        private void UctlPlayerTelephone_OnUnloaded(object sender, RoutedEventArgs e)
        {

        }
        public void BindData()
        {
            PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if ((objEnrollmentInfo.IsCredit) || (objEnrollmentInfo.IsLimited))
            {
                IsCreditOrLimited = true;
            }
            BindTelephoneType(ClientManager.PropertyID, null);
            bindStatus();
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                SetDefaultTelephoneType();
            }
            RequiredLabelAndIsOptInPerferredVisiblity();
        }
        public void ResetControl()
        {
            //chkOptin.IsChecked = false;
            Preferred.IsChecked = false;
            labelDelete.Visibility = Visibility.Visible;
        }
        private void BindTelephoneType(long? propertyId = null, long? phoneTypeId = null)
        {
            try
            {
                List<PhoneType> lst = clientManager.GetPhoneTypeList(propertyId, phoneTypeId);
                if (lst.Count > 0)
                {
                    lst.Insert(0, new PhoneType { PhoneTypeDesc = "-- Select One --" });
                    TypeComboBox.ItemsSource = lst;
                    TypeComboBox.DisplayMemberPath = "PhoneTypeDesc";
                    TypeComboBox.SelectedValuePath = "PhoneTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress BindTelephoneType -->" + ex.Message);
            }
        }

        public void SetDefaultTelephoneType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.TelephoneType:
                            if (enrollmentDefault.Active && TypeComboBox.ItemsSource != null)
                            {
                                List<PhoneType> phoneTypeList = (List<PhoneType>)TypeComboBox.ItemsSource;
                                if (!phoneTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = phoneTypeList.Where(x => x.PhoneTypeMasterID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        TypeComboBox.SelectedValue = SelectedItem.PhoneTypeID;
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
            List<TelephoneStatus> lst = clientManager.GetContactTypeStatus().OrderBy(ph => ph.ID).ToList();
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

        public string Validate()
        {
            var _out = "";
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool IsRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Telephone").IsRequired;
                if (IsRequiredCheck)
                {
                    sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Telephone Type") ? ",Telephone Type" : string.Empty));
                    sb.Append(string.Format("{0}", !(StatusComboBox.Text.ToLower() == "refused" || StatusComboBox.Text.ToLower() == "none provided") && FormValidator.IsRequired(txtTelephoneNumber, lbl, "Telephone Number")
                        ? ",Telephone Number" : (txtTelephoneNumber.Text.Length > 0) && FormValidator.IsValidLong(removeTelephoneMasking(txtTelephoneNumber.Text), lbl, "Telephone Number")
                        ? ",Telephone Number is Invalid" : string.Empty));
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtTelephoneNumber.Text))
                    {
                        if (FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Telephone Type"))
                        {
                            sb.Append(string.Format("{0}", ",Telephone Type"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                        if (txtTelephoneNumber.Text.Length < 7)
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number too short"));
                        }
                        else if (txtTelephoneNumber.Text.Length > 14)
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number too long"));
                        }
                        Regex rx = new Regex(Constants.MatchPhonePattern);
                        if (string.IsNullOrWhiteSpace(sb.ToString()) && !rx.IsMatch(txtTelephoneNumber.Text))
                        {
                            sb.Append("Phone Number is not in valid format e.g. (xxx)xxx-xxxx");
                        }
                        if (FormValidator.IsDropdownSelected(StatusComboBox, lbl, "Phone Status"))
                        {
                            sb.Append(string.Format("{0}", ",Phone Status"));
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

            if (StatusComboBox.SelectedItem != null && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4", "5") && (Preferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
            {
                var msg = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, StatusComboBox.Text);
                sb.Append(string.Format("{0}", msg));
            }

            if (StatusComboBox.SelectedItem != null && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4") && !string.IsNullOrEmpty(txtTelephoneNumber.Text))
            {
                sb.Append(string.Format("{0}", $",{StatusComboBox.Text} status cannot have Telephone account."));
            }

            _out = sb.ToString();
            return _out;
        }
        private string removeTelephoneMasking(string phone)
        {
            return phone.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
        }
        #region Validate Telephone Controls Border Color
        public void ValidateControlsToRed()
        {
            if (string.IsNullOrEmpty(txtTelephoneNumber.Text) && lblTelephoneRequired.Visibility == Visibility.Visible)
            {
                txtTelephoneNumber.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtTelephoneNumber.BorderBrush = System.Windows.Media.Brushes.Gray;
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

        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Telephone").IsRequired;
                bool IsOptInPerferredVisible = App.OtherCriteria.EnableContactPreference;
                if (!isRequired)
                {
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblTelephoneRequired.Visibility = Visibility.Collapsed;
                    // lblStatusRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblTypeRequired.Visibility = Visibility.Visible;
                    lblTelephoneRequired.Visibility = Visibility.Visible;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in RequiredLabelAndIsOptInPerferredVisiblity. -->" + ex.Message);
            }
        }

        public void BindTelephone(PlayerPhone objTelephone)
        {
            try
            {
                BindTelephoneType(null, objTelephone.PhoneTypeID);
                hdnTelephonePrimaryID = objTelephone.ID;
                labelDelete.Tag = objTelephone.ID;
                TypeComboBox.SelectedValue = objTelephone.PhoneTypeID.ToString();
                txtTelephoneNumber.Text = objTelephone.PhoneAreaCode + objTelephone.PhoneNumber;
                StatusComboBox.SelectedValue = Convert.ToString(objTelephone.ContactStatusTypeID);
                chkOptin.IsChecked = Convert.ToBoolean(objTelephone.OptIn);
                Preferred.IsChecked = Convert.ToBoolean(objTelephone.Preferred);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in BindTelephone. -->" + ex.Message);
            }
        }

        /// <summary>
        /// Saves the specified player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public bool Save(long playerId)
        {

            bool result = false;
            long EnrollmenttelephoneId = 0;
            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    var validateData = Validate();
                    if (String.IsNullOrEmpty(validateData))
                    {
                        PlayerPhone playerPhone = new PlayerPhone();

                        playerPhone.PlayerId = playerId;
                        var v = txtTelephoneNumber.Text;
                        string phoneNo = new string(v.Where(char.IsDigit).ToArray());
                        if (phoneNo.Length == 11 && phoneNo.Substring(0, 1) == "1") phoneNo = phoneNo.Substring(1);
                        playerPhone.PhoneNumber = phoneNo;
                        playerPhone.PhoneTypeID = Convert.ToInt32(TypeComboBox.SelectedValue);
                        playerPhone.Primary = true;
                        playerPhone.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
                        playerPhone.PhoneAreaCode = null;
                        playerPhone.Active = true;
                        playerPhone.GlobalPrefrence = false;
                        playerPhone.BadPhone = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                        playerPhone.ExcludePhone = StatusComboBox.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                        playerPhone.PropertyId = ClientManager.PropertyID;
                        playerPhone.Source = ClientManager.Source;
                        playerPhone.UserID = ClientManager.LogedInUser;
                        playerPhone.AuthorizerId = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                        playerPhone.TransactionDate = DateTime.Now;
                        if (stkOptPreferred.IsVisible)
                        {
                            playerPhone.Preferred = Convert.ToBoolean(Preferred.IsChecked);
                            playerPhone.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
                        }

                        if (hdnTelephonePrimaryID > 0)
                        {
                            playerPhone.ID = hdnTelephonePrimaryID;
                            playerPhone.UpdatedBy = App.UserName;
                            playerPhone.UpdatedDate = DateTime.Now;
                            EnrollmenttelephoneId = clientManager.UpdatePhone(playerPhone);
                            if (EnrollmenttelephoneId > 0)
                            {
                                if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmenttelephoneId = EnrollmenttelephoneId; }
                                return true;

                            }
                        }
                        else
                        {
                            if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((PhoneType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).PhoneTypeID) > 0)
                            {
                                playerPhone.CreatedBy = App.UserName;
                                playerPhone.CreatedDate = DateTime.Now;
                                EnrollmenttelephoneId = clientManager.InsertPhone(playerPhone);
                                if (EnrollmenttelephoneId > 0)
                                {
                                    if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmenttelephoneId = EnrollmenttelephoneId; }
                                    return true;

                                }
                            }
                            else
                            {
                                return true;
                            }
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
        private void txtTelephoneNumber_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtTelephoneNumber.Text))
            {
                Label lbl = new Label();
                if (!FormValidator.IsValidLong(txtTelephoneNumber.Text, lbl, "Telephone Number"))
                {
                    switch (Convert.ToInt64(StatusComboBox.SelectedValue))
                    {
                        case 2:
                            {
                                StatusComboBox.SelectedValue = 2;
                                chkOptin.IsChecked = true;
                            }
                            break;
                        case 4:
                            {
                                StatusComboBox.SelectedValue = 0;
                                chkOptin.IsChecked = false;
                            }
                            break;
                        case 5:
                            {
                                StatusComboBox.SelectedValue = 5;
                                chkOptin.IsChecked = false;
                            }
                            break;
                    }
                }
            }
        }
        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtTelephoneNumber.Text = string.Empty;
            StatusComboBox.SelectedIndex = 0;
        }
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelTelephoneCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null)
                {
                    var lstObjPlayerInfo = clientManager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);

                    Tag = tagvalue.ToString();
                    PlayerPhone ide = new PlayerPhone();
                    ide.ID = Convert.ToInt64(Tag);
                    ide.Active = false;
                    ide.PropertyId = ClientManager.PropertyID;
                    ide.Source = ClientManager.Source;
                    ide.UserID = ClientManager.LogedInUser;
                    ide.AuthorizerId = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                    ide.TransactionDate = DateTime.Now;

                    var isPreferred = lstObjPlayerInfo.Any(x => x.ID == ide.ID && x.Preferred == true);

                    clientManager.DeletePhone(ide);

                    if (isPreferred)
                    {
                        var newPreferredInfo = lstObjPlayerInfo.Where(p => p.ID != ide.ID && !p.BadPhone && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()))?.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                        if (newPreferredInfo != null)
                        {
                            var parentObj = (uctlEnrollPlayer)UIHelper.GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                            parentObj.updatePreferredPhone(newPreferredInfo.ID);
                            newPreferredInfo.Preferred = true;
                            newPreferredInfo.TransactionDate = DateTime.Now;
                            newPreferredInfo.UpdatedDate = DateTime.Now;
                            clientManager.UpdatePlayerPhone(newPreferredInfo);
                        }
                    }
                }
                if (ClientManager.EnrollmentMode == "edit")
                {
                    if (ClientManager.DelTelephoneCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelTelephoneCount = count;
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
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 4)
                {
                    txtTelephoneNumber.Text = string.Empty;
                    chkOptin.IsChecked = false;
                    Preferred.IsChecked = false;
                }
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 5)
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
