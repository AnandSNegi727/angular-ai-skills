using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using extensionInvoke = ATI.Loyalty.Common.Shared.Utilities.ExtensionInvoke;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEnrollPlayer.xaml
    /// </summary>
    public partial class uctlEnrollPlayer : UserControl
    {
        private const string KIOSK_ENROLLMENT_TYPE = "KIOSK_ENROLLMENT_TYPE";
        private const string ssnMaskedValue = "XXX-XX-XXXX";
        private const string defaultPasswordValue = "XXXXXXXXX";
        private const string EditMode = "edit";
        private const string ONEPRIMARYALLOWED = ",More than one primary id checked.";
        private int ONERECORD = 1;
        private const string CAPTUREIMAGEPREVIEW = "Capture Image";
        private const string IMAGEPREVIEW = "Image Preview";
        private bool isTemporaryPlayer = false;

        ClientManager clientManager = new ClientManager();
        List<string> lstGetLengthFAL = new List<string>();
        private const string idExpiredErr = ",ID Expired";
        private const string DISPLAYCAPTUREIDIMAGE = "DISPLAYCAPTUREIDIMAGE";
        private const string DUMMYBAS64VALUE = "0xFF";
        private const string DOBDOESNOTMATCH = ",DOB does not match.";
        private const string GENDERDOESNOTMATCH = ",Gender does not match.";
        private const string YES = "Y";
        #region Variable
        public bool IsCreditOrLimited { get; set; } = false;
        public bool IsCaptureIdImageEnabled { get; set; } = false;
        private string ScandataKey = string.Empty;
        private long PlayerId = 0;
        private bool _rescanButtonWasClicked;
        public long hdnSSNId { get; set; } = 0;
        PlayerEnrollmentInfo Info;
        public string UniversalPlayerId { get; set; } = string.Empty;
        public long AddressId { get; set; }
        public long EmailId { get; set; }
        public long TelephoneId { get; set; }
        public long SMSId { get; set; }
        public long SocialId { get; set; }
        public bool IsSSN_Required { get; set; }
        public ADGroupFunctions ViewSSNfunction { get; set; }
        public string ExistingSSN { get; set; }
        private const string LOYALTYLITE_EDITDAPPEDPLAYER = "LoyaltyLite_EditDappedPlayer";
        private const string RESCAN_BUTTON_MULTPLE_TIME_CLICK_WARNING_POPUP = "Pressing the Scan/Rescan button more than once on the same guest will overwrite all data fields.Do you wish to continue Yes or No?";
        private Dictionary<int, string> tempList = new Dictionary<int, string>();
        private Dictionary<int, string> Identification = new Dictionary<int, string>();
        private Dictionary<int, string> AddressEntity = new Dictionary<int, string>();
        private Dictionary<int, string> TelephoneEntity = new Dictionary<int, string>();
        private Dictionary<int, string> EmailEntity = new Dictionary<int, string>();
        private Dictionary<int, string> SocialEntity = new Dictionary<int, string>();
        private Dictionary<int, string> SMSEntity = new Dictionary<int, string>();
        private Dictionary<int, long> tempIds = new Dictionary<int, long>();
        public Dictionary<int, string> IdentificationList
        {
            get { return Identification != null ? (Dictionary<int, string>)Identification : new Dictionary<int, string>(); }
            set { Identification = value; }
        }

        public Dictionary<int, string> AddressList
        {
            get { return AddressEntity != null ? (Dictionary<int, string>)AddressEntity : new Dictionary<int, string>(); }
            set { AddressEntity = value; }
        }

        public Dictionary<int, string> TelephoneList
        {
            get { return TelephoneEntity != null ? (Dictionary<int, string>)TelephoneEntity : new Dictionary<int, string>(); }
            set { TelephoneEntity = value; }
        }

        public Dictionary<int, string> EmailList
        {
            get { return EmailEntity != null ? (Dictionary<int, string>)EmailEntity : new Dictionary<int, string>(); }
            set { EmailEntity = value; }
        }

        public Dictionary<int, string> SocialList
        {
            get { return SocialEntity != null ? (Dictionary<int, string>)SocialEntity : new Dictionary<int, string>(); }
            set { SocialEntity = value; }
        }

        public Dictionary<int, string> SmsList
        {
            get { return SMSEntity != null ? (Dictionary<int, string>)SMSEntity : new Dictionary<int, string>(); }
            set { SMSEntity = value; }
        }
        #endregion

        public string IDImageBase64Value { get; set; }

        public uctlEnrollPlayer()
        {
            InitializeComponent();
        }

        private void addPlayerAuthPopUp_AuthorizationConfirmed()
        {
            if (Enroll())
            {
                clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.PropertyID : ClientManager.SecondaryAuthDefaultProperty.PropertyID, (ClientManager.objPlayerSearch.HasDAPPlan) ? "Inactive" : "Active", false, "Completed : LoyaltyLite_EditDappedPlayer");
                this.CloseButton_Click(null, null);
                var info = new PlayerInfo();
                info.UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId;
                var searchPlayer = clientManager.searchPlayer(info);
                ClientManager.objPlayerSearch = searchPlayer[0];
                if (searchPlayer != null && searchPlayer.Count > 0)
                {
                    ClientManager.EnrollmentPlayerSearch = "enroll";
                    var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                    home.DashBoardLoading(searchPlayer[0]);
                }
            }
            else
                clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.PropertyID : ClientManager.SecondaryAuthDefaultProperty.PropertyID, (ClientManager.objPlayerSearch.HasDAPPlan) ? "Inactive" : "Active", true, "Failed : LoyaltyLite_EditDappedPlayer");
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.ViewSSNfunction = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWSSN");
            this.ExistingSSN = ssnMaskedValue;
            this.IsSSN_Required = false;
            this.btnOpenSSN.Visibility = Visibility.Hidden;
            this.btnCloseSSN.Visibility = Visibility.Hidden;
            this.PasswordTextBox.Visibility = Visibility.Hidden;
            GetMaxLenghtForFnLName();
            BindGender();
            BindPrefixType(ClientManager.PropertyID);
            BindSuffix(ClientManager.PropertyID);
            ClientManager.IsDupeCheckDone = false;
            App.EnrollmentDefaultList = clientManager.GetEnrollmentDefaultList();
            ClientManager.IsEnrollClicked = false;

            //Hide capture id image button if DISPLAYCAPTUREIDIMAGE='N'
            var DisplayCaptureIdImageConfig = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(DISPLAYCAPTUREIDIMAGE));
            if (DisplayCaptureIdImageConfig != null && !DisplayCaptureIdImageConfig.ConfigValue1.Equals("Y", StringComparison.InvariantCultureIgnoreCase))
            {
                BtnCaptureIDImage.Visibility = Visibility.Hidden;
            }
            else
            {
                IsCaptureIdImageEnabled = true;
            }
            if (ClientManager.EnrollmentMode == EditMode)
            {
                PlayerId = ClientManager.AccountDetails.PlayerId;
                UniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                Info = clientManager.GetPlayerInfo(PlayerId);
                ClientManager.EnrollTypeID = Info.EnrollmentTypeId != 0 ? Info.EnrollmentTypeId : 0;
                BindEnrollmentTypeList();
                BindSuffix(ClientManager.PropertyID);
                BindPrefixType(ClientManager.PropertyID);

                #region ID Image Scan
                if (ClientManager.AccountDetails.Image != null && ClientManager.AccountDetails.Image.Length > 0)
                {
                    IDImageBase64Value = Convert.ToBase64String(ClientManager.AccountDetails.Image, 0, ClientManager.AccountDetails.Image.Length);
                    SetIdImageScan(IDImageBase64Value);
                }

                #endregion

                if (Info.EnrollmentTypeId != 0)
                {
                    if (Info.IsCredit || Info.IsLimited)
                    {
                        IsCreditOrLimited = true;
                    }
                    EnrollmentTypeComboBox.SelectedValue = Convert.ToString(Info.EnrollmentTypeId);
                    Edit();
                }

                this.BindEnrollmentProperties(Info.EnrollmentPropertyId);

                if (ClientManager.TempAccount)
                {
                    txtFirstName.Focus();
                    ClientManager.TempAccount = false;
                    isTemporaryPlayer = true;
                }


                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ALLOWPLAYERACCOUNTTYPEUPDATE") != null)
                {
                    EnrollmentTypeComboBox.IsEnabled = true;
                }
                else
                {
                    EnrollmentTypeComboBox.IsEnabled = false;
                }
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    lblHeaderMessage.Content = Client.Resources.Resource.CR_LT_PERMISSION_DENIED_ERR_MSG;
                    lblHeaderMessage.Visibility = Visibility.Visible;
                    SetControlsEnable(false);
                    SetRequiredMessageVisibility(Visibility.Collapsed);
                }
                else
                {
                    labelIdentification.IsEnabled = true;
                    labelAddress.IsEnabled = true;
                    PrefixTypeComboBox.IsEnabled = true;
                    EnrollmentPropertyComboBox.IsEnabled = true;
                    txtFirstName.IsEnabled = true;
                    txtInitialName.IsEnabled = true;
                    txtLastName.IsEnabled = true;
                    SuffixComboBox.IsEnabled = true;
                    txtBirthDateEditor.IsEnabled = true;
                    GenderComboBox.IsEnabled = true;
                    this.ApplyViewSSNPermission(string.Empty);
                    txtOccupation.IsEnabled = true;
                }
            }
            else
            {
                BindEnrollmentTypeList();
            }
            this.addPlayerAuthPopUp.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(addPlayerAuthPopUp_AuthorizationConfirmed);
        }

        private void SetRequiredMessageVisibility(Visibility visibility)
        {
            lblPrefixRequired.Visibility = visibility;
            lblFirstRequired.Visibility = visibility;
            lblMiddleRequired.Visibility = visibility;
            lblLastRequired.Visibility = visibility;
            lblSuffixRequired.Visibility = visibility;
            lblBirthDateRequired.Visibility = visibility;
            lblGenderRequired.Visibility = visibility;
            lblOccupationRequired.Visibility = visibility;
        }

        private void SetControlsEnable(bool isEnabled)
        {
            labelIdentification.IsEnabled = isEnabled;
            labelAddress.IsEnabled = isEnabled;
            labelTelephone.IsEnabled = isEnabled;
            labelHeaderSMS.IsEnabled = isEnabled;
            labelSocialNetwork.IsEnabled = isEnabled;
            labelEmailAddress.IsEnabled = isEnabled;
            PrefixTypeComboBox.IsEnabled = isEnabled;
            EnrollmentPropertyComboBox.IsEnabled = isEnabled;
            txtFirstName.IsEnabled = isEnabled;
            txtInitialName.IsEnabled = isEnabled;
            txtLastName.IsEnabled = isEnabled;
            SuffixComboBox.IsEnabled = isEnabled;
            txtBirthDateEditor.IsEnabled = isEnabled;
            GenderComboBox.IsEnabled = isEnabled;
            txtSocialSecurity.IsEnabled = isEnabled;
            chkNonUsCitizen.IsEnabled = isEnabled;
            txtOccupation.IsEnabled = isEnabled;
            PlayerImage.IsEnabled = isEnabled;
            BtnClearRescan.IsEnabled = isEnabled;
            BtnCaptureIDImage.IsEnabled = isEnabled;
            EnrollmentTypeComboBox.IsEnabled = isEnabled;
            stkpnlButttons.IsEnabled = isEnabled;
        }

        protected void GetMaxLenghtForFnLName()
        {
            lstGetLengthFAL = clientManager.GetMaxLengthforPlayerFirstAndLastName();
            if (!lstGetLengthFAL.IsNullOrEmpty<string>())
            {
                txtFirstName.MaxLength = Convert.ToInt32((lstGetLengthFAL[0] == null || lstGetLengthFAL[0] == "0") ? "15" : lstGetLengthFAL[0]);
                txtLastName.MaxLength = Convert.ToInt32((lstGetLengthFAL[1] == null || lstGetLengthFAL[1] == "0") ? "15" : lstGetLengthFAL[1]);
            }
            else
            {
                txtFirstName.MaxLength = 15;
                txtLastName.MaxLength = 15;
            }
            ClientManager.PlayerFirstNameMaxLength = txtFirstName.MaxLength;
            ClientManager.PlayerLastNameMaxLength = txtLastName.MaxLength;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayer CloseButton_Click -->" + ex.Message);
            }
        }

        private void btnEnrollandPrint_Click(object sender, RoutedEventArgs e)
        {
            ClientManager.EnrollPrintStatus = "EnrollPrint";
            if (Enroll())
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PrintEnrollPlayerCard);
            }
        }

        private void btnEnrollOnly_Click(object sender, RoutedEventArgs e)
        {
            ClientManager.EnrollPrintStatus = "EnrollOnly";
            try
            {
                ClientManager _manager = new ClientManager();
                string exclusionPlanName;
                bool isRestricted = UIHelper.IsRestrictedAction(Restrictions.EditPatronData, out exclusionPlanName, hasDapOverridePermission: false);
                if (ClientManager.EnrollmentMode == EditMode && isRestricted)
                {
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, isRestricted ? "Inactive" : "Active", false, "Initiated : LoyaltyLite_EditDappedPlayer");
                    ClientManager.SecondaryAuthOperation = LOYALTYLITE_EDITDAPPEDPLAYER;
                    ClientManager.OverrideType = ClientManager.OverRideType.SecondaryUserAuthorization;
                    addPlayerAuthPopUp.Visibility = Visibility.Visible;
                }
                else
                {
                    if (Enroll())
                    {
                        this.Visibility = Visibility.Hidden;
                        var info = new PlayerInfo();
                        info.UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId;
                        var searchPlayer = clientManager.searchPlayer(info);
                        ClientManager.objPlayerSearch = searchPlayer[0];
                        if (searchPlayer != null && searchPlayer.Count > 0)
                        {
                            ClientManager.EnrollmentPlayerSearch = "enroll";
                            var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                            home.DashBoardLoading(searchPlayer[0]);
                        }
                    }
                    else if (ClientManager.EnrollmentMode == EditMode && isRestricted)
                        clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, ClientManager.PropertyID, isRestricted ? "Inactive" : "Active", true, "Failed : LoyaltyLite_EditDappedPlayer");
                }
            }
            catch (Exception ex)
            {
                if (ClientManager.EnrollmentMode == EditMode && ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, ClientManager.PropertyID, (ClientManager.objPlayerSearch.HasDAPPlan) ? "Inactive" : "Active", true, "Failed : LoyaltyLite_EditDappedPlayer");
                ClientManager.logEvent(LogLevel.ERROR, "Error in btnEnrollOnly_Click. -->" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayer CloseButton_Click -->" + ex.Message);
            }

        }

        private void btnAdd_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                var label = (Label)sender;
                int lastKey = 1;
                switch (label.Name.ToString())
                {
                    case "labelIdentification":
                        var ucPlayerIden = new uctlPlayerIdentification();
                        tempList = IdentificationList;
                        if (IdentificationList.Count > 0)
                        {
                            lastKey = IdentificationList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerIdentification_" + lastKey;
                        IdentificationList = tempList;
                        ucPlayerIden.Name = tempList[lastKey];
                        long count = ClientManager.DelIdentityCount;
                        count = count + 1;
                        ClientManager.DelIdentityCount = count;
                        ucPlayerIden.BindData();
                        if (stkpnlIdentification.Children.Count >= 1)
                            ucPlayerIden.ResetControl();
                        ucPlayerIden.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlIdentification.Children.Add(ucPlayerIden);
                        break;
                    case "labelAddress":
                        var ucPlayerAdd = new uctlPlayerAddress();
                        tempList = AddressList;
                        if (AddressList.Count > 0)
                        {
                            lastKey = AddressList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerAddress" + lastKey;
                        AddressList = tempList;
                        ucPlayerAdd.Name = tempList[lastKey];
                        long countadd = ClientManager.DelAddressCount;
                        countadd = countadd + 1;
                        ClientManager.DelAddressCount = countadd;
                        ucPlayerAdd.BindData();
                        if (stkpnlAddress.Children.Count >= 1)
                            ucPlayerAdd.ResetControl();
                        ucPlayerAdd.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlAddress.Children.Add(ucPlayerAdd);
                        break;
                    case "labelTelephone":
                        var ucPlayerTele = new uctlPlayerTelephone();
                        tempList = TelephoneList;
                        if (TelephoneList.Count > 0)
                        {
                            lastKey = TelephoneList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerTelephone" + lastKey;
                        TelephoneList = tempList;
                        ucPlayerTele.Name = tempList[lastKey];
                        long counttele = ClientManager.DelTelephoneCount;
                        counttele = counttele + 1;
                        ClientManager.DelTelephoneCount = counttele;
                        ucPlayerTele.BindData();
                        if (stkpnlTelephone.Children.Count >= 1)
                            ucPlayerTele.ResetControl();
                        ucPlayerTele.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlTelephone.Children.Add(ucPlayerTele);
                        break;
                    case "labelEmailAddress":
                        var ucPlayerEm = new uctlPlayerEmail();
                        tempList = EmailList;
                        if (EmailList.Count > 0)
                        {
                            lastKey = EmailList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerEmail" + lastKey;
                        EmailList = tempList;
                        ucPlayerEm.Name = tempList[lastKey];
                        long countemail = ClientManager.DelEmailCount;
                        countemail = countemail + 1;
                        ClientManager.DelEmailCount = countemail;
                        ucPlayerEm.BindData();
                        if (stkpnlEmailAddress.Children.Count >= 1)
                            ucPlayerEm.ResetControl();
                        ucPlayerEm.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlEmailAddress.Children.Add(ucPlayerEm);
                        break;
                    case "labelSocialNetwork":
                        var ucPlayerSo = new uctlPlayerSocial();
                        tempList = SocialList;
                        if (SocialList.Count > 0)
                        {
                            lastKey = SocialList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerSocial" + lastKey;
                        SocialList = tempList;
                        ucPlayerSo.Name = tempList[lastKey];
                        long countsocial = ClientManager.DelSocialCount;
                        countsocial = countsocial + 1;
                        ClientManager.DelSocialCount = countsocial;
                        ucPlayerSo.BindData();
                        if (stkpnlSocialNetwork.Children.Count >= 1)
                            ucPlayerSo.ResetControl();
                        ucPlayerSo.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlSocialNetwork.Children.Add(ucPlayerSo);
                        break;
                    case "labelHeaderSMS":
                        var ucPlayerSms = new uctlPlayerSMS();
                        tempList = SmsList;
                        if (SmsList.Count > 0)
                        {
                            lastKey = SmsList.Last().Key;
                            lastKey++;
                        }
                        tempList[lastKey] = "uctlPlayerSMS" + lastKey;
                        SmsList = tempList;
                        ucPlayerSms.Name = tempList[lastKey];
                        long countsms = ClientManager.DelSmsCount;
                        countsms = countsms + 1;
                        ClientManager.DelSmsCount = countsms;
                        ucPlayerSms.BindData();
                        if (stkpnlSMS.Children.Count >= 1)
                            ucPlayerSms.ResetControl();
                        ucPlayerSms.RequiredLabelAndIsOptInPerferredVisiblity();
                        stkpnlSMS.Children.Add(ucPlayerSms);
                        break;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in btnAdd_MouseLeftButtonUp. -->" + ex.Message);
            }
        }

        private void EnrollPlayerNotification_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (EnrollPlayerNotification.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }
        private void EnrollPlayerNotificationSpyder_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (EnrollPlayerNotificationSpyder.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayer EnrollPlayerNotificationSpyder_IsVisibleChanged");
            }
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        /// <summary>
        /// Enrolls this instance.
        /// </summary>
        /// <returns></returns>
        private bool Enroll()
        {
            ClientManager.IsEnrollClicked = true;
            string errorMessages = string.Empty;
            bool result = false;
            bool IsUpdate = false;
            bool IsExpiredDate = false;
            var identifications = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().ToList();
            var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
            var telephones = stkpnlTelephone.Children.OfType<uctlPlayerTelephone>().ToList();
            var emails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
            var socials = stkpnlSocialNetwork.Children.OfType<uctlPlayerSocial>().ToList();
            var sms = stkpnlSMS.Children.OfType<uctlPlayerSMS>().ToList();
            var pin = stkpnlPIN.Children.OfType<uctlPlayerPin>().FirstOrDefault();
            var global = stkpnlGlobalPreference.Children.OfType<uctlGlobalPreference>().FirstOrDefault();
            List<IdentificationType> identificationType = new List<IdentificationType>();
            errorMessages += Validate();
            if (stkpnlIdentification.IsVisible)
            {
                identifications.ForEach(x => errorMessages += x.Validate());
                errorMessages += ValidateIdentification();

                // While Identification ID expired then it will can process the data and will show the message for ID Expired as in Web App
                // Defect : 374854 Begin -----------------------------------------------
                identifications.ForEach(x => errorMessages += x.ValidateForExpiredDate());
                if (errorMessages == idExpiredErr)
                {
                    IsExpiredDate = true;
                    errorMessages = string.Empty;
                }
                //  End -----------------------------------------------------------------

                if (txtSocialSecurity.Text != null)
                {
                    identificationType = clientManager.GetIdentificationTypeList(Convert.ToInt64(ClientManager.PropertyID));
                    if (identificationType != null && identificationType.Count > 0 && !identificationType.AsEnumerable().Any(x => Convert.ToBoolean(x.IsSSN)))
                        errorMessages += ",No identification accept SSN.";
                }

                var primary = identifications.FindAll(x => x.IsPrimary == true);
                if (primary.Count > ONERECORD)
                {
                    // only one primary ID allowed.
                    errorMessages += ONEPRIMARYALLOWED;
                }
                foreach (var id in identifications)
                {
                    if ((!string.IsNullOrWhiteSpace(id.txtDOBDate.Text) && !string.IsNullOrWhiteSpace(txtBirthDateEditor.Text)) && (!Convert.ToDateTime(id.txtDOBDate.Text).Equals(Convert.ToDateTime(txtBirthDateEditor.Text))))
                    {
                        errorMessages += DOBDOESNOTMATCH;
                    }
                    if ((!string.IsNullOrWhiteSpace(id.GenderComboBox.Text) && !string.IsNullOrWhiteSpace(GenderComboBox.Text)) && (!(id.GenderComboBox.Text).Equals(GenderComboBox.Text)))
                    {
                        errorMessages += GENDERDOESNOTMATCH;
                    }

                }
            }
            address.ForEach(x => errorMessages += x.Validate());
            telephones.ForEach(x => errorMessages += x.Validate());
            emails.ForEach(x => errorMessages += x.Validate());
            socials.ForEach(x => errorMessages += x.Validate());
            sms.ForEach(x => errorMessages += x.Validate());
            if (stkpnlPIN.IsVisible)
                errorMessages += pin.Validate();
            errorMessages += ValidateType();
            errorMessages += ValidatePrefered();
            errorMessages += ValidateTempAddress();
            errorMessages += ValidateGlobalPreference();

            if (string.IsNullOrEmpty(errorMessages))
            {
                EnrollmentSpyder objEnrollmentSpyder = Save(PlayerId, out IsUpdate);
                PlayerId = objEnrollmentSpyder.PlayerId;
                ClientManager.EnrollmentnewPlayerId = PlayerId;
                UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId;

                if (PlayerId == 0 && string.IsNullOrEmpty(UniversalPlayerId))
                {
                    bool spiderConfigValue = clientManager.ReadSpiderConfig();
                    if (spiderConfigValue)
                        errorMessages = objEnrollmentSpyder.ErrorDescription ?? "The Spyder service has returned an error. Please  contact IT.";  //errorMessages = "The Spyder service has returned PlayerID is 0. Please contact IT.";
                    else
                        errorMessages = "Something went wrong.";

                    ClientManager.EnrollmentErrorMessages = errorMessages;
                    PIN.ResetPin();
                    EnrollPlayerNotificationSpyder.Visibility = Visibility.Visible;
                    ValidateControlsToRed();
                    identifications.ForEach(x => x.ValidateControlsToRed());
                    address.ForEach(x => x.ValidateControlsToRed());
                    telephones.ForEach(x => x.ValidateControlsToRed());
                    emails.ForEach(x => x.ValidateControlsToRed());
                    socials.ForEach(x => x.ValidateControlsToRed());
                    sms.ForEach(x => x.ValidateControlsToRed());
                    return false;
                }

                #region " Addres/Email Verification Started "

                if (IsContactVerificationEnabled()) return false;

                #endregion

                if (stkpnlIdentification.IsVisible)
                    identifications.ForEach(x => x.Save(PlayerId));

                #region ""      SSN Save        ""

                if (!string.IsNullOrEmpty(txtSocialSecurity.Text))
                {
                    if (identificationType != null && identificationType.Count > 0)
                    {
                        var IdentificationTypeId = identificationType.AsEnumerable().FirstOrDefault(x => Convert.ToBoolean(x.IsSSN) == true).IdentificationTypeID;
                        string encryptionKey = ClientManager.EncryptionKey;
                        string actualSSN = this.FormatSSNToNumber(txtSocialSecurity.Text);
                        string hexvalue = EncryptionUtil.Encrypt(actualSSN, encryptionKey);
                        PlayerIdentification playerIdentification = new PlayerIdentification();
                        playerIdentification.PlayerId = PlayerId;
                        playerIdentification.IdentificationTypeId = IdentificationTypeId;
                        playerIdentification.IDNumber = Convert.ToString(hexvalue);
                        playerIdentification.Primary = false;
                        playerIdentification.ExpireDate = (DateTime)SqlDateTime.MaxValue;
                        playerIdentification.PropertyId = ClientManager.PropertyID;
                        playerIdentification.Source = ClientManager.Source;
                        playerIdentification.UserID = ClientManager.LogedInUser;
                        playerIdentification.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                        playerIdentification.TransactionDate = DateTime.Now;
                        playerIdentification.NonUSCitizen = chkNonUsCitizen.IsChecked.GetValueOrDefault();
                        if (hdnSSNId > 0)
                        {
                            playerIdentification.ID = Convert.ToInt64(hdnSSNId);
                            playerIdentification.UpdatedBy = ClientManager.LogedInUser;
                            playerIdentification.UpdatedDate = DateTime.Now;
                            result = Convert.ToBoolean(clientManager.UpdateIdentification(playerIdentification));
                        }
                        else if (!string.IsNullOrEmpty(hexvalue))
                        {
                            playerIdentification.CreatedBy = ClientManager.LogedInUser;
                            playerIdentification.CreatedDate = DateTime.Now;
                            result = Convert.ToBoolean(clientManager.InsertIdentification(playerIdentification));
                        }
                        else
                        {
                            // if ssn is not set, don't create an empty ID record.
                            result = true;
                        }
                    }
                }
                else
                {
                    result = true;
                }

                #endregion

                if (!UIHelper.ValidatePlayerRestriction(Restrictions.EditContactPreferences, this.Parent, showError: false))
                {
                    if (stkpnlAddress.IsVisible)
                        address.ForEach(x => x.Save(PlayerId, x.VerificationStatusId));
                    if (stkpnlTelephone.IsVisible)
                        telephones.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlEmailAddress.IsVisible)
                        emails.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId, x.VerificationStatusId));
                    if (stkpnlSocialNetwork.IsVisible)
                        socials.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlSMS.IsVisible)
                        sms.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlGlobalPreference.IsVisible)
                        global.Save(PlayerId, AddressId, EmailId, TelephoneId, SocialId, SMSId);
                }
                if (stkpnlPIN.IsVisible)
                    pin.Save(PlayerId);

                if (!string.IsNullOrEmpty(IDImageBase64Value))
                {
                    byte[] playerIDImage = new byte[0];
                    byte[] CardIDImageBytes = System.Convert.FromBase64String(IDImageBase64Value);
                    int resultInsert = clientManager.ImageToDatabase(PlayerId, playerIDImage, CardIDImageBytes);
                }

                if (IsUpdate && !isTemporaryPlayer)
                {
                    SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);
                }
                else
                {
                    SyncPlayerAfterEnrollment(objEnrollmentSpyder);
                    if (stkpnlPIN.IsVisible)
                    {
                        if (!string.IsNullOrEmpty(pin.PlayerPin))
                        {
                            SyncPlayerPin(pin.PlayerPin, ClientManager.PropertyID, PlayerId, UniversalPlayerId);
                        }
                    }
                }
            }

            else
            {
                ClientManager.EnrollmentErrorMessages = errorMessages;
                PIN.ResetPin();
                EnrollPlayerNotification.Visibility = Visibility.Visible;
                ValidateControlsToRed();
                identifications.ForEach(x => x.ValidateControlsToRed());
                address.ForEach(x => x.ValidateControlsToRed());
                telephones.ForEach(x => x.ValidateControlsToRed());
                emails.ForEach(x => x.ValidateControlsToRed());
                socials.ForEach(x => x.ValidateControlsToRed());
                sms.ForEach(x => x.ValidateControlsToRed());
            }

            if (IsExpiredDate)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.IDExpiredPopup);
            }

            return result;
        }

        /// <summary>
        /// Sync player details after new enrollemnt
        /// </summary>
        /// <param name="objEnrollmentSpyder"></param>
        private void SyncPlayerAfterEnrollment(EnrollmentSpyder objEnrollmentSpyder)
        {
            // Sync player details after new enrollment
            if (objEnrollmentSpyder.IsSpyderServiceEnabled && objEnrollmentSpyder.BorrowedPropertyId != objEnrollmentSpyder.EnrolledPropertyId) // Spyder service is enabled and borrowed property is not same as hybrid property
            {
                clientManager.SyncPlayerAfterEnrollment(objEnrollmentSpyder.PlayerId, objEnrollmentSpyder.UniversalPlayerID, objEnrollmentSpyder.EnrolledPropertyId, ClientManager.LogedInUser, ClientManager.PropertyID); //push enrollment for hybrid property
            }
            else if (!objEnrollmentSpyder.IsSpyderServiceEnabled)
            {
                clientManager.SyncPlayerAfterEnrollment(objEnrollmentSpyder.PlayerId, objEnrollmentSpyder.UniversalPlayerID, objEnrollmentSpyder.EnrolledPropertyId, ClientManager.LogedInUser, ClientManager.PropertyID); //push enrollment for ATI Property
            }
        }

        private void SyncPlayerAfterUpdate(long playerID, string universalPlayerID)
        {
            try
            {
                clientManager.SyncPlayerAfterUpdate(playerID, UniversalPlayerId, "", App.UserName, 0, true, true, true, true, false, true, true);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ForceUpdate :: " + ex.Message);
            }
        }

        private void SyncPlayerPin(string PlayerPin, long DefaultPropId, long playerID, string universalPlayerID)
        {
            try
            {
                string encryptedKey = EncryptionUtil.Encrypt(PlayerPin, ClientManager.EncryptionKey);
                clientManager.SyncPlayerPin(encryptedKey, DefaultPropId, playerID, UniversalPlayerId, "", App.UserName, 0, true, true, true, true, false, true, true);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in SyncPlayerPin :: " + ex.Message);
            }
        }

        #region  Validate Enroll Controls Border Color
        public void ValidateControlsToRed()
        {

            if (string.IsNullOrEmpty(txtFirstName.Text) && lblFirstRequired.Visibility == Visibility.Visible)
            {
                txtFirstName.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtFirstName.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtLastName.Text) && lblLastRequired.Visibility == Visibility.Visible)
            {
                txtLastName.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtLastName.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtBirthDateEditor.Text) && lblBirthDateRequired.Visibility == Visibility.Visible)
            {
                txtBirthDateEditor.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtBirthDateEditor.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (PrefixTypeComboBox.SelectedIndex == 0 && lblPrefixRequired.Visibility == Visibility.Visible)
            {
                PrefixTypeComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                PrefixTypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }

            if (EnrollmentPropertyComboBox.SelectedIndex == 0 && lblEnrollmentPropertyRequired.Visibility == Visibility.Visible)
            {
                EnrollmentPropertyComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                EnrollmentPropertyComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }


            if (string.IsNullOrEmpty(txtInitialName.Text) && lblMiddleRequired.Visibility == Visibility.Visible)
            {
                txtInitialName.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtInitialName.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (SuffixComboBox.SelectedIndex == 0 && lblSuffixRequired.Visibility == Visibility.Visible)
            {
                SuffixComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                SuffixComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (GenderComboBox.SelectedIndex == 0 && lblGenderRequired.Visibility == Visibility.Visible)
            {
                GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtOccupation.Text) && lblOccupationRequired.Visibility == Visibility.Visible)
            {
                txtOccupation.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtOccupation.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
        }
        public void ResetControlsToGray()
        {
            txtFirstName.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtLastName.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtBirthDateEditor.BorderBrush = System.Windows.Media.Brushes.Gray;
            PrefixTypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            EnrollmentPropertyComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtInitialName.BorderBrush = System.Windows.Media.Brushes.Gray;
            SuffixComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtOccupation.BorderBrush = System.Windows.Media.Brushes.Gray;
        }
        #endregion

        public void updatePreferredPhone(long phoneId)
        {
            var telephones = stkpnlTelephone.Children.OfType<uctlPlayerTelephone>().ToList();
            var preferredPhone = telephones.FirstOrDefault(t => t.TelephonePrimaryID == phoneId).Preferred.IsChecked = true;
        }
        public void updatePreferredEmail(long emailId)
        {
            var eamil = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
            var preferredPhone = eamil.FirstOrDefault(t => t.HdnEmailPrimaryID == emailId).Preferred.IsChecked = true;
        }
        public void updatePreferredSocial(long socialId)
        {
            var social = stkpnlSocialNetwork.Children.OfType<uctlPlayerSocial>().ToList();
            var preferredPhone = social.FirstOrDefault(t => t.SocialPrimaryID == socialId).Preferred.IsChecked = true;
        }
        public void updatePreferredSMS(long smsId)
        {
            var sms = stkpnlSMS.Children.OfType<uctlPlayerSMS>().ToList();
            var preferredPhone = sms.FirstOrDefault(t => t.HdnSMSPrimaryID == smsId).Preferred.IsChecked = true;
        }
        public void updatePreferredAddress(long addressId)
        {
            var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
            var preferredPhone = address.FirstOrDefault(t => t.HdnAddressPrimaryID == addressId).Preferred.IsChecked = true;
        }
        public void IgnoreAndSave(List<PlayerAddress> verifiedAddress = null, List<PlayerEmail> verifiedEmail = null)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            PlayerPossibleDuplicateAccount.Visibility = Visibility.Hidden;
            if (ClientManager.IsEnrollClicked)
            {
                SetVerifiedAddressAndEmail(verifiedAddress, verifiedEmail);

                bool IsUpdate = false;
                List<IdentificationType> identificationType = new List<IdentificationType>();
                var identifications = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().ToList();
                var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();

                var telephones = stkpnlTelephone.Children.OfType<uctlPlayerTelephone>().ToList();
                var emails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
                var socials = stkpnlSocialNetwork.Children.OfType<uctlPlayerSocial>().ToList();
                var sms = stkpnlSMS.Children.OfType<uctlPlayerSMS>().ToList();
                var pin = stkpnlPIN.Children.OfType<uctlPlayerPin>().FirstOrDefault();
                var global = stkpnlGlobalPreference.Children.OfType<uctlGlobalPreference>().FirstOrDefault();
                string universalPlayerId = string.Empty;
                EnrollmentSpyder objEnrollmentSpyder = Save(PlayerId, out IsUpdate);
                PlayerId = objEnrollmentSpyder.PlayerId;
                ClientManager.EnrollmentnewPlayerId = PlayerId;
                UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId;

                if (PlayerId == 0 && string.IsNullOrEmpty(UniversalPlayerId))
                {
                    string errorMessages = string.Empty;
                    bool spiderConfigValue = clientManager.ReadSpiderConfig();
                    if (spiderConfigValue)
                        errorMessages = objEnrollmentSpyder.ErrorDescription ?? "The Spyder service has returned an error. Please  contact IT.";   //errorMessages = "The Spyder service has returned PlayerID is 0. Please contact IT.";
                    else
                        errorMessages = "Something went wrong.";

                    ClientManager.EnrollmentErrorMessages = errorMessages;
                    PIN.ResetPin();
                    EnrollPlayerNotification.Visibility = Visibility.Visible;
                    ValidateControlsToRed();
                    identifications.ForEach(x => x.ValidateControlsToRed());
                    address.ForEach(x => x.ValidateControlsToRed());
                    telephones.ForEach(x => x.ValidateControlsToRed());
                    emails.ForEach(x => x.ValidateControlsToRed());
                    socials.ForEach(x => x.ValidateControlsToRed());
                    sms.ForEach(x => x.ValidateControlsToRed());
                }
                else
                {
                    identifications.ForEach(x => x.Save(PlayerId));
                    //if (!string.IsNullOrEmpty(txtSocialSecurity.Text))
                    //{
                    //    if (identificationType != null && identificationType.Count > 0)
                    //    {
                    //        var IdentificationTypeId = identificationType.AsEnumerable().FirstOrDefault(x => Convert.ToBoolean(x.IsSSN) == true).IdentificationTypeID;
                    //        string encryptionKey = ClientManager.EncryptionKey;
                    //        string hexvalue = EncryptionUtil.Encrypt(txtSocialSecurity.Text, encryptionKey);
                    //        PlayerIdentification playerIdentification = new PlayerIdentification();
                    //        playerIdentification.PlayerId = PlayerId;
                    //        playerIdentification.IdentificationTypeId = IdentificationTypeId;
                    //        playerIdentification.IDNumber = Convert.ToString(hexvalue);
                    //        playerIdentification.CreatedBy = ClientManager.LogedInUser;
                    //        playerIdentification.CreatedDate = DateTime.Now;
                    //        clientManager.InsertIdentification(playerIdentification);
                    //    }
                    //}
                    #region ""      SSN Save        ""

                    if (!string.IsNullOrEmpty(txtSocialSecurity.Text))
                    {
                        if (identificationType != null && identificationType.Count > 0)
                        {
                            var IdentificationTypeId = identificationType.AsEnumerable().FirstOrDefault(x => Convert.ToBoolean(x.IsSSN) == true).IdentificationTypeID;
                            string encryptionKey = ClientManager.EncryptionKey;
                            string actualSSN = this.FormatSSNToNumber(txtSocialSecurity.Text);
                            string hexvalue = EncryptionUtil.Encrypt(actualSSN, encryptionKey);
                            PlayerIdentification playerIdentification = new PlayerIdentification();
                            playerIdentification.PlayerId = PlayerId;
                            playerIdentification.IdentificationTypeId = IdentificationTypeId;
                            playerIdentification.IDNumber = Convert.ToString(hexvalue);
                            playerIdentification.Primary = false;
                            playerIdentification.ExpireDate = (DateTime)SqlDateTime.MaxValue;
                            playerIdentification.PropertyId = ClientManager.PropertyID;
                            playerIdentification.Source = ClientManager.Source;
                            playerIdentification.UserID = ClientManager.LogedInUser;
                            playerIdentification.AuthorizerID = null;
                            playerIdentification.TransactionDate = DateTime.Now;
                            playerIdentification.NonUSCitizen = chkNonUsCitizen.IsChecked.GetValueOrDefault();
                            if (hdnSSNId > 0)
                            {
                                playerIdentification.ID = Convert.ToInt64(hdnSSNId);
                                playerIdentification.UpdatedBy = ClientManager.LogedInUser;
                                playerIdentification.UpdatedDate = DateTime.Now;
                                clientManager.UpdateIdentification(playerIdentification);
                            }
                            else if (!string.IsNullOrEmpty(hexvalue))
                            {
                                playerIdentification.CreatedBy = ClientManager.LogedInUser;
                                playerIdentification.CreatedDate = DateTime.Now;
                                clientManager.InsertIdentification(playerIdentification);
                            }
                        }
                    }

                    #endregion
                    if (stkpnlAddress.IsVisible)
                        address.ForEach(x => x.Save(PlayerId, x.VerificationStatusId));
                    if (stkpnlTelephone.IsVisible)
                        telephones.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlEmailAddress.IsVisible)
                        emails.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId, x.VerificationStatusId));
                    if (stkpnlSocialNetwork.IsVisible)
                        socials.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlSMS.IsVisible)
                        sms.OrderByDescending(x => x.Preferred.IsChecked == false).ToList().ForEach(x => x.Save(PlayerId));
                    if (stkpnlPIN.IsVisible)
                        pin.Save(PlayerId);
                    if (stkpnlGlobalPreference.IsVisible)
                        global.Save(PlayerId, AddressId, EmailId, TelephoneId, SocialId, SMSId);

                    if (IsUpdate && !isTemporaryPlayer)
                    {
                        SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);
                    }
                    else
                    {
                        SyncPlayerAfterEnrollment(objEnrollmentSpyder);
                        if (stkpnlPIN.IsVisible)
                        {
                            if (!string.IsNullOrEmpty(pin.PlayerPin))
                            {
                                SyncPlayerPin(pin.PlayerPin, ClientManager.PropertyID, PlayerId, UniversalPlayerId);
                            }
                        }
                    }

                    this.Visibility = Visibility.Hidden;
                    var info = new PlayerInfo();
                    info.UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId;
                    var searchPlayer = clientManager.searchPlayer(info);
                    ClientManager.objPlayerSearch = searchPlayer[0];
                    if (searchPlayer != null && searchPlayer.Count > 0
                        && ClientManager.EnrollPrintStatus != "EnrollPrint")
                    {
                        ClientManager.EnrollmentPlayerSearch = "enroll";
                        var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                        home.DashBoardLoading(searchPlayer[0]);
                    }
                    else
                    {
                        UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PrintEnrollPlayerCard);
                    }
                }
            }
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        private void SetVerifiedAddressAndEmail(List<PlayerAddress> verifiedAddress, List<PlayerEmail> verifiedEmail)
        {
            var ucAddress = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
            ucAddress.ForEach(addr =>
            {
                if (!verifiedAddress.IsNullOrEmpty()
                     && verifiedAddress.Any(a => a.ControlName.Equals(addr.Name)))
                {
                    var addres = verifiedAddress.FirstOrDefault(v => v.ControlName.Equals(addr.Name));
                    if (addres != null)
                    {
                        addr.BindVerifiedAddress(addres);
                    }
                }
            });

            var ucEmails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
            ucEmails.ForEach(em =>
            {
                if (!verifiedEmail.IsNullOrEmpty()
                     && verifiedEmail.Any(a => a.ControlName.Equals(em.Name)))
                {
                    var email = verifiedEmail.FirstOrDefault(v => v.ControlName.Equals(em.Name));
                    if (email != null)
                    {
                        em.BindVerifiedEmail(email);
                    }
                }
            });
        }

        public EnrollmentSpyder Save(long playerId, out bool IsUpdate)
        {
            IsUpdate = false;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            try
            {
                var objPlayerInfo = new PlayerEnrollmentInfo
                {

                    TitleId = Convert.ToInt64(PrefixTypeComboBox.SelectedValue),
                    FIRSTNAME = NormalizeLength(Convert.ToString(txtFirstName.Text), ClientManager.PlayerFirstNameMaxLength),
                    MIDDLENAME = NormalizeLength(Convert.ToString(txtInitialName.Text), ClientManager.PlayerLastNameMaxLength),
                    LASTNAME = Convert.ToString(txtLastName.Text),
                    Suffix = Convert.ToString(SuffixComboBox.SelectedValue),
                    DATEOFBIRTH = txtBirthDateEditor.Text == String.Empty ? DateTime.MinValue : Convert.ToDateTime(txtBirthDateEditor.Text),
                    Gender = Convert.ToString(GenderComboBox.SelectedValue),
                    EnrollmentTypeId = Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue),
                    Source = ClientManager.Source,
                    UserID = ClientManager.LogedInUser,
                    AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null,
                    TransactionDate = DateTime.Now,
                    Occupation = Convert.ToString(txtOccupation.Text),
                    SourcePropertyID = ClientManager.PropertyID,
                    LoggedInUserId = ClientManager.LoggedInUserId

                };

                if (EnrollmentPropertyComboBox.SelectedValue != null && !string.IsNullOrWhiteSpace(EnrollmentPropertyComboBox.SelectedValue.ToString()))
                {
                    objPlayerInfo.EnrollmentPropertyId = stkpnlEnrollmentProperty.Visibility == Visibility.Visible ? Convert.ToInt64(EnrollmentPropertyComboBox.SelectedValue) : ClientManager.PropertyID;
                }

                if (ClientManager.AccountDetails.PlayerId != 0)
                {
                    IsUpdate = true;
                    objPlayerInfo.PlayerId = ClientManager.AccountDetails.PlayerId;
                    objPlayerInfo.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                    ClientManager.EnrollmentnewUniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                    objPlayerInfo.UpdatedBy = App.UserName;
                    objPlayerInfo.UpdatedDate = DateTime.Now;
                    playerId = Convert.ToInt64(clientManager.UpdatePlayer(objPlayerInfo));
                    objEnrollmentSpyder.PlayerId = playerId;
                    objEnrollmentSpyder.UniversalPlayerID = ClientManager.AccountDetails.UniversalId;
                    objEnrollmentSpyder.EnrolledPropertyId = objPlayerInfo.EnrollmentPropertyId;
                }
                else
                {
                    IsUpdate = false;
                    objPlayerInfo.CreatedBy = App.UserName;
                    objPlayerInfo.CreatedDate = DateTime.Now;
                    objEnrollmentSpyder = clientManager.InsertPlayer(objPlayerInfo);
                    playerId = objEnrollmentSpyder.PlayerId;
                }


            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in Save. -->" + ex.Message);
            }
            return objEnrollmentSpyder;
        }
        public void RequiredLabelAndIsOptInPerferredVisiblity(long enrollmentid)
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool IsIdentity1RequiredCheck = false;
                bool IsIdentity2RequiredCheck = false;
                bool IsGenderRequiredCheck = false;
                bool IsEnrollmentPropertyRequiredCheck = false;
                bool IsOccupationRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Occupation").IsRequired;
                IsEnrollmentPropertyRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Enrollment Property").IsRequired;
                if (enrollmentTypeCriteria.EnrollmentTypeFieldList.Count > 0)
                {
                    IsIdentity1RequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 1").IsRequired;
                    IsIdentity2RequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 2").IsRequired;
                    IsGenderRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Gender").IsRequired;
                }

                this.IsSSN_Required = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SSN").IsRequired;
                bool IsSSNOptional = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SSN").IsOptional;
                bool IsIdentificationHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Identification").IsNotVisible;

                ADGroupFunctions function_Pin = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PINADD");
                OtherCriteria otherCriteria = clientManager.GetOtherCriteria();
                App.OtherCriteria = otherCriteria;
                bool IsEnablePreference = App.OtherCriteria.EnableContactPreference;
                List<EnrollmentType> enrollmentType = App.EnrollmentType;
                if (!IsIdentity1RequiredCheck)
                {
                    lblFirstRequired.Visibility = Visibility.Collapsed;
                    lblLastRequired.Visibility = Visibility.Collapsed;
                    lblBirthDateRequired.Visibility = Visibility.Collapsed;
                }

                lblEnrollmentPropertyRequired.Visibility = IsEnrollmentPropertyRequiredCheck ? Visibility.Visible : Visibility.Collapsed;

                if (!IsIdentity2RequiredCheck)
                {
                    lblPrefixRequired.Visibility = Visibility.Collapsed;
                    lblMiddleRequired.Visibility = Visibility.Collapsed;
                    lblSuffixRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblPrefixRequired.Visibility = Visibility.Visible;
                    lblMiddleRequired.Visibility = Visibility.Visible;
                    lblSuffixRequired.Visibility = Visibility.Visible;
                }

                if (!IsGenderRequiredCheck)
                    lblGenderRequired.Visibility = Visibility.Collapsed;
                else
                    lblGenderRequired.Visibility = Visibility.Visible;
                if (!IsOccupationRequiredCheck)
                    lblOccupationRequired.Visibility = Visibility.Collapsed;
                else
                    lblOccupationRequired.Visibility = Visibility.Visible;
                if (!IsEnablePreference)
                    stkpnlGlobalPreference.Visibility = Visibility.Collapsed;
                else
                    stkpnlGlobalPreference.Visibility = Visibility.Visible;

                if (!IsIdentificationHidden && (IsSSNOptional || this.IsSSN_Required))
                {
                    SSN_Grid.Visibility = Visibility.Visible;
                    this.UpdateNonCitizenDependencies();
                }
                else
                {
                    SSN_Grid.Visibility = Visibility.Collapsed;
                    lblSocialSecurityRequired.Visibility = Visibility.Collapsed;
                }
                if (function_Pin != null && !enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "PIN").IsNotVisible)
                {
                    stkpnlPIN.Visibility = Visibility.Visible;
                }
                else
                {
                    stkpnlPIN.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in RequiredLabelAndIsOptInPerferredVisiblity. -->" + ex.Message);
            }
        }

        public int GetDifferenceInYears(DateTime startDate, DateTime endDate)
        {
            //Excel documentation says "COMPLETE calendar years in between dates"
            int years = endDate.Year - startDate.Year;

            if (startDate.Month == endDate.Month &&// if the start month and the end month are the same
                endDate.Day < startDate.Day)// BUT the end day is less than the start day
            {
                years--;
            }
            else if (endDate.Month < startDate.Month)// if the end month is less than the start month
            {
                years--;
            }

            return years;
        }

        public string Validate()
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
            int MinimumAge;
            if (App.OtherCriteria.ExceptionCount > 0)
            {
                if (App.OtherCriteria.enrollmentException != null && App.OtherCriteria.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)))
                {
                    MinimumAge = App.OtherCriteria.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)).Age;
                }
                else
                    MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            }
            else
                MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            var lbl = new Label();
            int age = 0;
            if (!FormValidator.IsValidDateTime(txtBirthDateEditor.Text, lbl, "Birth Date"))
            {
                age = GetDifferenceInYears(Convert.ToDateTime(txtBirthDateEditor.Text), DateTime.Now);
                ClientManager.PlayerDateOfBirthEnrollment = Convert.ToDateTime(txtBirthDateEditor.Text);
                //age = DateTime.Now.Year - Convert.ToDateTime(txtBirthDateEditor.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtBirthDateEditor.Text).DayOfYear ? 1 : 0);
            }

            bool IsIdentity1RequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 1").IsRequired;
            bool IsIdentity2RequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 2").IsRequired;
            bool IsGenderRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Gender").IsRequired;
            bool IsOccupationRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Occupation").IsRequired;
            var _out = "";
            var sb = new StringBuilder();
            if (IsIdentity1RequiredCheck)
            {
                sb.Append(string.Format("{0}", FormValidator.IsRequired(txtFirstName, lbl, ",First Name") ? lbl.Content : string.Empty));
                sb.Append(string.Format("{0}", FormValidator.IsRequired(txtLastName, lbl, ",Last Name") ? lbl.Content : string.Empty));
                if (FormValidator.IsRequiredDateTime(txtBirthDateEditor.Text, lbl, "Birth Date"))
                    sb.Append(string.Format("{0}", ",Birth Date"));
                else if (FormValidator.IsValidDateTime(txtBirthDateEditor.Text, lbl, "Birth Date"))
                    sb.Append(string.Format("{0}", ",Birth Date"));
                else if (MinimumAge > age)
                {
                    sb.Append(string.Format("{0}", ",Birth Date is Under Age"));
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }
            }
            if (IsIdentity2RequiredCheck)
            {
                sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(PrefixTypeComboBox, lbl, "Prefix") ? ",Prefix" : string.Empty));
                sb.Append(string.Format("{0}", FormValidator.IsRequired(txtInitialName, lbl, ",Middle Name") ? lbl.Content : string.Empty));
                sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(SuffixComboBox, lbl, "Suffix") ? ",Suffix" : string.Empty));
            }
            if (IsGenderRequiredCheck)
            {
                sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(GenderComboBox, lbl, "Gender") ? ",Gender" : string.Empty));
            }

            if (IsOccupationRequiredCheck)
            {
                sb.Append(string.Format("{0}", FormValidator.IsRequired(txtOccupation, lbl, "Occupation") ? ",Occupation" : string.Empty));
            }

            if (SSN_Grid.Visibility == Visibility.Visible)
            {
                txtSocialSecurity.ToolTip = string.Empty;
                if (ssnMaskedValue.Equals(txtSocialSecurity.Text))
                {
                    if (lblSocialSecurityRequired.Visibility == Visibility.Visible && !chkNonUsCitizen.IsChecked.GetValueOrDefault())
                    {
                        txtSocialSecurity.Text = string.Empty;
                        sb.Append(string.Format("{0}", FormValidator.IsRequired(txtSocialSecurity, lbl, "Social Security #") ? ",Social Security #" : string.Empty));
                        txtSocialSecurity.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                        txtSocialSecurity.Text = ssnMaskedValue;
                    }
                    else
                    {
                        txtSocialSecurity.BorderBrush = Brushes.Transparent;
                    }
                }
                else
                {
                    if (!FormValidator.ValidateSSNFormat(txtSocialSecurity, lbl, "Social Security #"))
                    {
                        sb.Append(",Social Security #");
                        txtSocialSecurity.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                        txtSocialSecurity.ToolTip = Client.Resources.Resource.SSN_FORMAT_MSG;
                    }
                    else
                    {
                        txtSocialSecurity.BorderBrush = Brushes.Transparent;
                    }
                }
            }

            _out = sb.ToString();
            return (_out.Length > 1 ? _out.Substring(1, _out.Length - 1) : string.Empty);
        }

        private string ValidateGlobalPreference()
        {
            string message = string.Empty;
            var globalPreference = stkpnlGlobalPreference.Children.OfType<uctlGlobalPreference>().ToList();
            if ((globalPreference.Any(x => Convert.ToBoolean(x.chkAddress.IsVisible))) && (globalPreference.Any(x => Convert.ToBoolean(x.chkAddress.IsChecked))))
            {
                var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
                if (!address.Any(x => Convert.ToBoolean(x.Preferred.IsChecked)))
                    message = ",Address cannot be Global Preferred until it mark as preferred.";

                else if (!address.Any(x => Convert.ToBoolean(x.Preferred.IsChecked) && x.TypeComboBox.SelectedIndex > 0 && (x.txtAddressLine1.Text != string.Empty)))
                    message = ",Address cannot be Global Preferred without valid address detail.";
            }
            else if ((globalPreference.Any(x => Convert.ToBoolean(x.chkEmail.IsVisible))) && (globalPreference.Any(x => Convert.ToBoolean(x.chkEmail.IsChecked))))
            {
                var emails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
                if (!emails.Any(x => Convert.ToBoolean(x.Preferred.IsChecked)))
                    message = ",Email cannot be Global Preferred until it mark as preferred.";

                else if (!emails.Any(x => Convert.ToBoolean(x.Preferred.IsChecked) && x.TypeComboBox.SelectedIndex > 0 && (x.txtEmailAddress.Text != string.Empty)))
                    message = ",Email cannot be Global Preferred without valid email details.";
            }
            else if ((globalPreference.Any(x => Convert.ToBoolean(x.chkSMS.IsVisible))) && (globalPreference.Any(x => Convert.ToBoolean(x.chkSMS.IsChecked))))
            {
                var sms = stkpnlSMS.Children.OfType<uctlPlayerSMS>().ToList();
                if (!sms.Any(x => Convert.ToBoolean(x.Preferred.IsChecked)))
                    message = ",SMS cannot be Global Preferred until it mark as preferred.";

                else if (!sms.Any(x => Convert.ToBoolean(x.Preferred.IsChecked) && x.TypeComboBox.SelectedIndex > 0 && (x.txtAccount.Text != string.Empty)))
                    message = ",SMS cannot be Global Preferred without valid sms details.";
            }
            else if ((globalPreference.Any(x => Convert.ToBoolean(x.chkSocial.IsVisible))) && (globalPreference.Any(x => Convert.ToBoolean(x.chkSocial.IsChecked))))
            {
                var socials = stkpnlSocialNetwork.Children.OfType<uctlPlayerSocial>().ToList();
                if (!socials.Any(x => Convert.ToBoolean(x.Preferred.IsChecked)))
                    message = ",Social cannot be Global Preferred until it mark as preferred.";

                else if (!socials.Any(x => Convert.ToBoolean(x.Preferred.IsChecked) && x.TypeComboBox.SelectedIndex > 0 && (x.txtAccount.Text != string.Empty)))
                    message = ",Social cannot be Global Preferred without valid social details.";
            }
            else if ((globalPreference.Any(x => Convert.ToBoolean(x.chkTelephone.IsVisible))) && (globalPreference.Any(x => Convert.ToBoolean(x.chkTelephone.IsChecked))))
            {
                var telephones = stkpnlTelephone.Children.OfType<uctlPlayerTelephone>().ToList();
                if (!telephones.Any(x => Convert.ToBoolean(x.Preferred.IsChecked)))
                    message = ",Telephone cannot be Global Preferred until it mark as preferred.";

                else if (!telephones.Any(x => Convert.ToBoolean(x.Preferred.IsChecked) && x.TypeComboBox.SelectedIndex > 0 && (x.txtTelephoneNumber.Text != string.Empty)))
                    message = ",Telephone cannot be Global Preferred without valid telephone details.";
            }
            return message;
        }

        private string ValidateType()
        {
            string message = string.Empty;
            if (stkpnlAddress.IsVisible)
            {
                var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
                var anyDuplicate = address.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").Where(y => y.chkTempAddress.IsChecked == false).GroupBy(x => x.TypeComboBox.Text).Any(g => g.Count() > 1);
                if (anyDuplicate)
                    message += ",Address Type cannot be duplicate.";
            }
            if (stkpnlEmailAddress.IsVisible)
            {
                var emails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();
                var anyDuplicate = emails.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").GroupBy(x => x.TypeComboBox.Text).Any(g => g.Count() > 1);
                if (anyDuplicate)
                    message += ",Email Type cannot be duplicate.";
            }
            if (stkpnlSMS.IsVisible)
            {
                var sms = stkpnlSMS.Children.OfType<uctlPlayerSMS>().ToList();
                var anyDuplicate = sms.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").GroupBy(x => x.TypeComboBox.Text).Any(g => g.Count() > 1);
                if (anyDuplicate)
                    message += ",SMS Type cannot be duplicate.";
            }
            if (stkpnlSocialNetwork.IsVisible)
            {
                var socials = stkpnlSocialNetwork.Children.OfType<uctlPlayerSocial>();
                var anyDuplicate = socials.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").GroupBy(x => x.TypeComboBox.Text).Any(g => g.Count() > 1);
                if (anyDuplicate)
                    message += ",Social Type cannot be duplicate.";
            }
            if (stkpnlTelephone.IsVisible)
            {
                var telephones = stkpnlTelephone.Children.OfType<uctlPlayerTelephone>();
                var anyDuplicate = telephones.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").GroupBy(x => x.TypeComboBox.Text).Any(g => g.Count() > 1);
                if (anyDuplicate)
                    message += ",Phone Type cannot be duplicate.";
            }
            return message;
        }
        public long DefaultEnrollmentValueId(EnrollmentDefaultEnums enrollmentDefaultEnums)
        {
            long defaultValue = 0;
            long propertyId = ClientManager.PropertyID;
            if (App.EnrollmentDefaultList?.Any() == true)
            {
                var enrollmentDefault = App.EnrollmentDefaultList.Where(x => x.EnrollmentDefaultKey == enrollmentDefaultEnums.ToString());
                if (enrollmentDefault != null)
                {
                    switch (enrollmentDefaultEnums)
                    {
                        case EnrollmentDefaultEnums.EmailType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                List<ATI.Loyalty.Lite.Entity.EmailType> emailTypeList = clientManager.GetEmailTypeList(propertyId, null);
                                if (!emailTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = emailTypeList.Where(x => x.EmailTypeMasterID == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        defaultValue = SelectedItem.EmailTypeID;
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.SMSType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                List<SmsType> smsTypeList = clientManager.GetSMSTypeList();
                                if (!smsTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = smsTypeList.Where(x => x.SmsTypeID == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        defaultValue = SelectedItem.SmsTypeID;
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.TelephoneType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                List<PhoneType> phoneTypeList = clientManager.GetPhoneTypeList(propertyId, null);
                                if (!phoneTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = phoneTypeList.Where(x => x.PhoneTypeMasterID == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue).FirstOrDefault();

                                    if (SelectedItem != null)
                                    {
                                        defaultValue = SelectedItem.PhoneTypeID;
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.SocialNetworkType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                List<SocialType> socialTypeList = clientManager.GetSocialTypeList();
                                if (!socialTypeList.IsNullOrEmpty())
                                {
                                    var SelectedItem = socialTypeList.Where(x => x.SocialTypeID == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        defaultValue = SelectedItem.SocialTypeID;
                                    }
                                }
                            }
                            break;

                        default: break;
                    }

                }
            }
            return defaultValue;
        }
        private string ValidatePrefered()
        {
            var addressList = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, null);
            var telephonesList = clientManager.GetPhone(ClientManager.AccountDetails.PlayerId, null);
            var emailsList = clientManager.GetEmail(ClientManager.AccountDetails.PlayerId, null);
            var socialsList = clientManager.GetSocial(ClientManager.AccountDetails.PlayerId, null);
            var smsList = clientManager.GetSms(ClientManager.AccountDetails.PlayerId, null);
            string message = string.Empty;
            if (stkpnlAddress.IsVisible)
            {
                var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().Where(x => x.IsValidAddress()).ToList();

                if (address.Any())
                {
                    if (address.Where(x => Convert.ToBoolean(x.Preferred.IsChecked)).Count() > 1)
                        message = ",More than 1 address cannot be preferred.";

                    if ((ClientManager.EnrollmentMode != EditMode
                                && !address.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode == EditMode
                                && address.Count > addressList.Count
                                && !address.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false))))
                    {
                        message += ",1 preferred address is required.";
                    }
                }
            }
            if (stkpnlEmailAddress.IsVisible)
            {
                var emails = stkpnlEmailAddress.Children
                                        .OfType<uctlPlayerEmail>()
                                        .Where(x => !Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !Convert.ToString(x.TypeComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !string.IsNullOrEmpty(x.txtEmailAddress.Text))
                                        .ToList();
                //Check for enrollmnet defaults and filter out the list

                long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.EmailType);
                if (defaultValue != 0)
                {
                    var existingDefaultEmails = emails.Where(x => Convert.ToString(x.TypeComboBox.SelectedValue) == defaultValue.ToString());
                    if (existingDefaultEmails?.Any() == true)
                    {
                        var existingDefaultEmail = existingDefaultEmails.FirstOrDefault();
                        if (existingDefaultEmail != null && string.IsNullOrEmpty(existingDefaultEmail.txtEmailAddress.Text) && Convert.ToString(existingDefaultEmail.StatusComboBox.SelectedValue).IsIn("0", "-1"))
                        {
                            emails = emails.Except(existingDefaultEmails).ToList();
                        }
                    }
                }

                if (emails.Any())
                {
                    if (emails.Where(x => Convert.ToBoolean(x.Preferred.IsChecked)).Count() > 1)
                        message += ",More than 1 email cannot be preferred.";

                    var validEmailsStatusList = emails.Where(x => Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("2"));
                    if (validEmailsStatusList != null && validEmailsStatusList.Where(x => string.IsNullOrEmpty(x.txtEmailAddress.Text)).Any())
                    {
                        message += ",blank value of Email Address is not allowed in case of selected status Yes.";
                    }
                    if ((validEmailsStatusList.Any() && !validEmailsStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode != EditMode
                                && !validEmailsStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode == EditMode
                                && emails.Count > emailsList.Count
                                && !validEmailsStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false))))
                    {
                        message += ",1 preferred email is required.";
                    }
                }
            }
            if (stkpnlSMS.IsVisible)
            {
                var sms = stkpnlSMS.Children
                                .OfType<uctlPlayerSMS>()
                                .Where(x => !Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !Convert.ToString(x.TypeComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !string.IsNullOrEmpty(x.txtAccount.Text))
                                .ToList();
                //Check for enrollmnet defaults and filter out the list

                long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.SMSType);
                if (defaultValue != 0)
                {
                    var existingDefaultSMSes = sms.Where(x => Convert.ToString(x.TypeComboBox.SelectedValue) == defaultValue.ToString());
                    if (existingDefaultSMSes?.Any() == true)
                    {
                        var existingDefaultSMS = existingDefaultSMSes.FirstOrDefault();
                        if (existingDefaultSMS != null && string.IsNullOrEmpty(existingDefaultSMS.txtAccount.Text) && Convert.ToString(existingDefaultSMS.StatusComboBox.SelectedValue).IsIn("0", "-1"))
                        {
                            sms = sms.Except(existingDefaultSMSes).ToList();
                        }
                    }
                }

                if (sms.Any())
                {
                    if (sms.Where(x => Convert.ToBoolean(x.Preferred.IsChecked)).Count() > 1)
                        message += ",More than 1 sms cannot be preferred.";

                    var validSMSStatusList = sms.Where(x => Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("2"));
                    if (validSMSStatusList != null && validSMSStatusList.Where(x => string.IsNullOrEmpty(x.txtAccount.Text)).Any())
                    {
                        message += ",blank value of SMS number is not allowed in case of selected status Yes.";
                    }
                    if ((validSMSStatusList.Any() && !validSMSStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode != EditMode
                                && !validSMSStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode == EditMode
                                && sms.Count > smsList.Count
                                && !validSMSStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false))))
                    {
                        message += ",1 preferred sms is required.";
                    }
                }
            }
            if (stkpnlSocialNetwork.IsVisible)
            {
                var socials = stkpnlSocialNetwork.Children
                                            .OfType<uctlPlayerSocial>()
                                            .Where(x => !Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !Convert.ToString(x.TypeComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !string.IsNullOrEmpty(x.txtAccount.Text))
                                            .ToList();
                //Check for enrollmnet defaults and filter out the list

                long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.SocialNetworkType);
                if (defaultValue != 0)
                {
                    var existingDefaultSocials = socials.Where(x => Convert.ToString(x.TypeComboBox.SelectedValue) == defaultValue.ToString());
                    if (existingDefaultSocials?.Any() == true)
                    {
                        var existingDefaultSocial = existingDefaultSocials.FirstOrDefault();
                        if (existingDefaultSocial != null && string.IsNullOrEmpty(existingDefaultSocial.txtAccount.Text) && Convert.ToString(existingDefaultSocial.StatusComboBox.SelectedValue).IsIn("-1", "0"))
                        {
                            socials = socials.Except(existingDefaultSocials).ToList();
                        }
                    }
                }

                if (socials.Any())
                {
                    if (socials.Where(x => Convert.ToBoolean(x.Preferred.IsChecked)).Count() > 1)
                        message += ",More than 1 social cannot be preferred.";

                    var validSocialStatusList = socials.Where(x => Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("2"));


                    if (validSocialStatusList != null && validSocialStatusList.Where(x => string.IsNullOrEmpty(x.txtAccount.Text)).Any())
                    {
                        message += ",blank value of Social Account number is not allowed in case of selected status Yes.";
                    }
                    if ((validSocialStatusList.Any() && !validSocialStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode != EditMode
                                && !validSocialStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode == EditMode
                                && socials.Count > socialsList.Count
                                && !validSocialStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false))))
                    {
                        message += ",1 preferred social is required.";
                    }
                }
            }
            if (stkpnlTelephone.IsVisible)
            {
                var telephones = stkpnlTelephone.Children
                                            .OfType<uctlPlayerTelephone>()
                                            .Where(x => !Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !Convert.ToString(x.TypeComboBox.SelectedValue).IsIn("-1", "0")
                                                    || !string.IsNullOrEmpty(x.txtTelephoneNumber.Text))
                                            .ToList();
                //Check for enrollmnet defaults and filter out the list

                long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.TelephoneType);
                if (defaultValue != 0)
                {
                    var existingDefaultPhones = telephones.Where(x => Convert.ToString(x.TypeComboBox.SelectedValue) == defaultValue.ToString());
                    if (existingDefaultPhones?.Any() == true)
                    {
                        var existingDefaultPhone = existingDefaultPhones.FirstOrDefault();
                        if (existingDefaultPhone != null && string.IsNullOrEmpty(existingDefaultPhone.txtTelephoneNumber.Text) && Convert.ToString(existingDefaultPhone.StatusComboBox.SelectedValue).IsIn("0", "-1"))
                        {
                            telephones = telephones.Except(existingDefaultPhones).ToList();
                        }
                    }
                }
                if (telephones.Any())
                {
                    if (telephones.Where(x => Convert.ToBoolean(x.Preferred.IsChecked)).Count() > 1)
                        message += ",More than 1 telephone cannot be preferred.";

                    var validTelephoneStatusList = telephones.Where(x => Convert.ToString(x.StatusComboBox.SelectedValue).IsIn("2"));
                    if (validTelephoneStatusList != null && validTelephoneStatusList.Where(x => string.IsNullOrEmpty(x.txtTelephoneNumber.Text)).Any())
                    {
                        message += ",blank value of Phone number is not allowed in case of selected status Yes.";
                    }

                    if ((validTelephoneStatusList.Any() && !validTelephoneStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode != EditMode
                                && !validTelephoneStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false)))
                        || (ClientManager.EnrollmentMode == EditMode
                                && telephones.Count > telephonesList.Count
                                && !validTelephoneStatusList.Any(x => x.Preferred.IsChecked.GetValueOrDefault(false))))
                    {
                        message += ",1 preferred telephone is required.";
                    }
                }
            }
            return message;
        }
        private string ValidateTempAddress()
        {
            string message = string.Empty;
            if (stkpnlAddress.IsVisible)
            {
                var tempAddress = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
                var tempAddresscount = tempAddress.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").Count();
                var count = tempAddress.Where(x => Convert.ToBoolean(x.chkTempAddress.IsChecked) && Convert.ToString(x.lblhidnvalue.Content) != "delete").Count();

                if (tempAddresscount == count)
                {
                    message += ",Atleast a single address should be permanent.";
                }
            }
            return message;
        }

        private string ValidateIdentification()
        {
            string message = string.Empty;
            if (stkpnlIdentification.IsVisible)
            {
                var type = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().ToList();
                var anyDuplicate = type.Where(x => Convert.ToString(x.lblhidnvalue.Content) != "delete").GroupBy(x => x.TypeComboBox.SelectedValue.ToString()).Any(g => g.Count() > 1);

                if (anyDuplicate)
                {
                    message += ",Identification type should be different.";
                }
            }
            return message;
        }

        private void BindGender()
        {
            try
            {
                List<TypeInfo> lst = clientManager.GetGenderList();
                if (lst.Count > 0)
                {
                    lst.Insert(0, new TypeInfo { TypeName = "-- Select One --" });
                    GenderComboBox.ItemsSource = lst;
                    GenderComboBox.DisplayMemberPath = "TypeName";
                    GenderComboBox.SelectedValuePath = "TypeDesc";
                    GenderComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        private void BindPrefixType(long? propertyId)
        {
            try
            {
                List<Prefix> lst = clientManager.GetPrefixList(propertyId);
                if (lst.Count > 0)
                {
                    lst.Insert(0, new Prefix { TitleDesc = "-- Select One --" });
                    PrefixTypeComboBox.ItemsSource = lst;
                    PrefixTypeComboBox.DisplayMemberPath = "TitleDesc";
                    PrefixTypeComboBox.SelectedValuePath = "TitleID";
                    PrefixTypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        /// <summary>
        /// Converts to property.
        /// </summary>
        /// <param name="propertyDataset">The property dataset.</param>
        /// <returns></returns>
        private List<propertyIdDet> ConvertDataSetToProperty(DataSet propertyDataset)
        {
            List<propertyIdDet> properties = new List<propertyIdDet>();
            for (int i = 0; i < propertyDataset.Tables[0].Rows.Count; i++)
            {
                propertyIdDet propData = new propertyIdDet();
                propData.PropertyID = propertyDataset.Tables[0].Rows[i]["PropertyId"] != DBNull.Value ? Convert.ToInt64(propertyDataset.Tables[0].Rows[i]["PropertyId"]) : 0;
                propData.PropertyName = propertyDataset.Tables[0].Rows[i]["PropertyName"] != DBNull.Value ? propertyDataset.Tables[0].Rows[i]["PropertyName"].ToString() : string.Empty;
                properties.Add(propData);
            }

            return properties;
        }

        /// <summary>
        /// Binds the enrollment properties.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        private void BindEnrollmentProperties(long? propertyId = null)
        {
            try
            {
                if (stkpnlEnrollmentProperty.Visibility == Visibility.Visible)
                {
                    DataSet activeUserPropertiesDataSet = clientManager.GetActivePropertiesByName(string.Empty, string.Join(",", App.AssignedProperty.Select(x => x.PropertyID)));
                    List<propertyIdDet> activeUserProperties = this.ConvertDataSetToProperty(activeUserPropertiesDataSet);
                    this.BindProperty(activeUserProperties);
                    EnrollmentPropertyComboBox.SelectedValue = ClientManager.PropertyID;
                    if (propertyId.HasValue && propertyId.GetValueOrDefault() > 0)
                    {
                        bool isPropertyActive = activeUserProperties.Any(x => x.PropertyID == propertyId.GetValueOrDefault());

                        // If Property is Inactive , then rebind DropDown including Inactive property by default.
                        if (!isPropertyActive)
                        {
                            List<UC_X_Property> propList = clientManager.GetAnyProperties(PropertyID: propertyId.GetValueOrDefault());
                            this.AddCustomProperty(propList.FirstOrDefault().PropertyName, propList.FirstOrDefault().PropertyID);
                        }

                        EnrollmentPropertyComboBox.SelectedValue = propertyId;
                    }
                    else if (ClientManager.EnrollmentMode == EditMode)
                    {
                        this.AddCustomProperty(string.Empty, 0);
                        EnrollmentPropertyComboBox.SelectedValue = 0;
                    }
                }
                else
                {
                    if (propertyId.HasValue && propertyId.GetValueOrDefault() > 0)
                    {
                        EnrollmentPropertyComboBox.SelectedValue = propertyId;
                    }
                    else if (ClientManager.EnrollmentMode != EditMode)
                    {
                        EnrollmentPropertyComboBox.SelectedValue = ClientManager.PropertyID;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindEnrollmentProperties -->" + ex.Message);
            }
        }

        /// <summary>
        /// Adds the custom property.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="PropertyId">The property identifier.</param>
        private void AddCustomProperty(string propertyName, long? PropertyId)
        {
            List<propertyIdDet> unitedProperties = new List<propertyIdDet>();
            unitedProperties.AddRange(App.AssignedProperty);
            unitedProperties.Add(new propertyIdDet() { PropertyName = propertyName, PropertyID = PropertyId.GetValueOrDefault() });
            unitedProperties = unitedProperties.OrderBy(x => x.PropertyName).ToList<propertyIdDet>();
            this.BindProperty(unitedProperties);
        }

        /// <summary>
        /// Binds the property.
        /// </summary>
        /// <param name="properties">The properties.</param>
        private void BindProperty(List<propertyIdDet> properties)
        {
            EnrollmentPropertyComboBox.ItemsSource = properties;
            EnrollmentPropertyComboBox.DisplayMemberPath = "PropertyName";
            EnrollmentPropertyComboBox.SelectedValuePath = "PropertyID";
        }

        private void BindSuffix(long? propertyId)
        {
            try
            {
                List<Suffix> lst = clientManager.GetSuffixList(propertyId);
                if (lst.Count > 0)
                {

                    lst.Insert(0, new Suffix { SuffixDesc = "-- Select One --" });
                    SuffixComboBox.ItemsSource = lst;
                    SuffixComboBox.DisplayMemberPath = "SuffixDesc";
                    SuffixComboBox.SelectedValuePath = "SuffixID";
                    SuffixComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        /// <summary>
        /// Binds the enrollment type list.
        /// </summary>
        private void BindEnrollmentTypeList()
        {
            try
            {
                long enrolledProperty = ClientManager.PropertyID;
                List<EnrollmentType> enrollmentTypes;
                ADGroupFunctions function;
                ADGroupFunctions function1;

                if (ClientManager.EnrollmentMode == EditMode)
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITSTANDARDACCOUNT");
                    function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT");
                }
                else
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ENROLLSTANDARDACCOUNT");
                    function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ENROLLCREDITACCOUNT");
                }
                if (ClientManager.EnrollmentMode == EditMode && ClientManager.EnrollTypeID != 0)
                {
                    List<EnrollmentType> lstPlayerEnrollmentType = clientManager.GetEnrollmentTypeList(true, null, ClientManager.EnrollTypeID);
                    if (lstPlayerEnrollmentType != null && lstPlayerEnrollmentType.Count > 0)
                    {
                        enrolledProperty = lstPlayerEnrollmentType[0].PropertyId;
                    }
                }

                //Remove the Kiosk Enrollment Types corresponding to the Enrolled Property or Default Property.
                enrollmentTypes = clientManager.GetEnrollmentTypeList(true, enrolledProperty, null);
                List<LoyaltyConfiguration> kioskEnrollmentConfig = clientManager.SearchConfiguration(new LoyaltyConfiguration() { Code = KIOSK_ENROLLMENT_TYPE });
                List<UC_X_ConfigPropDetail> propertyConfig = clientManager.GetPropertyConfig(KIOSK_ENROLLMENT_TYPE, enrolledProperty);
                string kioskEnrollmentName = kioskEnrollmentConfig != null && kioskEnrollmentConfig.Any() ? kioskEnrollmentConfig.FirstOrDefault().ConfigValue1 : string.Empty;
                string enrollmentType = propertyConfig.Any() ? propertyConfig.FirstOrDefault().ConfigValue1 : kioskEnrollmentName;

                if (ClientManager.EnrollmentMode == EditMode)
                    enrollmentTypes.RemoveAll(x => x.EnrollmentName == enrollmentType && x.EnrollmentTypeID != ClientManager.EnrollTypeID);
                else
                    enrollmentTypes.RemoveAll(x => x.EnrollmentName == enrollmentType);

                App.EnrollmentType = enrollmentTypes;
                if (enrollmentTypes.Count > 0 && function != null && function1 != null)
                {

                    enrollmentTypes.Insert(0, new EnrollmentType { EnrollmentName = "-- Select One --" });
                    EnrollmentTypeComboBox.ItemsSource = enrollmentTypes;
                    EnrollmentTypeComboBox.DisplayMemberPath = "EnrollmentName";
                    EnrollmentTypeComboBox.SelectedValuePath = "EnrollmentTypeID";
                    EnrollmentTypeComboBox.SelectedIndex = 0;
                }
                else if (enrollmentTypes.Count > 0 && function1 != null)
                {

                    enrollmentTypes.RemoveAll(type => type.Default == true);
                    if (enrollmentTypes.Count > 0)
                    {
                        enrollmentTypes.Insert(0, new EnrollmentType { EnrollmentName = "-- Select One --" });
                        EnrollmentTypeComboBox.ItemsSource = enrollmentTypes;
                        EnrollmentTypeComboBox.DisplayMemberPath = "EnrollmentName";
                        EnrollmentTypeComboBox.SelectedValuePath = "EnrollmentTypeID";
                        EnrollmentTypeComboBox.SelectedIndex = 0;
                    }
                }
                else if (enrollmentTypes.Count > 0 && function != null)
                {
                    enrollmentTypes.RemoveAll(type => type.Credit == true);
                    if (enrollmentTypes.Count > 0)
                    {
                        enrollmentTypes.Insert(0, new EnrollmentType { EnrollmentName = "-- Select One --" });
                        EnrollmentTypeComboBox.ItemsSource = enrollmentTypes;
                        EnrollmentTypeComboBox.DisplayMemberPath = "EnrollmentName";
                        EnrollmentTypeComboBox.SelectedValuePath = "EnrollmentTypeID";
                        EnrollmentTypeComboBox.SelectedIndex = 0;
                    }
                }
                if (function == null && function1 == null)
                {
                    enrollmentTypes.Insert(0, new EnrollmentType { EnrollmentName = "-- Select One --" });
                    EnrollmentTypeComboBox.ItemsSource = null;
                    EnrollmentTypeComboBox.DisplayMemberPath = "EnrollmentName";
                    EnrollmentTypeComboBox.SelectedValuePath = "EnrollmentTypeID";
                    EnrollmentTypeComboBox.SelectedIndex = 0;
                }

                if (ClientManager.EnrollmentMode != EditMode && ClientManager.DelIdentityCount == 0 && ClientManager.DelAddressCount == 0
                    && ClientManager.DelEmailCount == 0 && ClientManager.DelSmsCount == 0 && ClientManager.DelSocialCount == 0 &&
                    ClientManager.DelTelephoneCount == 0)
                {
                    SetDefaultEnrollmentType();
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        /// <summary>
        /// Binds the identity.
        /// </summary>
        /// <param name="Info">The information.</param>
        public void BindIdentity(PlayerEnrollmentInfo Info)
        {
            if (Info.TitleId != 0)
                PrefixTypeComboBox.SelectedValue = Convert.ToString(Info.TitleId);
            txtFirstName.Text = Info.FIRSTNAME;
            txtInitialName.Text = Info.MIDDLENAME;
            txtLastName.Text = Info.LASTNAME;
            if (!string.IsNullOrEmpty(Info.Suffix))
                SuffixComboBox.SelectedValue = Info.Suffix;
            txtBirthDateEditor.Text = Info.DATEOFBIRTH != DateTime.MinValue ? Info.DATEOFBIRTH.ToShortDateString() : string.Empty;
            GenderComboBox.SelectedValue = Info.Gender;
            txtOccupation.Text = Info.Occupation;
        }

        private void PlayerPossibleDuplicateAccount_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (PlayerPossibleDuplicateAccount.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                    DialogPanel.Visibility = Visibility.Collapsed;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                    DialogPanel.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }

        }

        /// <summary>
        /// ApplyViewSSNPermission
        /// </summary>
        /// <param name="originalValue"></param>
        /// <param name="updateSSNText"></param>
        private void ApplyViewSSNPermission(string originalValue, bool updateSSNText = false)
        {
            txtSocialSecurity.Text = this.IsSSNTextEnabled() && updateSSNText ? originalValue : txtSocialSecurity.Text;
            txtSocialSecurity.IsEnabled = this.IsSSNTextEnabled();

            if(txtSocialSecurity.IsEnabled)
            {
                btnOpenSSN.Visibility = Visibility.Visible;
                txtSocialSecurity.Visibility = Visibility.Hidden;
                PasswordTextBox.Visibility = Visibility.Visible;
                string[] ssnText = txtSocialSecurity.Text.Split('-');
                this.PasswordTextBox.Password = string.Join("", ssnText);
            }
        }

        private void Edit()
        {
            var identifications = clientManager.GetIdentification(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelIdentityCount = identifications.Count;
            var address = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelAddressCount = address.Count;
            var telephones = clientManager.GetPhone(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelTelephoneCount = telephones.Count;
            var emails = clientManager.GetEmail(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelEmailCount = emails.Count;
            var socials = clientManager.GetSocial(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelSocialCount = socials.Count;
            var messages = clientManager.GetSms(ClientManager.AccountDetails.PlayerId, null);
            ClientManager.DelSmsCount = messages.Count;
            GetEnrollmentRequiredField(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));
            RequiredLabelAndIsOptInPerferredVisiblity(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));

            int lastKey = 1;
            int index = 1;

            #region Player Identity
            if (stkpnlPlayerIdentity.IsVisible)
                BindIdentity(Info);
            #endregion

            #region Identification
            if (stkpnlIdentification.IsVisible)
            {
                foreach (var identi in identifications)
                {
                    if (identi.IsSSN)
                    {
                        chkNonUsCitizen.IsChecked = identi.NonUSCitizen;
                        string decryptionKey = ClientManager.EncryptionKey;
                        string Originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                        this.ExistingSSN = string.IsNullOrWhiteSpace(Originalvalue) ? ssnMaskedValue : this.FormatNumberToSSN(Originalvalue.Replace("-", string.Empty));
                        if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                        {
                            txtSocialSecurity.IsEnabled = false;
                            chkNonUsCitizen.IsEnabled = false;
                        }
                        else
                        {
                            this.ApplyViewSSNPermission(this.ExistingSSN, updateSSNText: true);
                        }
                        hdnSSNId = identi.ID;
                        ClientManager.DelIdentityCount = ClientManager.DelIdentityCount - 1;
                    }
                    else
                    {
                        var userContIdentification = new uctlPlayerIdentification();
                        tempList = IdentificationList;
                        tempList[lastKey] = "uctlPlayerIdentification" + lastKey;
                        IdentificationList = tempList;
                        userContIdentification.Name = IdentificationList[lastKey];
                        userContIdentification.BindData();
                        userContIdentification.ResetControl();
                        userContIdentification.BindIdentification(identi);
                        stkpnlIdentification.Children.Add(userContIdentification);
                        index++;
                        lastKey++;
                    }
                }
                if (identifications.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelIdentification, null);

            }
            #endregion

            #region Address
            index = 2;
            lastKey = 1;
            if (stkpnlAddress.IsVisible)
            {
                foreach (var addr in address)
                {
                    var userContAdd = new uctlPlayerAddress();
                    tempList = AddressList;
                    tempList[lastKey] = "uctlPlayerAddress" + lastKey;
                    AddressList = tempList;
                    userContAdd.Name = AddressList[lastKey];
                    userContAdd.BindData();
                    userContAdd.ResetControl();
                    userContAdd.BindAddress(addr);
                    stkpnlAddress.Children.Add(userContAdd);
                    index++;
                    lastKey++;
                }
                if (address.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelAddress, null);
            }
            #endregion

            #region Telephone
            index = 1;
            lastKey = 1;
            if (stkpnlTelephone.IsVisible)
            {
                foreach (var telephone in telephones)
                {
                    var userContTele = new uctlPlayerTelephone();
                    tempList = TelephoneList;
                    tempList[lastKey] = "ucPlayerTelephone" + lastKey;
                    TelephoneList = tempList;
                    userContTele.Name = TelephoneList[lastKey];
                    userContTele.BindData();
                    userContTele.ResetControl();
                    userContTele.BindTelephone(telephone);
                    stkpnlTelephone.Children.Add(userContTele);
                    index++;
                    lastKey++;
                }
                if (telephones.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelTelephone, null);
            }
            #endregion

            #region Email
            index = 1;
            lastKey = 1;
            if (stkpnlEmailAddress.IsVisible)
            {
                foreach (var email in emails)
                {
                    var userContEmail = new uctlPlayerEmail();
                    tempList = EmailList;
                    tempList[lastKey] = "uctlPlayerEmail" + lastKey;
                    EmailList = tempList;
                    userContEmail.Name = EmailList[lastKey];
                    userContEmail.BindData();
                    userContEmail.ResetControl();
                    userContEmail.BindEmail(email);
                    stkpnlEmailAddress.Children.Add(userContEmail);
                    index++;
                    lastKey++;
                }
                if (emails.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelEmailAddress, null);
            }
            #endregion

            #region Social
            index = 1;
            lastKey = 1;
            if (stkpnlSocialNetwork.IsVisible)
            {
                foreach (var social in socials)
                {
                    var userContSocail = new uctlPlayerSocial();
                    tempList = SocialList;
                    tempList[lastKey] = "ucPlayerSocial" + lastKey;
                    SocialList = tempList;
                    userContSocail.Name = SocialList[lastKey];
                    userContSocail.BindData();
                    userContSocail.ResetControl();
                    userContSocail.BindSocialPlayer(social);
                    stkpnlSocialNetwork.Children.Add(userContSocail);
                    index++;
                    lastKey++;
                }
                if (socials.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelSocialNetwork, null);
            }
            #endregion

            #region SMS
            index = 1;
            lastKey = 1;
            if (stkpnlSMS.IsVisible)
            {
                foreach (var sms in messages)
                {
                    var userContSms = new uctlPlayerSMS();
                    tempList = SmsList;
                    tempList[lastKey] = "ucPlayerSMS" + lastKey;
                    SmsList = tempList;
                    userContSms.Name = SmsList[lastKey];
                    userContSms.BindData();
                    userContSms.ResetControl();
                    userContSms.BindSMSPlayer(sms);
                    stkpnlSMS.Children.Add(userContSms);
                    index++;
                    lastKey++;
                }
                if (messages.Count == 0)
                    btnAdd_MouseLeftButtonUp(labelHeaderSMS, null);
            }
            #endregion

            #region PIN
            if (stkpnlPIN.IsVisible)
            {
                stkpnlPIN.Visibility = Visibility.Collapsed;
            }

            #endregion

            #region ""  Global Preference  ""
            if (stkpnlGlobalPreference.IsVisible)
            {
                if (address.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                    GlobalPreference.BindData("chkAddress", IsCreditOrLimited);
                else if (emails.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                    GlobalPreference.BindData("chkEmail", IsCreditOrLimited);
                else if (messages.Any(x => Convert.ToBoolean(x.GlobalPreferences)))
                    GlobalPreference.BindData("chkSMS", IsCreditOrLimited);
                else if (socials.Any(x => Convert.ToBoolean(x.GlobalPreferences)))
                    GlobalPreference.BindData("chkSocial", IsCreditOrLimited);
                else if (telephones.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                    GlobalPreference.BindData("chkTelephone", IsCreditOrLimited);
                PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
                List<FlagType> dsStatus = clientManager.GetPlayerStatusFlagsList(ClientManager.AccountDetails.PlayerId);
                if (dsStatus.Count > 0)
                {
                    objPlayerStatusFlags.Active = dsStatus.AsEnumerable().FirstOrDefault(x => x.FlagTypeName == "Do Not Contact").Active;
                    GlobalPreference.chkDoNotContact.IsChecked = objPlayerStatusFlags.Active;
                }
            }
            btnEnrollandPrint.Visibility = Visibility.Collapsed;
            btnEnrollOnly.Content = "Save";
            #endregion            
        }

        public void GetEnrollmentRequiredField(long SelectedValues)
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = clientManager.GetEnrollmentRequiredField(SelectedValues);
                App.EnrollmentTypeCriteriaList = enrollmentTypeCriteria;
                bool IsPlayerIdentity1Hidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 1").IsNotVisible;
                bool IsPlayerIdentity2Hidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 2").IsNotVisible;
                bool IsGenderHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Gender").IsNotVisible;
                bool IsOccupationHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Occupation").IsNotVisible;
                bool IsIdentificationHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Identification").IsNotVisible;
                bool IsEnrollmentPropertyHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Enrollment Property").IsNotVisible;
                bool IsAddressHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Address").IsNotVisible;
                bool IsTelephoneHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Telephone").IsNotVisible;
                bool IsEmailAddHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Email address").IsNotVisible;
                bool IsSocialNetHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Social Network").IsNotVisible;
                bool IsSMSHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SMS").IsNotVisible;
                bool IsPINHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "PIN").IsNotVisible;
                bool IsSSNHidden = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "SSN").IsNotVisible;
                if (IsPlayerIdentity1Hidden && IsPlayerIdentity2Hidden && IsGenderHidden)
                {
                    labelHeaderPlayerIdentity.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelHeaderPlayerIdentity.Visibility = Visibility.Visible;
                }
                if (IsPlayerIdentity1Hidden)
                {
                    labelFirstName.Visibility = Visibility.Collapsed;
                    txtFirstName.Visibility = Visibility.Collapsed;
                    lblFirstRequired.Visibility = Visibility.Collapsed;
                    txtLastName.Visibility = Visibility.Collapsed;
                    labelLastName.Visibility = Visibility.Collapsed;
                    lblLastRequired.Visibility = Visibility.Collapsed;
                    labelBirthDate.Visibility = Visibility.Collapsed;
                    txtBirthDateEditor.Visibility = Visibility.Collapsed;
                    lblBirthDateRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelFirstName.Visibility = Visibility.Visible;
                    txtFirstName.Visibility = Visibility.Visible;
                    lblFirstRequired.Visibility = Visibility.Visible;
                    txtLastName.Visibility = Visibility.Visible;
                    labelLastName.Visibility = Visibility.Visible;
                    lblLastRequired.Visibility = Visibility.Visible;
                    labelBirthDate.Visibility = Visibility.Visible;
                    txtBirthDateEditor.Visibility = Visibility.Visible;
                    lblBirthDateRequired.Visibility = Visibility.Visible;
                }

                if (IsPlayerIdentity2Hidden)
                {
                    labelPrefixType.Visibility = Visibility.Collapsed;
                    PrefixTypeComboBox.Visibility = Visibility.Collapsed;
                    lblPrefixRequired.Visibility = Visibility.Collapsed;
                    lblMiddleRequired.Visibility = Visibility.Collapsed;
                    labelInitial.Visibility = Visibility.Collapsed;
                    txtInitialName.Visibility = Visibility.Collapsed;
                    labelSuffix.Visibility = Visibility.Collapsed;
                    SuffixComboBox.Visibility = Visibility.Collapsed;
                    lblSuffixRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelPrefixType.Visibility = Visibility.Visible;
                    PrefixTypeComboBox.Visibility = Visibility.Visible;
                    lblPrefixRequired.Visibility = Visibility.Visible;
                    lblMiddleRequired.Visibility = Visibility.Visible;
                    labelInitial.Visibility = Visibility.Visible;
                    txtInitialName.Visibility = Visibility.Visible;
                    labelSuffix.Visibility = Visibility.Visible;
                    SuffixComboBox.Visibility = Visibility.Visible;
                    lblSuffixRequired.Visibility = Visibility.Visible;
                }
                if (IsGenderHidden)
                {
                    labelGender.Visibility = Visibility.Collapsed;
                    GenderComboBox.Visibility = Visibility.Collapsed;
                    lblGenderRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelGender.Visibility = Visibility.Visible;
                    GenderComboBox.Visibility = Visibility.Visible;
                    lblGenderRequired.Visibility = Visibility.Visible;
                }
                if (IsOccupationHidden)
                {
                    labelOccupation.Visibility = Visibility.Collapsed;
                    txtOccupation.Visibility = Visibility.Collapsed;
                    lblOccupationRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelOccupation.Visibility = Visibility.Visible;
                    txtOccupation.Visibility = Visibility.Visible;
                    lblOccupationRequired.Visibility = Visibility.Visible;
                }
                if (IsIdentificationHidden)
                {
                    stkpnlIdentification.Visibility = Visibility.Collapsed;
                    stkpnllblIdentification.Visibility = Visibility.Collapsed;
                    SSN_Grid.Visibility = Visibility.Collapsed;
                    lblSocialSecurityRequired.Visibility = Visibility.Collapsed;
                    chkNonUsCitizen.Visibility = Visibility.Collapsed;
                    txtSocialSecurity.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlIdentification.Visibility = Visibility.Visible;
                    stkpnllblIdentification.Visibility = Visibility.Visible;
                    SSN_Grid.Visibility = IsSSNHidden ? Visibility.Collapsed : Visibility.Visible;
                }

                stkpnlEnrollmentProperty.Visibility = IsEnrollmentPropertyHidden ? Visibility.Collapsed : Visibility.Visible;
                if (IsAddressHidden)
                {
                    stkpnlAddress.Visibility = Visibility.Collapsed;
                    stkpnllblAddress.Visibility = Visibility.Collapsed;
                    GlobalPreference.chkAddress.Visibility = Visibility.Collapsed;
                    GlobalPreference.labelAddress.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlAddress.Visibility = Visibility.Visible;
                    stkpnllblAddress.Visibility = Visibility.Visible;
                    GlobalPreference.chkAddress.Visibility = Visibility.Visible;
                    GlobalPreference.labelAddress.Visibility = Visibility.Visible;
                }
                if (IsTelephoneHidden)
                {
                    stkpnlTelephone.Visibility = Visibility.Collapsed;
                    stkpnllblTelephone.Visibility = Visibility.Collapsed;
                    GlobalPreference.chkTelephone.Visibility = Visibility.Collapsed;
                    GlobalPreference.labelTelephone.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlTelephone.Visibility = Visibility.Visible;
                    stkpnllblTelephone.Visibility = Visibility.Visible;
                    GlobalPreference.chkTelephone.Visibility = Visibility.Visible;
                    GlobalPreference.labelTelephone.Visibility = Visibility.Visible;
                }
                if (IsEmailAddHidden)
                {
                    stkpnlEmailAddress.Visibility = Visibility.Collapsed;
                    stkpnllblEmailAddress.Visibility = Visibility.Collapsed;
                    GlobalPreference.chkEmail.Visibility = Visibility.Collapsed;
                    GlobalPreference.labelEmailAddress.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlEmailAddress.Visibility = Visibility.Visible;
                    stkpnllblEmailAddress.Visibility = Visibility.Visible;
                    GlobalPreference.chkEmail.Visibility = Visibility.Visible;
                    GlobalPreference.labelEmailAddress.Visibility = Visibility.Visible;
                }
                if (IsSocialNetHidden)
                {
                    stkpnlSocialNetwork.Visibility = Visibility.Collapsed;
                    stkpnllblSocialNetwork.Visibility = Visibility.Collapsed;
                    GlobalPreference.chkSocial.Visibility = Visibility.Collapsed;
                    GlobalPreference.labelSocialNetwork.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlSocialNetwork.Visibility = Visibility.Visible;
                    stkpnllblSocialNetwork.Visibility = Visibility.Visible;
                    GlobalPreference.chkSocial.Visibility = Visibility.Visible;
                    GlobalPreference.labelSocialNetwork.Visibility = Visibility.Visible;
                }
                if (IsSMSHidden)
                {
                    stkpnlSMS.Visibility = Visibility.Collapsed;
                    stkpnllblSMS.Visibility = Visibility.Collapsed;
                    GlobalPreference.chkSMS.Visibility = Visibility.Collapsed;
                    GlobalPreference.labelSMS.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlSMS.Visibility = Visibility.Visible;
                    stkpnllblSMS.Visibility = Visibility.Visible;
                    GlobalPreference.chkSMS.Visibility = Visibility.Visible;
                    GlobalPreference.labelSMS.Visibility = Visibility.Visible;
                }
                if (IsPINHidden)
                {
                    stkpnlPIN.Visibility = Visibility.Collapsed;
                }
                else
                {
                    stkpnlPIN.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlEnrollPlayer GetEnrollmentRequiredField -->" + ex.Message);
            }
        }


        private void EnrollmentTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientManager.EnrollmentMode == EditMode)
            {
                ClientManager.IsEnrollTypeChanged = Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue);
            }
            ClientManager.DelIdentityCount = 0;
            ClientManager.DelAddressCount = 0;
            ClientManager.DelTelephoneCount = 0;
            ClientManager.DelEmailCount = 0;
            ClientManager.DelSocialCount = 0;
            ClientManager.DelSmsCount = 0;
            var PlayerIdentification = new uctlPlayerIdentification();
            var Address = new uctlPlayerAddress();
            var Telephone = new uctlPlayerTelephone();
            var EmailAddress = new uctlPlayerEmail();
            var SocialNetwork = new uctlPlayerSocial();
            var PlayerSMS = new uctlPlayerSMS();
            stkpnlIdentification.Children.Clear();
            stkpnlAddress.Children.Clear();
            stkpnlTelephone.Children.Clear();
            stkpnlEmailAddress.Children.Clear();
            stkpnlSocialNetwork.Children.Clear();
            stkpnlSMS.Children.Clear();
            lblBirthDateRequired.Content = "Required";
            ResetControlsToGray();

            if (EnrollmentTypeComboBox.SelectedIndex != 0)
            {
                TotalPanel.Visibility = Visibility.Visible;
                BtnClearRescan.Visibility = Visibility.Visible;
                BtnCaptureIDImage.Visibility = IsCaptureIdImageEnabled ? Visibility.Visible : Visibility.Collapsed;
                if (ClientManager.EnrollmentMode == EditMode)
                {
                    if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                    {
                        BtnClearRescan.IsEnabled = false;
                    }
                    else
                    {
                        BtnClearRescan.IsEnabled = true;
                    }
                }
            }
            else
            {
                TotalPanel.Visibility = Visibility.Collapsed;
                BtnClearRescan.Visibility = Visibility.Collapsed;
                BtnCaptureIDImage.Visibility = Visibility.Collapsed;
            }

            if (ClientManager.EnrollmentMode == EditMode && ((Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue) != 0 && ClientManager.EnrollTypeID != 0)))
            {
                if (Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue) > 0)
                {
                    GetEnrollmentRequiredField(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));
                    RequiredLabelAndIsOptInPerferredVisiblity(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));
                    Edit();
                    this.BindEnrollmentProperties(Info.EnrollmentPropertyId);
                }
            }
            else
            {

                if (TotalPanel.IsVisible)
                {
                    if (Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue) > 0)
                    {
                        GetEnrollmentRequiredField(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));
                        RequiredLabelAndIsOptInPerferredVisiblity(Convert.ToInt64(EnrollmentTypeComboBox.SelectedValue));
                        this.BindEnrollmentProperties();
                        if (stkpnlIdentification.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelIdentification, null);
                        if (stkpnlAddress.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelAddress, null);
                        if (stkpnlTelephone.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelTelephone, null);
                        if (stkpnlEmailAddress.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelEmailAddress, null);
                        if (stkpnlSocialNetwork.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelSocialNetwork, null);
                        if (stkpnlSMS.IsVisible)
                            btnAdd_MouseLeftButtonUp(labelHeaderSMS, null);
                        if (stkpnlPIN.IsVisible)
                            PIN.RequiredLabelAndIsOptInPerferredVisiblity();
                    }
                }
            }
        }

        private void PrintCard_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (PrintCard.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }

        }
        private void TxtBirthDateEditorFocus()
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
            var lbl = new Label();
            bool IsIdentity1RequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Player Identity 1").IsRequired;
            int MinimumAge;
            if (App.OtherCriteria.ExceptionCount > 0)
            {
                if (App.OtherCriteria.enrollmentException != null && App.OtherCriteria.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)))
                {
                    MinimumAge = App.OtherCriteria.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)).Age;
                }
                else
                    MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            }
            else
                MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            int age = 0;
            if (!FormValidator.IsValidDateTime(txtBirthDateEditor.Text, lbl, "Birth Date"))
            {
                age = GetDifferenceInYears(Convert.ToDateTime(txtBirthDateEditor.Text), DateTime.Now);
                //age = DateTime.Now.Year - Convert.ToDateTime(txtBirthDateEditor.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtBirthDateEditor.Text).DayOfYear ? 1 : 0);
                if (MinimumAge > age)
                {
                    lblBirthDateRequired.Visibility = Visibility.Visible;
                    lblBirthDateRequired.Content = "Under Age";
                }
                else
                {
                    if (IsIdentity1RequiredCheck)
                    {
                        lblBirthDateRequired.Visibility = Visibility.Visible;
                        lblBirthDateRequired.Content = "Required";
                    }
                    else
                        lblBirthDateRequired.Visibility = Visibility.Collapsed;
                }
            }
        }
        private void TxtBirthDateEditor_OnCalendarClosed(object sender, RoutedEventArgs e)
        {
            TxtBirthDateEditorFocus();
        }
        private void TxtBirthDateEditor_LostFocus(object sender, RoutedEventArgs e)
        {
            TxtBirthDateEditorFocus();
            txtBox_LostFocus(null, null);
        }

        private string NormalizeLength(string value, int maxLength)
        {
            if (ClientManager.PlayerFirstNameMaxLength != 0 && ClientManager.PlayerLastNameMaxLength != 0)
            {
                return value.Length <= maxLength ? value : value.Substring(0, maxLength);
            }
            return value;
        }

        #region ID Scan

        private void btnScanId_Click(object sender, MouseButtonEventArgs e)
        {
            ScandataKey = Guid.NewGuid().ToString();
            ClientManager.IsScanningEnabled = true;
            BtnClearRescan.IsEnabled = false;
            ScanPopup.Visibility = Visibility.Visible;
            try
            {
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.EnableRaisingEvents = false;
                proc.StartInfo.CreateNoWindow = true;
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.Arguments = "ATI.Loyalty.Assist:PRN[" + clientManager.GetLoyaltyConnectionString() + "] [" + ScandataKey + "] [S]";
                proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath32BitKey] ?? string.Empty;
                if (!File.Exists(proc.StartInfo.FileName))
                {
                    proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath64BitKey] ?? string.Empty;
                    if (!File.Exists(proc.StartInfo.FileName))
                    {
                        ResetClearRescanBtAndPopup();
                        MessageBox.Show("Loyalty Assist not installed.");
                        return;
                    }
                }
                proc.Start();

                Application.Current.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => WaitForScan()));
            }
            catch (Exception ex)
            {
                ResetClearRescanBtAndPopup();
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUploadPlayerDocument OkButton_Click -->" + ex.Message);
            }
        }

        public void ResetClearRescanBtAndPopup()
        {
            ScanPopup.Visibility = Visibility.Hidden;
            ClientManager.IsScanningEnabled = false;
            BtnClearRescan.IsEnabled = true;
        }

        private void btnReScanId_Click(object sender, MouseButtonEventArgs e)
        {
            if (!_rescanButtonWasClicked || (_rescanButtonWasClicked && MessageBox.Show(RESCAN_BUTTON_MULTPLE_TIME_CLICK_WARNING_POPUP, "Warning", MessageBoxButton.YesNo) == MessageBoxResult.Yes))
            {
                if (_rescanButtonWasClicked)
                {
                    ClientManager.IsRescanClicked = true;
                    ScandataKey = Guid.NewGuid().ToString();
                    uctlPlayerAddress address = new uctlPlayerAddress();
                    uctlPlayerIdentification identification = new uctlPlayerIdentification();
                    if (stkpnlAddress.IsVisible)
                    {
                        address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList().First();
                    }
                    if (stkpnlIdentification.IsVisible)
                    {
                        if (stkpnlIdentification.Children != null && stkpnlIdentification.Children.Count > 0)
                        {
                            identification = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().ToList().FirstOrDefault();
                        }
                    }

                    //identification.TypeComboBox.SelectedValue

                    //identification.ComboState.SelectedValue
                    //address.ComboState.SelectedValue
                    SuffixComboBox.SelectedIndex = 0;
                    PrefixTypeComboBox.SelectedValue = "0";
                    txtSocialSecurity.Text = string.Empty;
                    //txtBirthDateEditor.Text = string.Empty;
                    identification.txtDOBDate.Text = string.Empty;
                    identification.txtIDNumber.Text = string.Empty;
                    identification.txtExpiryDate.Text = string.Empty;
                    identification.GenderComboBox.SelectedValue = "0";
                    //GenderComboBox.SelectedValue = string.Empty;
                    identification.TypeComboBox.SelectedIndex = 0;
                    GenderComboBox.SelectedIndex = 0;
                    txtFirstName.Text = string.Empty;
                    txtLastName.Text = string.Empty;
                    txtInitialName.Text = string.Empty;
                    address.txtAddressLine1.Text = string.Empty;
                    //address.txtCity.Text = string.Empty;
                    address.txtZip.Text = string.Empty;
                    address.txtZipPlusFour.Text = string.Empty;
                    address.txtAddressLine2.Text = string.Empty;
                    address.TypeComboBox.SelectedIndex = 0;
                    txtOccupation.Text = string.Empty;

                    btnScanId_Click(this, null);
                    ClientManager.IsDupeCheckDone = false;
                    ClientManager.IsRescanClicked = false;
                }
                else
                {
                    btnScanId_Click(this, null);
                    ClientManager.IsRescanClicked = false;
                    ClientManager.IsDupeCheckDone = false;
                }

                _rescanButtonWasClicked = true;
            }
        }

        private void WaitForScan()
        {
            //string filePath = "c:\\temp\\idcaptured.txt";
            DataSet ds = clientManager.GetScanDataByKey(ScandataKey, ClientManager.PropertyID);

            //if (File.Exists(filePath))
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ScanPopup.Visibility = Visibility.Hidden;
                ClientManager.IsScanningEnabled = false;
                BtnClearRescan.IsEnabled = true;
                try
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    string str = row["Status"].ToString();//File.ReadAllText(filePath);
                    if (str == "notfound")
                    {
                        MessageBox.Show("ID scanner not found.");
                        return;
                    }
                    else if (str == "canceled")
                        return;
                    else
                    {
                        uctlPlayerAddress address = new uctlPlayerAddress();
                        uctlPlayerIdentification identification = new uctlPlayerIdentification();
                        if (stkpnlAddress.IsVisible)
                        {
                            address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList().First();
                        }
                        if (stkpnlIdentification.IsVisible)
                        {
                            identification = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().ToList().First();
                        }
                        string status = string.Empty;

                        txtFirstName.Text = Convert.ToString(row["FirstName"]);
                        txtLastName.Text = Convert.ToString(row["LastName"]);
                        txtInitialName.Text = Convert.ToString(row["MiddleName"]);
                        identification.GenderComboBox.SelectedValue = Convert.ToString(row["Gender"]);
                        GenderComboBox.SelectedValue = Convert.ToString(row["Gender"]);
                        txtBirthDateEditor.Text = Convert.ToString(row["BirthDay"]);
                        identification.txtDOBDate.Text = Convert.ToString(row["BirthDay"]);
                        address.txtAddressLine1.Text = Convert.ToString(row["Address"]);
                        address.txtCity.Text = Convert.ToString(row["City"]);
                        identification.txtIDNumber.Text = Convert.ToString(row["IDNumber"]);
                        txtOccupation.Text = ds.Tables[0].Columns["Occupation"] != null && row["Occupation"] != null ? Convert.ToString(row["Occupation"]) : null;

                        if (identification.CountryComboBox.ItemsSource != null && row["Country"] != null)
                        {
                            identification.CountryComboBox.SelectedItem = ((List<CountryCode>)identification.CountryComboBox.ItemsSource).Where(X => X.CountryCodeID == Convert.ToInt64(row["Country"])).FirstOrDefault();
                        }

                        if (identification.ComboState.ItemsSource != null && row["State"] != null)
                            identification.ComboState.SelectedItem = ((List<StateCodeList>)identification.ComboState.ItemsSource).Where(X => X.StateCodeId == Convert.ToInt64(row["State"])).FirstOrDefault();

                        if (address.CountryComboBox.ItemsSource != null && row["Country"] != null)
                            address.CountryComboBox.SelectedItem = ((List<CountryCode>)address.CountryComboBox.ItemsSource).Where(X => X.CountryCodeID == Convert.ToInt64(row["Country"])).FirstOrDefault();

                        if (address.ComboState.ItemsSource != null && row["State"] != null)
                            address.ComboState.SelectedItem = ((List<StateCodeList>)address.ComboState.ItemsSource).Where(X => X.StateCodeId == Convert.ToInt64(row["State"])).FirstOrDefault();

                        if (identification.TypeComboBox.ItemsSource != null && row["IDType"] != null)
                            identification.TypeComboBox.SelectedItem = ((List<IdentificationType>)identification.TypeComboBox.ItemsSource).Where(X => X.IdentificationTypeData == "Driver's License").FirstOrDefault();

                        string zipCode = Convert.ToString(row["Zip"]);

                        if (zipCode.Length == 9)
                        {
                            address.txtZip.Text = zipCode.Substring(0, 5);
                            address.txtZipPlusFour.Text = zipCode.Substring(5, 4);
                        }
                        else
                            address.txtZip.Text = Convert.ToString(row["Zip"]);

                        identification.txtExpiryDate.Text = Convert.ToString(row["ExpireDate"]);
                        status = Convert.ToString(row["Status"]);
                    }
                }
                catch (Exception ex)
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in reading Identification: " + ex.Message);
                }

                //ID image scan
                ClientManager.IsIdImageScanEnabled = true;
                CaptureIDImageScanProcess(ScannerOption.CardScanRescan.ToString());
            }
            else
            {
                if (ClientManager.IsScanningEnabled)
                {
                    Thread.Sleep(5000);
                    Application.Current.Dispatcher.BeginInvoke(
                        DispatcherPriority.Background,
                        new Action(() => WaitForScan()));
                }
                else
                {
                    BtnClearRescan.IsEnabled = true;
                }
            }
        }

        private void CaptureIDImageScanProcess(string scannerOption)
        {
            try
            {
                PlayerSearchShortcutVM _viewModel = new PlayerSearchShortcutVM();

                string base64value = _viewModel.GetImageData(scannerOption);

                if (!string.IsNullOrWhiteSpace(base64value))
                {
                    SetIdImageScan(base64value);
                }
                else
                {
                    if (ClientManager.IsIdImageScanEnabled)
                    {
                        Application.Current.Dispatcher.BeginInvoke(
                            DispatcherPriority.Background,
                            new Action(() => CaptureIDImageScanProcess(scannerOption)));
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  CaptureIDImageScanProcess OkButton_Click -->" + ex.Message);
            }


        }

        private void SetIdImageScan(string base64value)
        {
            try
            {
                if (!base64value.Equals(DUMMYBAS64VALUE))
                {
                    IDImageBase64Value = base64value;
                    ClientManager.IsIdImageScanEnabled = false;
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.StreamSource = new MemoryStream(System.Convert.FromBase64String(base64value));
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.EndInit();
                    PlayerImage.Source = img;
                    ImagePopup.PlayerEnrollmentImage.Source = img;
                    ImagePopup.messageTextCaptureImage.Text = String.Empty;
                    PlayerImage.Visibility = Visibility.Visible;
                }
                else
                {
                    ClientManager.IsIdImageScanEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  SetIdImageScan OkButton_Click -->" + ex.Message);
            }

        }

        #endregion

        /// <summary>
        /// chkNonUsCitizen_Checked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkNonUsCitizen_Checked(object sender, RoutedEventArgs e)
        {
            this.UpdateNonCitizenDependencies();
        }


        /// <summary>
        /// UpdateNonCitizenDependencies
        /// </summary>
        private void UpdateNonCitizenDependencies()
        {
            lblSocialSecurityRequired.Visibility = this.IsSSNTextEnabled(considerRequired: true) ? Visibility.Visible : Visibility.Collapsed;
            bool isSSNTextShouldBeEnabled = this.IsSSNTextEnabled();
            txtSocialSecurity.IsEnabled = isSSNTextShouldBeEnabled;
            if (isSSNTextShouldBeEnabled)
            {

                if (ClientManager.EnrollmentMode == EditMode)
                {
                    btnOpenSSN.Visibility = Visibility.Visible;
                    btnCloseSSN.Visibility = Visibility.Hidden;
                    txtSocialSecurity.Text = this.ExistingSSN;
                }
                else
                {
                    btnOpenSSN.Visibility = Visibility.Hidden;
                    btnCloseSSN.Visibility = Visibility.Visible;
                    txtSocialSecurity.Text = ssnMaskedValue;
                }
                string[] ssnText = txtSocialSecurity.Text.Split('-');
                this.PasswordTextBox.Password = string.Join("", ssnText);
            }
            else
            {
                txtSocialSecurity.Text = string.Empty;
            }
        }

        /// <summary>
        /// IsSSNTextEnabled
        /// </summary>
        /// <param name="considerRequired"></param>
        /// <returns></returns>
        private bool IsSSNTextEnabled(bool considerRequired = false)
        {
            return this.ViewSSNfunction != null && !this.chkNonUsCitizen.IsChecked.GetValueOrDefault() && (considerRequired ? this.IsSSN_Required : true);
        }

        private string FormatNumberToSSN(string ssnActual)
        {
            return string.IsNullOrWhiteSpace(ssnActual) ? ssnMaskedValue : string.Format("{0}-{1}-{2}", ssnActual.Substring(0, 3), ssnActual.Substring(3, 2), ssnActual.Substring(5));
        }


        private string MapPasswordFieldToSSNTextBox(string ssn)
        {
            return string.IsNullOrWhiteSpace(ssn) ? ssnMaskedValue :
                ssn.Length > 3 && ssn.Length < 6 ? string.Format("{0}-{1}", ssn.Substring(0, 3), ssn.Substring(3, ssn.Length - 3)) :
                ssn.Length > 6 ? string.Format("{0}-{1}-{2}", ssn.Substring(0, 3), ssn.Substring(3, 2), ssn.Substring(5)) : ssn;
        }

        private string FormatSSNToNumber(string ssnActual)
        {
            return ssnMaskedValue.Equals(ssnActual) ? string.Empty : ssnActual.Trim();
        }


        /// <summary>
        /// chkNonUsCitizen_Unchecked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkNonUsCitizen_Unchecked(object sender, RoutedEventArgs e)
        {
            this.UpdateNonCitizenDependencies();
        }

        private void SSNText_AllowDigits(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == null)
            {
                e.Handled = false;
            }
            else
            {
                char[] characters = e.Text.ToCharArray();
                e.Handled = !characters.All(x => (((int)x) >= 48 && ((int)x) <= 57) || ((int)x) == 45);
            }
        }

        private void SSNText_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSocialSecurity.Text))
            {
                txtSocialSecurity.Text = ssnMaskedValue;
            }
            FocusManager.SetIsFocusScope(this, true);
            e.Handled = true;
        }

        private void SSN_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSocialSecurity.Text) && (!e.Changes.IsNullOrEmpty<TextChange>() && e.Changes.FirstOrDefault().RemovedLength == 0) && (txtSocialSecurity.Text.Length == 3 || txtSocialSecurity.Text.Length == 6))
            {
                txtSocialSecurity.Text = txtSocialSecurity.Text.Replace("--", "-");
                txtSocialSecurity.Text += "-";
                txtSocialSecurity.CaretIndex = txtSocialSecurity.Text.Length;
            }
        }

        private void SSN_TextGotFocus(object sender, RoutedEventArgs e)
        {
            if (ssnMaskedValue.Equals(txtSocialSecurity.Text))
            {
                txtSocialSecurity.Text = string.Empty;
                txtSocialSecurity.Visibility = Visibility.Hidden;
                PasswordTextBox.Password = txtSocialSecurity.Text;
                PasswordTextBox.Visibility = Visibility.Visible;
            }
        }

        private void DoDuplicateCheck(string firstName, string lastName, string gender, DateTime? birthDate, string city, string state, string add, string identificationType, string identificationId)
        {
            DuplicateEnrollmentCriteria enrollmentCriteria = ClientManager.DuplicateEnrollmentCriteria;
            if (enrollmentCriteria.IsFirstNameRequired && string.IsNullOrEmpty(txtFirstName.Text)
               || (enrollmentCriteria.IsLastNameRequired && string.IsNullOrEmpty(txtLastName.Text))
               || (enrollmentCriteria.IsGenderRequired && GenderComboBox.SelectedIndex == 0)
               || (enrollmentCriteria.IsDOBRequired && string.IsNullOrEmpty(txtBirthDateEditor.Text))
               || (!enrollmentCriteria.IsFirstNameRequired && !enrollmentCriteria.IsLastNameRequired && !enrollmentCriteria.IsGenderRequired
               && !enrollmentCriteria.IsStateRequired && !enrollmentCriteria.IsCityRequired && !enrollmentCriteria.IsDOBRequired && !enrollmentCriteria.IsIdentificationRequired)
               || (enrollmentCriteria.IsCityRequired && string.IsNullOrEmpty(city))
               || (enrollmentCriteria.IsStateRequired && (string.IsNullOrEmpty(state) || state == "0"))
               || (enrollmentCriteria.IsIdentificationRequired && string.IsNullOrEmpty(identificationId)))
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                return;
            }

            ClientManager.IsDupeCheckDone = true;
            ClientManager.LatestDuplicatePlayerInfo.FirstName = firstName;
            ClientManager.LatestDuplicatePlayerInfo.LastName = lastName;
            ClientManager.LatestDuplicatePlayerInfo.BirthDate = birthDate.HasValue ? birthDate.Value.ToString() : string.Empty;
            ClientManager.LatestDuplicatePlayerInfo.Gender = gender;
            ClientManager.LatestDuplicatePlayerInfo.City = city;
            ClientManager.LatestDuplicatePlayerInfo.State = state;
            ClientManager.LatestDuplicatePlayerInfo.IdentificationId = identificationId;
            ClientManager.LatestDuplicatePlayerInfo.IdentificationType = identificationType;


            List<PlayerDuplicateAccount> dsDuplicateAccount = new List<PlayerDuplicateAccount>();
            dsDuplicateAccount = clientManager.GetDuplicateAccount(txtFirstName.Text, txtLastName.Text, birthDate, gender, city, state, null, identificationType, identificationId);
            if (dsDuplicateAccount != null && dsDuplicateAccount.Count > 0)
            {
                ClientManager.duplicateAccountList = dsDuplicateAccount;
                PlayerPossibleDuplicateAccount.BindDuplicateAccountGrid(firstName, lastName, birthDate, gender, city, state, null);
                PlayerPossibleDuplicateAccount.Visibility = Visibility.Visible;
            }
        }

        private void GenderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            txtBox_LostFocus(null, null);
        }

        public void txtBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (App.OtherCriteria.EnableDuplicateCheck && ClientManager.EnrollmentMode != EditMode)
            {
                DuplicateEnrollmentCriteria enrollmentCriteria = ClientManager.DuplicateEnrollmentCriteria;
                bool isDupeCheckDone = ClientManager.IsDupeCheckDone;
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                var address = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList().OrderByDescending(i => i.Preferred.IsChecked.Value == true).ToList();
                PlayerAddress playerAddess = address.Count > 0 ? address.FirstOrDefault().GetAddress() : new PlayerAddress();
                string city = playerAddess.City;
                string state = Convert.ToString(playerAddess.StateCodeID);

                string identificationTypeId = string.Empty;
                string idNumber = string.Empty;
                string hexValue = string.Empty;

                //Product Backlog Item 587503: Enrollment Duplicate Criteria - Add Identification- Loyalty Lite

                var identification = stkpnlIdentification.Children.OfType<uctlPlayerIdentification>().FirstOrDefault();
                if (identification == null) return;
                PlayerIdentification plyrIdentification = identification?.GetIdentification();
                identificationTypeId = plyrIdentification?.IdentificationTypeId.ToString();
                idNumber = plyrIdentification?.IDNumber;

                string encryptionKey = ClientManager.EncryptionKey;
                hexValue = EncryptionUtil.Encrypt(idNumber, encryptionKey);

                //Call Duplicate procedure 
                string firstName = NormalizeLength(Convert.ToString(txtFirstName.Text), ClientManager.PlayerFirstNameMaxLength);
                string lastName = NormalizeLength(Convert.ToString(txtLastName.Text), ClientManager.PlayerLastNameMaxLength);
                DateTime? birthDate = null;
                if (!string.IsNullOrEmpty(txtBirthDateEditor.Text))
                {
                    birthDate = Convert.ToDateTime(txtBirthDateEditor.Text);
                }
                string gender = Convert.ToString(GenderComboBox.SelectedValue);

                if (!isDupeCheckDone)
                {
                    DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, null, identificationTypeId, Convert.ToString(hexValue));
                }

                if (isDupeCheckDone && (enrollmentCriteria.IsFirstNameRequired && firstName != null && ClientManager.LatestDuplicatePlayerInfo.FirstName.ToString().Trim() != firstName.Trim() ||
                       enrollmentCriteria.IsLastNameRequired && lastName != null && ClientManager.LatestDuplicatePlayerInfo.LastName.ToString().Trim() != lastName.Trim() ||
                       enrollmentCriteria.IsGenderRequired && gender != null && ClientManager.LatestDuplicatePlayerInfo.Gender.ToString().Trim() != gender.Trim() ||
                       enrollmentCriteria.IsCityRequired && city != null && ClientManager.LatestDuplicatePlayerInfo.City.ToString().Trim() != city.Trim() ||
                       enrollmentCriteria.IsStateRequired && state != null && ClientManager.LatestDuplicatePlayerInfo.State.ToString().Trim() != state.Trim() ||
                       enrollmentCriteria.IsDOBRequired && ClientManager.LatestDuplicatePlayerInfo.BirthDate.ToString() != (birthDate.HasValue ? birthDate.Value.ToString() : string.Empty) ||
                       enrollmentCriteria.IsIdentificationRequired && hexValue != null && ClientManager.LatestDuplicatePlayerInfo.IdentificationId.ToString().Trim() != hexValue.Trim() ||
                       enrollmentCriteria.IsIdentificationRequired && identificationTypeId != null && ClientManager.LatestDuplicatePlayerInfo.IdentificationType.ToString().Trim() != identificationTypeId.Trim()
                        ))
                {
                    DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, null, identificationTypeId, Convert.ToString(hexValue));
                }
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
        }
        public void SetDefaultEnrollmentType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (extensionInvoke.StringParseToEnum(enrollmentDefault.EnrollmentDefaultKey, EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.AccountType:
                            if (enrollmentDefault.Active)
                            {
                                List<EnrollmentType> enrollmentTypes = (List<EnrollmentType>)EnrollmentTypeComboBox.ItemsSource;
                                EnrollmentType selectedValue = (from en in enrollmentTypes
                                                                where en.AccountTypeMasterID == enrollmentDefault.EnrollmentDefaultValue && en.IsEnrollmentDefault
                                                                select en)?.FirstOrDefault();

                                if (selectedValue == null)
                                {
                                    selectedValue = (from r in enrollmentTypes
                                                     where r.AccountTypeMasterID == enrollmentDefault.EnrollmentDefaultValue
                                                     select r).FirstOrDefault();

                                }

                                if (selectedValue != null)
                                {
                                    EnrollmentTypeComboBox.SelectedValue = selectedValue.EnrollmentTypeID;
                                    EnrollmentTypeComboBox_SelectionChanged(null, null);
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

        private void btnEnrollOnly_GotFocus(object sender, RoutedEventArgs e)
        {
            ClientManager.IsEnrollClicked = true;
        }

        private void BtnCaptureIDImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.CreateNoWindow = true;
            proc.StartInfo.UseShellExecute = false;
            proc.StartInfo.Arguments = "ATI.Loyalty.Assist:PRN[" + clientManager.GetLoyaltyConnectionString() + "] [" + ScandataKey + "] [SS]";
            proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath32BitKey] ?? string.Empty;
            if (!File.Exists(proc.StartInfo.FileName))
            {
                proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath64BitKey] ?? string.Empty;
                if (!File.Exists(proc.StartInfo.FileName))
                {
                    ResetClearRescanBtAndPopup();
                    MessageBox.Show("Loyalty Assist not installed.");
                    return;
                }
            }
            proc.Start();
            BitmapImage bmp = new BitmapImage(new Uri("/ATI.Loyalty.Lite.Client;component/Images/iconPerson.PNG", UriKind.Relative));
            PlayerImage.Source = bmp;
            ImagePopup.Visibility = Visibility.Visible;
            ClientManager.IsIdImageScanEnabled = true;
            ImagePopup.DialogTitleLabel.Text = CAPTUREIMAGEPREVIEW;
            ImagePopup.messageTextCaptureImage.Text = "Please wait while we capture identification image...";
            ImagePopup.PlayerEnrollmentImage.Source = bmp;
            ImagePopup.PlayerEnrollmentImage.Margin = new Thickness(5, 0, 5, 20);

            //ID Image scan process
            Application.Current.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => CaptureIDImageScanProcess(ScannerOption.CardImageCapture.ToString())));

        }

        private void PlayerImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ImagePopup.Visibility = Visibility.Visible;
            ImagePopup.DialogTitleLabel.Text = IMAGEPREVIEW;
            ImagePopup.messageTextCaptureImage.Text = String.Empty;

            ImagePopup.PlayerEnrollmentImage.Margin = new Thickness(5, 0, 5, 60);
        }


        public bool IsContactVerificationEnabled()
        {
            bool isEnabled = false;
            try
            {
                var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
                if (enableContactVerification != null
                    && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                {
                    var addresses = stkpnlAddress.Children.OfType<uctlPlayerAddress>().ToList();
                    var emails = stkpnlEmailAddress.Children.OfType<uctlPlayerEmail>().ToList();

                    List<PlayerAddress> playerAddresses = new List<PlayerAddress>();
                    addresses.ForEach(x =>
                    {
                        var isChanged = true;
                        if (ClientManager.EnrollmentMode == EditMode && x.HdnAddressPrimaryID > 0)
                            isChanged = x.IsAddressChanged(ClientManager.AccountDetails.PlayerId);
                        var addr = x.GetAddress(x.Name);

                        if (x.IsVisible && !(string.IsNullOrWhiteSpace(addr.Address1) && string.IsNullOrWhiteSpace(addr.Address2)) && isChanged)
                        {
                            playerAddresses.Add(addr);
                        }
                    });

                    List<PlayerEmail> playerEmails = new List<PlayerEmail>();
                    emails.ForEach(x =>
                    {
                        if (!string.IsNullOrWhiteSpace(x.txtEmailAddress.Text))
                        {
                            var isEmailChanged = true;
                            if (ClientManager.EnrollmentMode == EditMode && x.HdnEmailPrimaryID > 0)
                                isEmailChanged = x.IsEmailChanged(ClientManager.AccountDetails.PlayerId);
                            var pemail = x.GetPlayerEmail(x.Name);

                            if (x.IsVisible && isEmailChanged)
                            {
                                playerEmails.Add(pemail);
                            }
                        }
                    });

                    if (playerAddresses.Any(p => !p.AddressType.IsNullOrEmpty() && !(string.IsNullOrEmpty(p.Address1) && string.IsNullOrWhiteSpace(p.Address2)))
                        || playerEmails.Any(e => !e.EmailTypeDesc.IsNullOrEmpty()))
                    {
                        ClientManager.PlayerAddresses = playerAddresses ?? new List<PlayerAddress>();
                        ClientManager.PlayerEmails = playerEmails ?? new List<PlayerEmail>();
                        ContactVerificationPopUp.Source = ClientManager.AccountDetails.PlayerId == 0
                                                            ? Constants.ContactVerificationConstant.ENROLL
                                                            : Constants.ContactVerificationConstant.EDITPATRON;
                        ContactVerificationPopUp.BindContactVerificationGrid();
                        if (ContactVerificationPopUp.ContactVerificationDataGrid.Items.Count > 0)
                        {
                            ContactVerificationPopUp.Visibility = Visibility.Visible;
                            btnEnrollOnly.IsEnabled = false;
                            btnEnrollandPrint.IsEnabled = false;
                            btnCancel.IsEnabled = false;
                            isEnabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(IsContactVerificationEnabled)} -->" + ex.Message);
            }
            return isEnabled;
        }

        private void btnOpenSSN_Click(object sender, RoutedEventArgs e)
        {
            btnCloseSSN.Visibility = Visibility.Visible;
            btnOpenSSN.Visibility = Visibility.Hidden;
            this.txtSocialSecurity.Visibility = Visibility.Visible;
            this.PasswordTextBox.Visibility = Visibility.Hidden;
            this.txtSocialSecurity.Text = MapPasswordFieldToSSNTextBox(this.PasswordTextBox.Password);
            txtSocialSecurity.CaretIndex = txtSocialSecurity.Text.Length;
        }

        private void btnCloseSSN_Click(object sender, RoutedEventArgs e)
        {
            btnOpenSSN.Visibility = Visibility.Visible;
            btnCloseSSN.Visibility = Visibility.Hidden;
            this.PasswordTextBox.Visibility = Visibility.Visible;
            string[] ssnText = txtSocialSecurity.Text.Split('-');
            this.PasswordTextBox.Password = string.Join("",ssnText);
            this.txtSocialSecurity.Visibility = Visibility.Hidden;
        }

        private void PasswordTextBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (PasswordTextBox.Password == defaultPasswordValue)
                this.txtSocialSecurity.Text = ssnMaskedValue;
            else
                this.txtSocialSecurity.Text = this.PasswordTextBox.Password;
        }
        private void txtSocialSecurity_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.V)
            {
                e.Handled = true;
                txtSocialSecurity.Text = string.Empty;
                PasswordTextBox.Password = string.Empty;
            }
        }      

        private void txtSocialSecurity_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            PasswordTextBox.ContextMenu = null;
            txtSocialSecurity.ContextMenu = null;
        }
    }
}
