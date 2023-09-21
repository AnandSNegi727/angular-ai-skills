using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlManagePlayerContactInformation.xaml
    /// </summary>
    public partial class uctlManagePlayerContactInformation : UserControl
    {
        #region Constants
        /// <summary>
        /// The deceased flag
        /// </summary>
        private const string DECEASED_FLAG = "deceased";

        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        private const string YES = "Y";
        #endregion

        #region Variable Declaration
        ClientManager clientmanager = new ClientManager();
        private static string ManageAction;
        public ObservableCollection<CheckedListItem<FlagType>> Flags { get; set; }
        private static List<ListEntity> GlobalListEntities = null;
        ADGroupFunctions SC_EDITCREDITACCOUNT = null;
        ADGroupFunctions SC_EDITCONTACTINFORMATION = null;
        bool CreditOrLimited_Block = false;
        AccountDetailsInfo objAccountDetailsInfo = null;
        bool IsDeceased = false;
        bool isUnDeceased = false;
        /// <summary>
        /// The deceased
        /// </summary>
        bool _Deceased = false;
        /// <summary>
        /// The victim
        /// </summary>
        bool _Victim = false;
        /// <summary>
        /// The archived
        /// </summary>
        bool _Archived = false;
        /// <summary>
        /// The enrollmentTypeCriteria
        /// </summary>
        EnrollmentTypeCriteria enrollmentTypeCriteria = null;
        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlManagePlayerContactInformation"/> class.
        /// </summary>
        public uctlManagePlayerContactInformation()
        {
            InitializeComponent();
            HideTabs(ManageAction);
            BindPlayerFlags();
            objAccountDetailsInfo = clientmanager.getAccountDetails(Convert.ToString(ClientManager.AccountDetails.PlayerId), ClientManager.AccountDetails.UniversalId);
            SC_EDITCREDITACCOUNT = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT");
            if ((objAccountDetailsInfo.EnrollmentTypeMasterID == 1 || objAccountDetailsInfo.EnrollmentTypeMasterID == 4 || objAccountDetailsInfo.IsCredit || objAccountDetailsInfo.IsLimited) && SC_EDITCREDITACCOUNT == null)
            {
                CreditOrLimited_Block = true;
            }
            SC_EDITCONTACTINFORMATION = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCONTACTINFORMATION");
            SetDefaultPermissions();
            BindPerferedContactInfo();
            this.addPlayerAuthPopUp.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(addPlayerAuthPopUp_AuthorizationConfirmed);
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
            PlayerEnrollmentInfo playerInfo = clientmanager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if (playerInfo.EnrollmentTypeId > 0)
            {
                enrollmentTypeCriteria = clientmanager.GetEnrollmentRequiredField(playerInfo.EnrollmentTypeId);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            if (SC_EDITCREDITACCOUNT == null && CreditOrLimited_Block)
            {
                rdbtnPhysicalAddress.IsEnabled = rdbtnEmailAddress.IsEnabled = rdbtnPhone.IsEnabled = rdbtnSMS.IsEnabled = rdbtnSocialNetworkAccounts.IsEnabled = false;
                stkPnlSaveCancel.IsEnabled = false;
            }
        }

        private void SetDefaultPermissions()
        {
            if (!CreditOrLimited_Block)
            {
                rdbtnPhysicalAddress.IsEnabled = true;
                Savebutton.IsEnabled = true;
            }
            else
            {
                rdbtnPhysicalAddress.IsEnabled = false;
                Savebutton.IsEnabled = false;
            }

            if (stkpnlPhysical.Visibility != Visibility.Visible && CreditOrLimited_Block)
            {
                Savebutton.IsEnabled = true;
            }

            if (SC_EDITCONTACTINFORMATION != null)
            {
                Addbutton.IsEnabled = true;
            }
            else
            {
                Addbutton.IsEnabled = false;
                Addbutton.Foreground = Brushes.Gray;
                Savebutton.IsEnabled = false;
                rdbtnPhysicalAddress.IsEnabled = rdbtnEmailAddress.IsEnabled = rdbtnPhone.IsEnabled = rdbtnSocialNetworkAccounts.IsEnabled = rdbtnSMS.IsEnabled = false;
            }
        }
        private void PreferenceType_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Addbutton.Visibility = Editbutton.Visibility = Deletebutton.Visibility = Visibility.Visible;
            TextBlock txt = (TextBlock)sender;
            HideTabs(txt.Name);
        }
        private void TabButton_Click(object sender, RoutedEventArgs e)
        {
            Addbutton.Visibility = Editbutton.Visibility = Deletebutton.Visibility = Visibility.Visible;
            lblMessageCredit.Visibility = Visibility.Collapsed;
            Savebutton.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
            HideTabs("hide");
            Button tabbtn = (Button)sender;
            switch (tabbtn.Name)
            {
                case "PhysicalAddressbutton":
                    stkpnlPhysical.Visibility = Visibility.Visible;
                    PhysicalAddressbutton.Background = new SolidColorBrush(Colors.Black);
                    bindPlayerAddress();

                    break;
                case "EmailAddressbutton":
                    stkpnlEmail.Visibility = Visibility.Visible;
                    EmailAddressbutton.Background = new SolidColorBrush(Colors.Black);
                    bindPlayerEmail();
                    break;
                case "Phonebutton":
                    stkpnlPhone.Visibility = Visibility.Visible;
                    Phonebutton.Background = new SolidColorBrush(Colors.Black);
                    bindPlayerPhone();
                    break;
                case "Socialbutton":
                    stkpnlSocial.Visibility = Visibility.Visible;
                    Socialbutton.Background = new SolidColorBrush(Colors.Black);
                    bindPlayerSocial();
                    break;
                case "SMSbutton":
                    stkpnlSMS.Visibility = Visibility.Visible;
                    SMSbutton.Background = new SolidColorBrush(Colors.Black);
                    bindplayerSMS();
                    break;
            }
        }
        private void HideTabs(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                lblMessageCredit.Visibility = Visibility.Collapsed;
                Savebutton.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                SetGlobalContactPreferrenceDefault();
                SetPanelVisiblility(Visibility.Collapsed);
                ValidatePermissions();

                switch (name)
                {
                    case "PhysicalAddresstxt":
                        stkpnlContactInfo.Visibility = Visibility.Visible;
                        stkpnlPhysical.Visibility = Visibility.Visible;
                        PhysicalAddressbutton.Background = new SolidColorBrush(Colors.Black);
                        bindPlayerAddress();
                        break;
                    case "EmailAddresstxt":
                        stkpnlContactInfo.Visibility = Visibility.Visible;
                        stkpnlEmail.Visibility = Visibility.Visible;
                        EmailAddressbutton.Background = new SolidColorBrush(Colors.Black);
                        bindPlayerEmail();
                        break;
                    case "Phonetxt":
                        stkpnlContactInfo.Visibility = Visibility.Visible;
                        stkpnlPhone.Visibility = Visibility.Visible;
                        Phonebutton.Background = new SolidColorBrush(Colors.Black);
                        bindPlayerPhone();
                        break;
                    case "SocialNetworkAccountstxt":
                        stkpnlContactInfo.Visibility = Visibility.Visible;
                        stkpnlSocial.Visibility = Visibility.Visible;
                        Socialbutton.Background = new SolidColorBrush(Colors.Black);
                        bindPlayerSocial();
                        break;
                    case "SMStxt":
                        stkpnlContactInfo.Visibility = Visibility.Visible;
                        stkpnlSMS.Visibility = Visibility.Visible;
                        SMSbutton.Background = new SolidColorBrush(Colors.Black);
                        bindplayerSMS();
                        break;
                }
            }
        }

        private void ValidatePermissions()
        {
            stkPanelRowControlBtns.IsEnabled = true;
            if (((objAccountDetailsInfo != null && (objAccountDetailsInfo.EnrollmentTypeMasterID == 1 || objAccountDetailsInfo.EnrollmentTypeMasterID == 4)) 
                || CreditOrLimited_Block) && SC_EDITCREDITACCOUNT == null)
            {
                lblMessageCredit.Content = ATI.Loyalty.Lite.Client.Resources.Resource.CR_LT_PERMISSION_DENIED_ERR_MSG;
                stkPanelRowControlBtns.IsEnabled = false;
                lblMessageCredit.Visibility = Visibility.Visible;
                lblMessageCredit.HorizontalAlignment = HorizontalAlignment.Center;
            }
        }

        private void SetGlobalContactPreferrenceDefault()
        {
            PhysicalAddressbutton.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
            EmailAddressbutton.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
            Phonebutton.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
            Socialbutton.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
            SMSbutton.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
        }

        private void SetPanelVisiblility(Visibility visibility)
        {
            stkpnlPhysical.Visibility = visibility;
            stkpnlEmail.Visibility = visibility;
            stkpnlPhone.Visibility = visibility;
            stkpnlSocial.Visibility = visibility;
            stkpnlSMS.Visibility = visibility;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardsDetails CloseButton_Click -->" + ex.Message);
            }
        }
        private void bindPlayerAddress()
        {
            List<PlayerAddress> objplayeraddress = clientmanager.getPlayerAddress(ClientManager.AccountDetails.UniversalId);
            if (objplayeraddress != null && objplayeraddress.Count > 0)
            {
                AddressxamGrid.ItemsSource = objplayeraddress;
                AddressxamGrid.Visibility = Visibility.Visible;
                var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
                if (enableContactVerification != null && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddressxamGrid.Columns["ContactVerificationStatusID"].Visibility = Visibility.Visible;
                }
                lblMessage.Content = "";
            }
            else
            {
                ClientManager.Message = "No Player Address Found";
                AddressxamGrid.Visibility = Visibility.Collapsed;
            }

            if (!CreditOrLimited_Block)
            {
                Addbutton.IsEnabled = true;
                lblMessageCredit.Visibility = Visibility.Collapsed;
                Savebutton.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
            }

            Deletebutton.Visibility = Visibility.Collapsed;
            ValidateAndEnableControlsBasedOnPermissions();
        }

        private void bindPlayerEmail()
        {
            List<PlayerEmail> objplayeremail = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
            if (objplayeremail != null && objplayeremail.Count > 0)
            {
                EmailxamGrid.ItemsSource = objplayeremail;
                EmailxamGrid.Visibility = Visibility.Visible;
                var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
                if (enableContactVerification != null && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                {
                    EmailxamGrid.Columns["ContactVerificationStatusID"].Visibility = Visibility.Visible;
                }
                lblMessage.Content = String.Empty;
            }
            else
            {
                ClientManager.Message = "No Player Email Found";
                EmailxamGrid.Visibility = Visibility.Collapsed;
                lblMessage.Content = String.Empty;
            }
            Addbutton.IsEnabled = true;
            Addbutton.Visibility = Editbutton.Visibility = Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions();
        }
        private void bindPlayerPhone()
        {
            List<PlayerPhone> objplayerphone = clientmanager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);
            if (objplayerphone != null && objplayerphone.Count > 0)
            {
                PhonexamGrid.ItemsSource = objplayerphone;
                PhonexamGrid.Visibility = Visibility.Visible;
                lblMessage.Content = String.Empty;
            }
            else
            {
                ClientManager.Message = "No Player Phone Found";
                PhonexamGrid.Visibility = Visibility.Collapsed;
            }
            Addbutton.IsEnabled = true;
            Addbutton.Visibility = Editbutton.Visibility = Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions();
        }
        private void bindPlayerSocial()
        {
            List<ContactSocial> objplayersocial = clientmanager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
            if (objplayersocial != null && objplayersocial.Count > 0)
            {
                SocialxamGrid.ItemsSource = objplayersocial;
                SocialxamGrid.Visibility = Visibility.Visible;
                lblMessage.Content = String.Empty;
            }
            else
            {
                ClientManager.Message = "No Player Social Found";
                SocialxamGrid.Visibility = Visibility.Collapsed;
            }
            Addbutton.IsEnabled = true;            
            ValidateAndEnableControlsBasedOnPermissions();

        }
        private void bindplayerSMS()
        {
            List<ContactSMS> objplayersms = clientmanager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);
            if (objplayersms != null && objplayersms.Count > 0)
            {
                SMSxamGrid.ItemsSource = objplayersms;
                SMSxamGrid.Visibility = Visibility.Visible;
                lblMessage.Content = String.Empty;
            }
            else
            {
                ClientManager.Message = "No Player SMS Found";
                SMSxamGrid.Visibility = Visibility.Collapsed;
            }
            Addbutton.IsEnabled = true;           
            ValidateAndEnableControlsBasedOnPermissions();
        }

        /// <summary>
        /// Binds the player flags.
        /// </summary>
        private void BindPlayerFlags()
        {
            IsDeceased = false;
            Flags = new ObservableCollection<CheckedListItem<FlagType>>();

            List<FlagType> flagTypes = clientmanager.GetPlayerStatusFlagsList(ClientManager.AccountDetails.PlayerId);
            flagTypes = flagTypes.Where(x => x.FlagTypeName.Equals("Deceased", StringComparison.InvariantCultureIgnoreCase) || x.FlagTypeName.Equals("Do Not Contact", StringComparison.InvariantCultureIgnoreCase)).ToList();
            foreach (FlagType type in flagTypes)
            {
                IsDeceased = type.FlagTypeName.ToLower() == DECEASED_FLAG && type.Active;
                Flags.Add(new CheckedListItem<FlagType>(type, type.Active));
            }
            lstPlayerFlag.ItemsSource = Flags;
        }
        private void ResetPreferredGrid()
        {
            labelPreferredValPhysicalAddress.Content = string.Empty;
            rdbtnPhysicalAddress.IsChecked = false;

            labelPreferredValEmailAddress.Content = string.Empty;
            rdbtnEmailAddress.IsChecked = false;

            labelPreferredValPhone.Content = string.Empty;
            rdbtnPhone.IsChecked = false;

            labelPreferredValSocialNetwork.Content = string.Empty;
            rdbtnSocialNetworkAccounts.IsChecked = false;

            labelPreferredValSMS.Content = string.Empty;
            rdbtnSMS.IsChecked = false;
        }

        private void BindPerferedContactInfo()
        {
            ResetPreferredGrid();
            List<PlayerAddress> listPlayerAdd = clientmanager.getPlayerAddress(ClientManager.AccountDetails.UniversalId);
            List<PlayerEmail> listPlayerEmail = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
            List<PlayerPhone> listPlayerPhone = clientmanager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);
            List<ContactSocial> listPlayerSocial = clientmanager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
            List<ContactSMS> listPlayerSms = clientmanager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);
            var lstGlobalListEntities = new List<ListEntity>();

            var add = listPlayerAdd.FirstOrDefault(x => x.Preferred);
            if (add != null)
            {
                labelPreferredValPhysicalAddress.Content = add.Address1;
                rdbtnPhysicalAddress.IsChecked = add.GlobalPrefrence;
                rdbtnPhysicalAddress.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                lstGlobalListEntities.Add(new ListEntity { ID = add.ID, Name = "rdbtnPhysicalAddress" });
            }
            else
                rdbtnPhysicalAddress.IsChecked = rdbtnPhysicalAddress.IsEnabled = false;

            var email = listPlayerEmail.FirstOrDefault(x => x.Preferred);
            if (email != null)
            {
                labelPreferredValEmailAddress.Content = email.EmailAddress;
                rdbtnEmailAddress.IsChecked = email.GlobalPrefrence;
                rdbtnEmailAddress.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                lstGlobalListEntities.Add(new ListEntity { ID = email.ID, Name = "rdbtnEmailAddress" });
            }
            else
                rdbtnEmailAddress.IsChecked = rdbtnEmailAddress.IsEnabled = false;

            var phone = listPlayerPhone.FirstOrDefault(x => x.Preferred);
            if (phone != null)
            {
                labelPreferredValPhone.Content = phone.FormattedPhoneNumber;
                rdbtnPhone.IsChecked = phone.GlobalPrefrence;
                rdbtnPhone.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                lstGlobalListEntities.Add(new ListEntity { ID = phone.ID, Name = "rdbtnPhone" });
            }
            else
                rdbtnPhone.IsChecked = rdbtnPhone.IsEnabled = false;


            var social = listPlayerSocial.FirstOrDefault(x => x.Preferred);
            if (social != null)
            {
                labelPreferredValSocialNetwork.Content = social.AccountIdentifier;
                rdbtnSocialNetworkAccounts.IsChecked = social.GlobalPreferences;
                rdbtnSocialNetworkAccounts.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                lstGlobalListEntities.Add(new ListEntity { ID = social.PlayerSocialID, Name = "rdbtnSocialNetworkAccounts" });
            }
            else
                rdbtnSocialNetworkAccounts.IsChecked = rdbtnSocialNetworkAccounts.IsEnabled = false;

            var sms = listPlayerSms.FirstOrDefault(x => x.Preferred);
            if (sms != null)
            {
                labelPreferredValSMS.Content = sms.FormattedPhoneNumber;
                rdbtnSMS.IsChecked = sms.GlobalPreferences;
                rdbtnSMS.IsEnabled = SC_EDITCONTACTINFORMATION != null ? true : false;
                lstGlobalListEntities.Add(new ListEntity { ID = sms.PlayerSMSID, Name = "rdbtnSMS" });
            }
            else
                rdbtnSMS.IsChecked = rdbtnSMS.IsEnabled = false;

            GlobalListEntities = lstGlobalListEntities;

        }

        /// <summary>
        /// Gets a descendant FrameworkElement based on its name.
        /// </summary>
        /// <returns>A descendant FrameworkElement with the specified name or null if not found.</returns>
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
        /// Handles the Click event of the Savebutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            _ = SaveContactInformationGrid();
        }

        private bool SaveContactInformationGrid()
        {
            try
            {
                var addressList = clientmanager.getPlayerAddress(ClientManager.AccountDetails.UniversalId);
                var telephonesList = clientmanager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);
                var emailsList = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
                var socialsList = clientmanager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
                var smsList = clientmanager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);

                if (_Victim)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return false;
                }
                else if (this.IsContactInformationExcluded())
                {
                    return false;
                }

                lblMessage.Content = string.Empty;
                foreach (CheckedListItem<FlagType> type in Flags)
                {
                    if (type.Item.FlagTypeName.ToLower() == DECEASED_FLAG && !type.IsChecked)
                    {
                        isUnDeceased = true;

                        break;
                    }
                }
                if (IsDeceased && isUnDeceased)
                {
                    ClientManager.OverrideType = ClientManager.OverRideType.SecondaryUserAuthorization;
                    clientmanager.insertPlayerAccessLog(DateTime.Now, ClientManager.AccountDetails.UniversalId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", false, "Initiated : " + ClientManager.SecondaryAuthOperation);
                    addPlayerAuthPopUp.Visibility = Visibility.Visible;
                }
                else
                {
                    #region Update Player Flags
                    string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                    string[] split = cookie.Split(new Char[] { ',' });
                    PlayerStatusFlags playerFlag = null;
                    foreach (CheckedListItem<FlagType> type in Flags)
                    {
                        DataSet ds = null;
                        playerFlag = new PlayerStatusFlags();
                        playerFlag.FlagTypeID = Convert.ToInt64(type.Item.FlagTypeID);
                        playerFlag.Active = Convert.ToBoolean(type.IsChecked);
                        playerFlag.PlayerId = ClientManager.AccountDetails.PlayerId;
                        playerFlag.CreatedBy = split[0].ToString();
                        playerFlag.PropertyId = ClientManager.PropertyID;
                        playerFlag.UserID = ClientManager.LogedInUser;
                        playerFlag.Source = ClientManager.Source;
                        playerFlag.TransactionDate = DateTime.Now;
                        playerFlag.AuthorizerID = null;
                        clientmanager.UpdatePlayerStatusFlags(playerFlag);

                        if (!IsDeceased && type.Item.FlagTypeName.ToLower() == DECEASED_FLAG && type.IsChecked)
                        {
                            ds = clientmanager.AddRemoveDeaceasedFlag(ClientManager.AccountDetails.PlayerId, true, ClientManager.LogedInUser);
                            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                List<UC_ST_OutboundTransaction> lstTransactions = PostPublisherMessage(ds, ClientManager.LoggedInUserId);
                                if (lstTransactions != null && lstTransactions.Count > 0)
                                {
                                    clientmanager.PublishRequestToOutbound(lstTransactions);
                                }
                            }
                        }
                    }

                    #endregion


                    #region Update Player Address Flags
                    if (stkpnlPhysical.Visibility == Visibility.Visible)
                    {
                        var objPlayerAddressList = new List<PlayerAddress>();
                        foreach (Row item in AddressxamGrid.Rows)
                        {
                            if (item.Control != null)
                            {
                                var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                                var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                                var chkBad = GetDescendantFromName(item.Control, "chkBoxBadAddress") as CheckBox;

                                var id = Convert.ToInt64(rdbPreferred.Tag);
                                var objPlayerAddress = addressList.FirstOrDefault(x => x.ID == id);
                                if (objPlayerAddress != null)
                                {
                                    objPlayerAddress.Preferred = Convert.ToBoolean(rdbPreferred.IsChecked);
                                    objPlayerAddress.UpdatedBy = split[0].ToString();
                                    objPlayerAddress.UpdatedDate = DateTime.Now;
                                    objPlayerAddress.OptIn = Convert.ToBoolean(chkOpt.IsChecked);
                                    objPlayerAddress.BadAddress = Convert.ToBoolean(chkBad.IsChecked);
                                    objPlayerAddress.Active = true;
                                    objPlayerAddress.PlayerId = ClientManager.AccountDetails.PlayerId;
                                    objPlayerAddressList.Add(objPlayerAddress);
                                }
                            }
                        }

                        Func<PlayerAddress, bool> isInvalidPreferred = objPlayerAddress =>
                        {
                            var res = false;

                            if (objPlayerAddress.BadAddress && (objPlayerAddress.Preferred || objPlayerAddress.OptIn))
                            {
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_STATUS_CANNOT_BE_SELECTED);
                                res = true;
                            }
                            return res;
                        };
                        if (objPlayerAddressList.Any(isInvalidPreferred))
                        {
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return false;
                        }
                        else
                        {
                            objPlayerAddressList.ForEach(objPlayerAddress =>
                            {
                                clientmanager.UpdateContactInformationAddress(objPlayerAddress);
                                if (objPlayerAddress.BadAddress)
                                {
                                    addressList.RemoveAll(x => x.ID == objPlayerAddress.ID);
                                    addressList.Add(objPlayerAddress);
                                    ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(objPlayerAddress.ID, GlobalConstants.ADDRESS, addressList, clientmanager);
                                }
                            });
                        }
                        bindPlayerAddress();
                    }
                    #endregion

                    #region Update Player Email Flags

                    if (stkpnlEmail.Visibility == Visibility.Visible)
                    {
                        var objPlayerEmailList = new List<PlayerEmail>();
                        foreach (Row item in EmailxamGrid.Rows)
                        {
                            if (item.Control != null)
                            {
                                var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                                var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                                var id = Convert.ToInt64(rdbPreferred.Tag);

                                var objPlayerEmail = emailsList.FirstOrDefault(x => x.ID == id);
                                if(objPlayerEmail != null)
                                {
                                    objPlayerEmail.Preferred = Convert.ToBoolean(rdbPreferred.IsChecked);
                                    objPlayerEmail.UpdatedBy = split[0].ToString();
                                    objPlayerEmail.UpdatedDate = DateTime.Now;
                                    objPlayerEmail.OptIn = Convert.ToBoolean(chkOpt.IsChecked);
                                    objPlayerEmail.Active = true;
                                    objPlayerEmail.PlayerId = ClientManager.AccountDetails.PlayerId;
                                    objPlayerEmail.UserID = ClientManager.LogedInUser;
                                    objPlayerEmail.TransactionDate = DateTime.Now;
                                    objPlayerEmail.Source = ClientManager.Source;
                                    objPlayerEmail.AuthorizerID = null;
                                }
                                objPlayerEmailList.Add(objPlayerEmail);
                            }
                        }

                        Func<PlayerEmail, bool> isInvalidPreferred = objPlayerEmail =>
                        {
                            var res = false;

                            if (objPlayerEmail.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerEmail.Preferred || objPlayerEmail.OptIn))
                            {
                                var email = emailsList.FirstOrDefault(em => em.ID == objPlayerEmail.ID);

                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, email.ContactStatusDesc);
                                res = true;
                            }
                            return res;
                        };
                        if (objPlayerEmailList.Any(isInvalidPreferred))
                        {
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return false;
                        }
                        else
                        {
                            objPlayerEmailList.ForEach(objPlayerEmail => clientmanager.UpdateContactInformationEmail(objPlayerEmail));
                        }
                        bindPlayerEmail();
                    }

                    #endregion

                    #region Update Player Phone Flags

                    if (stkpnlPhone.Visibility == Visibility.Visible)
                    {
                        var objPlayerPhoneList = new List<PlayerPhone>();

                        foreach (Row item in PhonexamGrid.Rows)
                        {
                            if (item.Control != null)
                            {
                                var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                                var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                                var id = Convert.ToInt64(rdbPreferred.Tag);
                                
                                var objPlayerPhone = telephonesList.FirstOrDefault(x => x.ID == id);
                                if(objPlayerPhone != null)
                                {
                                    objPlayerPhone.Preferred = Convert.ToBoolean(rdbPreferred.IsChecked);
                                    objPlayerPhone.UpdatedBy = split[0].ToString();
                                    objPlayerPhone.UpdatedDate = DateTime.Now;
                                    objPlayerPhone.OptIn = Convert.ToBoolean(chkOpt.IsChecked);
                                    objPlayerPhone.Active = true;
                                    objPlayerPhone.PlayerId = ClientManager.AccountDetails.PlayerId;
                                    objPlayerPhone.UserID = ClientManager.LogedInUser;
                                    objPlayerPhone.TransactionDate = DateTime.Now;
                                    objPlayerPhone.Source = ClientManager.Source;
                                    objPlayerPhone.AuthorizerId = null;
                                };
                                objPlayerPhoneList.Add(objPlayerPhone);
                            }
                        }

                        Func<PlayerPhone, bool> isInvalidPreferred = objPlayerPhone =>
                        {
                            var res = false;

                            if (objPlayerPhone.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerPhone.Preferred || objPlayerPhone.OptIn))
                            {
                                var phone = telephonesList.FirstOrDefault(ph => ph.ID == objPlayerPhone.ID);

                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, phone.ContactStatusDesc);
                                res = true;
                            }
                            return res;
                        };

                        if (objPlayerPhoneList.Any(isInvalidPreferred))
                        {
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return false;
                        }
                        else
                        {
                            objPlayerPhoneList.ForEach(objPlayerPhone => clientmanager.UpdatePlayerPhone(objPlayerPhone));
                        }
                        bindPlayerPhone();
                    }

                    #endregion

                    #region Update Player Social Flags

                    if (stkpnlSocial.Visibility == Visibility.Visible)
                    {
                        var objContactSocialList = new List<ContactSocial>();
                        foreach (Row item in SocialxamGrid.Rows)
                        {
                            if (item.Control != null)
                            {
                                var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                                var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                                var playerSocialID = Convert.ToInt64(rdbPreferred.Tag);
                                var objContactSocial = socialsList.FirstOrDefault(x => x.PlayerSocialID == playerSocialID);
                                if(objContactSocial != null)
                                {
                                    objContactSocial.Preferred = Convert.ToBoolean(rdbPreferred.IsChecked);
                                    objContactSocial.UpdatedBy = split[0].ToString();
                                    objContactSocial.UpdatedDate = DateTime.Now;
                                    objContactSocial.OptIn = Convert.ToBoolean(chkOpt.IsChecked);
                                    objContactSocial.Status = true;
                                    objContactSocial.PlayerID = ClientManager.AccountDetails.PlayerId;
                                };
                                objContactSocialList.Add(objContactSocial);
                            }
                        }

                        Func<ContactSocial, bool> isInvalidPreferred = objContactSocial =>
                        {
                            var res = false;

                            if (objContactSocial.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSocial.Preferred || objContactSocial.OptIn))
                            {
                                var social = socialsList.FirstOrDefault(sc => sc.PlayerSocialID == objContactSocial.PlayerSocialID);
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, social.ContactStatusDesc);
                                res = true;
                            }
                            return res;
                        };

                        if (objContactSocialList.Any(isInvalidPreferred))
                        {
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return false;
                        }
                        else
                        {
                            objContactSocialList.ForEach(objContactSocial => clientmanager.UpdateContactInfoSocial(objContactSocial));
                        }
                        bindPlayerSocial();
                    }

                    #endregion

                    #region Update Player SMS Flags

                    if (stkpnlSMS.Visibility == Visibility.Visible)
                    {
                        var objContactSMSList = new List<ContactSMS>();
                        foreach (Row item in SMSxamGrid.Rows)
                        {
                            if (item.Control != null)
                            {
                                var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                                var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                                var playerSMSID = Convert.ToInt64(rdbPreferred.Tag);
                                var objContactSMS = smsList.FirstOrDefault(x => x.PlayerSMSID == playerSMSID);
                                if(objContactSMS != null)
                                {
                                    objContactSMS.Preferred = Convert.ToBoolean(rdbPreferred.IsChecked);
                                    objContactSMS.UpdatedBy = split[0].ToString();
                                    objContactSMS.UpdatedDate = DateTime.Now;
                                    objContactSMS.OptIn = Convert.ToBoolean(chkOpt.IsChecked);
                                    objContactSMS.Status = true;
                                    objContactSMS.PlayerID = ClientManager.AccountDetails.PlayerId;
                                };
                                objContactSMSList.Add(objContactSMS);
                            }
                        }

                        Func<ContactSMS, bool> isInvalidPreferred = objContactSMS =>
                        {
                            var res = false;

                            if (objContactSMS.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSMS.Preferred || objContactSMS.OptIn))
                            {
                                var sms = smsList.FirstOrDefault(sc => sc.PlayerSMSID == objContactSMS.PlayerSMSID);
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, sms.ContactStatusDesc);
                                res = true;
                            }
                            return res;
                        };

                        if (objContactSMSList.Any(isInvalidPreferred))
                        {
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return false;
                        }
                        else
                        {
                            objContactSMSList.ForEach(objContactSMS => clientmanager.UpdateContactInfoSMS(objContactSMS));
                        }
                        bindplayerSMS();
                    }

                    #endregion

                    BindPerferedContactInfo();
                    BindPlayerFlags();
                    SetDefaultPermissions();
                    lblMessage.Content = "Contact preference updated successfully";
                }

                _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in Saving the Contact Preferences");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Handles the Click event of the Addbutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Addbutton_Click(object sender, RoutedEventArgs e)
        {
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (this.IsContactInformationExcluded())
            {
                return;
            }

            if (stkpnlPhysical.Visibility == Visibility.Visible)
            {
                uctlUpdateContactInfoAddressPopup.SetAction("Add");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoAddressPopup);
            }
            else if (stkpnlEmail.Visibility == Visibility.Visible)
            {
                uctlUpdateContactInfoEmailPopup.SetAction("Add");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoEmailPopup);
            }
            else if (stkpnlPhone.Visibility == Visibility.Visible)
            {
                uctlUpdateContactInfoPhonePopup.SetAction("Add");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoPhonePopup);
            }
            else if (stkpnlSocial.Visibility == Visibility.Visible)
            {
                uctlUpdateContactInfoSocialPopup.SetAction("Add");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoSocialPopup);
            }
            else if (stkpnlSMS.Visibility == Visibility.Visible)
            {
                uctlUpdateContactInfoSMSPopup.SetAction("Add");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoSMSPopup);
            }
            BindPerferedContactInfo();
        }

        /// <summary>
        /// Handles the Click event of the Editbutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Editbutton_Click(object sender, RoutedEventArgs e)
        {
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (this.IsContactInformationExcluded())
            {
                return;
            }

            if (stkpnlPhysical.Visibility == Visibility.Visible)
            {
                PlayerAddress Address = (PlayerAddress)this.AddressxamGrid.ActiveItem;
                if (Address != null)
                {
                    uctlUpdateContactInfoAddressPopup.SetAction("Edit", Address);
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoAddressPopup);
                }

            }
            else if (stkpnlEmail.Visibility == Visibility.Visible)
            {
                PlayerEmail Email = (PlayerEmail)this.EmailxamGrid.ActiveItem;
                if (Email != null)
                {
                    uctlUpdateContactInfoEmailPopup.SetAction("Edit", Email);
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoEmailPopup);
                }
            }
            else if (stkpnlPhone.Visibility == Visibility.Visible)
            {
                PlayerPhone phone = (PlayerPhone)this.PhonexamGrid.ActiveItem;
                if (phone != null)
                {
                    uctlUpdateContactInfoPhonePopup.SetAction("Edit", phone);
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoPhonePopup);
                }
            }
            else if (stkpnlSocial.Visibility == Visibility.Visible)
            {
                ContactSocial social = (ContactSocial)this.SocialxamGrid.ActiveItem;
                if (social != null)
                {
                    uctlUpdateContactInfoSocialPopup.SetAction("Edit", social);
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoSocialPopup);
                }

            }
            else if (stkpnlSMS.Visibility == Visibility.Visible)
            {
                ContactSMS sms = (ContactSMS)this.SMSxamGrid.ActiveItem;
                if (sms != null)
                {
                    uctlUpdateContactInfoSMSPopup.SetAction("Edit", sms);
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.UpdateContactInfoSMSPopup);
                }
            }
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManagePlayerContactInformation Cancelbutton_Click -->" + ex.Message);
            }
        }

        private void AddressxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            Deletebutton.Visibility = Visibility.Collapsed;
            ValidateAndEnableControlsBasedOnPermissions(isCellClicked: true);
            if (AddressxamGrid.Rows.Count == 1 && enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "ADDRESS").IsRequired)
            {
                Deletebutton.IsEnabled = false;
            }
        }

        private void EmailxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions(isCellClicked: true);
            if (EmailxamGrid.Rows.Count == 1 && enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "EMAIL ADDRESS").IsRequired)
            {
                Deletebutton.IsEnabled = false;
            }
        }

        private void PhonexamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions(isCellClicked: true);
            if (PhonexamGrid.Rows.Count == 1 && enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "TELEPHONE").IsRequired)
            {
                Deletebutton.IsEnabled = false;
            }
        }

        private void SocialxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions(isCellClicked: true);
            if (SocialxamGrid.Rows.Count == 1 && enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "SOCIAL NETWORK").IsRequired)
            {
                Deletebutton.IsEnabled = false;
            }
        }

        private void SMSxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            Deletebutton.Visibility = Visibility.Visible;
            ValidateAndEnableControlsBasedOnPermissions(isCellClicked: true);
            if (SMSxamGrid.Rows.Count == 1 && enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName.ToUpper() == "SMS").IsRequired)
            {
                Deletebutton.IsEnabled = false;
            }
        }

        private void ValidateAndEnableControlsBasedOnPermissions(bool isCellClicked = false)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCONTACTINFORMATION");
            if (function != null && ((CreditOrLimited_Block && SC_EDITCREDITACCOUNT != null) || !CreditOrLimited_Block))
            {
                Editbutton.Visibility = Deletebutton.Visibility = Addbutton.Visibility = Visibility.Visible;
                Editbutton.IsEnabled = Addbutton.IsEnabled = true;
                Deletebutton.IsEnabled = isCellClicked;
            }
            else
            {
                Deletebutton.Visibility = Visibility.Collapsed;
                Editbutton.IsEnabled = Deletebutton.IsEnabled = Addbutton.IsEnabled = false;
            }
        }

        public static void ManageSetAction(string action)
        {
            ManageAction = action;
            GlobalListEntities = null;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if(SC_EDITCREDITACCOUNT == null && CreditOrLimited_Block)
            {
                ((CheckBox)sender).IsChecked = !((CheckBox)sender).IsChecked.Value;
                return;
            }
            bool isDeceased = false;
            foreach (CheckedListItem<FlagType> type in Flags)
            {
                if (type.Item.FlagTypeName.ToUpper().Contains("DECEASED") && type.IsChecked)
                {
                    isDeceased = true;
                }
            }
            if (!isDeceased) return;
            var FlagTypes = new ObservableCollection<CheckedListItem<FlagType>>();
            foreach (CheckedListItem<FlagType> type in Flags)
            {
                var flagtype = type.Item;
                flagtype.Active = true;
                FlagTypes.Add(new CheckedListItem<FlagType>(flagtype, flagtype.Active));
            }
            Flags = new ObservableCollection<CheckedListItem<FlagType>>();
            Flags = FlagTypes;
            lstPlayerFlag.ItemsSource = Flags;
        }

        /// <summary>
        /// Handles the Checked event of the rdbtnPreferred control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void rdbtnPreferred_Checked(object sender, RoutedEventArgs e)
        {
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (this.IsContactInformationExcluded())
            {
                return;
            }

            if (GlobalListEntities != null)
            {
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                var opt = (RadioButton)sender;
                var lstGlobalListEntities = GlobalListEntities;
                var result = lstGlobalListEntities.FirstOrDefault(x => x.Name.Equals(opt.Name));
                if (result != null)
                {
                    if (result.Name == "rdbtnPhysicalAddress")
                    {
                        var id = Convert.ToInt64(result.ID);
                        var objPlayerAddress = clientmanager.GetAddress(ClientManager.AccountDetails.PlayerId, null).FirstOrDefault(x => x.ID == id);
                        bool isTemporary = false;
                        if (objPlayerAddress.TempAddressEndDateTime > DateTime.MinValue && objPlayerAddress.TempAddressStartDateTime > DateTime.MinValue)
                            isTemporary = true;
                        else
                            isTemporary = false;
                        if(objPlayerAddress != null)
                        {
                            objPlayerAddress.Primary = true;
                            objPlayerAddress.GlobalPrefrence = true;
                            objPlayerAddress.Preferred = true;
                            objPlayerAddress.UpdatedBy = split[0].ToString();
                            objPlayerAddress.UpdatedDate = DateTime.Now;
                            objPlayerAddress.Active = true;
                            //OptIn = true,
                            objPlayerAddress.IsTempAddress = isTemporary;
                            objPlayerAddress.PlayerId = ClientManager.AccountDetails.PlayerId;
                            objPlayerAddress.PropertyId = ClientManager.PropertyID;
                            objPlayerAddress.Source = ClientManager.Source;
                            objPlayerAddress.UserID = ClientManager.LogedInUser;
                            objPlayerAddress.TransactionDate = DateTime.Now;
                            objPlayerAddress.AuthorizerID = null;
                            
                            if (objPlayerAddress.BadAddress && (objPlayerAddress.Preferred || objPlayerAddress.OptIn || objPlayerAddress.GlobalPrefrence.GetValueOrDefault(false)))
                            {
                                ClientManager.Message = Client.Resources.Resource.BAD_STATUS_CANNOT_BE_SELECTED;
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                clientmanager.UpdateContactInformationAddress(objPlayerAddress);
                                lblMessage.Content = "Contact preference updated successfully";
                            }
                        }
                    }
                    else if (result.Name == "rdbtnEmailAddress")
                    {
                        var emailsList = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId);
                        var id = Convert.ToInt64(result.ID);
                        var objPlayerEmail = emailsList.FirstOrDefault(x => x.ID == id);
                        if(objPlayerEmail != null)
                        {
                            objPlayerEmail.Primary = true;
                            objPlayerEmail.GlobalPrefrence = true;
                            objPlayerEmail.Preferred = true;
                            objPlayerEmail.UpdatedBy = split[0].ToString();
                            objPlayerEmail.UpdatedDate = DateTime.Now;
                            objPlayerEmail.Active = true;
                            //OptIn = true,
                            objPlayerEmail.PlayerId = ClientManager.AccountDetails.PlayerId;
                            objPlayerEmail.PropertyID = ClientManager.PropertyID;
                            objPlayerEmail.Source = ClientManager.Source;
                            objPlayerEmail.UserID = ClientManager.LogedInUser;
                            objPlayerEmail.TransactionDate = DateTime.Now;
                            objPlayerEmail.AuthorizerID = null;

                            if (objPlayerEmail.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerEmail.Preferred || objPlayerEmail.OptIn || objPlayerEmail.GlobalPrefrence.GetValueOrDefault(false)))
                            {
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, objPlayerEmail.ContactStatusDesc);
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                clientmanager.UpdateContactInformationEmail(objPlayerEmail);
                                lblMessage.Content = "Contact preference updated successfully";
                            }
                        }
                    }
                    else if (result.Name == "rdbtnPhone")
                    {
                        var telephonesList = clientmanager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);
                        var id = Convert.ToInt64(result.ID);
                        var objPlayerPhone = telephonesList.FirstOrDefault(x => x.ID == id);
                        if(objPlayerPhone != null)
                        {
                            objPlayerPhone.Primary = true;
                            objPlayerPhone.GlobalPrefrence = true;
                            objPlayerPhone.Preferred = true;
                            objPlayerPhone.UpdatedBy = split[0].ToString();
                            objPlayerPhone.UpdatedDate = DateTime.Now;
                            objPlayerPhone.Active = true;
                            // OptIn = true,
                            objPlayerPhone.PlayerId = ClientManager.AccountDetails.PlayerId;
                            objPlayerPhone.PropertyId = ClientManager.PropertyID;
                            objPlayerPhone.Source = ClientManager.Source;
                            objPlayerPhone.UserID = ClientManager.LogedInUser;
                            objPlayerPhone.TransactionDate = DateTime.Now;
                            objPlayerPhone.AuthorizerId = null;
                            
                            if (objPlayerPhone.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objPlayerPhone.Preferred || objPlayerPhone.OptIn || objPlayerPhone.GlobalPrefrence.GetValueOrDefault(false)))
                            {
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, objPlayerPhone.ContactStatusDesc);
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                clientmanager.UpdatePlayerPhone(objPlayerPhone);
                                lblMessage.Content = "Contact preference updated successfully";
                            }
                        }
                    }
                    else if (result.Name == "rdbtnSocialNetworkAccounts")
                    {
                        var socialsList = clientmanager.getPlayerSocial(ClientManager.AccountDetails.PlayerId);
                        var playerSocialID = Convert.ToInt64(result.ID);
                        var objContactSocial = socialsList.FirstOrDefault(x => x.PlayerSocialID == playerSocialID);
                        if (objContactSocial != null)
                        {
                            objContactSocial.Preferred = true;
                            objContactSocial.GlobalPreferences = true;
                            objContactSocial.UpdatedBy = split[0].ToString();
                            objContactSocial.UpdatedDate = DateTime.Now;
                            objContactSocial.Status = true;
                            //OptIn = true,
                            objContactSocial.PlayerID = ClientManager.AccountDetails.PlayerId;

                            if (objContactSocial.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSocial.Preferred || objContactSocial.OptIn || objContactSocial.GlobalPreferences.GetValueOrDefault(false)))
                            {
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, objContactSocial.ContactStatusDesc);
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                clientmanager.UpdateContactInfoSocial(objContactSocial);
                                lblMessage.Content = "Contact preference updated successfully";
                            }
                        }
                    }
                    else if (result.Name == "rdbtnSMS")
                    {
                        var smsList = clientmanager.getPlayerSMS(ClientManager.AccountDetails.PlayerId);
                        var playerSMSID = Convert.ToInt64(result.ID);
                        var objContactSms = smsList.FirstOrDefault(x => x.PlayerSMSID == playerSMSID);
                        if (objContactSms != null)
                        {
                            objContactSms.Preferred = true;
                            objContactSms.GlobalPreferences = true;
                            objContactSms.UpdatedBy = split[0].ToString();
                            objContactSms.UpdatedDate = DateTime.Now;
                            objContactSms.Status = true;
                            //OptIn = true,
                            objContactSms.PlayerID = ClientManager.AccountDetails.PlayerId; ;
                            if (objContactSms.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()) && (objContactSms.Preferred || objContactSms.OptIn || objContactSms.GlobalPreferences.GetValueOrDefault(false)))
                            {
                                ClientManager.Message = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, objContactSms.ContactStatusDesc);
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                clientmanager.UpdateContactInfoSMS(objContactSms);
                                lblMessage.Content = "Contact preference updated successfully";
                            }
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Handles the Click event of the Deletebutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Deletebutton_Click(object sender, RoutedEventArgs e)
        {

            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (this.IsContactInformationExcluded())
            {
                return;
            }
            if(stkpnlPhone.Visibility == Visibility.Visible || stkpnlEmail.Visibility == Visibility.Visible)
            {
                ConfirmBox_UserConfirmed();
                return;
            }

            ClientManager.ConfirmUpdateMessage = " delete ?";
            ConfirmBox.Visibility = Visibility.Visible;

        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                ConfirmBox.Visibility = Visibility.Hidden;

                if (stkpnlPhysical.Visibility == Visibility.Visible)
                {
                    PlayerAddress Address = (PlayerAddress)this.AddressxamGrid.ActiveItem;
                    if (Address != null)
                    {
                        PlayerAddress ide = new PlayerAddress();
                        ide.ID = Address.ID;
                        ide.Active = false;
                        ide.Source = ClientManager.Source;
                        ide.PropertyId = ClientManager.PropertyID;
                        ide.UserID = ClientManager.LogedInUser;
                        ide.AuthorizerID = null;
                        ide.TransactionDate = DateTime.Now;
                        clientmanager.DeleteAddress(ide);
                        if (Address.Preferred)
                        {
                            var objPlayerAddress = clientmanager.getPlayerAddress(ClientManager.AccountDetails.UniversalId).Where(p=> !p.BadAddress);
                            var newPreferredInfo = objPlayerAddress.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                            if (newPreferredInfo != null)
                            {
                                newPreferredInfo.Preferred = true;
                                newPreferredInfo.TransactionDate = DateTime.Now;
                                newPreferredInfo.UpdatedDate = DateTime.Now;
                                clientmanager.UpdateAddress(newPreferredInfo);
                            }
                        }
                        bindPlayerAddress();
                    }
                }
                else if (stkpnlEmail.Visibility == Visibility.Visible)
                {
                    PlayerEmail Email = (PlayerEmail)this.EmailxamGrid.ActiveItem;
                    if (Email != null)
                    {
                        PlayerEmail ide = new PlayerEmail();
                        ide.ID = Email.ID;
                        ide.Active = false;
                        ide.PropertyID = ClientManager.PropertyID;
                        ide.Source = ClientManager.Source;
                        ide.UserID = ClientManager.LogedInUser;
                        ide.AuthorizerID = null;
                        ide.TransactionDate = DateTime.Now;

                        clientmanager.DeleteEmail(ide);
                        if (Email.Preferred)
                        {
                            var objPlayerEmail = clientmanager.GetAllEmail(ClientManager.AccountDetails.UniversalId).Where(p => p.ID != ide.ID && !p.BadEmail && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()));
                            var newPreferredInfo = objPlayerEmail.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                            if (newPreferredInfo != null)
                            {
                                newPreferredInfo.Preferred = true;
                                newPreferredInfo.TransactionDate = DateTime.Now;
                                newPreferredInfo.UpdatedDate = DateTime.Now;
                                clientmanager.UpdateEmail(newPreferredInfo);
                            }
                        }
                        bindPlayerEmail();
                    }
                }
                else if (stkpnlPhone.Visibility == Visibility.Visible)
                {
                    PlayerPhone phone = (PlayerPhone)this.PhonexamGrid.ActiveItem;
                    if (phone != null)
                    {
                        PlayerPhone ide = new PlayerPhone();
                        ide.ID = phone.ID;
                        ide.Active = false;
                        ide.PropertyId = ClientManager.PropertyID;
                        ide.Source = ClientManager.Source;
                        ide.UserID = ClientManager.LogedInUser;
                        ide.AuthorizerId = null;
                        ide.TransactionDate = DateTime.Now;

                        clientmanager.DeletePhone(ide);
                        if (phone.Preferred)
                        {
                            var objPlayerPhone = clientmanager.getPlayerPhone(ClientManager.AccountDetails.UniversalId).Where(p => p.ID != ide.ID && !p.BadPhone && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()));
                            var newPreferredInfo = objPlayerPhone.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                            if(newPreferredInfo != null)
                            {
                                newPreferredInfo.Preferred = true;
                                newPreferredInfo.TransactionDate = DateTime.Now;
                                newPreferredInfo.UpdatedDate = DateTime.Now;
                                clientmanager.UpdatePlayerPhone(newPreferredInfo);
                            }
                        }
                        bindPlayerPhone();
                    }
                }
                else if (stkpnlSocial.Visibility == Visibility.Visible)
                {
                    ContactSocial social = (ContactSocial)this.SocialxamGrid.ActiveItem;
                    if (social != null)
                    {
                        ContactSocial ide = new ContactSocial();
                        ide.PlayerSocialID = social.PlayerSocialID;
                        ide.Status = false;

                        clientmanager.DeleteSocial(ide);
                        if (social.Preferred)
                        {
                            var objPlayerSocial = clientmanager.getPlayerSocial(ClientManager.AccountDetails.PlayerId).Where(p => p.PlayerSocialID != ide.PlayerSocialID && !p.BadSocial && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()));
                            var newPreferredInfo = objPlayerSocial.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                            if (newPreferredInfo != null)
                            {
                                newPreferredInfo.Preferred = true;
                                newPreferredInfo.UpdatedDate = DateTime.Now;
                                clientmanager.UpdateContactInfoSocial(newPreferredInfo);
                            }
                        }
                        bindPlayerSocial();
                    }
                }
                else if (stkpnlSMS.Visibility == Visibility.Visible)
                {
                    ContactSMS sms = (ContactSMS)this.SMSxamGrid.ActiveItem;
                    if (sms != null)
                    {
                        ContactSMS ide = new ContactSMS();
                        ide.PlayerSMSID = sms.PlayerSMSID;
                        ide.Status = false;

                        clientmanager.DeleteSms(ide);
                        if (sms.Preferred)
                        {
                            var objPlayerSMS = clientmanager.getPlayerSMS(ClientManager.AccountDetails.PlayerId).Where(p => p.PlayerSMSID != ide.PlayerSMSID && !p.BadSMS && !p.ContactStatusDesc.IsIn(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), ContactStatusTypeEnum.Bad.GetDisplayName()));
                            var newPreferredInfo = objPlayerSMS.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                            if (newPreferredInfo != null)
                            {
                                newPreferredInfo.Preferred = true;
                                newPreferredInfo.UpdatedDate = DateTime.Now;
                                clientmanager.UpdateContactInfoSMS(newPreferredInfo);
                            }
                        }
                        bindplayerSMS();
                    }
                }

                BindPerferedContactInfo();
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManagePlayerContactInformation ConfirmBox_UserConfirmed");
            }
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }
        /// <summary>
        /// Adds the player authentication pop up authorization confirmed.
        /// </summary>
        private void addPlayerAuthPopUp_AuthorizationConfirmed()
        {
            #region Update Player Flags
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            PlayerStatusFlags playerFlag = null;
            try
            {
                foreach (CheckedListItem<FlagType> type in Flags)
                {
                    DataSet ds = null;
                    bool isDeceasedRemoval = false;
                    isDeceasedRemoval = (IsDeceased && type.Item.FlagTypeName.ToLower() == DECEASED_FLAG && !type.IsChecked) ? true : false;
                    playerFlag = new PlayerStatusFlags();
                    playerFlag.FlagTypeID = Convert.ToInt64(type.Item.FlagTypeID);
                    playerFlag.Active = Convert.ToBoolean(type.IsChecked);
                    playerFlag.PlayerId = ClientManager.AccountDetails.PlayerId;
                    playerFlag.CreatedBy = split[0].ToString();
                    playerFlag.PropertyId = ClientManager.PropertyID;
                    playerFlag.UserID = ClientManager.LogedInUser;
                    playerFlag.Source = ClientManager.Source;
                    playerFlag.TransactionDate = DateTime.Now;
                    playerFlag.AuthorizerID = isDeceasedRemoval ? ClientManager.SecondaryAuthUser : null;
                    clientmanager.UpdatePlayerStatusFlags(playerFlag);
                    if (isDeceasedRemoval)
                    {
                       ds= clientmanager.AddRemoveDeaceasedFlag(ClientManager.AccountDetails.PlayerId, false, ClientManager.LogedInUser);
                        if(ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            List<UC_ST_OutboundTransaction> lstTransactions = PostPublisherMessage(ds, ClientManager.LoggedInUserId);
                            if(lstTransactions != null && lstTransactions.Count > 0)
                            {
                                clientmanager.PublishRequestToOutbound(lstTransactions);
                            }
                        }
                    }
                }

                #endregion


                #region Update Player Address Flags
                if (stkpnlPhysical.Visibility == Visibility.Visible)
                {
                    foreach (Row item in AddressxamGrid.Rows)
                    {
                        if (item.Control != null)
                        {
                            var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                            var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                            var objPlayerAddress = new PlayerAddress
                            {
                                ID = Convert.ToInt64(rdbPreferred.Tag),
                                Preferred = Convert.ToBoolean(rdbPreferred.IsChecked),
                                UpdatedBy = split[0].ToString(),
                                UpdatedDate = DateTime.Now,
                                OptIn = Convert.ToBoolean(chkOpt.IsChecked),
                                Active = true,
                                PlayerId = ClientManager.AccountDetails.PlayerId
                            };
                            clientmanager.UpdateContactInformationAddress(objPlayerAddress);
                        }
                    }
                    bindPlayerAddress();
                }
                #endregion

                #region Update Player Email Flags

                if (stkpnlEmail.Visibility == Visibility.Visible)
                {
                    foreach (Row item in EmailxamGrid.Rows)
                    {
                        if (item.Control != null)
                        {
                            var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                            var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;

                            var objPlayerEmail = new PlayerEmail
                            {
                                ID = Convert.ToInt64(rdbPreferred.Tag),
                                Preferred = Convert.ToBoolean(rdbPreferred.IsChecked),
                                UpdatedBy = split[0].ToString(),
                                UpdatedDate = DateTime.Now,
                                OptIn = Convert.ToBoolean(chkOpt.IsChecked),
                                Active = true,
                                PlayerId = ClientManager.AccountDetails.PlayerId
                            };
                            clientmanager.UpdateContactInformationEmail(objPlayerEmail);
                        }
                    }
                    bindPlayerEmail();
                }

                #endregion

                #region Update Player Phone Flags

                if (stkpnlPhone.Visibility == Visibility.Visible)
                {
                    foreach (Row item in PhonexamGrid.Rows)
                    {
                        if (item.Control != null)
                        {
                            var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                            var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;

                            var objPlayerPhone = new PlayerPhone
                            {
                                ID = Convert.ToInt64(rdbPreferred.Tag),
                                Preferred = Convert.ToBoolean(rdbPreferred.IsChecked),
                                UpdatedBy = split[0].ToString(),
                                UpdatedDate = DateTime.Now,
                                OptIn = Convert.ToBoolean(chkOpt.IsChecked),
                                Active = true,
                                PlayerId = ClientManager.AccountDetails.PlayerId
                            };
                            clientmanager.UpdatePlayerPhone(objPlayerPhone);
                        }
                    }
                    bindPlayerPhone();
                }

                #endregion

                #region Update Player Social Flags

                if (stkpnlSocial.Visibility == Visibility.Visible)
                {
                    foreach (Row item in SocialxamGrid.Rows)
                    {
                        if (item.Control != null)
                        {
                            var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                            var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                            var objContactSocial = new ContactSocial
                            {
                                PlayerSocialID = Convert.ToInt64(rdbPreferred.Tag),
                                Preferred = Convert.ToBoolean(rdbPreferred.IsChecked),
                                UpdatedBy = split[0].ToString(),
                                UpdatedDate = DateTime.Now,
                                OptIn = Convert.ToBoolean(chkOpt.IsChecked),
                                Status = true,
                                PlayerID = ClientManager.AccountDetails.PlayerId                                
                            };
                            clientmanager.UpdateContactInfoSocial(objContactSocial);
                        }
                    }
                    bindPlayerSocial();
                }

                #endregion

                #region Update Player SMS Flags

                if (stkpnlSMS.Visibility == Visibility.Visible)
                {
                    foreach (Row item in SMSxamGrid.Rows)
                    {
                        if (item.Control != null)
                        {
                            var rdbPreferred = GetDescendantFromName(item.Control, "RdbRadioButton") as RadioButton;
                            var chkOpt = GetDescendantFromName(item.Control, "chkBoxOptIn") as CheckBox;
                            var objContactSMS = new ContactSMS
                            {
                                PlayerSMSID = Convert.ToInt64(rdbPreferred.Tag),
                                Preferred = Convert.ToBoolean(rdbPreferred.IsChecked),
                                UpdatedBy = split[0].ToString(),
                                UpdatedDate = DateTime.Now,
                                OptIn = Convert.ToBoolean(chkOpt.IsChecked),
                                Status = true,
                                PlayerID = ClientManager.AccountDetails.PlayerId                                
                            };
                            clientmanager.UpdateContactInfoSMS(objContactSMS);
                        }
                    }
                    bindplayerSMS();
                }

                #endregion

                BindPerferedContactInfo();
                BindPlayerFlags();
                SetDefaultPermissions();
                clientmanager.insertPlayerAccessLog(DateTime.Now, ClientManager.AccountDetails.UniversalId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.PropertyID : ClientManager.SecondaryAuthDefaultProperty.PropertyID, "Inactive", false, "Completed : " + ClientManager.SecondaryAuthOperation);
                lblMessage.Content = "Contact preference updated successfully";
            }
            catch (Exception)
            {
                lblMessage.Content = "Something went wrong. Contact update failed.";
                clientmanager.insertPlayerAccessLog(DateTime.Now, ClientManager.AccountDetails.UniversalId, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser, string.IsNullOrEmpty(ClientManager.SecondaryAuthUser.Trim()) ? ClientManager.PropertyID : ClientManager.SecondaryAuthDefaultProperty.PropertyID, "Inactive", true, "Failed : " + ClientManager.SecondaryAuthOperation);
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlManagePlayerContactInformation ConfirmBox_UserConfirmed");

            }
        }

        private bool IsContactInformationExcluded()
        {
            return UIHelper.ValidatePlayerRestriction(Restrictions.EditContactPreferences, this.Parent) || UIHelper.ValidatePlayerRestriction(Restrictions.EditPatronData, this.Parent);
        }

        private List<UC_ST_OutboundTransaction> PostPublisherMessage(DataSet ds, long? sessionUserId)
        {
            List<UC_ST_OutboundTransaction> lstTransactions = new List<UC_ST_OutboundTransaction>();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                UC_ST_OutboundTransaction transactionObject = new UC_ST_OutboundTransaction();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);
                transactionObject.PlayerMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PlayerMod"]);
                transactionObject.OutboundQueue = ds.Tables[0].Rows[i]["OutboundQueue"].ToString();
                transactionObject.OutboundTransactionTypeID = Convert.ToInt64(ds.Tables[0].Rows[i]["OutboundTransactionTypeID"]);
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["TransactionDateTime"])))
                {
                    transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                }
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("{OUTBOUNDTRANSACTIONID}", IdGenerator.Next().ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["CreatedDate"])))
                {
                    transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                }
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["UpdatedDate"])))
                {
                    transactionObject.UpdatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["UpdatedDate"]);
                }
                transactionObject.UpdatedBy = ds.Tables[0].Rows[i]["UpdatedBy"].ToString();
                transactionObject.PropertyMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PropertyMod"]);
                lstTransactions.Add(transactionObject);
          }
            return lstTransactions;

        }

        private void chkPlayerFlag_Initialized(object sender, EventArgs e)
        {
            if (SC_EDITCONTACTINFORMATION == null || 
                (SC_EDITCREDITACCOUNT == null && CreditOrLimited_Block))
            {
                ((UIElement)sender).IsEnabled = false;
            }
        }

        private void GridControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (SC_EDITCONTACTINFORMATION == null || 
                (SC_EDITCREDITACCOUNT == null && CreditOrLimited_Block))
            {
                ((UIElement)sender).IsEnabled = false;
            }
        }
    }
}
