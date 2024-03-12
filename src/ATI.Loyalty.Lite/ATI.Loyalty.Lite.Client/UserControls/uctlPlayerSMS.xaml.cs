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
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerSMS.xaml
    /// </summary>
    public partial class uctlPlayerSMS : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private long hdnSMSPrimaryID = 0;
        public long HdnSMSPrimaryID { get => hdnSMSPrimaryID; }

        /// <summary>
        /// The is credit or limited
        /// </summary>
        private bool IsCreditOrLimited = false;
        public uctlPlayerSMS()
        {
            InitializeComponent();
        }

        private void UctlPlayerSMS_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    stkpnl.IsEnabled = false;
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblAccountRequired.Visibility = Visibility.Collapsed;
                    lblStatusRequired.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerSMS UctlPlayerSMS_OnLoaded -->" + ex.Message);
            }
        }

        private void UctlPlayerSMS_OnUnloaded(object sender, RoutedEventArgs e)
        {
            RequiredLabelAndIsOptInPerferredVisiblity();
        }
        public void BindData()
        {
            PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if (objEnrollmentInfo.IsCredit || objEnrollmentInfo.IsLimited)
            {
                IsCreditOrLimited = true;
            }
            BindSMSType();
            bindStatus();
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                SetDefaultSMSType();
            }
            RequiredLabelAndIsOptInPerferredVisiblity();
        }
        public void ResetControl()
        {
            //chkOptin.IsChecked = false;
            Preferred.IsChecked = false;
            labelDelete.Visibility = Visibility.Visible;
        }
        private void BindSMSType()
        {
            try
            {
                List<SmsType> lst = clientManager.GetSMSTypeList();
                if (lst.Count > 0)
                {
                    lst.Insert(0, new SmsType { SmsTypeDesc = "-- Select One --" });
                    TypeComboBox.ItemsSource = lst;
                    TypeComboBox.DisplayMemberPath = "SmsTypeDesc";
                    TypeComboBox.SelectedValuePath = "SmsTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerSMS BindSMSType");
            }
        }

        public void SetDefaultSMSType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.SMSType:
                            if (enrollmentDefault.Active && TypeComboBox.ItemsSource != null)
                            {
                                List<SmsType> smsTypeList = (List<SmsType>)TypeComboBox.ItemsSource;
                                if (!smsTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = smsTypeList.Where(x => x.SmsTypeID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        TypeComboBox.SelectedValue = SelectedItem.SmsTypeID;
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

        public void BindSMSPlayer(ContactSMS contact)
        {
            hdnSMSPrimaryID = contact.PlayerSMSID;
            labelDelete.Tag = contact.PlayerSMSID;
            chkOptin.IsChecked = contact.OptIn;
            Preferred.IsChecked = contact.Preferred;
            TypeComboBox.SelectedValue = contact.SmsTypeID.ToString();
            txtAccount.Text = contact.Number;
            StatusComboBox.SelectedValue = Convert.ToString(contact.ContactStatusTypeID);

        }

        public bool Save(long playerId)
        {
            bool result = false;
            long EnrollmentsmsId = 0;
            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    ContactSMS contact = new ContactSMS();

                    contact.PlayerID = playerId;
                    contact.SmsTypeID = Convert.ToInt32(TypeComboBox.SelectedValue);
                    contact.Number = txtAccount.Text;
                    contact.Status = true;
                    contact.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
                    contact.BadSMS = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                    if (stkOptPreferred.IsVisible)
                    {
                        contact.Preferred = Convert.ToBoolean(Preferred.IsChecked);
                        contact.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
                    }
                    if (hdnSMSPrimaryID > 0)
                    {
                        contact.PlayerSMSID = hdnSMSPrimaryID;
                        contact.UpdatedBy = App.UserName;
                        contact.UpdatedDate = DateTime.Now;
                        EnrollmentsmsId = clientManager.UpdateSms(contact);
                        if (EnrollmentsmsId > 0)
                        {
                            if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentsmsId = EnrollmentsmsId; }
                            return true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((SmsType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).SmsTypeID) > 0)
                        {
                            contact.CreatedBy = App.UserName; ;
                            contact.CreatedDate = DateTime.Now;
                            EnrollmentsmsId = clientManager.InsertSms(contact);
                            if (EnrollmentsmsId > 0)
                            {
                                if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentsmsId = EnrollmentsmsId; }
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
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  Save BindSMSType -->" + ex.Message);
            }
            return result;

        }
        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SMS").IsRequired;
                bool IsOptInPerferredVisible = App.OtherCriteria.EnableContactPreference;
                if (!isRequired)
                {
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblAccountRequired.Visibility = Visibility.Collapsed;
                    lblStatusRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblTypeRequired.Visibility = Visibility.Visible;
                    lblAccountRequired.Visibility = Visibility.Visible;
                    lblStatusRequired.Visibility = Visibility.Visible;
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
        public string Validate()
        {
            var _out = "";
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool IsRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SMS").IsRequired;
                if (IsRequiredCheck)
                {
                    sb.Append(string.Format("{0}",
                        FormValidator.IsDropdownSelected(TypeComboBox, lbl, ",SMS Type") ? ",SMS Type" : string.Empty));
                    sb.Append(string.Format("{0}",
                        FormValidator.IsRequired(txtAccount, lbl, "SMS Account") && !(StatusComboBox.SelectedValue.ToString() == "1" || StatusComboBox.SelectedValue.ToString() == "4") ? ",SMS Account" : string.Empty));
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtAccount.Text))
                    {
                        if (FormValidator.IsDropdownSelected(TypeComboBox, lbl, "SMS Type"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Type"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                        if (FormValidator.IsValidLong(txtAccount.Text, lbl, "SMS Account"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Account"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                        if (FormValidator.IsDropdownSelected(StatusComboBox, lbl, "SMS Status"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Status"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                    }
                    else
                        sb.Append(string.Format("{0}", string.Empty));
                }

            }

            if (StatusComboBox.SelectedItem != null && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4", "5") && (Preferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
            {
                var msg = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, StatusComboBox.Text);
                sb.Append(string.Format("{0}", msg));
            }

            if (StatusComboBox.SelectedItem != null && Convert.ToString(StatusComboBox.SelectedValue).IsIn("4") && !string.IsNullOrEmpty(txtAccount.Text))
            {
                sb.Append(string.Format("{0}", $",{StatusComboBox.Text} status cannot have SMS account."));
            }

            _out = sb.ToString();
            return _out;
        }

        #region Validate SMS Controls Border Color
        public void ValidateControlsToRed()
        {
            if (string.IsNullOrEmpty(txtAccount.Text) && lblAccountRequired.Visibility == Visibility.Visible)
            {
                txtAccount.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtAccount.BorderBrush = System.Windows.Media.Brushes.Gray;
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
        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtAccount.Text = string.Empty;
        }
        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelSmsCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null)
                {
                    var lstObjPlayerInfo = clientManager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);
                    Tag = tagvalue.ToString();
                    ContactSMS ide = new ContactSMS();
                    ide.PlayerSMSID = Convert.ToInt64(Tag);
                    ide.Status = false;
                    clientManager.DeleteSms(ide);

                    var isPreferred = lstObjPlayerInfo.Any(x => x.PlayerSMSID == ide.PlayerSMSID && x.Preferred == true);
                    if (isPreferred)
                    {
                        var newPreferredInfo = lstObjPlayerInfo.Where(p=> p.PlayerSMSID != ide.PlayerSMSID && !p.BadSMS && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()))?.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                        if (newPreferredInfo != null)
                        {
                            var parentObj = (uctlEnrollPlayer)UIHelper.GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                            parentObj.updatePreferredSMS(newPreferredInfo.PlayerSMSID);
                            newPreferredInfo.Preferred = true;
                            newPreferredInfo.UpdatedDate = DateTime.Now;
                            clientManager.UpdateContactInfoSMS(newPreferredInfo);
                        }
                    }
                }
                if (ClientManager.EnrollmentMode == "edit")
                {

                    if (ClientManager.DelSmsCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelSmsCount = count;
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
                    txtAccount.Text = string.Empty;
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

        private void txtAccount_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAccount.Text))
            {
                Label lbl = new Label();
                if (!FormValidator.IsValidLong(txtAccount.Text, lbl, "Account"))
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
