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
    /// Interaction logic for uctlPlayerSocial.xaml
    /// </summary>
    public partial class uctlPlayerSocial : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private long hdnSocialPrimaryID = 0;
        public long SocialPrimaryID { get => hdnSocialPrimaryID; }

        /// <summary>
        /// The is credit or limited
        /// </summary>
        private bool IsCreditOrLimited = false;
        public uctlPlayerSocial()
        {
            InitializeComponent();
        }

        private void UctlPlayerSocial_OnLoaded(object sender, RoutedEventArgs e)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerSocial UctlPlayerSocial_OnLoaded -->" + ex.Message);
            }
        }

        private void UctlPlayerSocial_OnUnloaded(object sender, RoutedEventArgs e)
        {

        }
        public void BindData()
        {
            PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if ((objEnrollmentInfo.IsCredit) || (objEnrollmentInfo.IsLimited))
            {
                IsCreditOrLimited = true;
            }
            BindSocialType();
            bindStatus();
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                SetDefaultSocialNetworkType();
            }
            RequiredLabelAndIsOptInPerferredVisiblity();
        }
        public void ResetControl()
        {
            //chkOptin.IsChecked = false;
            Preferred.IsChecked = false;
            labelDelete.Visibility = Visibility.Visible;
        }
        private void BindSocialType()
        {
            try
            {
                List<SocialType> lst = clientManager.GetSocialTypeList();
                if (lst.Count > 0)
                {
                    lst.Insert(0, new SocialType { SocialTypeDesc = "-- Select One --" });
                    TypeComboBox.ItemsSource = lst;
                    TypeComboBox.DisplayMemberPath = "SocialTypeDesc";
                    TypeComboBox.SelectedValuePath = "SocialTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerSocial BindSocialType -->" + ex.Message);
            }
        }

        public void SetDefaultSocialNetworkType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.SocialNetworkType:
                            if (enrollmentDefault.Active && TypeComboBox.ItemsSource != null)
                            {
                                List<SocialType> socialTypeList = (List<SocialType>)TypeComboBox.ItemsSource;
                                if (!socialTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = socialTypeList.Where(x => x.SocialTypeID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        TypeComboBox.SelectedValue = SelectedItem.SocialTypeID;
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
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Social Network").IsRequired;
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

            var _out = string.Empty;
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool IsRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Social Network").IsRequired;
                if (IsRequiredCheck)
                {
                    sb.Append(string.Format("{0}",
                        FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Social Type") ? ",Social Type" : string.Empty));
                    sb.Append(string.Format("{0}",
                    FormValidator.IsRequired(txtAccount, lbl, "Social Account") ? ",Social Account" : string.Empty));
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtAccount.Text))
                    {
                        if (FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Social Type"))
                        {
                            sb.Append(string.Format("{0}", ",Social Type"));
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                        }
                        if (FormValidator.IsDropdownSelected(StatusComboBox, lbl, "Social Status"))
                        {
                            sb.Append(string.Format("{0}", ",Social Status"));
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
                sb.Append(string.Format("{0}", $",{StatusComboBox.Text} status cannot have Social account."));
            }

            _out = sb.ToString();
            return _out;
        }

        #region Validate Socical Controls Border Color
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

        public void BindSocialPlayer(ContactSocial contact)
        {
            hdnSocialPrimaryID = contact.PlayerSocialID;
            labelDelete.Tag = contact.PlayerSocialID;
            chkOptin.IsChecked = contact.OptIn;
            Preferred.IsChecked = contact.Preferred;
            TypeComboBox.SelectedValue = contact.SocialTypeID.ToString();
            txtAccount.Text = contact.AccountIdentifier;
            StatusComboBox.SelectedValue = Convert.ToString(contact.ContactStatusTypeID);
        }
        public bool Save(long playerId)
        {
            bool result = false;
            long EnrollmentsocialId = 0;
            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    ContactSocial contact = new ContactSocial();

                    contact.PlayerID = playerId;
                    contact.SocialTypeID = Convert.ToInt32(TypeComboBox.SelectedValue);
                    contact.Preferred = (bool)Preferred.IsChecked ? true : false;
                    contact.AccountIdentifier = txtAccount.Text;
                    contact.OptIn = (bool)chkOptin.IsChecked ? true : false;
                    contact.Status = true;
                    contact.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
                    contact.BadSocial = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                    if (hdnSocialPrimaryID > 0)
                    {
                        contact.PlayerSocialID = hdnSocialPrimaryID;
                        contact.UpdatedBy = App.UserName;
                        contact.UpdatedDate = DateTime.Now;
                        EnrollmentsocialId = clientManager.UpdateSocial(contact);
                        if (EnrollmentsocialId > 0)
                        {
                            if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentsocialId = EnrollmentsocialId; }
                            result = true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((SocialType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).SocialTypeID) > 0)
                        {
                            contact.CreatedBy = App.UserName;
                            contact.CreatedDate = DateTime.Now;
                            EnrollmentsocialId = clientManager.InsertSocial(contact);
                            if (EnrollmentsocialId > 0)
                            {
                                if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentsocialId = EnrollmentsocialId; }
                                result = true;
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
        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtAccount.Text = string.Empty;
        }
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelSocialCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null)
                {
                    var lstObjPlayerInfo = clientManager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
                    
                    Tag = tagvalue.ToString();
                    ContactSocial ide = new ContactSocial();
                    ide.PlayerSocialID = Convert.ToInt64(Tag);
                    ide.Status = false;
                    
                    var isPreferred = lstObjPlayerInfo.Any(x => x.PlayerSocialID == ide.PlayerSocialID && x.Preferred == true);
                    
                    clientManager.DeleteSocial(ide);
                    
                    if (isPreferred)
                    {
                        var newPreferredInfo = lstObjPlayerInfo.Where(p => p.PlayerSocialID != ide.PlayerSocialID && !p.BadSocial && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()))?.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                        if (newPreferredInfo != null)
                        {

                            var parentObj = (uctlEnrollPlayer)UIHelper.GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                            parentObj.updatePreferredSocial(newPreferredInfo.PlayerSocialID);
                            newPreferredInfo.Preferred = true;
                            newPreferredInfo.UpdatedDate = DateTime.Now;
                            clientManager.UpdateContactInfoSocial(newPreferredInfo);
                        }
                    }
                }

                if (ClientManager.EnrollmentMode == "edit")
                {
                    if (ClientManager.DelSocialCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelSocialCount = count;
                }
                else
                {
                    lblhidnvalue.Content = "delete";
                    this.Visibility = Visibility.Collapsed;
                }
            }
            ////var UserControlName=((uctlEnrollPlayer)(sender.ToString())
            //((uctlEnrollPlayer)((Grid)this.Parent).Parent).DeleteControls(Tag, 0, 0);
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
                switch(Convert.ToInt64(StatusComboBox.SelectedValue))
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
