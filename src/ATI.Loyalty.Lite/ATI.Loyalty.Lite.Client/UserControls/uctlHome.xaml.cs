using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.PlayerPin;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.AppCode;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.MessageHelper;
using ATI.Loyalty.Lite.Client.Resource;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ScreenScrapingDLL.Class;
using static ATI.Loyalty.Lite.Client.Manager.ClientManager;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Balance;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// 
    /// </summary>
    public delegate void getConnectionHost();
    /// <summary>
    /// Interaction logic for UctlHome.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class UctlHome : UserControl
    {
        #region Constants
        private const string OASISLOYALTYLITE = "OASIS LOYALTY LITE";
        /// <summary>
        /// The view kiosk promotion permission
        /// </summary>
        private const string VIEW_KIOSK_PROMOTIONS_PERMISSION = "SC_VIEWKIOSKPROMOTIONSTAB";
        /// <summary>
        /// The view point transaction permission
        /// </summary>
        private const string VIEW_POINT_TRANSACTION_PERMISSION = "SC_VIEWPOINTTRANSACTIONTAB";
        /// <summary>
        /// The view promo transaction permission
        /// </summary>
        private const string VIEW_PROMO_TRANSACTION_PERMISSION = "SC_VIEWPROMOTRANSACTIONSTAB";
        /// <summary>
        /// The view promo balances
        /// </summary>
        private const string VIEW_PROMO_BALANCES = "SC_VIEWPROMOBALANCES";
        /// <summary>
        /// The sc showdiscretionary
        /// </summary>
        private const string SC_SHOWDISCRETIONARY = "SC_SHOWDISCRETIONARY";
        /// <summary>
        /// The sc viewgiftpointbucket
        /// </summary>
        private const string SC_VIEWGIFTPOINTBUCKET = "SC_VIEWGIFTPOINTBUCKET";

        private const string SC_VIEWPLAYERBUCKETTRANSACTION = "SC_VIEWPLAYERBUCKETTRANSACTION";
        /// <summary>
        /// The hundred
        /// </summary>
        private const int HUNDRED = 100;
        /// <summary>
        /// The format string
        /// </summary>
        private const string FORMAT_STRING = "{0}";
        /// <summary>
        /// The double zero
        /// </summary>
        private const string DOUBLE_ZERO = "0.00";
        /// <summary>
        /// The format string c
        /// </summary>
        private const string FORMAT_STRING_C = "{0:C}";
        /// <summary>
        /// The format string n
        /// </summary>
        private const string FORMAT_STRING_N = "{0:n0}";
        /// <summary>
        /// The zero
        /// </summary>
        private const string ZERO = "0";
        /// <summary>
        /// The dollar zero
        /// </summary>
        private const string DOLLAR_ZERO = "$0";
        /// <summary>
        /// The result
        /// </summary>
        private const string RESULT = "RESULT";
        /// <summary>
        /// The one
        /// </summary>
        private const int ONE = 1;
        /// <summary>
        /// The zero int
        /// </summary>
        private const int ZERO_INT = 0;
        /// <summary>
        /// The view player dashboard stackpanel
        /// </summary>
        private const string VIEW_PLAYER_DASHBOARD_STACKPANEL = "ViewPlayerDashboardStackPanel";
        /// <summary>
        /// The full name
        /// </summary>
        private const string FULL_NAME = "FullName";
        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";
        /// <summary>
        /// The loyaltylite
        /// </summary>
        private const string LOYALTYLITE = "LoyaltyLite";
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        /// <summary>
        /// The user authentication string
        /// </summary>
        private const string USER_AUTHENTICATION_STRING = "User Authentication Starting.";
        /// <summary>
        /// The usernamereq
        /// </summary>
        private const string USERNAMEREQ = "UserNameRq";
        /// <summary>
        /// The user name not provided
        /// </summary>
        private const string USER_NAME_NOT_PROVIDED = "User Name not provided for authentication.";
        /// <summary>
        /// The passwordrq
        /// </summary>
        private const string PASSWORDRQ = "PasswordRq";
        /// <summary>
        /// The password not provided
        /// </summary>
        private const string PASSWORD_NOT_PROVIDED = "Password not provided for authentication.";
        /// <summary>
        /// The domainrq
        /// </summary>
        private const string DOMAINRQ = "DomainRq";
        /// <summary>
        /// The domain name not provided
        /// </summary>
        private const string DOMAIN_NAME_NOT_PROVIDED = "Domain name not provided for authentication.";
        /// <summary>
        /// The authentication function invoke started
        /// </summary>
        private const string AUTHENTICATION_FUNCTION_INVOKE_STARTED = "Authentication function invoke started.";
        /// <summary>
        /// The sc viewdiscreet
        /// </summary>
        private const string SC_VIEWDISCREET = "SC_VIEWDISCREET";
        /// <summary>
        /// The sc viewtodaystierpoints
        /// </summary>
        private const string SC_VIEWTODAYSTIERPOINTS = "SC_VIEWTODAYSTIERPOINTS";
        /// <summary>
        /// The sc viewtodayscomp
        /// </summary>
        private const string SC_VIEWTODAYSCOMP = "SC_VIEWTODAYSCOMP";
        /// <summary>
        /// The sc viewcomments
        /// </summary>
        private const string SC_VIEWCOMMENTS = "SC_VIEWCOMMENTS";
        /// <summary>
        /// The sc manageplayerinterest
        /// </summary>
        private const string SC_MANAGEPLAYERINTEREST = "SC_MANAGEPLAYERINTEREST";
        /// <summary>
        /// The sc viewpointstonextachiever
        /// </summary>
        private const string SC_VIEWPOINTSTONEXTACHIEVER = "SC_VIEWPOINTSTONEXTACHIEVER";
        /// <summary>
        /// The sc showbucketawards
        /// </summary>
        private const string SC_SHOWBUCKETAWARDS = "SC_SHOWBUCKETAWARDS";
        /// <summary>
        /// The sc viewrunningbalances
        /// </summary>
        private const string SC_VIEWRUNNINGBALANCES = "SC_VIEWRUNNINGBALANCES";
        /// <summary>
        /// The sc cashbackearningshist
        /// </summary>
        private const string SC_CASHBACKEARNINGSHIST = "SC_CASHBACKEARNINGSHIST";
        private const string SC_VIEWPLAYERBUCKETEARNING = "SC_VIEWPLAYERBUCKETEARNING";
        /// <summary>
        /// The sc issuecomp
        /// </summary>
        private const string SC_ISSUECOMP = "SC_ISSUECOMP";
        /// <summary>
        /// The sc viewplayeroptin
        /// </summary>
        private const string SC_VIEWPLAYEROPTIN = "SC_VIEWPLAYEROPTIN";

        /// <summary>
        /// The sc linkplayer
        /// </summary>
        private const string SC_LINKPLAYER = "SC_LINKPLAYER";
        /// <summary>
        /// The sc archiveplayer
        /// </summary>
        private const string SC_ARCHIVEPLAYER = "SC_ARCHIVEPLAYER";
        /// <summary>
        /// The sc donotarchive
        /// </summary>
        private const string SC_DONOTARCHIVE = "SC_DONOTARCHIVE";
        /// <summary>
        /// The sc playerhistory
        /// </summary>
        private const string SC_PLAYERHISTORY = "SC_PLAYERHISTORY";
        /// <summary>
        /// The sc playerinformationsync
        /// </summary>
        private const string SC_PLAYERINFORMATIONSYNC = "SC_PLAYERINFORMATIONSYNC";
        private const string SC_BALANCEEXPIRATIONEXCEPTION = "SC_BALANCEEXPIRATIONFLAG";
        /// <summary>
        /// The sc pushplayerenrollment
        /// </summary>
        private const string SC_PUSHPLAYERENROLLMENT = "SC_PUSHPLAYERENROLLMENT";
        /// <summary>
        /// The sc redeemchoicecredits
        /// </summary>
        private const string SC_REDEEMCHOICECREDITS = "SC_REDEEMCHOICECREDITS";
        /// <summary>
        /// The sc unlinkplayer
        /// </summary>
        private const string SC_UNLINKPLAYER = "SC_UNLINKPLAYER";

        /// <summary>
        /// The sc viewcomptransactions
        /// </summary>
        private const string SC_VIEWCOMPTRANSACTIONS = "SC_VIEWCOMPTRANSACTIONS";
        /// <summary>
        /// The sc viewcompearningshist
        /// </summary>
        private const string SC_VIEWCOMPEARNINGSHIST = "SC_VIEWCOMPEARNINGSHIST";
        /// <summary>
        /// The sc viewdiscretionarycomptab
        /// </summary>
        private const string SC_VIEWDISCRETIONARYCOMPTAB = "SC_VIEWDISCRETIONARYCOMPTAB";
        /// <summary>
        /// The sc viewcomptransactionshist
        /// </summary>
        private const string SC_VIEWCOMPTRANSACTIONSHIST = "SC_VIEWCOMPTRANSACTIONSHIST";
        /// <summary>
        /// The sc viewplayeroffers
        /// </summary>
        private const string SC_VIEWPLAYEROFFERS = "SC_VIEWPLAYEROFFERS";
        /// <summary>
        /// The sc viewplayerstatushistory
        /// </summary>
        private const string SC_VIEWPLAYERSTATUSHISTORY = "SC_VIEWPLAYERSTATUSHISTORY";
        /// <summary>
        /// The sc viewpromotion
        /// </summary>
        private const string SC_VIEWPROMOTION = "SC_VIEWPROMOTION";
        /// <summary>
        /// The sc viewstatuspointearnings
        /// </summary>
        private const string SC_VIEWSTATUSPOINTEARNINGS = "SC_VIEWSTATUSPOINTEARNINGS";
        /// <summary>
        /// The sc viewgiftpoint
        /// </summary>
        private const string SC_VIEWGIFTPOINT = "SC_VIEWGIFTPOINT";
        /// <summary>
        /// The sc adjustplayerstatus
        /// </summary>
        private const string SC_ADJUSTPLAYERSTATUS = "SC_ADJUSTPLAYERSTATUS";
        /// <summary>
        /// The sc adjustchoicecredits
        /// </summary>
        private const string SC_ADJUSTCHOICECREDITS = "SC_ADJUSTCHOICECREDITS";

        /// <summary>
        /// The sc theoreticalearnings
        /// </summary>
        private const string SC_THEORETICALEARNINGS = "SC_THEORETICALEARNINGS";
        /// <summary>
        /// The sc viewpendingearn
        /// </summary>
        private const string SC_VIEWPENDINGEARN = "SC_VIEWPENDINGEARN";
        /// <summary>
        /// The sc viewcontactinformation
        /// </summary>
        private const string SC_VIEWCONTACTINFORMATION = "SC_VIEWCONTACTINFORMATION";
        /// <summary>
        /// The sc viewoverflowratings
        /// </summary>
        private const string SC_VIEWOVERFLOWRATINGS = "SC_VIEWOVERFLOWRATINGS";
        /// <summary>
        /// The sc viewawardstab
        /// </summary>
        private const string SC_VIEWAWARDSTAB = "SC_VIEWAWARDSTAB";
        /// <summary>
        /// The sc reprintcard
        /// </summary>
        private const string SC_REPRINTCARD = "SC_REPRINTCARD";
        /// <summary>
        /// The sc reissuecard
        /// </summary>
        private const string SC_REISSUECARD = "SC_REISSUECARD";
        /// <summary>
        /// The sc manageguestpreferences
        /// </summary>
        private const string SC_MANAGEGUESTPREFERENCES = "SC_MANAGEGUESTPREFERENCES";
        /// <summary>
        /// The sc editstandardaccount
        /// </summary>
        private const string SC_EDITSTANDARDACCOUNT = "SC_EDITSTANDARDACCOUNT";
        /// <summary>
        /// The sc editcreditaccount
        /// </summary>
        private const string SC_EDITCREDITACCOUNT = "SC_EDITCREDITACCOUNT";
        /// <summary>
        /// The sc eventblockview
        /// </summary>
        private const string SC_EVENTBLOCKVIEW = "SC_EVENTBLOCKVIEW";
        /// <summary>
        /// The sc eventblockedit
        /// </summary>
        private const string SC_EVENTBLOCKEDIT = "SC_EVENTBLOCKEDIT";
        /// <summary>
        /// The sc enrollstandardaccount
        /// </summary>
        private const string SC_ENROLLSTANDARDACCOUNT = "SC_ENROLLSTANDARDACCOUNT";
        /// <summary>
        /// The sc enrollcreditaccount
        /// </summary>
        private const string SC_ENROLLCREDITACCOUNT = "SC_ENROLLCREDITACCOUNT";
        /// <summary>
        /// The sc viewusertransactionlog
        /// </summary>
        private const string SC_VIEWUSERTRANSACTIONLOG = "SC_VIEWUSERTRANSACTIONLOG";
        /// <summary>
        /// The sc viewplayertransactionlog
        /// </summary>
        private const string SC_VIEWPLAYERTRANSACTIONLOG = "SC_VIEWPLAYERTRANSACTIONLOG";
        /// <summary>
        /// The SC View Configurable exclusion player
        /// </summary>
        private const string SC_VIEWCONFIGUREDEXCLUSIONPLAYER = "SC_VIEWCONFIGUREDEXCLUSIONPLAYER";
        private const string SC_ADJUSTBUCKETBALANCE = "SC_ADJUSTBUCKETBALANCE";



        /// <summary>
        /// The authentication invoke complete
        /// </summary>
        private const string AUTHENTICATION_INVOKE_COMPLETE = "Authentication function invoke complete.";
        /// <summary>
        /// The no
        /// </summary>
        private const string NO = "No";
        /// <summary>
        /// The yes
        /// </summary>
        private const string YES = "Yes";
        /// <summary>
        /// The password will expire in
        /// </summary>
        private const string THE_PASSWORD_WILL_EXPIRE_IN = "The password will expire in ";
        /// <summary>
        /// The do you want to change
        /// </summary>
        private const string DO_YOU_WANT_TO_CHANGE = " days. Do you want to change?";
        /// <summary>
        /// The password expired contact it
        /// </summary>
        private const string PASSWORD_EXPIRED_CONTACT_IT = "The password has expired. Please contact to IT.";
        /// <summary>
        /// The password has expired
        /// </summary>
        private const string PASSWORD_HAS_EXPIRED = "password has expired.";
        /// <summary>
        /// The loginfail
        /// </summary>
        private const string LOGINFAIL = "LoginFail";
        /// <summary>
        /// The user authentication unsuccessful
        /// </summary>
        private const string USER_AUTHENTICATION_UNSUCCESSFUL = "User Authentication Unsuccessful";
        /// <summary>
        /// The error in submitbutton click
        /// </summary>
        private const string ERROR_IN_SUBMITBUTTON_CLICK = "Error in SubmitButton_Click function in UctlHome.xaml: ";
        /// <summary>
        /// The editenrollplayer
        /// </summary>
        private const string EDITENROLLPLAYER = "EDITENROLLPLAYER";
        /// <summary>
        /// The managecontactinformation
        /// </summary>
        private const string MANAGECONTACTINFORMATION = "MANAGECONTACTINFORMATION";
        /// <summary>
        /// The loyaltylite dashboard
        /// </summary>
        private const string LOYALTYLITE_DASHBOARD = "LoyaltyLite_Dashbord";
        /// <summary>
        /// The inactive
        /// </summary>
        private const string INACTIVE = "Inactive";
        /// <summary>
        /// The active
        /// </summary>
        private const string ACTIVE = "Active";
        /// <summary>
        /// The loyaltylite editdappedplayer
        /// </summary>
        private const string LOYALTYLITE_EDITDAPPEDPLAYER = "LoyaltyLite_EditDappedPlayer";
        private const string KioskManagerURL = "KioskManagerURL";
        private const string KioskUsername = "Username";
        private const string KioskPassword = "Password";
        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        private const string PlayerLookupURL = "PlayerLookupURL";
        private const string FORMAT_STRING_CZERO = "{0:c0}";
        private const string DAP_PROP_OVERRIDE = "DAPPROPOVERRIDE";
        private const string DAP_OVERRIDE = "SC_DAPOVERRIDE";
        private const string EVENT_MANAGEMENT = "Event Management";
        private const string TICKET_PICK_UP = "TICKETPICKUP";
        private const string BUCKET_BALANCE_POPUP = "VIEWBUCKETBALANCEPOPUP";
        /// <summary>
        /// The sc viewpromotion
        /// </summary>
        private const string SC_VIEWHOTELRESERVATION = "SC_VIEWHOTELRESERVATION";
        /// <summary>
        /// The sc addpin
        /// </summary>
        private const string SC_ADDPIN = "SC_PINADD";
        /// <summary>
        /// The sc resetpin
        /// </summary>
        private const string SC_RESETPIN = "SC_PINRESET";
        private const string Merge_Error_Flag_Message = "Errors were encountered during the Merge/Unmerge, which can be seen in User Transaction/Player Transaction Log.\nYou can retry failed steps from UniMerge Application.";
        /// <summary>
        /// The tierpoint retain column
        /// </summary>
        private const string TIERPOINTRETAIN_COLUMN = "Need to Retain Tier";
        /// <summary>
        /// The view kiosk promotion permission
        /// </summary>
        private const string SC_VIEWPLAYERGROUPSTAB = "SC_VIEWPLAYERGROUPSTAB";
        /// <summary>
        /// MobileAccount flag
        /// </summary>
        private const string MobileAccount = "MobileAccount";
        private const string TransactionArchivingFlag = "Transaction Archiving";

        #endregion



        #region Variable/Property Declaration       
        /// <summary>
        /// The client manager
        /// </summary>
        private ClientManager _clientManager;

        /// <summary>
        /// Gets or sets the client manager.
        /// </summary>
        /// <value>
        /// The client manager.
        /// </value>
        public ClientManager ClientManager
        {
            get { return _clientManager; }
            set { _clientManager = value; }
        }
        #endregion

        /// <summary>
        /// The page timer
        /// </summary>
        System.Timers.Timer PageTimer = null;
        /// <summary>
        /// The host connect timer
        /// </summary>
        System.Timers.Timer HostConnectTimer = null;
        /// <summary>
        /// The page loading
        /// </summary>
        System.Timers.Timer PageLoading = null;
        /// <summary>
        /// The object functions
        /// </summary>
        List<ADGroupFunctions> objFunctions = new List<ADGroupFunctions>();
        /// <summary>
        /// The object assigned properties
        /// </summary>
        List<propertyIdDet> objAssignedProperties = new List<propertyIdDet>();
        /// <summary>
        /// The stack array
        /// </summary>
        StackPanel[] stackArray = new StackPanel[32];
        /// <summary>
        /// The lock host timer
        /// </summary>
        bool lockHostTimer = false;
        /// <summary>
        /// The string menu status
        /// </summary>
        string StrMenuStatus = "";
        /// <summary>
        /// The asynchronous handler
        /// </summary>
        static EventWaitHandle AsyncHandler = new EventWaitHandle(false, EventResetMode.ManualReset);
        /// <summary>
        /// The lock screen scrap
        /// </summary>
        bool LockScreenScrap = false;
        /// <summary>
        /// The objprop
        /// </summary>
        propertyIdDet objprop;
        /// <summary>
        /// The LST override type information
        /// </summary>
        List<OverrideTypeInfo> lstOverrideTypeInfo = new List<OverrideTypeInfo>();
        //int CompletedCount = 0;
        #region Delegate Declaration
        /// <summary>
        /// Delegate authenticateUserdel
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="objprop">The objprop.</param>
        /// <param name="objFunctions">The object functions.</param>
        /// <param name="objAssignedProperties">The object assigned properties.</param>
        /// <param name="pwdExpNotifyPeriods">The password exp notify periods.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public delegate bool authenticateUserdel(string userName, string password, string domainName, out propertyIdDet objprop, out List<ADGroupFunctions> objFunctions, out List<propertyIdDet> objAssignedProperties, out long pwdExpNotifyPeriods, out bool isRestrictTransaction);

        /// <summary>
        /// Delegate showdel
        /// </summary>
        delegate void showdel();


        #endregion
        /// <summary>
        /// The object pageinfo
        /// </summary>
        List<PageInfo> objPageinfo = null;

        /// <summary>
        /// The is credit
        /// </summary>
        bool IsCredit = false;
        /// <summary>
        /// The is limited
        /// </summary>
        bool IsLimited = false;

        /// <summary>
        /// The host name
        /// </summary>
        string HostName = string.Empty;
        private PlayerEnrollmentInfo objEnrollmentInfo;
        string MenuName = string.Empty;
        /// <summary>
        /// The format zero n
        /// </summary>
        private const string FORMAT_ZERO_N = "{0:N0}";
        private const string SUCCESSFUL = "Successful";
        LoyaltyConfiguration _kioskManager;

        private List<PlayerGroupParticipationFlags> _participationFlags = new List<PlayerGroupParticipationFlags>();

        private List<BucketBalanceExpiration> _bucketbalanceExpiration = new List<BucketBalanceExpiration>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UctlHome"/> class.
        /// </summary>
        public UctlHome()
        {
            InitializeComponent();
            _clientManager = new ClientManager();
            lstOverrideTypeInfo = _clientManager.getOverrideTypes();
            HostName = Dns.GetHostName();
            IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();
            App.InnerGrid = ModalPopUpHolderInner;
            GetKioskManagerConfig();
        }

        private void GetKioskManagerConfig()
        {
            List<LoyaltyConfiguration> KioskManagers = _clientManager.SearchConfiguration(new LoyaltyConfiguration() { Code = KioskManagerURL });
            _kioskManager = KioskManagers.Find(b => b.Code == KioskManagerURL);
        }

        /// <summary>
        /// USER CONTROL LOADING
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {//LOADS DATA TO THE COMBOBOXES
            try
            {

                ProductVersionLabel.Content = "OASIS LOYALTY LITE " + System.Configuration.ConfigurationManager.AppSettings["ProductVersion"].ToString();
                TierInfo objTier = new TierInfo();
                ClientManager.InsertCompleted += new EventHandler(clientManager_InsertCompleted);
                ClientManager.Confirm += new EventHandler(clientManager_Confirm);
                ClientManager.PixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;

                PlayerHistoryStackPanel.IsEnabled = false;
                PlayerActionsStackPanel.IsEnabled = false;
                ViewPlayerDashboardStackPanel.IsEnabled = false;
                SearchPlayerStackPanel.IsEnabled = false;
                DockableControl.ApplicationMode = App.ApplicationMode;
                ClientManager.IsAppLocked = DockableControl.IsAppLocked;
                UpdateBucketText();

                BrushConverter bc = new BrushConverter();
                ModalPopUpHolderInnerTitle.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                LoginTitle.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                LoadingTitle.Background = (Brush)bc.ConvertFrom(App.ColorTheme);

                try
                {
                    string details = "";
                    string filePath = Assembly.GetExecutingAssembly().Location.Replace("ATI.Loyalty.Lite.Client.exe", "userdetails.txt");

                    if (File.Exists(filePath))
                    {
                        using (TextReader tr = new StreamReader(filePath))
                        {
                            details = tr.ReadLine();
                        }
                    }
                    else
                    {
                        File.Create(filePath);
                    }
                    DomainComboBox.ItemsSource = App.DomainInfoList;
                    DomainComboBox.DisplayMemberPath = "DomainName";
                    DomainComboBox.SelectedValuePath = "DomainId";
                    // string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));

                    if (details != null)
                    {
                        string[] split = details.Split(new Char[] { ',' });
                        DomainComboBox.Text = split[1].Trim().ToString();
                        UserIDTextBox.Text = split[0].Trim().ToString();
                    }

                    SaveDomainNameCheckbox.IsChecked = true;
                    ClientManager.logEvent(LogLevel.INFO, "User Details  extraction from cookie successful");
                }
                catch (Exception ex)
                {
                    DomainComboBox.SelectedIndex = -1;
                    ClientManager.logEvent(LogLevel.INFO, "User Details Not available in cookie. -->" + ex.ToString());
                }

                DominantPropertyComboBox.DisplayMemberPath = "PropertyName";
                DominantPropertyComboBox.SelectedValuePath = "CropProp";
                TierComboBox.DisplayMemberPath = "TierName";
                TierComboBox.SelectedValuePath = "TierId";
                StateComboBox.DisplayMemberPath = "StateCode";
                StateComboBox.SelectedValuePath = "StateCodeID";
                BindInHouse();
                PatronMatchxamGrid.ItemsSource = null;
                generateStackPanelList();
                PatronMatchxamGrid.RowHover = RowHoverType.Row;

                ClientManager.logEvent(LogLevel.INFO, "UctlHome loaded.");

                ConfirmBox.YesButton.Style = null;
                ConfirmBox.CancelButton.Style = null;
                ConfirmBox.YesButton.Foreground = Brushes.White;
                ConfirmBox.YesButton.Width = 50;
                ConfirmBox.YesButton.Background = Brushes.Black;
                ConfirmBox.CancelButton.Foreground = Brushes.White;
                ConfirmBox.CancelButton.Width = 50;
                ConfirmBox.CancelButton.Background = Brushes.Black;

                Messenger.OnCardSwiped += OnCardSwiped;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UctlHome loaded: " + ex.ToString());
            }
        }

        private void BindInHouse()
        {
            InHouseComboBox.Items.Insert(0, "Yes");
            InHouseComboBox.Items.Insert(1, "No");
        }

        /// <summary>
        /// Called when [card swiped].
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        private void OnCardSwiped(string universalPlayerId)
        {
            App.UniversalPlayerId = universalPlayerId;
            if (App.CardSwipeMode == EVENT_MANAGEMENT)
            {
                Show_UserControl(UIHelper.EventTicketPickUp);
            }
            else
            {
                PlayerIDTextBox.Text = universalPlayerId;
                PlayerSearchButton_Click(null, null);
            }
            App.CardSwipeMode = string.Empty;
        }

        /// <summary>
        /// Updates the bucket text.
        /// </summary>
        private void UpdateBucketText()
        {
            try
            {
                ViewCompTransactionsHistTextBlock.Text = string.Format("{0} Transactions", App.DisplayComp.BucketName);

                ViewStatuspointEarningsTextBlock.Text = string.Format("{0} Earnings", App.TierPointBucketViewInfo.DisplayName);
                //ViewGiftpointEarningsTextBlock.Text = string.Format("{0} Earnings", App.DisplayGiftPoints.BucketName);

                PlayerSearchTierLabel.Content = App.TierDisplayName;
                DashBoardNextTierLabel.Content = string.Format("Points to Next {0}:", App.TierDisplayName);
                AdjustPlayerStatusTextBlock.Text = string.Format("Adjust Player {0}", App.TierDisplayName);
                ViewPlayerStatusHistoryTextBlock.Text = string.Format("{0} History", App.TierDisplayName);

                ViewPromoTransactionsTextBlock.Text = String.Format($"{App.PromoBucketViewInfo.DisplayName} Transactions");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UpdateBucketText: " + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the InsertCompleted event of the clientManager control.
        /// </summary> 
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        void clientManager_InsertCompleted(object sender, EventArgs e)
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                    LoadIdVerificationPopup(playerId);
                    LoadExpiredIDPopup(ClientManager.objPlayerSearch);
                    LoadCommentPopup(ClientManager.objPlayerSearch, false);
                    DashBoardLoading(ClientManager.objPlayerSearch);
                    ClientManager.logEvent(LogLevel.INFO, "Player Details in Dashboard updated.");
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome clientManager_InsertCompleted -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Confirm event of the clientManager control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        void clientManager_Confirm(object sender, EventArgs e)
        {
            try
            {
                gridMenu.IsEnabled = ClientManager.ConfirmStatus;
                ClientManager.logEvent(LogLevel.INFO, "Main Menu enabled status changed to " + ClientManager.ConfirmStatus + ".");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome clientManager_Confirm -->" + ex.ToString());
            }
        }

        //private void LoadComplete(IAsyncResult result)
        //{
        //    CompletedCount++;
        //    if (CompletedCount >= 4)
        //        AsyncHandler.Set();
        //}

        /// <summary>
        /// LOGGING IN
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, USER_AUTHENTICATION_STRING);
                objprop = new propertyIdDet();
                objFunctions = null;
                objprop = null;
                objAssignedProperties = null;
                string user_name = UserIDTextBox.Text.Trim();
                LogedInUser = UserIDTextBox.Text.Trim();
                string password = PasswordTextBox.Password.Trim();
                //VALIDATIONS
                if (user_name.Equals(String.Empty))
                {
                    App.getMessage(USERNAMEREQ);
                    UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, USER_NAME_NOT_PROVIDED);
                    return;
                }

                App.UserName = user_name;

                if (password.Equals(String.Empty))
                {
                    App.getMessage(PASSWORDRQ);
                    UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, PASSWORD_NOT_PROVIDED);
                    return;
                }

                if (DomainComboBox.SelectedIndex == -1)
                {
                    App.getMessage(DOMAINRQ);
                    UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, DOMAIN_NAME_NOT_PROVIDED);
                    return;
                }

                App.DomainName = DomainComboBox.Text;

                long pwdExpNotifyPeriods = 0;
                bool isRestrictTransaction;
                authenticateUserdel objauthenticateUserdel = new authenticateUserdel(_clientManager.authenticateUser);
                IAsyncResult AsyncAuthenticateResult = objauthenticateUserdel.BeginInvoke(user_name, password, DomainComboBox.Text, out objprop, out objFunctions, out objAssignedProperties, out pwdExpNotifyPeriods, out isRestrictTransaction, null, null);
                ClientManager.logEvent(LogLevel.INFO, AUTHENTICATION_FUNCTION_INVOKE_STARTED);
                //AsyncHandler.WaitOne();

                bool b = objauthenticateUserdel.EndInvoke(out objprop, out objFunctions, out objAssignedProperties, out pwdExpNotifyPeriods, out isRestrictTransaction, AsyncAuthenticateResult);
                App.IsRestrictTransaction = isRestrictTransaction;
                if (objFunctions != null)
                {
                    // TODO: Create global to store SC_ViewDiscreet
                    ADGroupFunctions function = objFunctions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWDISCREET);
                    ClientManager.ViewDiscreetPlayerEnabled = function != null;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWTODAYSTIERPOINTS);
                    DashboardTierPointsLabel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                    DashboardTierPointsValue.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWCOMMENTS);
                    ViewCommentStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_MANAGEPLAYERINTEREST);
                    ManagePlayerInterestStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPOINTSTONEXTACHIEVER);
                    //PointsToNextAchieverPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_SHOWBUCKETAWARDS);
                    //CompBucketAwardBalancePanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                    //CashbackPointBucketAwardBalancePanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWRUNNINGBALANCES);
                    ViewPlayerRunningBalancesHistStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYERBUCKETEARNING);
                    CashbackEarningsHistStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ISSUECOMP);
                    IssueCompStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYEROPTIN);
                    OptInStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;


                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_LINKPLAYER);
                    LinkPlayerStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().IsIn(SC_ARCHIVEPLAYER , SC_DONOTARCHIVE));
                    ArchivePlayerStatusStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_PLAYERHISTORY);
                    PlayerHistoryStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_PLAYERINFORMATIONSYNC);
                    PlayerInformationSyncStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_BALANCEEXPIRATIONEXCEPTION);
                    BalanceExpirationExceptionStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_PUSHPLAYERENROLLMENT);
                    PushPlayerEnrollmentStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_UNLINKPLAYER);
                    UnlinkPlayerStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWDISCRETIONARYCOMPTAB);
                    ViewDiscretionaryCompTabStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;


                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYEROFFERS);
                    ViewPlayerOffersStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYERSTATUSHISTORY);
                    ViewPlayerStatusHistoryStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPROMOTION);
                    ViewPromotionStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWSTATUSPOINTEARNINGS);
                    ViewStatuspointEarningsStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;


                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ADJUSTPLAYERSTATUS);
                    AdjustPlayerStatusStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPENDINGEARN);
                    ViewPendingEarningsStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWCONTACTINFORMATION);
                    ManageContactInformationStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWOVERFLOWRATINGS);
                    ViewManageOverflowEarningsStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWAWARDSTAB);
                    ViewBucketAwardsStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYERBUCKETTRANSACTION);
                    ViewPointTransactionsStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEW_PROMO_TRANSACTION_PERMISSION);
                    ViewPromoTransactionsStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEW_PROMO_BALANCES);
                    DashboardPromoBucketAwardsPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEW_PROMO_BALANCES);
                    DashboardPromoBucketPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_REPRINTCARD);
                    ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_REISSUECARD);
                    PrintCardStackPanel.Visibility = (function != null || function1 != null) ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_MANAGEGUESTPREFERENCES);
                    ManageGuestPreferencesStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_EDITSTANDARDACCOUNT || a.ADGroupFunctionDesc.ToUpper() == SC_EDITCREDITACCOUNT);
                    EditEnrollPlayerStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_EVENTBLOCKVIEW);
                    EventBlockStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ENROLLSTANDARDACCOUNT || a.ADGroupFunctionDesc.ToUpper() == SC_ENROLLCREDITACCOUNT);
                    EnrollPlayerStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWUSERTRANSACTIONLOG);
                    ViewUserTransactionLogStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYERTRANSACTIONLOG);
                    PlayerTransactionLogStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ADJUSTBUCKETBALANCE);
                    AdjustBucketBalanceStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == VIEW_KIOSK_PROMOTIONS_PERMISSION);
                    ViewKioskPromotionsStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    TicketPickUpStackPanel.Visibility = Visibility.Visible;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_VIEWCONFIGUREDEXCLUSIONPLAYER");
                    ViewManagePlayerExclusionsStackPanel.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWPLAYERGROUPSTAB);
                    ViewPlayerGroupsStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                }
                ClientManager.logEvent(LogLevel.INFO, AUTHENTICATION_INVOKE_COMPLETE);

                //Load duplicate check criteria
                ClientManager.DuplicateEnrollmentCriteria = _clientManager.getDuplicateEnrollmentCriteria();

                if (b == true && !(SearchPlayerStackPanel.Visibility == Visibility.Collapsed && ViewPlayerDashboardStackPanel.Visibility == Visibility.Collapsed && PlayerActionsStackPanel.Visibility == Visibility.Collapsed && PlayerHistoryStackPanel.Visibility == Visibility.Collapsed))
                {
                    long configPwdExpNotifyPeriod = _clientManager.getPwdExpNotifyPeriod();

                    if (configPwdExpNotifyPeriod > 0)
                    {
                        ConfirmBox.CancelButton.Content = NO;
                        ConfirmBox.YesButton.Content = YES;

                        if ((pwdExpNotifyPeriods > 0) && (pwdExpNotifyPeriods <= configPwdExpNotifyPeriod))
                        {
                            ConfirmBox.Visibility = Visibility.Visible;
                            ConfirmBox.UpdateMessageTextBlock.Text = THE_PASSWORD_WILL_EXPIRE_IN + pwdExpNotifyPeriods + DO_YOU_WANT_TO_CHANGE;
                        }
                        else if (pwdExpNotifyPeriods == configPwdExpNotifyPeriod || pwdExpNotifyPeriods > configPwdExpNotifyPeriod)
                        {
                            IsSuccess(objprop);
                        }
                        else if (pwdExpNotifyPeriods <= 0)
                        {
                            ClientManager.Message = PASSWORD_EXPIRED_CONTACT_IT;
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            PasswordTextBox.Clear();
                            ClientManager.logEvent(LogLevel.WARN, PASSWORD_HAS_EXPIRED);
                            _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, FAILED, ClientManager.PropertyID, IpAddress);
                        }
                        else
                            IsSuccess(objprop);
                    }

                    else
                    {
                        IsSuccess(objprop);
                    }

                }
                else
                {
                    App.getMessage(LOGINFAIL);
                    UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                    PasswordTextBox.Clear();
                    ClientManager.logEvent(LogLevel.WARN, USER_AUTHENTICATION_UNSUCCESSFUL);
                    _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, FAILED, ClientManager.PropertyID, IpAddress);
                }
            }
            catch (Exception ex)
            {
                App.getMessage(LOGINFAIL);
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ClientManager.logEvent(LogLevel.ERROR, ERROR_IN_SUBMITBUTTON_CLICK + ex.ToString());
                _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, FAILED, ClientManager.PropertyID, IpAddress);
            }
        }

        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            ClientManager.ConfirmStatus = false;
            ClientManager.IsConfirm = false;
            Show_UserControl(UIHelper.ChangePasswordPopup);
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs" /> instance containing the event data.</param>
        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Hidden)
                {
                    if (ClientManager.IsConfirm && ClientManager.ConfirmStatus)
                        IsSuccess(objprop);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers ConfirmBox_IsVisibleChanged -->" + ex.ToString());
            }

        }

        /// <summary>
        /// Determines whether the specified objprop is success.
        /// </summary>
        /// <param name="objprop">The objprop.</param>
        private void IsSuccess(propertyIdDet objprop)
        {
            ClientManager.logEvent(LogLevel.INFO, "Authentication Successful.");
            DockableControl.IsLoggedIn = true;

            this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
            {
                getConnectionHost objgetConnectionHost = new getConnectionHost(ConnectHostFun);
                IAsyncResult AsyncgetConnectionHost = objgetConnectionHost.BeginInvoke(null, null);
            }));

            Uri cookieUriUser = new Uri(Assembly.GetExecutingAssembly().Location + @"\user");
            ClientManager.logEvent(LogLevel.INFO, "New Cookie Created.");

            if (SaveDomainNameCheckbox.IsChecked == true)
            {
                SaveDomainNameCheckbox.IsChecked = false;
                Application.SetCookie(cookieUriUser, UserIDTextBox.Text + "," + DomainComboBox.Text);
                ClientManager.logEvent(LogLevel.INFO, "User ID and Domain name stored in the cookie.");
            }
            else
            {
                Application.SetCookie(cookieUriUser, UserIDTextBox.Text);
                ClientManager.logEvent(LogLevel.INFO, "User ID stored in the cookie.");
            }
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            LoginedUserNameLabel.Content = "LOGGED IN AS : " + split[0].Trim().ToUpper().ToString();
            LoginStackPanel.Visibility = Visibility.Collapsed;
            LogOutStackPanel.Visibility = Visibility.Visible;

            BrushConverter bc = new BrushConverter();
            SearchPlayerBorderStackPanel.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
            PlSearchImage.Visibility = Visibility.Visible;

            showChildMenu();
            if (SearchPlayerStackPanel.Visibility == Visibility.Visible)
            {
                SearchPlayerSubStackPanel.Visibility = Visibility.Visible;
                StrMenuStatus = "SearchPlayerStackPanel";
            }
            PlayerHistoryStackPanel.IsEnabled = true;
            PlayerActionsStackPanel.IsEnabled = true;
            ViewPlayerDashboardStackPanel.IsEnabled = true;
            SearchPlayerStackPanel.IsEnabled = true;
            UserIDTextBox.Clear();
            PasswordTextBox.Clear();
            DomainComboBox.SelectedIndex = -1;
            ClientManager.PropertyID = objprop == null ? 1 : objprop.PropertyID;
            var property = App.PropertyInfoList.SingleOrDefault(s => s.PropertyId == ClientManager.PropertyID);
            ClientManager.PropertyName = property == null ? string.Empty : property.CorpProp;
            string uriString = App.IsRestrictTransaction ? @"/Images/redbadge.png" : @"/Images/greenbadge.png";
            UserVerificationBadge.Source = new BitmapImage(new Uri(uriString, UriKind.Relative));
            UserVerificationBadge.ToolTip = objprop?.PropertyName;
            DominantPropertyComboBox.ItemsSource = App.PropertyInfoList;
            App.AssignedProperty = new List<propertyIdDet>(objAssignedProperties);

            string propertyIDs = string.Empty;
            foreach (var item in App.AssignedProperty)
            {
                if (string.IsNullOrWhiteSpace(propertyIDs))
                {
                    propertyIDs = item.PropertyID.ToString();
                }
                else
                {
                    propertyIDs = propertyIDs + " ," + Convert.ToString(item.PropertyID);
                }
            }

            App.AssignedPropertyIDs = propertyIDs;

            TierComboBox.ItemsSource = App.TierInfoList;
            StateComboBox.ItemsSource = App.StateDetailsList;

            DominantPropertyComboBox.DisplayMemberPath = "PropertyName";
            DominantPropertyComboBox.SelectedValuePath = "PropertyId";
            TierComboBox.DisplayMemberPath = "TierName";
            TierComboBox.SelectedValuePath = "TierId";
            StateComboBox.DisplayMemberPath = "StateCode";
            StateComboBox.SelectedValuePath = "StateCodeID";

            _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, SUCCESSFUL, ClientManager.PropertyID, IpAddress);
            if (SearchPlayerStackPanel.Visibility == Visibility.Collapsed && ViewPlayerDashboardStackPanel.Visibility == Visibility.Collapsed && PlayerActionsStackPanel.Visibility == Visibility.Collapsed && PlayerHistoryStackPanel.Visibility == Visibility.Collapsed)
            {
                App.getMessage("GroupIdInv");
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ClientManager.logEvent(LogLevel.WARN, "Authentication successful, but ADGroup not found.");
            }

            ClientManager.ResetCache();
        }

        /// <summary>
        /// Shows this instance.
        /// </summary>
        private void show()
        {
            try
            {
                App.getMessage("PlzWait");
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                    {
                        MessageTextBlock.Text = ClientManager.Message;
                        ModalPopUpHolderInner.Visibility = Visibility.Hidden;
                        LoadingPanel.Visibility = Visibility.Visible;
                    }));
                if (!App.PageLoading)
                {
                    PageLoading = new System.Timers.Timer(500);
                    PageLoading.Elapsed += new ElapsedEventHandler(PageLoading_Elapsed);
                    PageLoading.Enabled = true;
                    PageLoading.Start();
                    App.PageLoading = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome show :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Elapsed event of the PageLoading control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs" /> instance containing the event data.</param>
        void PageLoading_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (!App.PageLoading)
                waitcompleted();
        }

        /// <summary>
        /// Waitcompleteds this instance.
        /// </summary>
        private void waitcompleted()
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                   {
                       LoadingPanel.Visibility = Visibility.Hidden;
                       ModalPopUpHolderInner.Visibility = Visibility.Visible;
                   }));
                PageLoading.Stop();
                PageLoading.Elapsed -= new ElapsedEventHandler(PageLoading_Elapsed);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome waitcompleted :: " + ex.ToString());
            }
        }

        /// <summary>
        /// Connects the host fun.
        /// </summary>
        private void ConnectHostFun()
        {
            try
            {
                if (App.ModeOfOperation == OperationMode.ACSC)
                {
                    lockHostTimer = true;
                    ClientManager.ConnectHost();
                    ClientManager.logEvent(LogLevel.INFO, "Client Manager initialising screenscrapping.");
                    objPageinfo = ClientManager.getSreenDefinitions();
                    lockHostTimer = false;
                    SetTimers();
                }
                else
                {
                    var screenDef = _clientManager.getAllATIScreenDef();
                    foreach (ATIScreenDef item in screenDef)
                    {
                        ATIScreenScraper.GetInstance().AddNewMonitor(item.ProcessName, item.ClassName, item.WindowRoute, item.ParentWindowTitle, item.PlayerIDRegEx);
                    }
                    ATIScreenScraper.GetInstance().OnPlayerUpdate += new ATIScreenScraper.PlayerUpdateHandler(UctlHome_OnPlayerUpdate);
                    SetATITimer();
                }
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in initialising Client Manager screenscrapping.");
            }
        }

        /// <summary>
        /// Handles the OnPlayerUpdate event of the UctlHome control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PlayerUpdateEventArgs" /> instance containing the event data.</param>
        void UctlHome_OnPlayerUpdate(object sender, PlayerUpdateEventArgs e)
        {
            App.FieldValue = e.UniversePlayerID;
            int playerID = 0;
            if (int.TryParse(e.UniversePlayerID, out playerID))
            {
                ClientManager.logEvent(LogLevel.INFO, "ID Captured from ATI application:" + playerID);
                string universePlayerID = ClientManager.GetUniversePlayerID(playerID);
                ClientManager.logEvent(LogLevel.INFO, "UniverseID:" + universePlayerID);
                if (!string.IsNullOrWhiteSpace(universePlayerID))
                {
                    PlayerIDTextBox.Text = universePlayerID;
                    PlayerSearchButton_Click(new object(), new RoutedEventArgs());
                }
            }
        }

        /// <summary>
        /// Loads items to Stackpanel Array
        /// </summary>
        private void generateStackPanelList()
        {
            try
            {
                stackArray[0] = (StackPanel)AdjustChoiceCreditsStackPanel;
                //stackArray[1] = (StackPanel)AdjustHADollarsStackPanel;
                stackArray[2] = (StackPanel)AdjustPlayerStatusStackPanel;
                //stackArray[3] = (StackPanel)AdjustStatusPointsStackPanel;
                stackArray[4] = (StackPanel)UnlinkPlayerStackPanel;
                stackArray[5] = (StackPanel)LinkPlayerStackPanel;
                stackArray[6] = (StackPanel)ViewPlayerStatusHistoryStackPanel;
                //stackArray[7] = (StackPanel)ViewChoiceCreditEarningsStackPanel;
                stackArray[8] = (StackPanel)ViewStatuspointEarningsStackPanel;
                //stackArray[9] = (StackPanel)ViewChoiceCreditSpendHistStackPanel;
                stackArray[10] = (StackPanel)ViewPlayerDashboardStackPanel;
                stackArray[11] = (StackPanel)SearchPlayerStackPanel;
                //stackArray[12] = (StackPanel)RedeemChoiceCreditsStackPanel;
                //stackArray[13] = (StackPanel)ViewCompEarningsHistStackPanel;
                stackArray[14] = (StackPanel)ViewCompTransactionsHistStackPanel;
                stackArray[15] = (StackPanel)ViewPromotionStackPanel;
                stackArray[16] = (StackPanel)ViewPlayerOffersStackPanel;
                //stackArray[17] = (StackPanel)AdjustCashbackPointsStackPanel;
                // stackArray[18] = (StackPanel)CashbackEarningsHistStackPanel;
                stackArray[19] = (StackPanel)PushPlayerEnrollmentStackPanel;
                stackArray[20] = (StackPanel)IssueCompStackPanel;
                stackArray[21] = (StackPanel)ManagePlayerInterestStackPanel;
                stackArray[22] = (StackPanel)PlayerInformationSyncStackPanel;
                stackArray[23] = (StackPanel)AdjustGiftPointsStackPanel;
                stackArray[24] = (StackPanel)ViewGiftPointStackPanel;
                stackArray[25] = (StackPanel)ViewDiscretionaryCompTabStackPanel;
                stackArray[26] = (StackPanel)ManageGuestPreferencesStackPanel;
                stackArray[27] = (StackPanel)PrintCardStackPanel;
                stackArray[28] = (StackPanel)AdjustBucketBalanceStackPanel;
                //stackArray[29] = (StackPanel)ArchivePlayerStatusStackPanel;
                stackArray[30] = (StackPanel)ViewBucketBalancePopupStackPanel;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome generateStackPanelList -->" + ex.ToString());
            }

        }

        /// <summary>
        /// Clears the controls.
        /// </summary>
        private void ClearControls()
        {
            try
            {

                PlayerIDTextBox.Clear();
                CityTextBox.Clear();
                StateComboBox.SelectedIndex = -1;
                EarningFromDateEditor.Value = null;
                DominantPropertyComboBox.SelectedIndex = -1;
                InHouseComboBox.SelectedIndex = -1;
                TierComboBox.SelectedIndex = -1;
                EmailTextBox.Clear();
                PhoneTextBox.Clear();
                ArchivedAccountCheckBox.IsChecked = false;
                JumpedToLinkedAccountComboBox.SelectedIndex = -1;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                if (split.Length > 0)
                    UserIDTextBox.Text = split[0].Trim().ToString();
                if (split.Length > 1)
                    DomainComboBox.Text = split[1].Trim().ToString();

                ClientManager.logEvent(LogLevel.INFO, "Control values cleared in Search stack panel.");
            }
            catch (Exception ex)
            {
                DomainComboBox.SelectedIndex = -1;
                ClientManager.logEvent(LogLevel.INFO, "Control values cleared in Search stack panel. -->" + ex.ToString());
            }
        }

        /// <summary>
        /// LOG OUT
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            string filePath = "";
            try
            {
                App.FieldValue = String.Empty;
                LoginedUserNameLabel.Content = "";
                StopTimers();

                ClientManager.DisConnectHost();
                LoginStackPanel.Visibility = Visibility.Visible;
                LogOutStackPanel.Visibility = Visibility.Collapsed;
                StrMenuStatus = "";
                CollapseMenu();
                PlayerHistoryStackPanel.IsEnabled = false;
                PlayerActionsStackPanel.IsEnabled = false;
                ViewPlayerDashboardStackPanel.IsEnabled = false;
                SearchPlayerStackPanel.IsEnabled = false;
                EnrollPlayerStackPanel.Visibility = Visibility.Collapsed;
                ClearControls();
                PatronMatchPanel.Visibility = Visibility.Collapsed;
                _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, SUCCESSFUL, ClientManager.PropertyID, IpAddress, true);
                UIHelper.RemoveComponent(ModalPopUpHolderInner);
                ClientManager.objPlayerSearch = new PlayerSearch();
                ClientManager.logEvent(LogLevel.INFO, "User logged out.");
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                filePath = Assembly.GetExecutingAssembly().Location.Replace("ATI.Loyalty.Lite.Client.exe", "userdetails.txt");
                DockableControl.IsLoggedIn = false;

                LogedInUser = string.Empty;
                if (split.Count() > 1)
                {
                    if (split[0].ToString() != "" && split[1].ToString() != "")
                    {
                        using (StreamWriter sw = new StreamWriter(filePath))
                        {
                            sw.Write(split[0].ToString() + "," + split[1].ToString());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                try
                {
                    _clientManager.USP_UC_L_OverrideLog_LoginResult(LogedInUser, LOYALTYLITE, FAILED, ClientManager.PropertyID, IpAddress, true);
                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        sw.Write("");
                    }
                }
                catch (Exception)
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Write access to file: " + filePath + " not granted.");
                }
                ClientManager.logEvent(LogLevel.ERROR, "Error in LogOutButton_Click function in uctlHome. -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the MouseDown event of the Grid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void Grid_MouseDown(object sender, RoutedEventArgs e)
        {
            try
            {
                FrameworkElement feSource = e.Source as FrameworkElement;
                if (feSource?.Name != "" && feSource?.Name != null)
                {
                    ShowMenu(feSource.Name);

                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome Grid_MouseDown -->" + ex.ToString());
            }

        }

        /// <summary>
        /// MANAGING THE MENUS
        /// </summary>
        /// <param name="StrMenuName">Name of the string menu.</param>
        public void ShowMenu(string StrMenuName)
        {
            try
            {
                BrushConverter bc = new BrushConverter();
                string strName;
                if (StrMenuName.Contains("TextBlock"))
                    strName = StrMenuName.Substring(0, StrMenuName.Length - 9);
                else if (StrMenuName.Contains("StackPanel"))
                    strName = StrMenuName.Substring(0, StrMenuName.Length - 10);
                else //if(StrMenuName.Contains("Image"))
                    strName = StrMenuName.Substring(0, StrMenuName.Length - 5);

                ADGroupFunctions SC_DapOverride = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == DAP_OVERRIDE);
                ADGroupFunctions SC_DapPropOverride = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == DAP_PROP_OVERRIDE);

                switch (strName.ToUpper())
                {
                    case "PLSEARCH":
                        CollapseMenu();
                        StrMenuStatus = "";
                        break;
                    case "PLDASHBOARD":
                        CollapseMenu();
                        StrMenuStatus = "";
                        break;
                    case "PLACTIONS":
                        CollapseMenu();
                        StrMenuStatus = "";
                        break;
                    case "PLHISTORY":
                        CollapseMenu();
                        StrMenuStatus = "";
                        break;
                    case "SEARCHPLAYER":

                        CollapseMenu();
                        if (SearchPlayerSubStackPanel.Visibility == Visibility.Collapsed)
                        {
                            if (StrMenuStatus != "PlayerSearchStackPanel")
                            {
                                SearchPlayerBorderStackPanel.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                                SearchPlayerSubStackPanel.Visibility = Visibility.Visible;
                                PlSearchImage.Visibility = Visibility.Visible;
                                StrMenuStatus = "PlayerSearchStackPanel";
                            }
                            else
                                StrMenuStatus = "";
                        }
                        break;
                    case "VIEWPLAYERDASHBOARD":
                        if (ClientManager.objPlayerSearch.PlayerId != null)
                        {
                            CollapseMenu();
                            if (PlDashboardSubStackPanel.Visibility == Visibility.Collapsed)
                            {
                                if (StrMenuStatus != "PlayerDashboardStackPanel")
                                {
                                    ViewPlayerDashboardBorderStackPanel.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                                    PlDashboardSubStackPanel.Visibility = Visibility.Visible;
                                    PlDashboardImage.Visibility = Visibility.Visible;
                                    StrMenuStatus = "PlayerDashboardStackPanel";
                                    List<PlayerExclusionFlagStatus> playerExclusionStatus = _clientManager.GetPatronExclusionStatus(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), DateTimeOffset.Now);
                                    if (playerExclusionStatus != null && playerExclusionStatus.Any())
                                    {
                                        var configurableStatus = playerExclusionStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == true && x.IsFlag == true).FirstOrDefault();
                                        if (configurableStatus != null)
                                        {
                                            brdIsConfigurableExclusion.Visibility = Visibility.Visible;
                                        }
                                        else
                                        {
                                            brdIsConfigurableExclusion.Visibility = Visibility.Collapsed;
                                        }
                                    }
                                    else
                                    {
                                        brdIsConfigurableExclusion.Visibility = Visibility.Collapsed;
                                    }
                                    brdIsDap.Visibility = objPlayerSearch.HasDAPPlan ? Visibility.Visible : Visibility.Collapsed;
                                }
                                else
                                    StrMenuStatus = "";
                            }
                            DockableControl.IsPlayerSelected = true;
                        }
                        else
                        {
                            App.getMessage("PlyrSrchRq");
                            UIHelper.LoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                            DockableControl.IsPlayerSelected = false;
                        }
                        break;
                    case "PLAYERACTIONS":
                        if (ClientManager.objPlayerSearch.PlayerId != null)
                        {
                            CollapseMenu();
                            this.SetProfitabilityTabVisibility();
                            ATI.Loyalty.PlayerPin.PlayerPin objPin = ClientManager.GetPlayerPin(Convert.ToInt64(objPlayerSearch.PlayerId), EncryptionKey);
                            if (objPin != null && !String.IsNullOrWhiteSpace(objPin.Pin))
                            {
                                ADGroupFunctions function = objFunctions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_RESETPIN);
                                AddResetPlayerPinStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                                AddResetPinTextBlock.Text = "Reset Pin";
                                App.PinStatus = "RESET PIN";
                            }
                            else
                            {
                                ADGroupFunctions function = objFunctions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ADDPIN);
                                AddResetPlayerPinStackPanel.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                                AddResetPinTextBlock.Text = "Add Pin";
                                App.PinStatus = "ADD PIN";
                            }
                            if (PlActionsSubStackPanel.Visibility == Visibility.Collapsed)
                            {
                                if (StrMenuStatus != "PlayerActionsStackPanel" && ClientManager.objPlayerSearch != null && !ClientManager.objPlayerSearch.IsPlayerMerged)
                                {
                                    PlayerActionsBorderStackPanel.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                                    PlActionsSubStackPanel.Visibility = Visibility.Visible;
                                    PlActionsImage.Visibility = Visibility.Visible;
                                    StrMenuStatus = "PlayerActionsStackPanel";
                                }
                                else
                                    StrMenuStatus = "";
                            }
                        }
                        else
                        {
                            App.getMessage("PlyrSrchRq");
                            UIHelper.LoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        break;

                    case "PLAYERHISTORY":
                        if (ClientManager.objPlayerSearch.PlayerId != null)
                        {

                            CollapseMenu();
                            if (PlHistorySubStackPanel.Visibility == Visibility.Collapsed)
                            {
                                if (StrMenuStatus != "PlayerHistoryStackPanel")
                                {
                                    PlayerHistoryBorderStackPanel.Background = (Brush)bc.ConvertFrom(App.ColorTheme);
                                    PlHistorySubStackPanel.Visibility = Visibility.Visible;
                                    PlHistoryImage.Visibility = Visibility.Visible;
                                    StrMenuStatus = "PlayerHistoryStackPanel";
                                }
                                else
                                    StrMenuStatus = "";
                            }
                        }
                        else
                        {
                            App.getMessage("PlyrSrchRq");
                            UIHelper.LoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        break;
                    case "ADJUSTCHOICECREDITS":
                        if ((ClientManager.objPlayerSearch.HasDAPPlan) || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.ADJUSTBUCKETVALUE);
                        }
                        break;
                    case "ADJUSTGIFTPOINTS":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.AdjustBucketBalance, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            App.SelectedBucket = App.DisplayGiftPoints;
                            Show_UserControl(UIHelper.ADJUSTBUCKETVALUE);
                        }
                        break;
                    case "ADJUSTPROMO":

                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.objPlayerSearch.IsPlayerMerged)
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.AdjustBucketBalance, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            App.SelectedBucket = App.PromoBucketDisplayNameObj;
                            Show_UserControl(UIHelper.ADJUSTBUCKETVALUE);
                        }
                        break;
                    case "ADJUSTPLAYERSTATUS":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
                           || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId)
                           || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId)
                           || ClientManager.objPlayerSearch.IsPlayerMerged)
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.AdjustTier, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.ADJUSTPLAYERSTATUS);
                        }
                        break;
                    case "LINKPLAYER":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.LinkUnlinkAccounts, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.LINKPLAYER);
                        }
                        break;
                    case "UNLINKPLAYER":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.LinkUnlinkAccounts, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            if (ClientManager.AccountDetails.Linkplayers.Count == 0)
                            {
                                App.getMessage("NoLnkdPly");
                                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                                ModalPopUpHolder.Visibility = Visibility.Visible;
                                ModalPopUpHolderInner.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                Show_UserControl(UIHelper.UNLINKPLAYER);
                            }
                        }
                        break;
                    case "VIEWCOMPTRANSACTIONSHIST":
                        Show_UserControl(UIHelper.CHOICECOMPTRANSACTIONS);
                        break;
                    case "VIEWDISCRETIONARYCOMPTRANSACTIONSHIST":
                        Show_UserControl(UIHelper.DISCRETIONARYCOMPTRANSACTIONS);
                        break;
                    case "VIEWPLAYERSTATUSHISTORY":
                        Show_UserControl(UIHelper.STATUSHISTORY);
                        break;
                    case "VIEWSTATUSPOINTEARNINGS":
                        if (ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.STATUSPOINTEARNINGS);
                        }
                        break;
                    case "VIEWGIFTPOINTEARNINGS":
                        if (ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.GIFTSPOINTEARNINGS);
                        }
                        break;
                    case "VIEWCOMMENT":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerComment, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PLAYERCOMMENT);
                        }
                        break;
                    case "VIEWPROMOTION":
                        Show_UserControl(UIHelper.PLAYERPROMOTION);
                        break;
                    case "VIEWPLAYEROFFERS":
                        Show_UserControl(UIHelper.PLAYEROFFERS);
                        break;
                    case "PLAYERINFORMATIONSYNC":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerInformationSync, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PLAYERINFORMATIONSYNC);
                        }
                        break;
                    case "BALANCEEXPIRATIONEXCEPTION":
                        if ((ClientManager.objPlayerSearch.HasDAPPlan && !ClientManager.HasDapOverridePermissionGranted) || ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.BALANCEEXPIRATIONEXCEPTION);
                        }
                        break;
                    case "PUSHPLAYERENROLLMENT":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PushPlayerEnrollment, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PUSHPLAYERENROLLMENT);
                        }
                        break;
                    case "VIEWPLAYERRUNNINGBALANCESHIST":
                        Show_UserControl(UIHelper.PLAYERRUNNINGBALANCE);
                        break;
                    case "CASHBACKEARNINGSHIST":
                        if (ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.CASHBACKEARNINGHISTORY);
                        }
                        break;
                    case "VIEWISSUECOMP":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            PlayerRestriction issueCompRestriction = _clientManager.GetPlayerRestriction(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId, Restrictions.IssueComp, ClientManager.HasDapOverridePermissionGranted);
                            PlayerRestriction issueDCompRestriction = _clientManager.GetPlayerRestriction(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId, Restrictions.IssueDiscretionaryComp, ClientManager.HasDapOverridePermissionGranted);
                            if (issueCompRestriction.IsRestricted && issueDCompRestriction.IsRestricted) // When both are restricted, then don't open Issue_Comp Popup
                            {
                                App.getMessage("DAPPlDeny");
                                string message = (issueCompRestriction?.ExclusionPlan?.ExclusionPlanName == issueDCompRestriction?.ExclusionPlan?.ExclusionPlanName)
                                                  ? issueCompRestriction?.ExclusionPlan?.ExclusionPlanName
                                                  : string.Concat(issueCompRestriction?.ExclusionPlan?.ExclusionPlanName,
                                                                  " ", ResourceFile.And, " ",
                                                                  issueDCompRestriction?.ExclusionPlan?.ExclusionPlanName);
                                ClientManager.Message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, message);
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                return;
                            }
                            else
                            {
                                ClientManager.SelectedCompItemSearch = null;
                                Show_UserControl(UIHelper.ISSUECOMP);
                            }
                        }
                        break;
                    case "VIEWOPTIN":
                        if (ClientManager.objPlayerSearch.HasDAPPlan || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.OPTIN);
                        }
                        break;
                    case "MANAGEPLAYERINTEREST":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerInterest, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.MANAGEPLAYERINTEREST);
                        }
                        break;
                    case "ADDRESETPIN":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.AddOrResetPin, this.Parent))
                        {
                            return;
                        }
                        else if (_clientManager.IsPlayerPinLocked(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("BdPin");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.ADDRESETPIN);
                        }
                        break;
                    case "UNLOCK":
                        {
                            try
                            {
                                LockScreenScrap = false;
                                App.AdjustScreenEnabled = true;
                                UnlockImage.Visibility = Visibility.Collapsed;
                                LockImage.Visibility = Visibility.Visible;
                                DockableControl.IsUserLocked = true;
                                lockHostTimer = true;
                                ClientManager.ConnectHost();
                                lockHostTimer = false;
                                SetTimers();
                                ClientManager.logEvent(LogLevel.INFO, "Screen Scrapping Started.");
                                try
                                {
                                    DashBoardLoading(ClientManager.objPlayerSearch);
                                }
                                catch (Exception ex)
                                {
                                    ClientManager.logEvent(LogLevel.INFO, "Error in Dashboardloading after lock " + ex.ToString());
                                }
                            }
                            catch (Exception ex)
                            {
                                ClientManager.logEvent(LogLevel.ERROR, "Error in starting Screen Scrapping. -->" + ex.ToString());
                            }
                        }
                        break;
                    case "LOCK":
                        {
                            try
                            {
                                LockScreenScrap = true;
                                App.AdjustScreenEnabled = false;
                                LockImage.Visibility = Visibility.Collapsed;
                                UnlockImage.Visibility = Visibility.Visible;
                                DockableControl.IsUserLocked = false;
                                StopTimers();
                                lockHostTimer = true;
                                ClientManager.DisConnectHost();
                                ClientManager.logEvent(LogLevel.INFO, "Screen Scrapping Stopped.");
                                try
                                {
                                    DashBoardLoading(ClientManager.objPlayerSearch);
                                }
                                catch (Exception ex)
                                {
                                    ClientManager.logEvent(LogLevel.INFO, "Error in Dashboardloading after lock " + ex.ToString());
                                }

                            }
                            catch (Exception)
                            {
                                ClientManager.logEvent(LogLevel.INFO, "Error in stopping Screen Scrapping.");
                            }
                        }
                        break;
                    case "VIEWPENDINGEARNINGS":
                        if (IsArchivedPlayer(AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.ViewPendingEarnings);
                        }
                        break;
                    case MANAGECONTACTINFORMATION:
                        if (CheckDeceasedFlag(AccountDetails.PlayerId) || IsArchivedPlayer(AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.EditContactPreferences, this.Parent) || UIHelper.ValidatePlayerRestriction(Restrictions.EditPatronData, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            ClientManager.SecondaryAuthOperation = "LoyaltyLite_DeceasedPlayerUnFlagged";
                            uctlManagePlayerContactInformation.ManageSetAction(string.Empty);
                            Show_UserControl(UIHelper.ManagePlayerContactInformation);
                        }
                        break;
                    case "VIEWMANAGEOVERFLOWEARNINGS":
                        if (ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.ManageOverFlowEarnings);
                        }
                        break;

                    case "PRINTCARD":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PrintCards, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PrintPlayerCard);
                        }
                        break;

                    case "VIEWBUCKETAWARDS":
                        Show_UserControl(UIHelper.BucketAwards);
                        break;
                    case "VIEWPOINTTRANSACTIONS":
                        Show_UserControl(UIHelper.PlayerTransactions);
                        break;
                    case "VIEWPROMOTRANSACTIONS":
                        Show_UserControl(UIHelper.PromoTransactions);
                        break;
                    case "MANAGEGUESTPREFERENCES":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage(DAP_PLAYER_DENY);
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerInterest, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PlayerGuestPreferences);
                        }
                        break;
                    case EDITENROLLPLAYER:
                        objEnrollmentInfo = _clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
                        IsCredit = objEnrollmentInfo.IsCredit;
                        IsLimited = objEnrollmentInfo.IsLimited;
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else if (UIHelper.ValidatePlayerRestriction(Restrictions.EditPatronData, this.Parent))
                        {
                            return;
                        }
                        else
                        {
                            ADGroupFunctions function1 = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_EDITCREDITACCOUNT);
                            ADGroupFunctions function2 =
                                    ClientManager.allowedPermissions.Find(
                                        a => a.ADGroupFunctionDesc.ToUpper() == SC_EDITSTANDARDACCOUNT);
                            if ((objEnrollmentInfo != null && function1 != null && function2 != null) || objEnrollmentInfo.IsCredit || objEnrollmentInfo.IsLimited)
                            {
                                ClientManager.EnrollmentMode = "edit";
                                Show_UserControl(UIHelper.EnrollPlayer);
                            }
                            else if (objEnrollmentInfo.EnrollmentName.ToUpper() == "STANDARD")
                            {
                                if (function2 != null)
                                {
                                    ClientManager.EnrollmentMode = "edit";
                                    Show_UserControl(UIHelper.EnrollPlayer);
                                }
                                else
                                {
                                    ClientManager.Message = "Player not authorized";
                                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                                }
                            }
                            else
                            {
                                ClientManager.Message = "Player not authorized";
                                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            }
                        }
                        break;
                    case "ENROLLP":
                        ClientManager.EnrollmentMode = string.Empty;
                        ClientManager.AccountDetails.PlayerId = 0;
                        Show_UserControl(UIHelper.EnrollPlayer);
                        break;
                    case "EVENTBLOCK":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            ClientManager.EnrollmentMode = string.Empty;
                            Show_UserControl(UIHelper.EventBlocks);
                        }
                        break;
                    case TICKET_PICK_UP:
                        App.CardSwipeMode = EVENT_MANAGEMENT;
                        Show_UserControl(UIHelper.PlayerSearchShortcut);
                        break;
                    case "VIEWUSERTRANSACTIONLOG":
                        Show_UserControl(UIHelper.UserTransactionLog);
                        break;
                    case "PLAYERTRANSACTIONLOG":
                        Show_UserControl(UIHelper.PlayerTransactionLog);
                        break;
                    case "VIEWKIOSKPROMOTIONS":
                        ShowKioskManagerURL();
                        break;
                    case "VIEWPROFITABILITY":
                        Show_UserControl(UIHelper.DashboardProfitability);
                        break;
                    case "PLAYERARCHIVALSTATUS":
                        if (IsDAPPlayer() || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Show_UserControl(UIHelper.PlayerArchivalStatus);
                        }
                        break;
                    case "VIEWMANAGEPLAYEREXCLUSIONS":
                        if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                        {
                            App.getMessage("DAPPlDeny");
                            UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            ClientManager.IsReadOnlyExclusion = false;
                            Show_UserControl(UIHelper.ManagePlayerExclusions);
                        }
                        break;
                    case BUCKET_BALANCE_POPUP:
                        {
                            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId)
                            || ClientManager.objPlayerSearch.IsPlayerMerged)
                            {
                                App.getMessage("DAPPlDeny");
                                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                                ModalPopUpHolder.Visibility = Visibility.Visible;
                                ModalPopUpHolderInner.Visibility = Visibility.Visible;
                            }
                            else if (UIHelper.ValidatePlayerRestriction(Restrictions.ViewBucketBalancePopup, this.Parent))
                            {
                                return;
                            }
                            else
                            {
                                Show_UserControl(UIHelper.BucketBalancePopup);
                            }
                        }
                        break;
                    case "VIEWPLAYERGROUPS":
                        Show_UserControl(UIHelper.ViewPlayerGroups);
                        break;
                }
                if (LoginStackPanel.Visibility != Visibility.Visible)
                {
                    showChildMenu();
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome ShowMenu -->" + ex.ToString());
            }
        }

        private void SetProfitabilityTabVisibility()
        {
            var profitability_function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_VIEWPROFITABILITYTAB");
            if (profitability_function == null
        || ClientManager.objPlayerSearch.IsPlayerMerged
        || ClientManager.objPlayerSearch.HasDAPPlan
        || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
        || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId))
            {
                ViewProfitabilityStackPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                ViewProfitabilityStackPanel.Visibility = Visibility.Visible;
            }
        }

        private void ShowKioskManagerURL()
        {
            string url = null;

            try
            {
                KioskUrl kioskUrl = ClientManager.GetKioskUrl(ClientManager.LogedInUser, App.DomainName);

                if (string.IsNullOrEmpty(kioskUrl.EncryptedUrl))
                {
                    MessageBox.Show("Access denied for logged-in user.", OASISLOYALTYLITE);
                    return;
                }

                string decryptedURL = ATI.Loyalty.Common.Authentication.Cryptography.DecryptString(kioskUrl.EncryptedUrl);
                if (string.IsNullOrEmpty(decryptedURL))
                {
                    MessageBox.Show("Could not decrypt Kiosk Manager URL!", OASISLOYALTYLITE);
                }

                url = string.Format("{0}{1}", Convert.ToString(decryptedURL).Trim(), Convert.ToString(objPlayerSearch.UniversalPlayerId).Trim());
                url = string.Format("{0}&domain={1}&userId={2}", url, App.DomainName, ClientManager.LogedInUser);


                Process.Start(string.Format("{0}.exe", kioskUrl.Browser), url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Cannot show Kiosk Promotions site. {0}", ex.ToString()), OASISLOYALTYLITE);
            }
        }

        /// <summary>
        /// Shows the child menu.
        /// </summary>
        private void showChildMenu()
        {
            try
            {
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWGIFTPOINTBUCKET);
                foreach (StackPanel stkChild in stackArray)
                {
                    if (stkChild != null)
                    {
                        var Filtered = objFunctions.Where(t => t.ADGroupFunctionDesc == "SC_" + stkChild.Name.Replace("StackPanel", "").ToUpper());
                        if (Filtered.Any())
                        {
                            stkChild.Visibility = Visibility.Visible;

                        }
                        else
                        {
                            stkChild.Visibility = Visibility.Collapsed;

                        }
                    }
                }

                ViewBucketBalancePopupStackPanel.Visibility = Visibility.Visible;
                if (AdjustChoiceCreditsStackPanel.Visibility == Visibility.Collapsed
                    && AdjustGiftPointsStackPanel.Visibility == Visibility.Collapsed
                    && AdjustPlayerStatusStackPanel.Visibility == Visibility.Collapsed
                    && UnlinkPlayerStackPanel.Visibility == Visibility.Collapsed
                    && LinkPlayerStackPanel.Visibility == Visibility.Collapsed
                      && PlayerInformationSyncStackPanel.Visibility == Visibility.Collapsed
                      && ManagePlayerInterestStackPanel.Visibility == Visibility.Collapsed
                       && ManageGuestPreferencesStackPanel.Visibility == Visibility.Collapsed
                       && PrintCardStackPanel.Visibility == Visibility.Collapsed
                        && ViewCommentStackPanel.Visibility == Visibility.Collapsed
                         && ViewPlayerOffersStackPanel.Visibility == Visibility.Collapsed
                         && IssueCompStackPanel.Visibility == Visibility.Collapsed
                      && OptInStackPanel.Visibility == Visibility.Collapsed
                      && PushPlayerEnrollmentStackPanel.Visibility == Visibility.Collapsed
                    && ViewPromotionStackPanel.Visibility == Visibility.Collapsed
                    && AdjustBucketBalanceStackPanel.Visibility == Visibility.Collapsed
                    && AddResetPlayerPinStackPanel.Visibility == Visibility.Collapsed)
                    PlayerActionsStackPanel.Visibility = Visibility.Collapsed;
                else
                    PlayerActionsStackPanel.Visibility = Visibility.Visible;
                if (ViewStatuspointEarningsStackPanel.Visibility == Visibility.Collapsed
                    && ViewGiftPointStackPanel.Visibility == Visibility.Collapsed
                    && ViewPlayerStatusHistoryStackPanel.Visibility == Visibility.Collapsed
                    && ViewCompTransactionsHistStackPanel.Visibility == Visibility.Collapsed
                    && ViewDiscretionaryCompTabStackPanel.Visibility == Visibility.Collapsed
                    && ViewPlayerRunningBalancesHistStackPanel.Visibility == Visibility.Collapsed
                    && ViewBucketBalancePopupStackPanel.Visibility == Visibility.Collapsed)
                    PlayerHistoryStackPanel.Visibility = Visibility.Collapsed;
                else
                    PlayerHistoryStackPanel.Visibility = Visibility.Visible;
                if (function == null)
                    AdjustGiftPointsStackPanel.Visibility = Visibility.Collapsed;

                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_REPRINTCARD);
                if (function != null)
                    PrintCardStackPanel.Visibility = Visibility.Visible;
                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_REISSUECARD);
                if (function != null)
                    PrintCardStackPanel.Visibility = Visibility.Visible;
            }
            catch (Exception)
            {
                foreach (StackPanel stkChild in stackArray)
                {
                    stkChild.Visibility = Visibility.Collapsed;
                }
                PlayerActionsStackPanel.Visibility = Visibility.Collapsed;
                PlayerHistoryStackPanel.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// MENU COLLAPSE
        /// </summary>
        void CollapseMenu()
        {
            try
            {
                BrushConverter bc = new BrushConverter();

                SearchPlayerBorderStackPanel.Background = (Brush)bc.ConvertFrom("#999A9B");
                SearchPlayerStackPanel.Visibility = Visibility.Visible;
                SearchPlayerSubStackPanel.Visibility = System.Windows.Visibility.Collapsed;
                PlSearchImage.Visibility = System.Windows.Visibility.Collapsed;
                PlDashboardImage.Visibility = System.Windows.Visibility.Collapsed;
                PlActionsImage.Visibility = System.Windows.Visibility.Collapsed;
                PlHistoryImage.Visibility = System.Windows.Visibility.Collapsed;

                ViewPlayerDashboardBorderStackPanel.Background = (Brush)bc.ConvertFrom("#999A9B");
                ViewPlayerDashboardStackPanel.Visibility = Visibility.Visible;
                PlDashboardSubStackPanel.Visibility = System.Windows.Visibility.Collapsed;

                PlayerActionsStackPanel.Visibility = Visibility.Visible;
                PlayerActionsBorderStackPanel.Background = (Brush)bc.ConvertFrom("#999A9B");
                PlActionsSubStackPanel.Visibility = System.Windows.Visibility.Collapsed;

                PlayerHistoryStackPanel.Visibility = Visibility.Visible;
                PlayerHistoryBorderStackPanel.Background = (Brush)bc.ConvertFrom("#999A9B");
                PlHistorySubStackPanel.Visibility = System.Windows.Visibility.Collapsed;

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome CollapseMenu -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Shows the user control.
        /// </summary>
        /// <param name="UserControl">The user control.</param>
        void Show_UserControl(string UserControl)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent((Grid)ModalPopUpHolderInner, UserControl);

                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome Show_UserControl -->" + ex.ToString());
            }

        }

        /// <summary>
        /// SEARCHING PLAYERS
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void PlayerSearchButton_Click(object sender, RoutedEventArgs e)
        {
            IClientManagerWrapper configWrapper = new ClientManagerWrapper();
            try
            {
                ClientManager.objPlayerSearch.PlayerId = null;
                ClientManager.ResetFrozenBuckets();
                ClientManager.ResetFrozenGroups();
                App.FieldValue = PlayerIDTextBox.Text;
                DockableControl.IsPlayerSelected = false;
                if (SearchValid())
                {
                    try
                    {
                        IPlayerBusiness playerBusiness = new PlayerBusiness(configWrapper);

                        bool IsuniversalId = checkIfUniversalId(PlayerIDTextBox.Text.Trim());

                        PlayerInfo player = playerBusiness.GetPlayerInfo(IsuniversalId ? PlayerIDTextBox.Text.Trim() : string.Empty,
                                                                         !IsuniversalId ? PlayerIDTextBox.Text.Trim() : string.Empty,
                                                                         !IsuniversalId ? PlayerIDTextBox.Text.Trim() : string.Empty,
                                                                         !IsuniversalId ? PlayerIDTextBox.Text.Trim() : string.Empty,
                                                                         CityTextBox.Text.Trim(), EarningFromDateEditor.Text, EmailTextBox.Text.Trim(), PhoneTextBox.Text.Trim(), Convert.ToBoolean(ArchivedAccountCheckBox.IsChecked));

                        if (DominantPropertyComboBox.SelectedIndex != -1)
                        {
                            player.PropertyId = Convert.ToInt64(DominantPropertyComboBox.SelectedValue);
                        }
                        if (StateComboBox.SelectedIndex != -1)
                        {
                            player.State = (StateComboBox.Text.Trim() == string.Empty) ? null : StateComboBox.Text.Trim();
                        }
                        if (TierComboBox.SelectedIndex != -1)
                        {
                            player.TierId = Convert.ToInt64(TierComboBox.SelectedValue);
                        }
                        if (InHouseComboBox.SelectedIndex != -1)
                        {
                            player.InHouse = InHouseComboBox.SelectedValue.ToString();
                        }
                        player.IncludeArchived = Convert.ToBoolean(ArchivedAccountCheckBox.IsChecked);
                        player.CurrentDate = DateTimeOffset.Now;
                        List<PlayerSearch> searchPlayer = playerBusiness.SearchPlayer(player);

                        ATIScreenScraper.IsPlayerFound = searchPlayer.Count > 0;
                        if (searchPlayer.Count == 1)
                        {
                            ClientManager.logEvent(LogLevel.INFO, "One Player found.");
                            ModalPopUpHolder.Visibility = Visibility.Hidden;
                            ClientManager.objPlayerSearch = searchPlayer.FirstOrDefault();
                            long.TryParse(ClientManager.objPlayerSearch.PlayerId, out long playerId);
                            LoadIdVerificationPopup(playerId);
                            LoadExpiredIDPopup(ClientManager.objPlayerSearch);
                            LoadCommentPopup(ClientManager.objPlayerSearch);
                            DashBoardLoading(ClientManager.objPlayerSearch, true);
                            DockableControl.IsPlayerSelected = true;
                            ClientManager.logEvent(LogLevel.INFO, "Player Information loaded into the dashboard.");
                        }
                        else if (searchPlayer.Count == 0)
                        {
                            ClientManager.logEvent(LogLevel.INFO, "No Player found in the search.");
                            DockableControl.IsPlayerSelected = false;
                            if (!App.ScreenScrapEnabled)
                            {
                                App.getMessage("PlyrNotFnd");

                                PatronMatchPanel.Visibility = Visibility.Visible;
                                PatronMatchxamGrid.Visibility = Visibility.Hidden;
                                NoPlayerFound.Content = ClientManager.Message;
                                ModalPopUpHolder.Visibility = Visibility.Visible;
                                ModalPopUpHolderInner.Visibility = Visibility.Visible;
                                ModalPopUpHolderInner.Children.Clear();
                                if (!ModalPopUpHolderInner.Children.Contains(PatronMatchPanel))
                                    ModalPopUpHolderInner.Children.Add(PatronMatchPanel);
                            }
                        }
                        else
                        {
                            ClientManager.logEvent(LogLevel.INFO, searchPlayer.Count + " Players found in the search.");
                            PatronMatchxamGrid.PagerSettings.CurrentPageIndex = 1;
                            PatronMatchxamGrid.ItemsSource = searchPlayer;
                            PatronMatchPanel.Visibility = Visibility.Visible;
                            ModalPopUpHolder.Visibility = Visibility.Visible;
                            ModalPopUpHolderInner.Visibility = Visibility.Visible;
                            PatronMatchxamGrid.Visibility = Visibility.Visible;
                            NoPlayerFound.Content = "";
                            ModalPopUpHolderInner.Children.Clear();
                            DockableControl.IsPlayerSelected = true;
                            if (!ModalPopUpHolderInner.Children.Contains(PatronMatchPanel))
                                ModalPopUpHolderInner.Children.Add(PatronMatchPanel);
                            ClientManager.logEvent(LogLevel.INFO, "Player list loaded into Grid.");
                        }
                        ClearControls();
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in PlayerSearchButton_Click in uctlHome -->" + ex.ToString());
                    }
                }
                else
                {
                    App.getMessage("InvSrch");
                    UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                    ModalPopUpHolder.Visibility = Visibility.Visible;
                    ModalPopUpHolderInner.Visibility = Visibility.Visible;
                    ClientManager.logEvent(LogLevel.WARN, "Search incomplete due to invalid search parameters.");
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome PlayerSearchButton_Click -->" + ex.ToString());
            }
        }

        private bool checkIfUniversalId(string input)
        {
            return input.Length > 2 ? int.TryParse(input.Substring(2), out int result) : false;
        }

        /// <summary>
        /// Searches the valid.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool SearchValid()
        {
            try
            {
                if (PlayerIDTextBox.Text.Trim() != string.Empty)
                    return true;
                if (CityTextBox.Text.Trim() != string.Empty)
                    return true;
                if (!String.IsNullOrEmpty(EarningFromDateEditor.Text))
                    return true;
                if (DominantPropertyComboBox.SelectedIndex != -1)
                    return true;
                if (StateComboBox.SelectedIndex != -1)
                    return true;
                if (TierComboBox.SelectedIndex != -1)
                    return true;
                if (EmailTextBox.Text.Trim() != string.Empty)
                    return true;
                if (PhoneTextBox.Text.Trim() != string.Empty)
                    return true;
                if (InHouseComboBox.SelectedIndex != -1)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome SearchValid -->" + ex.ToString());
                return false;
            }

        }

        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PatronMatchPanel.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome CloseButton_Click -->" + ex.ToString());
            }
        }

        private void LoadIdVerificationPopup(long playerId)
        {
            if (!_clientManager.RecoverIdVerified(playerId))
            {
                ModalPopUpHolder.Visibility = Visibility.Visible;
                UIHelper.LoadComponent(ModalPopUpHolderInner, UIHelper.IdVerification);
            }

        }
        /// <summary>
        /// Loads the comment popup.
        /// </summary>
        /// <param name="objPlayerSearch">The object player search.</param>
        /// <param name="showCommentWindow">if set to <c>true</c> [show comment window].</param>
        private void LoadCommentPopup(PlayerSearch objPlayerSearch, bool showCommentWindow = true)
        {
            var comments = _clientManager.GetComment(objPlayerSearch.PlayerId);

            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWCOMMENTS);

            if (comments != null && comments.Count > 0 && function != null)
            {
                brdCommentCount.Visibility = Visibility.Visible;
                CommentCount.Text = comments.Count.ToString();

                if (comments.Any(x => x.TopPriority > 0) && showCommentWindow)
                {
                    ClientManager.IsTopPriority = true;
                    UIHelper.LoadComponent(ModalPopUpHolder, UIHelper.PLAYERCOMMENT);
                }
            }
            else
            {
                brdCommentCount.Visibility = Visibility.Collapsed;
                CommentCount.Text = "0";
            }
        }

        /// <summary>
        /// Loads the expired identifier popup.
        /// </summary>
        /// <param name="objPlayerSearch">The object player search.</param>
        /// <param name="showCommentWindow">if set to <c>true</c> [show comment window].</param>
        private void LoadExpiredIDPopup(PlayerSearch objPlayerSearch, bool showCommentWindow = true)
        {
            string id = _clientManager.GetIndentificationValidationCheck(Convert.ToInt64(objPlayerSearch.PlayerId));
            if (id != String.Empty)
            {
                brdIDExpired.Visibility = Visibility.Visible;
                ClientManager.IDExpired = id;
                if (showCommentWindow)
                {
                    UIHelper.LoadComponent(ModalPopUpHolder, UIHelper.IDExpiredPopup);
                }
            }
            else
            {
                ClientManager.IDExpired = "";
                brdIDExpired.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Dashes the board loading.
        /// </summary>
        /// <param name="objPlayerSearch">The object player search.</param>
        public void DashBoardLoading(PlayerSearch objPlayerSearch, bool isFirstSearch = false)
        {
            try
            {
                IClientManagerWrapper configWrapper = new ClientManagerWrapper();
                AccountDetailsInfo objAccountDetailsInfo = _clientManager.getAccountDetails(objPlayerSearch.PlayerId, objPlayerSearch.UniversalPlayerId, ignoreCorporateRewardRestriction: true);
                ClientManager.logEvent(LogLevel.INFO, ResourceFile.AccountFetched);

                List<PlayerInfo> objPlayerInfo = _clientManager.GetPlayerTierInfo(objPlayerSearch.UniversalPlayerId);
                List<IncompleteProfileFlags> _objIncompleteFlags;
                long PlayerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
                _objIncompleteFlags = ClientManager.GetIncompleteProfileFlags(PlayerID);
                bool checkDeceased = ClientManager.CheckDeceasedFlag(PlayerID);
                bool checkDNC = ClientManager.CheckDoNotContactFlag(PlayerID);
                bool brdTempAcVisible = _clientManager.CheckTempAccount(PlayerID);
                ClientManager.TempAccount = brdTempAcVisible;
                bool brdTempAddressVisible = _clientManager.CheckTempAddressFlag(PlayerID);
                DataTable res = new DataTable();
                res = _clientManager.GetPlayerArchivalActivity(PlayerID);
                bool archived = false;
                bool doNotArchived = false;
                Boolean.TryParse(res.Rows[0]["Archived"].ToString(), out archived);
                Boolean.TryParse(res.Rows[0]["DoNotArchived"].ToString(), out doNotArchived);
                btnAR.Visibility = archived ? Visibility.Visible : Visibility.Collapsed;
                btnNA.Visibility = doNotArchived ? Visibility.Visible : Visibility.Collapsed;
                var flagNames = _clientManager.GetPlayerFlagNames(PlayerID);
                brdMergeError.Visibility = flagNames.Any(x => x.Equals(GlobalConstants.MergeErrorFlag, StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed;
                btnMA.Visibility = flagNames.Any(x => x.Equals(MobileAccount, StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed;
                btnTA.Visibility = flagNames.Any(x => x.Equals(TransactionArchivingFlag, StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed;

                DataSet dsPropDap = _clientManager.GetDapPlan(PlayerID);
                PlayerEnrollmentInfo lstPlayerInfo = _clientManager.GetPlayerInfo(PlayerID);
                List<PlayerExclusionFlagStatus> playerExclusionStatus = _clientManager.GetPatronExclusionStatus(PlayerID, DateTimeOffset.Now);

                // Player Group Flags
                _participationFlags = _clientManager.GetPlayerGroupParticipationFlags(PlayerID, DateTime.Now.Date, true);

                btnGp.Visibility = _participationFlags.Any(x => x.IsEarner.HasValue && !x.IsEarner.Value && x.IsRedeemer.HasValue && !x.IsRedeemer.Value) ? Visibility.Visible : Visibility.Collapsed;
                btnGr.Visibility = _participationFlags.Any(x => x.IsRedeemer.HasValue && x.IsRedeemer.Value) ? Visibility.Visible : Visibility.Collapsed;
                btnGe.Visibility = _participationFlags.Any(x => x.IsEarner.HasValue && x.IsEarner.Value) ? Visibility.Visible : Visibility.Collapsed;

                _bucketbalanceExpiration = _clientManager.GetBucketBalanceExpirationByPlayerId(PlayerID);
                btnBE.Visibility = _bucketbalanceExpiration.Any()? Visibility.Visible : Visibility.Collapsed;               


                if (isFirstSearch)
                {
                    if (checkDeceased || objPlayerSearch.IsPlayerMerged || objPlayerSearch.HasDAPPlan)
                        ClientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, INACTIVE, false, LOYALTYLITE_DASHBOARD);
                    else
                        ClientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, ACTIVE, false, LOYALTYLITE_DASHBOARD);
                }
                CommonBusiness common = new CommonBusiness();
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                    {
                        gridMenu.IsEnabled = true;
                        if (objAccountDetailsInfo.Image != null)
                        {
                            BitmapImage img = new BitmapImage();
                            img.BeginInit();
                            img.StreamSource = new MemoryStream(objAccountDetailsInfo.Image);
                            img.CacheOption = BitmapCacheOption.OnLoad;
                            img.EndInit();
                            PlayerImage.Source = img;
                            PlayerImage.Visibility = Visibility.Visible;
                            DefaultImage.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            PlayerImage.Source = null;
                            PlayerImage.Visibility = Visibility.Collapsed;
                            DefaultImage.Visibility = Visibility.Visible;
                        }
                        //decimal discretionaryComp = _clientManager.GetDiscretionaryComp(Convert.ToInt64(objPlayerSearch.PlayerId), ClientManager.PropertyID);
                        //var ds = _clientManager.GetBucketAwardBalance(Convert.ToInt64(objPlayerSearch.PlayerId), Convert.ToString(App.AssignedPropertyIDs), App.PromoBucketDisplayNameObj.BucketName);
                        //if (ds != null)
                        //{
                        //    if (!lstPlayerInfo.IsPlayerMerged)
                        //    {
                        //        //NameLabel.Foreground = Brushes.Black;
                        //        //CompBucketAwardBalanceLabel.Content = string.Format("{0:C}", Math.Truncate(100 * Convert.ToDecimal(ds.Comps) / 100)); //refer UC_X_Bucket 3=Comps
                        //        //CashbackPointBucketAwardBalanceLabel.Content = string.Format("{0:n0}", Math.Truncate(100 * Convert.ToDecimal(ds.CashbackPoints) / 100));//refer UC_X_Bucket 2=Cashback Points
                        //        //PromoBucketAwardBalancePanelBalanceLabel.Content = string.Format("{0:C}", Math.Truncate(100 * Convert.ToDecimal(ds.BucketAwardsBalance) / 100));
                        //    }
                        //    else
                        //    {
                        //        NameLabel.Foreground = Brushes.RoyalBlue;
                        //        //CompBucketAwardBalanceLabel.Content = ZERO;
                        //        //CashbackPointBucketAwardBalanceLabel.Content = ZERO;
                        //        //PromoBucketAwardBalancePanelBalanceLabel.Content = DOUBLE_ZERO;
                        //    }
                        //}
                        if (!string.IsNullOrWhiteSpace(objAccountDetailsInfo.PlayerName))
                        {
                            NameLabel.Text = objAccountDetailsInfo.Title + ' ' + objAccountDetailsInfo.PlayerName.Trim();
                        }
                        PlayerIdLabel.Text = objPlayerSearch.UniversalPlayerId;
                        if (objPlayerSearch.DateOfBirth == DateTime.MinValue)
                            DOBLabel.Content = "DOB: ";
                        else
                            DOBLabel.Content = "DOB: " + objPlayerSearch.DateOfBirth.ToShortDateString();
                        MemberSinceLabel.Text = "Member Since: " + objPlayerSearch.MemberSince.ToShortDateString();
                        ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ASSOCIATE_ALTERNATE_CARD");
                        if (objPlayerInfo.Count > 0 && objPlayerInfo[0].DisplayExpirationDate)
                        {
                            if (objAccountDetailsInfo.ExpirationDate != null && objAccountDetailsInfo.ExpirationDate != DateTime.MinValue)
                            {
                                ExpirationDate.Text = ResourceFile.TierExpiration + objAccountDetailsInfo.ExpirationDate.ToShortDateString();
                            }
                            else
                            {
                                ExpirationDate.Text = ResourceFile.TierExpiration;
                            }
                            ExpirationDate.Visibility = System.Windows.Visibility.Visible;
                        }
                        else
                        {
                            ExpirationDate.Visibility = System.Windows.Visibility.Hidden;
                        }

                        StatusLabel.Text = objAccountDetailsInfo.Status;
                        AccountTypeLabel.Text = ResourceFile.EnrollmentType + objAccountDetailsInfo.EnrollmentName;
                        OccupationLabel.Text = "Occupation: " + lstPlayerInfo.Occupation;
                        List<UC_X_Property> properties = ClientManager.GetAnyProperties(PropertyID: lstPlayerInfo.EnrollmentPropertyId);
                        if (properties.Any())
                        {
                            EnrollmentPropertyLabel.Visibility = Visibility.Visible;
                            EnrollmentPropertyLabel.Text = "Enrolled At: " + properties.FirstOrDefault().PropertyName;
                        }
                        else
                        {
                            EnrollmentPropertyLabel.Visibility = Visibility.Collapsed;
                        }

                        if (_clientManager.HasScheduledTours(Convert.ToInt64(objPlayerSearch.PlayerId)))
                        {
                            brdTr.Visibility = Visibility.Visible;
                        }
                        else
                            brdTr.Visibility = Visibility.Collapsed;

                        bdrInterest.Visibility = objAccountDetailsInfo.IsPlayerIntrested ? Visibility.Visible : Visibility.Collapsed;
                        brdIsDap.Visibility = objPlayerSearch.HasDAPPlan ? Visibility.Visible : Visibility.Collapsed;
                        brdIsMerged.Visibility = objPlayerSearch.IsPlayerMerged ? Visibility.Visible : Visibility.Collapsed;
                        if (playerExclusionStatus != null && playerExclusionStatus.Any())
                        {
                            var configurableStatus = playerExclusionStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == true).FirstOrDefault();
                            if (configurableStatus != null)
                            {
                                brdIsConfigurableExclusion.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                brdIsConfigurableExclusion.Visibility = Visibility.Collapsed;
                            }
                        }
                        else
                        {
                            brdIsConfigurableExclusion.Visibility = Visibility.Collapsed;
                        }
                        if (objAccountDetailsInfo.IsCredit)
                            brdCr.Visibility = Visibility.Visible;
                        else
                            brdCr.Visibility = Visibility.Collapsed;

                        if (objAccountDetailsInfo.IsLimited)
                            brdLt.Visibility = Visibility.Visible;
                        else
                            brdLt.Visibility = Visibility.Collapsed;

                        if (_objIncompleteFlags != null && _objIncompleteFlags.Count > ZERO_INT)
                            inComProfile.Visibility = Visibility.Visible;
                        else
                            inComProfile.Visibility = Visibility.Collapsed;
                        if (checkDNC)
                            brdDonot.Visibility = Visibility.Visible;
                        else
                            brdDonot.Visibility = Visibility.Collapsed;
                        if (checkDeceased)
                            brdDeceased.Visibility = Visibility.Visible;
                        else
                            brdDeceased.Visibility = Visibility.Collapsed;
                        if (brdTempAcVisible)
                            brdTempAc.Visibility = Visibility.Visible;
                        else
                            brdTempAc.Visibility = Visibility.Collapsed;
                        if (brdTempAddressVisible)
                            brdTempAddress.Visibility = Visibility.Visible;
                        else
                            brdTempAddress.Visibility = Visibility.Collapsed;
                        App.PlayersHostCollection = configWrapper.GetPlayerHostsByPlayerId(PlayerID);
                        App.HotelStayCollection = configWrapper.GetHotelStay(PlayerID);

                        if (App.PlayersHostCollection.Count > 0)
                        {
                            App.PlayersHostUserLocationCollection = App.PlayersHostCollection.Where(x => x.HostPropertyId == ClientManager.PropertyID).ToList();
                            bdrHost.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            App.PlayersHostUserLocationCollection = new List<PlayerHost>();
                            bdrHost.Visibility = Visibility.Collapsed;
                        }

                        if (ClientManager.IsPlayerCheckedIn(PlayerID))
                        {
                            bdrCheckedIn.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            bdrCheckedIn.Visibility = Visibility.Collapsed;
                        }

                        ADGroupFunctions functionHt = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWHOTELRESERVATION);
                        bdrCheckedIn.IsEnabled = functionHt != null ? true : false;

                        if (ClientManager.IsPlayerInHouse(PlayerID, ClientManager.PropertyID))
                        {
                            bdrInHouse.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            bdrInHouse.Visibility = Visibility.Collapsed;
                        }

                        // validates and updates the ctrl visibility
                        this.ValidateAndUpdateValidCtrlVisibility(PlayerID);

                        List<Ati.Buckets.Models.BO.BalanceExpiration> lstBalanceExpiration = ClientManager.GetPlayerBucketExceptions(PlayerID);
                        if (lstBalanceExpiration != null && lstBalanceExpiration.Any())
                        {
                            btnBucketBalanceException.Visibility = Visibility.Visible;
                            App.PlayerBalanceExpirationCollection = lstBalanceExpiration;
                        }
                        else
                        {
                            btnBucketBalanceException.Visibility = Visibility.Collapsed;
                        }
                        if (_clientManager.IsPlayerPinLocked(PlayerID))
                        {
                            brdIsPinLocked.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            brdIsPinLocked.Visibility = Visibility.Collapsed;
                        }

                        ADGroupFunctions resetFunction = objFunctions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_RESETPIN);
                        brdIsPinLocked.IsEnabled = resetFunction != null ? true : false;

                        ClientManager.BindBalanceSummary(lstPlayerInfo.IsPlayerMerged, ClientManager.PropertyID);

                        if (!lstPlayerInfo.IsPlayerMerged)
                        {
                            PointsToNextTierLabel.Content = string.Format("{0:n0}", Convert.ToInt64(objAccountDetailsInfo.PointsToNextTier));
                        }
                        else
                        {
                            PointsToNextTierLabel.Content = "0";
                        }
                        MissingInfoLabel.Text = ResourceFile.MissingInfo + objAccountDetailsInfo.MissingInfo;
                        FlagsLabel.Text = ResourceFile.Flags + objAccountDetailsInfo.Flag;
                        if (objAccountDetailsInfo.Linkplayers.Count == 0)
                        {
                            JumpedToLinkedAccountComboBox.IsEnabled = false;
                        }
                        else
                        {
                            JumpedToLinkedAccountComboBox.IsEnabled = true;
                            JumpedToLinkedAccountComboBox.ItemsSource = objAccountDetailsInfo.Linkplayers;
                            JumpedToLinkedAccountComboBox.DisplayMemberPath = FULL_NAME;
                            JumpedToLinkedAccountComboBox.SelectedValuePath = PLAYER_ID;
                        }
                        if (PlDashboardSubStackPanel.Visibility != Visibility.Visible)
                        {
                            ShowMenu(VIEW_PLAYER_DASHBOARD_STACKPANEL);
                        }

                        //DashBoardChoiceCreditsPanel.Visibility = showChoiceCredits ? Visibility.Visible : Visibility.Collapsed;

                        function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWPOINSTTONEXTTIER");
                        if (function == null)
                            DashBoardNextTierPanel.Visibility = Visibility.Collapsed;
                        else
                            DashBoardNextTierPanel.Visibility = Visibility.Visible;

                        function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWTIERPOINTSBALANCE");
                        if (function == null || string.IsNullOrEmpty(TierPointBucketDisplayName))
                        {
                            DashboardTierPoints.Visibility = Visibility.Collapsed;
                            DashboardTierPointsEarnedToday.Visibility = Visibility.Collapsed;
                            DashboardTierRetainPoints.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            DashboardTierPointsLabel.Text = $"{TierPointBucketDisplayName}:";
                            ShowBalance(DashboardTierPointsValue, TierPointBucketBalance);

                            DashboardTodaydTierPoints.Text = $"{TierPointBucketDisplayName} Earned Today: ";
                            ShowBalance(DashboardTodaysTierPointsValue, TierPointBucketEarnedTodaysBalance);

                            DashboardTierPoints.Visibility = Visibility.Visible;
                            DashboardTierPointsEarnedToday.Visibility = Visibility.Visible;

                            string PointsToRetainTier = "0";
                            var bucketPrecisionSymbol = GetBucketPrecisionWithSymbol();
                            PointsToRetainTier = GetFormatedBalance(objAccountDetailsInfo.PointsToRetainTier, bucketPrecisionSymbol.Item1, bucketPrecisionSymbol.Item2);

                            DashboardTierRetainPointsLabel.Text = $"{TIERPOINTRETAIN_COLUMN}:";
                            DashboardTierRetainPointsValue.Text = (!string.IsNullOrEmpty(Convert.ToDateTime(objAccountDetailsInfo.ExpirationDate).ToString("d")) && objAccountDetailsInfo.ExpirationDate != DateTime.MinValue && objAccountDetailsInfo.ExpirationDate != DateTime.MaxValue) ? $"{PointsToRetainTier} by {objAccountDetailsInfo.ExpirationDate.ToShortDateString()}" : $"{PointsToRetainTier}";
                            DashboardTierRetainPoints.Visibility = Visibility.Visible;
                        }

                        function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEW_PROMO_BALANCES);

                        if (function == null || string.IsNullOrEmpty(PromoBucketDisplayName))
                        {
                            DashboardPromoBucketPanel.Visibility = Visibility.Collapsed;
                            DashboardPromoBucketAwardsPanel.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            DashboardPromoPointsLabel.Text = $"{PromoBucketDisplayName}:";
                            ShowBalance(DashboardPromoPointsValue, PromoBucketBalance);

                            DashboardPromoAwards.Text = $"{PromoBucketDisplayName} Awards:";
                            ShowBalance(DashboardPromoAwardsValue, PromoBuckeAwardtBalance);

                            DashboardPromoBucketPanel.Visibility = Visibility.Visible;
                            DashboardPromoBucketAwardsPanel.Visibility = Visibility.Visible;
                        }

                        if (!string.IsNullOrEmpty(PrimaryPointBucketDisplayName))
                        {
                            if (!IsPrimaryPointConsolidatedBucket)
                            {
                                PrimaryPointBucketPanel1.Visibility = Visibility.Visible;
                                DashboardPrimaryPointsLabel.Text = $"{PrimaryPointBucketDisplayName}:";
                                ShowBalance(DashboardPrimaryPointsValue, PrimaryPointBucketBalance);
                                primaryPointBucketExpander.Visibility = Visibility.Collapsed;
                            }
                            else
                            {
                                PrimaryPointBucketPanel1.Visibility = Visibility.Collapsed;
                                primaryPointBucketExpander.Visibility = Visibility.Visible;
                                ShowBalance(primaryPointBucketExpander, PrimaryPointBucketDisplayName, PrimaryPointBucketBalance);
                                PrimaryPointSubBucketGrid.ItemsSource = PrimaryPointsSubBuckets;
                            }
                            PrimaryPointBucketPanel2.Visibility = Visibility.Visible;
                            PrimaryPointBucketPanel3.Visibility = Visibility.Visible;

                            DashboardTodaysPrimaryPoints.Text = $"{PrimaryPointBucketDisplayName} Earned Today:";
                            ShowBalance(DashboardTodaysPrimaryPointsValue, PrimaryPointBucketEarnedToday);

                            DashboardPrimaryPointsAwards.Text = $"{PrimaryPointBucketDisplayName} Awards:";
                            ShowBalance(DashboardTierPointsAwardsValue, PrimaryPointBucketAwards);
                        }
                        else
                        {
                            PrimaryPointBucketPanel1.Visibility = Visibility.Collapsed;
                            PrimaryPointBucketPanel2.Visibility = Visibility.Collapsed;
                            PrimaryPointBucketPanel3.Visibility = Visibility.Collapsed;
                            primaryPointBucketExpander.Visibility = Visibility.Collapsed;
                        }

                        function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWCOMPSBALANCE");
                        if (!string.IsNullOrEmpty(CompOnOasisBucketDisplayName) && function != null)
                        {
                            if (!IsCompOnOasisConsolidatedBucket)
                            {
                                oasisCompBucketExpander.Visibility = Visibility.Collapsed;
                                OasisCompBucketPanel.Visibility = Visibility.Visible;
                                DashboardOasisCompBucketLabel.Text = $"{CompOnOasisBucketDisplayName}:";
                                ShowBalance(DashboardOasisCompBucketValue, CompOnOasisBucketBalance);
                            }
                            else
                            {
                                OasisCompBucketPanel.Visibility = Visibility.Collapsed;
                                oasisCompBucketExpander.Visibility = Visibility.Visible;
                                ShowBalance(oasisCompBucketExpander, CompOnOasisBucketDisplayName, CompOnOasisBucketBalance);

                                OasisCompSubBucketGrid.ItemsSource = CompOnOasisSubBuckets;
                            }
                            OasisCompBucketEarnedTodayLabel.Text = $"{CompOnOasisBucketDisplayName} Earned Today:";
                            ShowBalance(OasisCompBucketEarnedTodayValue, CompOnOasisBucketEarnedToday);

                            OasisCompBucketAwardsLabel.Text = $"{CompOnOasisBucketDisplayName} Awards:";
                            ShowBalance(OasisCompBucketAwardsValue, CompOnOasisBucketAwards);

                            OasisCompBucketEarnedTodayPanel.Visibility = Visibility.Visible;
                            OasisCompBucketAwardsPanel.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            OasisCompBucketPanel.Visibility = Visibility.Collapsed;
                            oasisCompBucketExpander.Visibility = Visibility.Collapsed;
                            OasisCompBucketEarnedTodayPanel.Visibility = Visibility.Collapsed;
                            OasisCompBucketAwardsPanel.Visibility = Visibility.Collapsed;
                        }

                        //Hiding Tier Information in case of exclusion, archival and deceased                       
                        if (checkDeceased || archived || (objPlayerSearch.HasDAPPlan && !HasDapOverridePermissionGranted))
                        {
                            DashBoardNextTierPanel.Visibility = Visibility.Collapsed;
                            DashboardTierPoints.Visibility = Visibility.Collapsed;
                            DashboardTierRetainPoints.Visibility = Visibility.Collapsed;
                            StatusLabel.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            DashBoardNextTierPanel.Visibility = Visibility.Visible;
                            DashboardTierPoints.Visibility = Visibility.Visible;
                            DashboardTierRetainPoints.Visibility = Visibility.Visible;
                            StatusLabel.Visibility = Visibility.Visible;
                        }

                        ClientManager.logEvent(LogLevel.INFO, ResourceFile.DashboardLoaded);
                    }));

                //show IsPromoFz if account is Frozen account
                IsPromoFz.Visibility = ClientManager.FrozenBuckets.Any() ? Visibility.Visible : Visibility.Collapsed;
                btnGF.Visibility = ClientManager.FrozenGroups.Any() ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                if (ClientManager.CheckDeceasedFlag(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId)) || objPlayerSearch.IsPlayerMerged || objPlayerSearch.HasDAPPlan)
                    ClientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, INACTIVE, true, LOYALTYLITE_DASHBOARD);
                else
                    ClientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, ACTIVE, true, LOYALTYLITE_DASHBOARD);

                ClientManager.logEvent(LogLevel.ERROR, "Error in DashBoardLoading function in uctlHome :" + ex.ToString());
            }
        }

        /// <summary>
        ///  Validates and updates the ctrl visibility
        /// </summary>
        /// <param name="playerID">The player identifier</param>
        private void ValidateAndUpdateValidCtrlVisibility(long playerID)
        {
            var playerFlags = ClientManager.GetPlayerExternalFlags(playerID);

            bdrWallet.Visibility = !playerFlags.IsNullOrEmpty()
                                    && playerFlags.Any(x => x.Equals(PlayerFlagType.Wallet.GetDescription(),
                                                                    StringComparison.InvariantCultureIgnoreCase))
                                    ? Visibility.Visible : Visibility.Collapsed;
            bdrPbtCash.Visibility = !playerFlags.IsNullOrEmpty()
                                    && playerFlags.Any(x => x.Equals(PlayerFlagType.PBTCash.GetDescription(),
                                                                    StringComparison.InvariantCultureIgnoreCase))
                                    ? Visibility.Visible : Visibility.Collapsed;
            bdrFO.Visibility = !playerFlags.IsNullOrEmpty()
                                    && playerFlags.Any(x => x.Equals(PlayerFlagType.Frozen.GetDescription(),
                                                                    StringComparison.InvariantCultureIgnoreCase))
                                    ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Handles the Click event of the CancelButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UserIDTextBox.Clear();
                PasswordTextBox.Clear();
                DomainComboBox.SelectedIndex = -1;
                SaveDomainNameCheckbox.IsChecked = false;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome CancelButton_Click -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the SearchPlayerStackPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs" /> instance containing the event data.</param>
        private void SearchPlayerStackPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                SearchPlayerBorderStackPanel.Visibility = SearchPlayerStackPanel.Visibility;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome SearchPlayerStackPanel_IsVisibleChanged -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ViewPlayerDashboardStackPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs" /> instance containing the event data.</param>
        private void ViewPlayerDashboardStackPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                ViewPlayerDashboardBorderStackPanel.Visibility = ViewPlayerDashboardStackPanel.Visibility;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome ViewPlayerDashboardStackPanel_IsVisibleChanged -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the PlayerActionsStackPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs" /> instance containing the event data.</param>
        private void PlayerActionsStackPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                PlayerActionsBorderStackPanel.Visibility = PlayerActionsStackPanel.Visibility;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome PlayerActionsStackPanel_IsVisibleChanged -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the PlayerHistoryStackPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs" /> instance containing the event data.</param>
        private void PlayerHistoryStackPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                PlayerHistoryBorderStackPanel.Visibility = PlayerHistoryStackPanel.Visibility;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome PlayerHistoryStackPanel_IsVisibleChanged -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the PatronMatchxamGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CellClickedEventArgs" /> instance containing the event data.</param>
        private void PatronMatchxamGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            try
            {
                XamGrid _XamDataGrid = (XamGrid)sender;
                ClientManager.objPlayerSearch = (PlayerSearch)_XamDataGrid.ActiveItem;
                ClientManager.logEvent(LogLevel.INFO, "Player details fetched from grid for dashboardloading");

                if (ClientManager.objPlayerSearch != null)
                {
                    LoadExpiredIDPopup(ClientManager.objPlayerSearch);
                    var comments = _clientManager.GetComment(ClientManager.objPlayerSearch.PlayerId);
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWCOMMENTS);
                    if (comments != null && comments.Count > 0 && function != null)
                    {
                        brdCommentCount.Visibility = Visibility.Visible;
                        CommentCount.Text = comments.Count.ToString();
                        if (comments.Any(x => x.TopPriority > 0))
                        {
                            ModalPopUpHolder.Visibility = Visibility.Collapsed;
                            ClientManager.IsTopPriority = true;
                            Show_UserControl(UIHelper.PLAYERCOMMENT);
                        }
                    }
                    DashBoardLoading(ClientManager.objPlayerSearch);
                    PatronMatchPanel.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in PatronMatchxamGrid_CellClicked function in uctlHome -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the JumpedToLinkedAccountComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs" /> instance containing the event data.</param>
        private void JumpedToLinkedAccountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                string[] Id = JumpedToLinkedAccountComboBox.SelectedValue.ToString().Split(new Char[] { ',' });

                var info = new PlayerInfo();

                info.UniversalPlayerId = Id[1].Trim().ToString();
                var searchPlayer = _clientManager.searchPlayer(info);
                if (searchPlayer != null && searchPlayer.Count > 0)
                {
                    ClientManager.objPlayerSearch = searchPlayer.First();
                    DashBoardLoading(ClientManager.objPlayerSearch);
                    ClientManager.logEvent(LogLevel.INFO, "Jumped to linked account with PlayerId - " + ClientManager.objPlayerSearch.PlayerId);
                }
                else
                    ClientManager.logEvent(LogLevel.ERROR, "Unable to jump to linked account with PlayerId - " + ClientManager.objPlayerSearch.PlayerId);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in JumpedToLinkedAccountComboBox_SelectionChanged function in uctlHome -->" + ex.ToString());
            }
        }

        #region  CODE FOR SCREEN SCRAPPER

        /// <summary>
        /// Sets the timers.
        /// </summary>
        private void SetTimers()
        {
            try
            {
                if (PageTimer == null)
                {
                    PageTimer = new System.Timers.Timer();
                    //string refreshTime = "5";
                    int refreshTime = ClientManager.getTimerInterval();
                    try
                    {
                        if (refreshTime > 0)
                        {
                            PageTimer.Interval = refreshTime * 1000;
                        }
                        else
                        {
                            PageTimer.Interval = 5 * 1000;
                        }
                    }
                    catch
                    {
                        PageTimer.Interval = 5 * 1000;
                    }
                    PageTimer.Elapsed += new System.Timers.ElapsedEventHandler(PageTimer_Elapsed);
                    PageTimer.Enabled = true;
                    PageTimer.Start();
                }

                //HostConnect timer
                if (HostConnectTimer == null)
                {
                    HostConnectTimer = new System.Timers.Timer();
                    //string refreshTime = "5";
                    int refreshTime = ClientManager.getTimerInterval();
                    try
                    {
                        HostConnectTimer.Interval = 30 * 1000;
                    }
                    catch
                    {
                        HostConnectTimer.Interval = 30 * 1000;
                    }
                    HostConnectTimer.Elapsed += new System.Timers.ElapsedEventHandler(HostConnectTimer_Elapsed);
                    HostConnectTimer.Enabled = true;
                    HostConnectTimer.Start();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Sets the ati timer.
        /// </summary>
        private void SetATITimer()
        {
            //HostConnect timer
            if (HostConnectTimer == null)
            {
                HostConnectTimer = new System.Timers.Timer();
                int refreshTime = ClientManager.getTimerInterval();
                try
                {
                    HostConnectTimer.Interval = 5 * 1000;
                }
                catch
                {
                    HostConnectTimer.Interval = 5 * 1000;
                }
                HostConnectTimer.Elapsed += new System.Timers.ElapsedEventHandler(ATITimer_Elapsed);
                HostConnectTimer.Enabled = true;
                HostConnectTimer.Start();
            }
        }

        /// <summary>
        /// Stops the timers.
        /// </summary>
        private void StopTimers()
        {
            try
            {
                if (PageTimer != null && PageTimer.Enabled)
                {
                    PageTimer.Enabled = false;
                    PageTimer.Stop();

                    PageTimer.Dispose();
                    PageTimer = null;
                }

                if (HostConnectTimer.Enabled)
                {
                    HostConnectTimer.Enabled = false;
                    HostConnectTimer.Stop();

                    HostConnectTimer.Dispose();
                    HostConnectTimer = null;
                }
            }
            catch
            {
            }
        }
        /// <summary>
        /// Handles the Elapsed event of the ATITimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs" /> instance containing the event data.</param>
        private void ATITimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    try
                    {
                        if (DockableControl.IsUserLocked)
                        {
                            App.ScreenScrapEnabled = ATIScreenScraper.GetInstance().PerformMonitor();
                        }
                        else
                        {
                            ATIScreenScraper.GetInstance().ClearPlayerID();
                        }

                    }
                    catch { }
                }));
            }
            catch { }
        }

        /// <summary>
        /// Handles the Elapsed event of the HostConnectTimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs" /> instance containing the event data.</param>
        private void HostConnectTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    try
                    {
                        Process[] processes = Process.GetProcessesByName(Win32Native.TARGET_WINDOW_CLASS);
                        if (processes != null)
                        {
                            if (processes.Length > 0)
                            {
                                if (App.AdjustScreenEnabled == false)
                                {
                                    if (lockHostTimer == false)
                                    {
                                        ClientManager.ConnectHost();
                                    }
                                }
                            }
                            else
                            {
                                App.AdjustScreenEnabled = false;
                            }
                        }
                    }
                    catch { }
                }));
            }
            catch { }
        }
        /// <summary>
        /// Handles the Elapsed event of the PageTimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs" /> instance containing the event data.</param>
        private void PageTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    try
                    {
                        if (App.ScreenManualDef == ClientManager.getReservationScreen())
                        {
                        }
                        else
                        {
                            string FieldValue = ClientManager.getScreendata(objPageinfo);
                            if (FieldValue != App.FieldValue)
                            {
                                ClientManager.logEvent(LogLevel.INFO, "Data retrieved from iseries, " + FieldValue);
                                if (FieldValue.Contains("Error") || FieldValue.Contains("Eror"))
                                {
                                }
                                else
                                {
                                    if (LockScreenScrap == false)
                                    {
                                        if (!String.IsNullOrEmpty(FieldValue))
                                        {
                                            if (FieldValue.Trim() != "")
                                            {
                                                App.FieldValue = FieldValue;

                                                PlayerIDTextBox.Text = FieldValue;
                                                PlayerSearchButton_Click(new object(), new RoutedEventArgs());
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        App.ScreenManualDef = string.Empty;
                    }
                }));
            }
            catch { }
        }

        #endregion

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                StopTimers();
                ClientManager.DisConnectHost();
                ClientManager.logEvent(LogLevel.INFO, "Home Control Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlHome UserControl_Unloaded -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnApplicationExit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnApplicationExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown(0);
        }

        /// <summary>
        /// Handles the Click event of the ToggleButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            DockableControl.IsAppLocked = toggleButton.IsChecked == true;
            ClientManager.IsAppLocked = toggleButton.IsChecked == true;
            ClientManager.lastMainWindowWidth = 0;
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the brdCommentCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void brdCommentCount_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
            {
                App.getMessage("DAPPlDeny");
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerComment, this.Parent))
            {
                return;
            }
            else
            {
                Show_UserControl(UIHelper.PLAYERCOMMENT);
            }
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the bdrInterest control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void bdrInterest_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
            {
                App.getMessage("DAPPlDeny");
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.PlayerInterest, this.Parent))
            {
                return;
            }
            else
            {
                Show_UserControl(UIHelper.PLAYERINTERESTS);
            }
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the BdrHost control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void BdrHost_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.PLAYERHOSTS);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the brdIsDap control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void brdIsDap_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.IsReadOnlyExclusion = true;
            Show_UserControl(UIHelper.ManagePlayerExclusions);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the brdIsMerged control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void brdIsMerged_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                // lookup merge survivor
                var survivor = _clientManager.GetMergeSurvivor(ClientManager.AccountDetails.PlayerId);

                if (survivor != null && survivor.PlayerID > 0)
                {
                    ClientManager.logEvent(LogLevel.INFO, String.Format("Found merge survivor of {0} for playerID {1} ", survivor.UniversalPlayerID, ClientManager.AccountDetails.PlayerId));
                    var info = new PlayerInfo();

                    info.UniversalPlayerId = survivor.UniversalPlayerID;
                    var searchPlayer = _clientManager.searchPlayer(info);
                    if (searchPlayer != null && searchPlayer.Count > 0)
                    {
                        ClientManager.objPlayerSearch = searchPlayer.First();
                        DashBoardLoading(ClientManager.objPlayerSearch);
                        return;
                    }
                }

                App.getMessage("NoMrgSurv");
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;

                ClientManager.logEvent(LogLevel.INFO, "Did not find merge survivor for playerID - " + ClientManager.AccountDetails.PlayerId);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, String.Format("Failed to lookup merge survivor {0} : {1}", ClientManager.AccountDetails.PlayerId, ex.ToString()));
            }
        }
        /// <summary>
        /// Handles the MouseLeftButtonUp event of the IN control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void IN_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.FlagIncompleteProfilePopUp);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the NC control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void NC_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.FlagDoNotContactPopUp);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the DC control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void DC_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.FlagDeceasedPlayerPopUp);
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the ID control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void ID_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.IDExpiredPopup);
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the Tm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void Tm_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.TempAccount = true;
            Show_UserControl(UIHelper.TempAccountPopup);
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the Sa control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void Sa_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.TempAddressPopup);
        }

        /// <summary>
        /// Handles the Click event of the ChangePassLink control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void ChangePassLink_Click(object sender, RoutedEventArgs e)
        {
            Show_UserControl(UIHelper.ChangePasswordPopup);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the CR control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void CR_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.CreditPopup);

        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the TR control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void TR_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.TrPopUP);

        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the LT control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void LT_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.LimitedPopup);
        }
        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the Prop86 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void Prop86_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.IsReadOnlyExclusion = true;
            Show_UserControl(UIHelper.ManagePlayerExclusions);
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the IsPromoFz control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void IsPromoFz_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.PlayerFrozenAccount);
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the GF control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void GF_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.PlayerFrozenGroups);
        }
        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the IsArchived control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void IsArchived_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.PlayerArchivalStatus);
        }
        private void PhoneTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void bdrCheckedIn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.HOTELSTAY);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the TextBlock control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void TextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
            {
                App.getMessage("DAPPlDeny");
                UIHelper.RemoveAndLoadComponent(ModalPopUpHolderInner, UIHelper.MESSAGEBOX);
                ModalPopUpHolder.Visibility = Visibility.Visible;
                ModalPopUpHolderInner.Visibility = Visibility.Visible;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.UnlockPin, this.Parent))
            {
                return;
            }
            else
            {
                App.ResetBadPin = true;
                App.PinStatus = "RESET PIN";
                Show_UserControl(UIHelper.ADDRESETPIN);
            }
        }

        /// <summary>
        /// Handles the OnMouseLeftButtonUp event of the Fl button for player configurable exclusion.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void brdIsConfigurableExclusion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWCONFIGUREDEXCLUSIONPLAYER);
            if (function == null)
            {
                ClientManager.Message = ResourceFile.UnAuthorizedAccess;
                ClientManager.Title = ResourceFile.ConfigurableExclusionAlertTitle;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                ClientManager.IsReadOnlyExclusion = true;
                Show_UserControl(UIHelper.ManagePlayerExclusions);
            }
        }
        private void TextBlock_MouseLeftButtonUp_BalanceException(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.BALANCEEXPIRATIONEXCEPTIONPOPUP);
        }

        private bool IsDAPPlayer()
        {
            bool isDap = false;
            List<PlayerExclusionFlagStatus> playerExclusionStatus = _clientManager.GetPatronExclusionStatus(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), DateTimeOffset.Now);
            if (playerExclusionStatus != null && playerExclusionStatus.Any())
            {
                var playerExclusionDap = playerExclusionStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                isDap = playerExclusionDap != null ? true : false;
            }
            else
            {
                isDap = false;
            }
            return isDap;
        }

        private void ShowBalance(Label controlId, string balance)
        {
            if (balance.Contains("-"))
            {
                controlId.Content = $"({balance.Replace("-", string.Empty)})";
                controlId.Foreground = Brushes.Red;
            }
            else
            {
                controlId.Content = balance;
            }
        }

        private void ShowBalance(Expander controlId, string displayName, string balance)
        {
            if (balance.Contains("-"))
            {
                controlId.Header = $"{displayName}: ({balance.Replace("-", string.Empty)})";
                controlId.Foreground = Brushes.Red;
            }
            else
            {
                controlId.Header = $"{displayName}: {balance}";
            }
        }

        private void MR_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.Title = GlobalConstants.MergeErrorFlag;
            ClientManager.Message = Merge_Error_Flag_Message;
            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
        }

        private Tuple<short, string> GetBucketPrecisionWithSymbol()
        {
            var bucketInfoCollection = ClientManager.BucketInfoCollection;
            var bucketViewInfoCollection = ClientManager.AllBucketViews;
            int primaryBucketId = 0;

            if (bucketInfoCollection != null)
            {
                var pointBucketViewId = bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(GlobalConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;
                var bucketViewIds = new List<int>();
                if (pointBucketViewId != 0)
                    bucketViewIds.Add(pointBucketViewId);

                var tierPointBucketView = bucketViewInfoCollection.SingleOrDefault(b => b.Id.Equals(pointBucketViewId));

                foreach (var bucket in tierPointBucketView.BucketInfo)
                {
                    if (bucket.IsPrimaryBucket)
                        primaryBucketId = bucket.Id;
                }

                var bucketInfo = bucketInfoCollection.SingleOrDefault(b => b.ID == primaryBucketId);

                if (bucketInfo != null)
                {
                    return new Tuple<short, string>(bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                }
            }

            return new Tuple<short, string>(0, null);
        }

        /// <summary>
        /// Handles the Click event of the PlayerSearchButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        private void PlayerSearchEnter_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            PlayerSearchButton_Click(new object(), new RoutedEventArgs());
            e.Handled = true;
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the PC control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void PC_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.PBTCashPopup);
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the FO control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs" /> instance containing the event data.</param>
        private void FO_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.FOPopUp);
        }

        private void GP_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.PlayerGroupParticipationFlags = _participationFlags.Where(x => x.IsEarner.HasValue && !x.IsEarner.Value && x.IsRedeemer.HasValue && !x.IsRedeemer.Value).ToList();
            Show_UserControl(UIHelper.PlayerGroupsFlagTypePopup);
        }
        private void BE_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.BucketBalanceExpirationList = _bucketbalanceExpiration;
            Show_UserControl(UIHelper.BucketBalanceExpiration);
        }
        private void GR_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.PlayerGroupParticipationFlags = _participationFlags.Where(x => x.IsRedeemer.HasValue && x.IsRedeemer.Value).ToList();
            Show_UserControl(UIHelper.PlayerGroupsFlagTypePopup);
        }
        private void GE_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientManager.PlayerGroupParticipationFlags = _participationFlags.Where(x => x.IsEarner.HasValue && x.IsEarner.Value).ToList();
            Show_UserControl(UIHelper.PlayerGroupsFlagTypePopup);
        }

        private void MA_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.MobileAccountPopup);
        }
        private void TA_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Show_UserControl(UIHelper.TransationArchivingPopup);
        }
    }
}
