using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Business.CacheHelper;
using ATI.Loyalty.WebApp.Business.DAL;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Entity.Enums;
using ATI.Loyalty.WebApp.Player_Enrollment;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using BUSINESS.SyncPlayer;
using DocumentFormat.OpenXml.Bibliography;
using Entity;
using Infragistics.Web.UI.EditorControls;
using Infragistics.Web.UI.LayoutControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using dBUtil = ATI.Loyalty.Common.Shared.Utilities.DBUtil;
using EncryptionUtil = ATI.Loyalty.WebApp.Business.EncryptionUtil;
using extensionInvoke = ATI.Loyalty.Common.Shared.Utilities.ExtensionInvoke;

namespace ATI.Loyalty.WebApp
{
    public partial class EnrollNewPlayer : BasePage
    {
        #region Constants
        /// <summary>
        /// The playerpin
        /// </summary>
        private const string PLAYERPIN = "PlayerPIN";
        /// <summary>
        /// The defaultprop
        /// </summary>
        private const string DEFAULTPROP = "DefaultProp";
        /// <summary>
        /// The isssn
        /// </summary>
        private const string ISSSN = "IsSSN";

        private const string ssnMaskedValue = "XXX-XX-XXXX";
        /// <summary>
        /// The SSN
        /// </summary>
        private const string SSN = "SSN";
        /// <summary>
        /// The enrollment property name
        /// </summary>
        private const string EnrollmentPropertyName = "Enrollment Property";
        /// <summary>
        /// The noidacceptssn
        /// </summary>
        private const string NOIDACCEPTSSN = ",No identification accept SSN.";
        /// <summary>
        /// The mmddyyyy
        /// </summary>
        private const string MMDDYYYY = "MM/dd/yyyy";
        /// <summary>
        /// The dobdoesnotmatch
        /// </summary>
        private const string DOBDOESNOTMATCH = ",DOB does not match.";
        /// <summary>
        /// The negone
        /// </summary>
        private const string NEGONE = "-1";
        /// <summary>
        /// The gendoesnotmatch
        /// </summary>
        private const string GENDOESNOTMATCH = ",Gender does not match.";
        /// <summary>
        /// The mode
        /// </summary>
        private const string MODE = "Mode";
        /// <summary>
        /// The edit
        /// </summary>
        private const string EDIT = "Edit";
        private const string ONEPRIMARYALLOWED = ",More than one primary identification checked.";
        private int ONERECORD = 1;

        /// <summary>
        /// The notpossdupaccnt
        /// </summary>
        private const string NOTPOSSDUPACCNT = "NOTIFICATION - POSSIBLE DUPLICATE ACCOUNT";

        /// <summary>
        /// The configva l1
        /// </summary>
        private const string CONFIGVAL1 = "ConfigValue1";
        /// <summary>
        /// The y
        /// </summary>
        private const string Y = "Y";
        /// <summary>
        /// The somethingwentwrong
        /// </summary>
        private const string SOMETHINGWENTWRONG = "Something went wrong.";
        /// <summary>
        /// The notification
        /// </summary>
        private const string NOTIFICATION = "NOTIFICATION";

        /// <summary>
        /// The authorization
        /// </summary>
        private const string AUTHORIZATION = "AUTHORIZATION";

        /// <summary>
        /// The zero
        /// </summary>
        private const string ZERO = "0";
        /// <summary>
        /// The strunivid
        /// </summary>
        private const string STRUNIVID = "str_UniversalPlayerID";
        /// <summary>
        /// The usersessiondata
        /// </summary>
        private const string USERSESSIONDATA = "UserSessionData";
        /// <summary>
        /// The identificationtypeid
        /// </summary>
        private const string IDENTIFICATIONTYPEID = "IdentificationTypeID";
        /// <summary>
        /// The syncplayerpin
        /// </summary>
        private const string SYNCPLAYERPIN = "SyncPlayerPin";
        /// <summary>
        /// The enrollnewplayer
        /// </summary>
        private const string ENROLLNEWPLAYER = "EnrollNewPlayer";
        /// <summary>
        /// The enrollmenterror
        /// </summary>
        private const string ENROLLMENTERROR = "Enrollment cannot be completed. Please see<span style='color: red;'> red </span>outlined fields for missing or incorrect information.";
        /// <summary>
        /// The enrollmenterror normal
        /// </summary>
        private const string ENROLLMENTERROR_NORMAL = "Enrollment cannot be completed. Please see fields for missing or incorrect information.";
        /// <summary>
        /// The enroll
        /// </summary>
        private const string ENROLL = "Enroll";
        /// <summary>
        /// The playerid
        /// </summary>
        private const string PLAYERID = "PlayerId";
        /// <summary>
        /// The enrollprint
        /// </summary>
        private const string ENROLLPRINT = "EnrollPrint";
        /// <summary>
        /// The playerdashboard
        /// </summary>
        private const string PLAYERDASHBOARD = "PlayerDashBoard.aspx?UPlayerId=";
        /// <summary>
        /// The amp playerid
        /// </summary>
        private const string AMP_PLAYERID = "&PlayerId=";
        /// <summary>
        /// The ignore save
        /// </summary>
        private const string IGNORE_SAVE = "IgnoreAndSave";
        /// <summary>
        /// The playerpin caps
        /// </summary>
        private const string PLAYERPIN_CAPS = "PLAYERPIN";

        /// <summary>
        /// The secondary authentication configuration code
        /// </summary>
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";

        /// <summary>
        /// The yes
        /// </summary>
        private const string YES = "Y";

        private const string PROPERTY_ID = "PropertyID";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string PROPERTY_DAP = "PROPERTYDAP";
        private const string KIOSK_ENROLLMENT_TYPE = "KIOSK_ENROLLMENT_TYPE";
        private const string CARD_SWIPE_SERVICE_URL = "TokenworksCardReaderServiceUrl";
        private const string CARD_SWIPE_SERVICE_URL_EXTENSION = "/CardService";
        private const char BACKSLASH = '/';
        private const string SSN_FORMAT_MSG = "SSN_FORMAT_MSG";
        #endregion

        #region ""      Variable        ""
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;
        /// <summary>
        /// The information
        /// </summary>
        PlayerInfo Info;
        /// <summary>
        /// The string universal player identifier
        /// </summary>
        string str_UniversalPlayerID = string.Empty;
        /// <summary>
        /// The temporary list
        /// </summary>
        private Dictionary<Guid, string> tempList = new Dictionary<Guid, string>();
        /// <summary>
        /// The temporary ids
        /// </summary>
        private Dictionary<Guid, long> tempIds = new Dictionary<Guid, long>();
        IExclusionManager _exclusionManager;
        /// <summary>
        /// The enrollment manager
        /// </summary>
        private EnrollmentManager _enrollmentManager = new EnrollmentManager();

        /// <summary>
        /// The property identifier
        /// </summary>
        private long? propertyID;

        AccessControlManager _accessControlManager = new AccessControlManager();
        /// <summary>
        /// Gets or sets the address identifier.
        /// </summary>
        /// <value>The address identifier.</value>
        public long AddressId { get; set; }
        /// <summary>
        /// Gets or sets the email identifier.
        /// </summary>
        /// <value>The email identifier.</value>
        public long EmailId { get; set; }
        /// <summary>
        /// Gets or sets the telephone identifier.
        /// </summary>
        /// <value>The telephone identifier.</value>
        public long TelephoneId { get; set; }
        /// <summary>
        /// Gets or sets the SMS identifier.
        /// </summary>
        /// <value>The SMS identifier.</value>
        public long SMSId { get; set; }
        /// <summary>
        /// Gets or sets the social identifier.
        /// </summary>
        /// <value>The social identifier.</value>
        public long SocialId { get; set; }

        private string ExistingSSNText
        {
            get => Session[GetSSNKey()] as string;
            set => Session[GetSSNKey()] = value;
        }

        private string GetSSNKey()
        {
            if (ViewState["SSNKey"] == null)
            {
                ViewState["SSNKey"] = Guid.NewGuid().ToString();
            }

            return "ExistingSSNText_" + ViewState["SSNKey"];
        }

        PlayerManager objPlayerManager;

        private long SecondaryAuth_DefaultProperty;
        /// <summary>
        /// Gets or sets the identification ids.
        /// </summary>
        /// <value>The identification ids.</value>
        public Dictionary<Guid, long> IdentificationIds
        {
            get { return ViewState["IdentificationIds"] != null ? (Dictionary<Guid, long>)ViewState["IdentificationIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["IdentificationIds"] = value; }
        }
        /// <summary>
        /// Gets or sets the address ids.
        /// </summary>
        /// <value>The address ids.</value>
        public Dictionary<Guid, long> AddressIds
        {
            get { return ViewState["AddressIds"] != null ? (Dictionary<Guid, long>)ViewState["AddressIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["AddressIds"] = value; }
        }
        /// <summary>
        /// Gets or sets the telephone ids.
        /// </summary>
        /// <value>The telephone ids.</value>
        public Dictionary<Guid, long> TelephoneIds
        {
            get { return ViewState["TelephoneIds"] != null ? (Dictionary<Guid, long>)ViewState["TelephoneIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["TelephoneIds"] = value; }
        }
        /// <summary>
        /// Gets or sets the email ids.
        /// </summary>
        /// <value>The email ids.</value>
        public Dictionary<Guid, long> EmailIds
        {
            get { return ViewState["EmailIds"] != null ? (Dictionary<Guid, long>)ViewState["EmailIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["EmailIds"] = value; }
        }
        /// <summary>
        /// Gets or sets the social ids.
        /// </summary>
        /// <value>The social ids.</value>
        public Dictionary<Guid, long> SocialIds
        {
            get { return ViewState["SocialIds"] != null ? (Dictionary<Guid, long>)ViewState["SocialIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["SocialIds"] = value; }
        }
        /// <summary>
        /// Gets or sets the SMS ids.
        /// </summary>
        /// <value>The SMS ids.</value>
        public Dictionary<Guid, long> SmsIds
        {
            get { return ViewState["SmsIds"] != null ? (Dictionary<Guid, long>)ViewState["SmsIds"] : new Dictionary<Guid, long>(); }
            set { ViewState["SmsIds"] = value; }
        }

        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>The player identifier.</value>
        public long PlayerId { get { return ViewState[PLAYERID] != null ? (long)ViewState[PLAYERID] : 0; } set { ViewState[PLAYERID] = value; } }
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>The universal player identifier.</value>
        public string UniversalPlayerId
        {
            get
            {
                return ViewState["UniversalPlayerId"] != null ? (string)ViewState["UniversalPlayerId"] : string.Empty;
            }
            set
            {
                ViewState["UniversalPlayerId"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the enrollment type list.
        /// </summary>
        /// <value>The enrollment type list.</value>
        public DataSet EnrollmentTypeList
        {
            get
            {
                return ViewState["EnrollmentTypeList"] != null ? (DataSet)ViewState["EnrollmentTypeList"] : new DataSet();
            }
            set
            {
                ViewState["EnrollmentTypeList"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the enrollment type fields.
        /// </summary>
        /// <value>The enrollment type fields.</value>
        public EnrollmentTypeCriteria EnrollmentTypeFields
        {
            get
            {
                return ViewState["EnrollmentTypeFields"] != null ? (EnrollmentTypeCriteria)ViewState["EnrollmentTypeFields"] : new EnrollmentTypeCriteria();
            }
            set
            {
                ViewState["EnrollmentTypeFields"] = value;
            }
        }
        /// <summary>
        /// Gets or sets the other criterias.
        /// </summary>
        /// <value>The other criterias.</value>
        public OtherCriteria OtherCriterias
        {
            get
            {
                return ViewState["OtherCriterias"] != null ? (OtherCriteria)ViewState["OtherCriterias"] : new OtherCriteria();
            }
            set
            {
                ViewState["OtherCriterias"] = value;
            }
        }
        public List<EnrollmentDefault> EnrollmentDefaultList
        {
            get
            {
                return ViewState[GlobalConstants.ENROLLMENT_DEFAULT] != null ? (List<EnrollmentDefault>)ViewState[GlobalConstants.ENROLLMENT_DEFAULT] : new List<EnrollmentDefault>();
            }
            set
            {
                ViewState[GlobalConstants.ENROLLMENT_DEFAULT] = value;
            }
        }
        /// <summary>
        /// Gets or sets the duplicate criterias.
        /// </summary>
        /// <value>The duplicate criterias.</value>
        public DuplicateCriteria DuplicateCriterias
        {
            get
            {
                return ViewState["DuplicateCriterias"] != null ? (DuplicateCriteria)ViewState["DuplicateCriterias"] : new DuplicateCriteria();
            }
            set
            {
                ViewState["DuplicateCriterias"] = value;
            }
        }

        public List<PlayerAddress> PlayerAddressesViewState
        {
            get => ViewState["PlayerAddressViewState"] != null ? (List<PlayerAddress>)ViewState["PlayerAddressViewState"] : new List<PlayerAddress>();
            set => ViewState["PlayerAddressViewState"] = value;
        }

        public List<PlayerEmail> PlayerEmailAddressesViewState
        {
            get => ViewState["EmailAddressViewState"] != null ? (List<PlayerEmail>)ViewState["EmailAddressViewState"] : new List<PlayerEmail>();
            set => ViewState["EmailAddressViewState"] = value;
        }

        /// <summary>
        /// Gets or sets the identification list.
        /// </summary>
        /// <value>The identification list.</value>
        public Dictionary<Guid, string> IdentificationList
        {
            get { return ViewState["Identification"] != null ? (Dictionary<Guid, string>)ViewState["Identification"] : new Dictionary<Guid, string>(); }
            set { ViewState["Identification"] = value; }
        }
        /// <summary>
        /// Gets or sets the address list.
        /// </summary>
        /// <value>The address list.</value>
        public Dictionary<Guid, string> AddressList
        {
            get { return ViewState["Address"] != null ? (Dictionary<Guid, string>)ViewState["Address"] : new Dictionary<Guid, string>(); }
            set { ViewState["Address"] = value; }
        }
        /// <summary>
        /// Gets or sets the telephone list.
        /// </summary>
        /// <value>The telephone list.</value>
        public Dictionary<Guid, string> TelephoneList
        {
            get { return ViewState["Telephone"] != null ? (Dictionary<Guid, string>)ViewState["Telephone"] : new Dictionary<Guid, string>(); }
            set { ViewState["Telephone"] = value; }
        }
        /// <summary>
        /// Gets or sets the email list.
        /// </summary>
        /// <value>The email list.</value>
        public Dictionary<Guid, string> EmailList
        {
            get { return ViewState["Email"] != null ? (Dictionary<Guid, string>)ViewState["Email"] : new Dictionary<Guid, string>(); }
            set { ViewState["Email"] = value; }
        }
        /// <summary>
        /// Gets or sets the social list.
        /// </summary>
        /// <value>The social list.</value>
        public Dictionary<Guid, string> SocialList
        {
            get { return ViewState["Social"] != null ? (Dictionary<Guid, string>)ViewState["Social"] : new Dictionary<Guid, string>(); }
            set { ViewState["Social"] = value; }
        }
        /// <summary>
        /// Gets or sets the SMS list.
        /// </summary>
        /// <value>The SMS list.</value>
        public Dictionary<Guid, string> SmsList
        {
            get { return ViewState["SMS"] != null ? (Dictionary<Guid, string>)ViewState["SMS"] : new Dictionary<Guid, string>(); }
            set { ViewState["SMS"] = value; }
        }
        /// <summary>
        /// Gets or sets the address type identifier list.
        /// </summary>
        /// <value>The address type identifier list.</value>
        public Dictionary<Guid, long> AddressPropertyIDList
        {
            get { return ViewState["AddressPropertyID"] != null ? (Dictionary<Guid, long>)ViewState["AddressPropertyID"] : new Dictionary<Guid, long>(); }
            set { ViewState["AddressPropertyID"] = value; }
        }
        /// <summary>
        /// Gets or sets the email type identifier list.
        /// </summary>
        /// <value>The email type identifier list.</value>
        public Dictionary<Guid, long> EmailTypeIDList
        {
            get { return ViewState["EmailTypeID"] != null ? (Dictionary<Guid, long>)ViewState["EmailTypeID"] : new Dictionary<Guid, long>(); }
            set { ViewState["EmailTypeID"] = value; }
        }
        /// <summary>
        /// Gets or sets the phone type identifier list.
        /// </summary>
        /// <value>The phone type identifier list.</value>
        public Dictionary<Guid, long> PhoneTypeIDList
        {
            get { return ViewState["PhoneTypeID"] != null ? (Dictionary<Guid, long>)ViewState["PhoneTypeID"] : new Dictionary<Guid, long>(); }
            set { ViewState["PhoneTypeID"] = value; }
        }
        /// <summary>
        /// Gets or sets the identification type identifier list.
        /// </summary>
        /// <value>The identification type identifier list.</value>
        public Dictionary<Guid, long> IdentificationTypeIDList
        {
            get { return ViewState[IDENTIFICATIONTYPEID] != null ? (Dictionary<Guid, long>)ViewState[IDENTIFICATIONTYPEID] : new Dictionary<Guid, long>(); }
            set { ViewState[IDENTIFICATIONTYPEID] = value; }
        }
        /// <summary>
        /// Class propertyIdDet.
        /// </summary>
        public class propertyIdDet
        {
            /// <summary>
            /// Gets or sets the property identifier.
            /// </summary>
            /// <value>The property identifier.</value>
            public long PropertyID { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether [default flag].
            /// </summary>
            /// <value><c>true</c> if [default flag]; otherwise, <c>false</c>.</value>
            public bool DefaultFlag { get; set; }
            /// <summary>
            /// Gets or sets the name of the property.
            /// </summary>
            /// <value>The name of the property.</value>
            public string PropertyName { get; set; }
        }
        /// <summary>
        /// The object session information page
        /// </summary>
        private SessionInfo _objSessionInfoPage;
        /// <summary>
        /// The overridetype
        /// </summary>
        UC_X_OverrideType overridetype = null;

        CultureInfo CultureInfo => new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);

        string CultureDateFormat => CultureInfo?.DateTimeFormat?.ShortDatePattern;


        #endregion

        /// <summary>
        /// Gets or sets a value indicating whether [property dap].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [property dap]; otherwise, <c>false</c>.
        /// </value>
        private bool _PropertyDap
        {
            get
            {
                if (Session[PROPERTY_DAP] != null)
                {
                    return (bool)Session[PROPERTY_DAP];
                }
                else
                {
                    PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
                    DataSet dsPropertyDapGrid = objPropDapdal.GetPropertyDAPbyPlayerID(PlayerId);
                    if (dsPropertyDapGrid != null && dsPropertyDapGrid.Tables.Count > 0 && dsPropertyDapGrid.Tables[0].Rows.Count > 0)
                    {
                        long property = Convert.ToInt64(Session[DEFAULT_PROP]);
                        bool IsDefaultExist = dsPropertyDapGrid.Tables[0].AsEnumerable().Any(row => property == row.Field<long>(PROPERTY_ID));
                        _PropertyDap = IsDefaultExist ? true : false;
                    }
                    else
                    {
                        _PropertyDap = false;
                    }
                    return _PropertyDap;
                }
            }
            set
            {
                Session[PROPERTY_DAP] = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [disable clendar].
        /// </summary>
        /// <value><c>true</c> if [disable clendar]; otherwise, <c>false</c>.</value>
        public bool DisableClendar
        {
            get { return Convert.ToBoolean(ViewState["DisableClendar"]); }
            set { ViewState["DisableClendar"] = value; }
        }

        public static long PropIdForScan;

        #region ""      Page Events     ""
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("ENROLLNEWPLAYER,EDITPATRONDATA", "ENROLL PLAYER", ref _objSessionInfoPage, ref _objGroupPermission, CommonPopup))
            {
                try
                {
                    if (!Request.QueryString.AllKeys.Contains(MODE) || Request.QueryString[MODE] != EDIT)
                    {
                        if (!IsPostBack)
                        {
                            ExistingSSNText = ssnMaskedValue;
                        }
                        else
                        {
                            ExistingSSNText = txtSSN.Text;
                        }
                    }

                    _objSessionInfoPage = new SessionInfo();

                    if (Session[USERSESSIONDATA] != null)
                    {
                        _objSessionInfoPage = (SessionInfo)Session[USERSESSIONDATA];
                        hdnUserName.Value = _objSessionInfoPage.LoginName;
                    }
                    if (Session["PlayerID"] != null)
                    {
                        PlayerId = Convert.ToInt64(Session["PlayerID"]);
                        headerTitle.InnerText = "Edit Player Data";
                    }
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                        Session["CrLtPermission"] = _objGroupPermission.EDITCREDITACCOUNT;
                    }
                    if (!IsPostBack)
                    {
                        Session["IsDupeCheckDone"] = null;
                        Session["IsEnroll"] = null;
                        hdnCurrentElement.Value = string.Empty;
                        Session[GlobalConstants.EnrollmentPropertyString] = null;
                        DisableClendar = false;
                        hidScanDataKey.Value = Guid.NewGuid().ToString();
                        hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString);

                        Session[App_Constants.AppConstants.TemporaryPlayer] = Session[App_Constants.AppConstants.TemporaryPlayer] != null ? Session[App_Constants.AppConstants.TemporaryPlayer].ToString() : "";
                        if (Session[App_Constants.AppConstants.TemporaryPlayer] != null && !string.IsNullOrWhiteSpace(Session[App_Constants.AppConstants.TemporaryPlayer].ToString()))
                        {
                            ViewState[App_Constants.AppConstants.TemporaryPlayer] = Session[App_Constants.AppConstants.TemporaryPlayer].ToString();
                        }

                        if (ViewState[App_Constants.AppConstants.TemporaryPlayer] == null || string.IsNullOrWhiteSpace(ViewState[App_Constants.AppConstants.TemporaryPlayer].ToString()))
                        {
                            IPlayerDAL playerDAL = new PlayerDAL();
                            ViewState[App_Constants.AppConstants.TemporaryPlayer] = playerDAL.IsTempPlayer(PlayerId);
                        }

                        Session["ExpiredId"] = Session["ExpiredId"] != null ? Session["ExpiredId"].ToString() : "";

                        propertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                        PropIdForScan = propertyID.Value;

                        //Fetch the Enrollment Name Configured for Kiosk and remove the same from Enrollment Type List.
                        ConfigurationBLL configBll = new ConfigurationBLL();
                        UC_X_Config kioskConfig = configBll.LoadConfigurationByName(KIOSK_ENROLLMENT_TYPE);

                        hdnCardScanRescan.Value = ScannerOption.CardScanRescan.ToString();
                        hdnCardImageCapture.Value = ScannerOption.CardImageCapture.ToString();

                        DataSet dsConfig = ConfigDetailsDAL.GetConfigInfoByCode(CARD_SWIPE_SERVICE_URL);
                        if (dsConfig != null && dsConfig.Tables != null && dsConfig.Tables.Count > 0 && dsConfig.Tables[0].Rows != null && dsConfig.Tables[0].Rows.Count > 0 && dsConfig.Tables[0].Rows[0][CONFIGVAL1] != null)
                            ServiceURL.Value = dsConfig.Tables[0].Rows[0][CONFIGVAL1].ToString().TrimEnd(BACKSLASH) + CARD_SWIPE_SERVICE_URL_EXTENSION;

                        if (!Request.QueryString.AllKeys.Contains(MODE))
                        {
                            List<UC_X_ConfigPropDetail> propertyConfig = configBll.GetPropertyConfigByCode(KIOSK_ENROLLMENT_TYPE, propertyID);
                            string enrollmentType = propertyConfig.Any() ? propertyConfig.FirstOrDefault().ConfigValue1 : (kioskConfig != null ? kioskConfig.ConfigValue1 : string.Empty);
                            EnrollmentTypeList = EnrollmentDAL.GetEnrollmentTypeList(true, propertyID);

                            if (EnrollmentTypeList != null && EnrollmentTypeList.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Temporary"]) || Convert.ToString(row["Name"]) == enrollmentType)
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                            }

                            Session["PlayerID"] = null;
                            Session["IsCreditOrLimited"] = false;
                            if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.ENROLLCREDITACCOUNT && _objGroupPermission.ENROLLSTANDARDACCOUNT)
                            {
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.ENROLLCREDITACCOUNT)
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Default"]))  // Standard
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.ENROLLSTANDARDACCOUNT)
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Credit"]))    //Credit
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else
                            {
                                BindDropDown(ddlEnrolType, null, "ID", "Name");
                                ScriptManager.RegisterStartupScript(this.Page, GetType(), "alert", "alert('Not authorized to enroll player!');", true);
                            }
                        }
                        else
                        {
                            string enrollmentType = string.Empty;
                            long enrollPropertyId = 0;
                            PlayerId = Convert.ToInt64(Session[PLAYERID]);
                            UniversalPlayerId = Convert.ToString(Session["str_UniversalPlayerId"]);

                            Info = EnrollmentDAL.GetPlayerInfo(PlayerId);
                            if (Session["IsEnrollTypeChanged"] != null && Convert.ToInt64(Session["IsEnrollTypeChanged"]) != 0)
                            {
                                Info.EnrollmentTypeId = Convert.ToInt64(Session["IsEnrollTypeChanged"]);
                                Session["IsEnrollTypeChanged"] = null;
                            }
                            EnrollmentTypeList = EnrollmentDAL.GetEnrollmentTypeList(null, null, Info.EnrollmentTypeId);
                            if (EnrollmentTypeList != null && EnrollmentTypeList.Tables[0].Rows.Count > 0)
                            {
                                enrollPropertyId = Convert.ToInt64(EnrollmentTypeList.Tables[0].Rows[0]["PropertyID"]);
                            }
                            else
                            {
                                enrollPropertyId = Info.EnrollmentPropertyId;
                            }

                            EnrollmentTypeList = EnrollmentDAL.GetEnrollmentTypeList(true, enrollPropertyId);
                            List<UC_X_ConfigPropDetail> propertyConfig = configBll.GetPropertyConfigByCode(KIOSK_ENROLLMENT_TYPE, enrollPropertyId);
                            enrollmentType = propertyConfig.Any() ? propertyConfig.FirstOrDefault().ConfigValue1 : (kioskConfig != null ? kioskConfig.ConfigValue1 : string.Empty);

                            if (EnrollmentTypeList != null && EnrollmentTypeList.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if ((Convert.ToBoolean(row["Temporary"]) || Convert.ToString(row["Name"]) == enrollmentType) && (Convert.ToInt64(row["ID"]) != Info.EnrollmentTypeId))
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                            }

                            Session["IsCreditOrLimited"] = Info.IsCreditOrLimited;
                            Session["IsCredit"] = Info.IsCredit;
                            Session["IsLimited"] = Info.IsLimited;

                            if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.EDITSTANDARDACCOUNT && _objGroupPermission.EDITCREDITACCOUNT)
                            {
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.EDITCREDITACCOUNT && (Convert.ToBoolean(Session["IsCredit"]) || Convert.ToBoolean(Session["IsCreditOrLimited"]) || Convert.ToBoolean(Session["IsLimited"])))
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Default"]) && Convert.ToInt64(row["ID"]) != Info.EnrollmentTypeId)      //Standard
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else if (EnrollmentTypeList != null && EnrollmentTypeList.Tables.Count > 0 && _objGroupPermission.EDITSTANDARDACCOUNT && !Convert.ToBoolean(Session["IsCreditOrLimited"]))
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Credit"]) && Convert.ToInt64(row["ID"]) != Info.EnrollmentTypeId)
                                        row.Delete();
                                    else if (Convert.ToBoolean(row["Limited"]) && Convert.ToInt64(row["ID"]) != Info.EnrollmentTypeId)
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                            }
                            else
                            {
                                foreach (DataRow row in EnrollmentTypeList.Tables[0].Rows)
                                {
                                    if (Convert.ToBoolean(row["Default"]) && Convert.ToInt64(row["ID"]) != Info.EnrollmentTypeId)      //Standard
                                        row.Delete();
                                }
                                EnrollmentTypeList.AcceptChanges();
                                BindDropDown(ddlEnrolType, EnrollmentTypeList.Tables[0], "ID", "Name");
                                btnEnrollOnly.Enabled = false;
                                btnCancel.Enabled = false;
                                pnlSubSection.Enabled = false;
                                EnrollmentPropertyPanel.Enabled = false;
                                pnlEnrolType.Enabled = false;
                            }
                            if (pnlSubSection.Visible)
                            {
                                #region Enrollment Type
                                if (Info.EnrollmentTypeId != 0)
                                {
                                    ddlEnrolType.SelectedValue = Convert.ToString(Info.EnrollmentTypeId);
                                }
                                #endregion
                                GetEnrollmentConfiguration();
                                this.BindEnrollmentProperty(Info.EnrollmentPropertyId);
                            }
                        }
                        hdnIdentiyFirstNameId.Value = ucPlayerIdentity.IdentityFirstName.ClientID;
                        pnlPIN.Visible = _objGroupPermission.PINADD;
                        divPin.Visible = pnlPIN.Visible;
                        pnlSubSection.Visible = ddlEnrolType.SelectedValue != NEGONE;
                        EnrollmentPropertyPanel.Visible = ddlEnrolType.SelectedValue != NEGONE;
                        pnlIDScan.Visible = ddlEnrolType.SelectedValue != NEGONE;
                        ucPlayerIdentity.BindData();
                        if (Request.QueryString[MODE] == EDIT)
                        {
                            ddlEnrolType.Enabled = _objGroupPermission.ALLOWPLAYERACCOUNTTYPEUPDATE;

                        }
                        if (!_objGroupPermission.EDITCREDITACCOUNT && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                        {
                            pnlIDScan.Enabled = false;
                            ddlEnrolType.Enabled = false;
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "DisableScanButtons", "DisableScanButtons();", true);
                        }
                        else
                        {
                            if (Request.QueryString[MODE] == EDIT)
                            {
                                ddlEnrolType.Enabled = _objGroupPermission.ALLOWPLAYERACCOUNTTYPEUPDATE;

                            }
                            else
                            {
                                ddlEnrolType.Enabled = true;
                                ScriptManager.RegisterStartupScript(this.Page, GetType(), "EnableScanButtons", "EnableScanButtons();", true);
                            }
                        }

                        EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
                        EnrollmentDefaultList = manager.GetEnrollmentDefault();
                    }
                    if (!StaticGlobalInfo.objConfigInfo.DisplayCaptureIdImage)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "hideCaptureImageBtn", "hideCaptureImageBtn();", true);
                    }
                    if (pnlSubSection.Visible)
                    {
                        ucPlayerIdentity.RemoveValidationClass();
                        ucPlayerPin.RemoveValidationClass();
                        pnlSSN.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == SSN).IsNotVisible;
                        chkNonUsCitizen.Visible = pnlSSN.Visible;
                        Control postBackOwner = this.GetControlThatCausedPostBack(this.Page);
                        bool ssnOverride = (postBackOwner != null && postBackOwner.ID.Equals(chkNonUsCitizen.ID) && !(chkNonUsCitizen as CheckBox).Checked) ? false : true;
                        ViewSSNRequired(ssnOverridenFlag: ssnOverride);
                        txtSSN.CssClass = txtSSN.CssClass.Replace("ValidationError", "");
                    }
                    // First Get Enrollment Type and then Confiration on basis of Enrollment type then Initialize the controls  
                    // and Initialize on every post back to maintain  dynamiclly added controls.
                    // in case of edit
                    if (pnlSubSection.Visible && Request["__EVENTTARGET"] != ddlEnrolType.ClientID.ToString() && !Convert.ToBoolean(hdnDeleteClick.Value))
                        InitializeControls();
                    else if (Request["__EVENTTARGET"] == btnDelete.ClientID)
                        btnDelete_Click(null, null);
                    else if (Request["__EVENTTARGET"] == ddlEnrollmentProperty.ClientID)
                        EnrollmentPropertyDropDown_SelectedIndexChanged(null, null);
                    else if (Request["__EVENTTARGET"] == ddlEnrolType.ClientID)
                        ddlEnrolType_SelectedIndexChanged(null, null);

                    //This section depend on InitializeControl function.
                    if (pnlSubSection.Visible && !IsPostBack && (!Request.QueryString.AllKeys.Contains(MODE) || Request.QueryString[MODE] != EDIT))
                    {
                        btnAdd_Click(btnIdentification, null);
                        btnAdd_Click(btnAddress, null);
                        btnAdd_Click(btnTelephone, null);
                        btnAdd_Click(btnEmail, null);
                        btnAdd_Click(btnSocial, null);
                        btnAdd_Click(btnSMS, null);
                    }
                    else if (!IsPostBack && pnlSubSection.Visible && Request.QueryString[MODE] == EDIT)
                    {
                        str_UniversalPlayerID = Convert.ToString(Session[STRUNIVID]);
                        if (str_UniversalPlayerID != "")
                        {
                            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
                            if (lstPlayerInfo.Count > 0)
                            {
                                Label lbl = (Label)Master.FindControl("lblContent");
                                lbl.Text = " - " + lstPlayerInfo[0].IdentificationValue + " - " + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lstPlayerInfo[0].MIDDLENAME);
                            }
                        }
                        Edit();
                        hdnPanelEdit.Value = EDIT;
                    }

                    if (Request.QueryString[MODE] == EDIT && isDap() && Session[PLAYERPIN] != null && Session[PLAYERPIN].ToString() != string.Empty)
                    {
                        var pin = pnlPIN.Controls.OfType<ucPlayerPin>().FirstOrDefault();
                        pin.PlayerPin = Session[PLAYERPIN].ToString();
                    }

                    if (!IsPostBack && !Request.QueryString.AllKeys.Contains(MODE) && Request.QueryString[MODE] != EDIT && IdentificationList.Count == 0
                        && AddressList.Count == 0 && TelephoneList.Count == 0 && EmailList.Count == 0
                        && SocialList.Count == 0 && SmsList.Count == 0)
                    {
                        SetDefaultEnrollmentType();
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", ENROLLNEWPLAYER, ex.Message);
                }
            }
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            Session.Remove(GetSSNKey());
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var btn = (Button)sender;
                Guid lastKey = Guid.NewGuid();

                switch (btn.ID.ToString())
                {
                    #region Identification

                    case "btnIdentification":
                        if (pnlIdentification.Visible)
                        {
                            ucPlayerIdentification ucPlayerIden;
                            tempList = IdentificationList;
                            if (IdentificationList.Count > 0)
                            {
                                lastKey = IdentificationList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerIdentification_" + lastKey.ToString().Replace('-', '_');
                            IdentificationList = tempList;
                            ucPlayerIden = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                            ((HiddenField)ucPlayerIden.FindControl("hdnCounter")).Value = IdentificationList.Count.ToString();
                            ucPlayerIden.ID = IdentificationList[lastKey];
                            ucPlayerIden.BindData(IdentificationList[lastKey], true);
                            var i = pnlIdentification.Controls.Count - 4;
                            pnlIdentification.Controls.AddAt(i, ucPlayerIden);
                            if (IdentificationList.Count > 1)
                                ucPlayerIden.ShowDelete(lastKey);
                            BindIdentificationCalendar(ucPlayerIden);
                        }
                        break;

                    #endregion

                    #region Address

                    case "btnAddress":
                        if (pnlAddress.Visible)
                        {
                            ucPlayerAddress ucPlayerAdd;
                            tempList = AddressList;
                            if (AddressList.Count > 0)
                            {
                                lastKey = AddressList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerAddress" + lastKey.ToString().Replace('-', '_');
                            AddressList = tempList;
                            ucPlayerAdd = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                            ((HiddenField)ucPlayerAdd.FindControl("hdnCounter")).Value = AddressList.Count.ToString();
                            ucPlayerAdd.ID = AddressList[lastKey];
                            ucPlayerAdd.BindData(true);
                            //pnlAddress.Controls.AddAt(pnlAddress.Controls.Count - 2, ucPlayerAdd);
                            pnlAddress.Controls.Add(ucPlayerAdd);
                            if (AddressList.Count > 1)
                                ucPlayerAdd.ShowDelete(lastKey);
                            BindAddressCalendar(ucPlayerAdd);
                            if (pnlAddress.Controls.OfType<ucPlayerAddress>().Count() == 1)
                                ucPlayerAdd.ShowOptInPrefferd();
                        }
                        break;

                    #endregion

                    #region Telephone

                    case "btnTelephone":
                        if (pnlTelephone.Visible)
                        {
                            ucPlayerTelephone ucPlayerTele;
                            tempList = TelephoneList;
                            if (TelephoneList.Count > 0)
                            {
                                lastKey = TelephoneList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerTelephone" + lastKey.ToString().Replace('-', '_');
                            TelephoneList = tempList;
                            ucPlayerTele = (ucPlayerTelephone)LoadControl("~/Player Enrollment/ucPlayerTelephone.ascx");
                            ucPlayerTele.ID = TelephoneList[lastKey];
                            ucPlayerTele.BindData();
                            //pnlTelephone.Controls.AddAt(pnlTelephone.Controls.Count - 2, ucPlayerTele);
                            pnlTelephone.Controls.Add(ucPlayerTele);
                            if (TelephoneList.Count > 1)
                                ucPlayerTele.ShowDelete(lastKey);
                            if (pnlTelephone.Controls.OfType<ucPlayerTelephone>().Count() == 1)
                                ucPlayerTele.ShowOptInPrefferd();
                        }
                        break;

                    #endregion

                    #region Email

                    case "btnEmail":
                        if (pnlEmail.Visible)
                        {
                            ucPlayerEmail ucPlayerEm;
                            tempList = EmailList;
                            if (EmailList.Count > 0)
                            {
                                lastKey = EmailList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerEmail" + lastKey.ToString().Replace('-', '_');
                            EmailList = tempList;
                            ucPlayerEm = (ucPlayerEmail)LoadControl("~/Player Enrollment/ucPlayerEmail.ascx");
                            ucPlayerEm.ID = EmailList[lastKey];
                            ucPlayerEm.BindData();
                            //pnlEmail.Controls.AddAt(pnlEmail.Controls.Count - 2, ucPlayerEm);
                            pnlEmail.Controls.Add(ucPlayerEm);
                            if (EmailList.Count > 1)
                                ucPlayerEm.ShowDelete(lastKey);
                            if (pnlEmail.Controls.OfType<ucPlayerEmail>().Count() == 1)
                                ucPlayerEm.ShowOptInPrefferd();
                        }
                        break;

                    #endregion

                    #region Social

                    case "btnSocial":
                        if (pnlSocial.Visible)
                        {
                            ucPlayerSocial ucPlayerSo;
                            tempList = SocialList;
                            if (SocialList.Count > 0)
                            {
                                lastKey = SocialList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerSocial" + lastKey.ToString().Replace('-', '_');
                            SocialList = tempList;
                            ucPlayerSo = (ucPlayerSocial)LoadControl("~/Player Enrollment/ucPlayerSocial.ascx");
                            ucPlayerSo.ID = SocialList[lastKey];
                            ucPlayerSo.BindData(true);
                            //pnlSocial.Controls.AddAt(pnlSocial.Controls.Count - 2, ucPlayerSo);
                            pnlSocial.Controls.Add(ucPlayerSo);
                            if (SocialList.Count > 1)
                                ucPlayerSo.ShowDelete(lastKey);
                            if (pnlSocial.Controls.OfType<ucPlayerSocial>().Count() == 1)
                                ucPlayerSo.ShowOptInPrefferd();
                        }
                        break;

                    #endregion

                    #region SMS

                    case "btnSMS":
                        if (pnlSMS.Visible)
                        {
                            ucPlayerSMS ucPlayerSms;
                            tempList = SmsList;
                            if (SmsList.Count > 0)
                            {
                                lastKey = SmsList.Last().Key;
                                lastKey = Guid.NewGuid();
                            }
                            tempList[lastKey] = "ucPlayerSMS" + lastKey.ToString().Replace('-', '_');
                            SmsList = tempList;
                            ucPlayerSms = (ucPlayerSMS)LoadControl("~/Player Enrollment/ucPlayerSMS.ascx");
                            ucPlayerSms.ID = SmsList[lastKey];
                            ucPlayerSms.BindData(true);
                            //pnlSMS.Controls.AddAt(pnlSMS.Controls.Count - 1, ucPlayerSms);
                            pnlSMS.Controls.Add(ucPlayerSms);
                            if (SmsList.Count > 1)
                                ucPlayerSms.ShowDelete(lastKey);
                            if (pnlSMS.Controls.OfType<ucPlayerSMS>().Count() == 1)
                                ucPlayerSms.ShowOptInPrefferd();
                        }
                        break;

                        #endregion
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAdd_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnEnrollPrint control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnEnrollPrint_Click(object sender, EventArgs e)
        {
            try
            {
                //hdnAction is used to decide on which screen to return after clicking on No button
                // on cancel enrollment popup.
                hdnAction.Value = ENROLLPRINT;
                if (Enroll())
                {
                    try
                    {
                        hidplayer.Value = Convert.ToString(Session[STRUNIVID]);
                        hdnPlayer.Value = Convert.ToString(PlayerId);
                        #region Show Print Card PopUp

                        ResetPopupPanel();
                        wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                        if (OtherCriterias.PromptDefault)
                        {
                            txtNumberOfCard.Text = Convert.ToString(OtherCriterias.DefaultCount);
                        }
                        hdnMaxCardCount.Value = Convert.ToString(OtherCriterias.MaxActiveCards);
                        lblMaxNumberOfCard.Text = (OtherCriterias.MaxActiveCards == 0) ? Localize("NOLIMIT") : string.Format(Localize("MAXIMUM"), OtherCriterias.MaxActiveCards.ToString());
                        btnNUmberOfCard.Enabled = OtherCriterias.DefaultCount > 0;

                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowPrintCardPopup", "ShowPrintCardPopup('" + NOTIFICATION + "');", true);
                        updPnlPrintCard.Update();
                        #endregion
                    }
                    catch (Exception innerEx)
                    {
                        Session["IsCloseButton"] = null;
                        Response.Redirect(PLAYERDASHBOARD +
                                           StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out string externalPlayerID) + AMP_PLAYERID +
                                           PlayerId, false);
                        ErrorLoggerDAL.ErrorLog("btnEnrollPrint_Click_PrintBlock", ENROLLNEWPLAYER, innerEx.Message);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEnrollPrint_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnEnrollOnly control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnEnrollOnly_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction playerRestriction = new PlayerRestriction();
                if (Session[DEFAULTPROP] != null)
                {
                    propertyID = Convert.ToInt64(Session[DEFAULTPROP]);
                    playerRestriction = IsExcluded(Restrictions.EditPatronData, propertyID.Value, PlayerId, false);
                }

                string js = FormDAL.OverrideJS(OverRideType.InactiveAccountAuthorization);
                if (Request.QueryString.AllKeys.Contains(MODE) && (playerRestriction.IsRestricted) && js != string.Empty)
                {
                    if (ValidateData())
                    {
                        hdnOverrideTypeID.Value = Convert.ToInt64(OverRideType.InactiveAccountAuthorization).ToString();

                        objPlayerManager = new PlayerManager();
                        ddlEditDapAccount.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.InactiveAccountAuthorization);
                        ddlEditDapAccount.DataTextField = "OverrideReason";
                        ddlEditDapAccount.DataValueField = "ID";
                        ddlEditDapAccount.DataBind();
                        ddlEditDapAccount.Items.Insert(0, new ListItem("Select Reason", "0"));

                        Rewards.DAL.OverrideDAL overridedal = new Rewards.DAL.OverrideDAL();
                        var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(OverRideType.InactiveAccountAuthorization))[0];
                        pnlReason.Visible = one.ShowReason;
                        pnlPass.Visible = one.ShowPassword;
                        pnlComment.Visible = one.ShowComment;
                        pnlLoginName.Visible = one.ShowPassword && one.IsVisibleSecondaryUserAuthorization && one.IsActiveSecondaryUserAuthorization;
                        reqReason.Visible = one.RequireReason;
                        reqPass.Visible = one.RequirePassword;
                        reqComment.Visible = one.RequireComment;
                        reqUsername.Visible = one.RequirePassword && one.IsVisibleSecondaryUserAuthorization && one.IsActiveSecondaryUserAuthorization;
                        ddlEditDapAccount.Visible = true;

                        wdwAuthorization.Header.CaptionText = AUTHORIZATION;
                        wdwAuthorization.InitialLocation = DialogWindowPosition.Centered;
                        wdwAuthorization.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                        _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "Initiated : LoyaltyWebApp_EditDappedProfile");
                    }
                }
                else
                {
                    if (Request.QueryString.AllKeys.Contains(MODE) && playerRestriction.IsRestricted)
                    {
                        _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "Initiated : LoyaltyWebApp_EditDappedProfile");
                    }
                    hdnAction.Value = "EnrollOnly";
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEnrollOnly_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnYes_Click(object sender, EventArgs e)
        {
            try
            {
                string externalPlayerID = string.Empty;
                Session["IsCloseButton"] = null;
                Response.Redirect(PLAYERDASHBOARD +
                                           StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out externalPlayerID) + AMP_PLAYERID +
                                           PlayerId, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnYes_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnNo_Click(object sender, EventArgs e)
        {
            try
            {
                ResetPopupPanel();
                if (hdnOpenWindow.Value == "PosibleDuplicate")
                {
                    pnlDuplicate.Visible = true;
                    wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                    wdwNotification.Header.CaptionText = NOTPOSSDUPACCNT;
                    wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                else if (hdnOpenWindow.Value == "PatronAccount")
                {
                    pnlViewPatron.Visible = true;
                    wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                    wdwNotification.Header.CaptionText = "View Patron Account";
                    wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnNo_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOk_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOKSypder control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnOKSypder_Click(object sender, EventArgs e)
        {
            try
            {
                wdwNotificationEnroll.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOk_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnNUmberOfCard control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnNUmberOfCard_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtNumberOfCard.Text))
                {
                    btnNUmberOfCard.Enabled = false;
                    PrindCard(Convert.ToInt32(txtNumberOfCard.Text));

                }
            }
            catch (Exception ex)
            {
                btnNUmberOfCard.Enabled = true;
                ErrorLoggerDAL.ErrorLog("btnNUmberOfCard_Click", ENROLLNEWPLAYER, ex.Message);
                Session["IsCloseButton"] = null;
                Response.Redirect("PlayerDashBoard.aspx?UPlayerId=" +
                                             StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out string externalPlayerId) + "&PlayerId=" +
                                             PlayerId, true);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the EnrollmentPropertyDropDown control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void EnrollmentPropertyDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlEnrollmentProperty.SelectedValue != NEGONE)
                {
                    long? propertyID = Convert.ToInt32(ddlEnrollmentProperty.SelectedValue);
                    Session[GlobalConstants.EnrollmentPropertyString] = propertyID;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnrollmentPropertyDropDown_SelectedIndexChanged", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlEnrolType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void ddlEnrolType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString.AllKeys.Contains(MODE) && Request.QueryString[MODE] == EDIT)
                {
                    Session["IsEnrollTypeChanged"] = ddlEnrolType.SelectedValue;
                    Response.Redirect("~/enrollNewPlayer.aspx?Mode=Edit", false);
                }

                pnlSubSection.Visible = ddlEnrolType.SelectedValue != NEGONE;
                EnrollmentPropertyPanel.Visible = ddlEnrolType.SelectedValue != NEGONE;

                pnlIDScan.Visible = ddlEnrolType.SelectedValue != NEGONE;
                if (!_objGroupPermission.EDITCREDITACCOUNT && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                {
                    pnlIDScan.Enabled = false;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "DisableScanButtons", "DisableScanButtons();", true);
                }
                else
                {
                    pnlIDScan.Enabled = ddlEnrolType.SelectedValue != NEGONE;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "EnableScanButtons", "EnableScanButtons();", true);
                }

                if (pnlSubSection.Visible)
                {

                    GetEnrollmentConfiguration();
                    InitializeControls();
                    this.BindEnrollmentProperty(Session[GlobalConstants.EnrollmentPropertyString] != null ? Convert.ToInt64(Session[GlobalConstants.EnrollmentPropertyString]) : default(long?));

                    #region Shwo Default Control
                    //if no contact control is visible for before enrollment type but after changing 
                    //enrollment type there is configured to show the control then we should show 
                    //with default intilization
                    if (pnlIdentification.Visible && IdentificationList.Count == 0)
                        btnAdd_Click(btnIdentification, null);
                    if (pnlAddress.Visible && AddressList.Count == 0)
                        btnAdd_Click(btnAddress, null);
                    if (pnlTelephone.Visible && TelephoneList.Count == 0)
                        btnAdd_Click(btnTelephone, null);
                    if (pnlEmail.Visible && EmailList.Count == 0)
                        btnAdd_Click(btnEmail, null);
                    if (pnlSocial.Visible && SocialList.Count == 0)
                        btnAdd_Click(btnSocial, null);
                    if (pnlSMS.Visible && SmsList.Count == 0)
                        btnAdd_Click(btnSMS, null);
                    #endregion

                    ucPlayerPin.BindData();
                    ucPlayerIdentity.NoVisibleIdentity();
                    pnlSSN.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == SSN).IsNotVisible;
                    chkNonUsCitizen.Visible = pnlSSN.Visible;
                    ViewSSNRequired();
                    ddlEnrolType.Focus();

                    dvPnlSubSection.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlEnrolType_SelectedIndexChanged", ENROLLNEWPLAYER, ex.Message);
            }
        }

        private void BindEnrollmentProperty(long? selectedPropertyId)
        {
            bool isEditPatron = Request.QueryString.AllKeys.Contains(MODE) && Request.QueryString[MODE] == EDIT;

            EnrollmentPropertyPanel.Visible = (EnrollmentTypeFields.EnrollmentTypeFieldList != null)
                ? EnrollmentTypeFields.EnrollmentTypeFieldList.Any(x => x.FieldName.Equals(EnrollmentPropertyName)) && !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == EnrollmentPropertyName).IsNotVisible
                : false;

            if (EnrollmentPropertyPanel.Visible)
            {
                PropertyNetworkRangeManager networkRangeManager = new PropertyNetworkRangeManager();
                DataSet propertyDs = networkRangeManager.GetAllProperty(string.Empty, Convert.ToString(Session["AssignedProperties"]));
                if (propertyDs != null && propertyDs.Tables.Count > 0)
                {
                    BindDropDown(ddlEnrollmentProperty, propertyDs.Tables[0], "PropertyId", "PropertyName", customSelectText: string.Empty);
                    bool isRequired = EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == EnrollmentPropertyName).IsRequired;
                    reqEnrollmentProperty.Visible = isRequired;
                    ddlEnrollmentProperty.SelectedValue = Session[DEFAULTPROP].ToString();
                    Session[GlobalConstants.EnrollmentPropertyString] = ddlEnrollmentProperty.SelectedValue;

                    if (selectedPropertyId.HasValue && selectedPropertyId.GetValueOrDefault() != 0)
                    {
                        bool isPropertyActive = false;
                        for (int i = 0; i < propertyDs.Tables[0].Rows.Count; i++)
                        {
                            if (propertyDs.Tables[0].Rows[i]["PropertyId"].ToString().Equals(selectedPropertyId.ToString()))
                            {
                                isPropertyActive = true;
                                break;
                            }
                        }

                        // If Property is Inactive , then rebind DropDown including Inactive property by default.
                        if (!isPropertyActive)
                        {
                            ConfigurationBLL bll = new ConfigurationBLL();
                            List<UC_X_Property> propList = bll.GetAnyProperties(PropertyID: selectedPropertyId.GetValueOrDefault());
                            DataRow newRow = propertyDs.Tables[0].NewRow();
                            newRow[0] = propList.FirstOrDefault().PropertyID;
                            newRow[1] = propList.FirstOrDefault().PropertyName;
                            propertyDs.Tables[0].Rows.Add(newRow);
                            DataView viewProp = propertyDs.Tables[0].DefaultView;
                            viewProp.Sort = "PropertyName ASC";
                            BindDropDown(ddlEnrollmentProperty, viewProp, "PropertyId", "PropertyName", customSelectText: string.Empty);
                        }

                        ddlEnrollmentProperty.SelectedValue = selectedPropertyId.ToString();
                        Session[GlobalConstants.EnrollmentPropertyString] = ddlEnrollmentProperty.SelectedValue;
                    }
                    else if (isEditPatron)
                    {
                        var li = new ListItem { Text = string.Empty, Value = NEGONE };
                        ddlEnrollmentProperty.Items.Insert(0, li);
                        ddlEnrollmentProperty.SelectedIndex = 0;
                        Session[GlobalConstants.EnrollmentPropertyString] = null;
                    }
                }
            }
            else
            {
                if (selectedPropertyId.HasValue && selectedPropertyId.GetValueOrDefault() != 0)
                {
                    Session[GlobalConstants.EnrollmentPropertyString] = selectedPropertyId.ToString();
                }
                else if (!isEditPatron) // Enroll new Player Case
                {
                    Session[GlobalConstants.EnrollmentPropertyString] = Session[DEFAULTPROP].ToString();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                hdnDeleteClick.Value = "false";
                string argument = Convert.ToString(Request.Form["__EVENTARGUMENT"]);
                string[] controlValue = argument.Split(',');
                string id = string.IsNullOrEmpty(controlValue[2]) ? ZERO : controlValue[2];
                DeleteControls(controlValue[0], controlValue[1], Convert.ToInt64(id));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnDelete_Click", ENROLLNEWPLAYER, ex.Message);
            }
        }
        #endregion

        #region ""      Methods         ""
        /// <summary>
        /// Initializes the controls.
        /// </summary>
        private void InitializeControls()
        {
            try
            {
                int index = 1;
                Guid lastKey = Guid.NewGuid();

                if (EnrollmentTypeFields != null && EnrollmentTypeFields.EnrollmentTypeFieldList != null && EnrollmentTypeFields.EnrollmentTypeFieldList.Count() > 0)
                {
                    #region ""      Player Identity     ""
                    pnlPlayerIdentity.Visible = !(EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 1").IsNotVisible && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 2").IsNotVisible && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Gender").IsNotVisible);
                    #endregion

                    #region ""      Identification      ""
                    pnlIdentification.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Identification").IsNotVisible;
                    if (pnlIdentification.Visible)
                    {
                        bool isFirst = true;
                        if (IsPostBack && pnlSubSection.Visible && Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT && (!_objGroupPermission.EDITCREDITACCOUNT) && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                        {

                            var identifications = EnrollmentDAL.GetIdentification(PlayerId, null);
                            #region Identification
                            if (pnlIdentification.Visible)
                            {
                                var identTypeIds = new Dictionary<Guid, long>();
                                foreach (var identi in identifications)
                                {
                                    if (identi.IsSSN)
                                    {
                                        string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                        string Originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                                        ExistingSSNText = string.IsNullOrWhiteSpace(Originalvalue) ? ssnMaskedValue : GetFormattedSsn(Originalvalue.ToUpper().Replace("-", string.Empty));
                                        ViewSSNRequired();
                                        hdnSSNId.Value = Convert.ToString(identi.ID);
                                        chkNonUsCitizen.Checked = identi.NonUSCitizen;
                                        chkNonUsCitizen_CheckedChanged(null, null);
                                    }
                                    else
                                    {
                                        tempList = IdentificationList;
                                        tempList[lastKey] = "ucPlayerIdentification" + lastKey.ToString().Replace('-', '_');
                                        IdentificationList = tempList;
                                        var userCont = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                                        userCont.ID = IdentificationList[lastKey];
                                        userCont.BindData(IdentificationList[lastKey], false, identi.PropertyId);
                                        userCont.BindIdentification(identi);
                                        pnlIdentification.Controls.AddAt(index, userCont);
                                        BindIdentificationCalendar(userCont);
                                        tempIds = IdentificationIds;
                                        tempIds.Add(lastKey, identi.ID);
                                        identTypeIds.Add(lastKey, identi.PropertyId);
                                        IdentificationIds = tempIds;
                                        userCont.ShowDelete(lastKey);
                                        index++;
                                        lastKey = Guid.NewGuid();
                                        if (Session["ExpiredId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["ExpiredId"])) && Convert.ToInt64(Session["ExpiredId"]) == identi.ID)
                                            hdnExpiryDateControl.Value = userCont.ExpireDate.ClientID;

                                    }
                                }
                                IdentificationTypeIDList = identTypeIds;
                                if (identifications.Where(x => !x.IsSSN).Count() == 0)
                                    btnAdd_Click(btnIdentification, null);
                            }
                            #endregion

                        }
                        else
                        {
                            foreach (var identi in IdentificationList)
                            {
                                var userCont = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                                userCont.ID = identi.Value;
                                bool HideBad = true;
                                if (IdentificationIds.Keys.Any(x => x.Equals(identi.Key)))
                                    HideBad = false;

                                if (IdentificationTypeIDList.Any(X => X.Key == identi.Key))
                                    userCont.BindData(identi.Value, HideBad, IdentificationTypeIDList[identi.Key]);
                                else
                                    userCont.BindData(identi.Value, HideBad);

                                pnlIdentification.Controls.AddAt(index, userCont);
                                BindIdentificationCalendar(userCont);
                                if (isFirst)
                                {
                                    if (IdentificationIds.Keys.Any(x => x.Equals(identi.Key)))
                                        userCont.ShowDelete(identi.Key);
                                }
                                else
                                    userCont.ShowDelete(identi.Key);
                                isFirst = false;
                                index++;
                            }
                        }
                    }
                    #endregion

                    #region ""      Address     ""
                    index = 1;
                    pnlAddressCard.Visible = pnlAddress.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Address").IsNotVisible;

                    Label lblAddress = (Label)ucGlobalPreference.FindControl("lblAddress");
                    RadioButton rbAddress = (RadioButton)ucGlobalPreference.FindControl("rbAddress");
                    if (pnlAddress.Visible)
                    {
                        if (IsPostBack && pnlSubSection.Visible && Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT && (!_objGroupPermission.EDITCREDITACCOUNT) && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                        {
                            var address = EnrollmentDAL.GetAddress(PlayerId, null);
                            #region Address
                            index = 1;
                            lastKey = Guid.NewGuid();
                            if (pnlAddress.Visible)
                            {
                                PlayerAddressesViewState = address;
                                var addressPropertyIDList = new Dictionary<Guid, long>();
                                foreach (var addr in address)
                                {
                                    var userContAdd = new ucPlayerAddress();
                                    tempList = AddressList;
                                    tempList[lastKey] = "ucPlayerAddress" + lastKey.ToString().Replace('-', '_');
                                    AddressList = tempList;
                                    userContAdd = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                                    userContAdd.ID = AddressList[lastKey];
                                    userContAdd.BindData(false, addr.PropertyId, true);
                                    userContAdd.BindAddress(addr);
                                    pnlAddress.Controls.AddAt(index, userContAdd);
                                    BindAddressCalendar(userContAdd);
                                    userContAdd.ShowDelete(lastKey);
                                    tempIds = AddressIds;
                                    tempIds.Add(lastKey, addr.ID);
                                    addressPropertyIDList.Add(lastKey, addr.PropertyId);
                                    AddressIds = tempIds;
                                    index++;
                                    lastKey = Guid.NewGuid();
                                }
                                AddressPropertyIDList = addressPropertyIDList;
                                if (address.Count == 0)
                                    btnAdd_Click(btnAddress, null);
                            }
                            #endregion
                        }
                        else
                        {
                            bool isEditMode = Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT;
                            bool isFirst = true;
                            lblAddress.Visible = true;
                            rbAddress.Visible = true;
                            foreach (var address in AddressList)
                            {
                                var userCont = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                                userCont.ID = address.Value;
                                bool HideBad = true;
                                if (AddressIds.Keys.Any(x => x.Equals(address.Key)))
                                    HideBad = false;

                                if (AddressPropertyIDList.Any(X => X.Key == address.Key))
                                    userCont.BindData(HideBad, AddressPropertyIDList[address.Key], isEditMode);
                                else
                                    userCont.BindData(HideBad, 0, isEditMode);

                                pnlAddress.Controls.AddAt(index, userCont);
                                BindAddressCalendar(userCont);
                                if (isFirst)
                                {
                                    if (AddressIds.Keys.Any(x => x.Equals(address.Key)))
                                        userCont.ShowDelete(address.Key);
                                }
                                else
                                    userCont.ShowDelete(address.Key);
                                isFirst = false;
                                index++;
                            }
                        }
                    }
                    else
                    {
                        lblAddress.Visible = false;
                        rbAddress.Visible = false;
                    }
                    #endregion

                    #region  ""       Telephone       ""
                    index = 1;
                    pnlTelephoneCard.Visible = pnlTelephone.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Telephone").IsNotVisible;
                    Label lblTelephone = (Label)ucGlobalPreference.FindControl("lblTelephone");
                    RadioButton rbTelephone = (RadioButton)ucGlobalPreference.FindControl("rbTelephone");
                    if (pnlTelephone.Visible)
                    {
                        bool isFirst = true;
                        lblTelephone.Visible = true;
                        rbTelephone.Visible = true;
                        foreach (var telephone in TelephoneList)
                        {
                            var userCont = (ucPlayerTelephone)LoadControl("~/Player Enrollment/ucPlayerTelephone.ascx");
                            userCont.ID = telephone.Value;
                            if (PhoneTypeIDList.Any(X => X.Key == telephone.Key))
                                userCont.BindData(PhoneTypeIDList[telephone.Key]);
                            else
                                userCont.BindData();
                            pnlTelephone.Controls.AddAt(index, userCont);
                            if (isFirst)
                            {
                                if (TelephoneIds.Keys.Any(x => x.Equals(telephone.Key)))
                                    userCont.ShowDelete(telephone.Key);
                            }
                            else
                                userCont.ShowDelete(telephone.Key);
                            isFirst = false;
                            index++;
                        }
                    }
                    else
                    {
                        lblTelephone.Visible = false;
                        rbTelephone.Visible = false;
                    }
                    #endregion

                    #region ""      Email       ""
                    index = 1;
                    pnlEmailCard.Visible = pnlEmail.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Email address").IsNotVisible;
                    Label lblEmail = (Label)ucGlobalPreference.FindControl("lblEmail");
                    RadioButton rbEmail = (RadioButton)ucGlobalPreference.FindControl("rbEmail");
                    if (pnlEmail.Visible)
                    {
                        bool isFirst = true;
                        lblEmail.Visible = true;
                        rbEmail.Visible = true;
                        foreach (var email in EmailList)
                        {
                            var userCont = (ucPlayerEmail)LoadControl("~/Player Enrollment/ucPlayerEmail.ascx");
                            userCont.ID = email.Value;

                            if (EmailTypeIDList.Any(X => X.Key == email.Key))
                                userCont.BindData(EmailTypeIDList[email.Key]);
                            else
                                userCont.BindData();

                            pnlEmail.Controls.AddAt(index, userCont);
                            if (isFirst)
                            {
                                if (EmailIds.Keys.Any(x => x.Equals(email.Key)))
                                    userCont.ShowDelete(email.Key);
                            }
                            else
                                userCont.ShowDelete(email.Key);
                            isFirst = false;
                            index++;
                        }
                    }
                    else
                    {
                        lblEmail.Visible = false;
                        rbEmail.Visible = false;
                    }
                    #endregion

                    #region ""      Social      ""
                    index = 1;
                    pnlSocialCard.Visible = pnlSocial.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Social Network").IsNotVisible;
                    Label lblSocial = (Label)ucGlobalPreference.FindControl("lblSocial");
                    RadioButton rbSocial = (RadioButton)ucGlobalPreference.FindControl("rbSocial");
                    if (pnlSocial.Visible)
                    {
                        bool isFirst = true;
                        lblSocial.Visible = true;
                        rbSocial.Visible = true;
                        foreach (var social in SocialList)
                        {
                            var userCont = (ucPlayerSocial)LoadControl("~/Player Enrollment/ucPlayerSocial.ascx");
                            userCont.ID = social.Value;
                            bool HideBad = true;
                            if (SocialIds.Keys.Any(x => x.Equals(social.Key)))
                                HideBad = false;
                            userCont.BindData(HideBad);
                            pnlSocial.Controls.AddAt(index, userCont);
                            if (isFirst)
                            {
                                if (SocialIds.Keys.Any(x => x.Equals(social.Key)))
                                    userCont.ShowDelete(social.Key);
                            }
                            else
                                userCont.ShowDelete(social.Key);
                            isFirst = false;
                            index++;
                        }
                    }
                    else
                    {
                        lblSocial.Visible = false;
                        rbSocial.Visible = false;
                    }
                    #endregion

                    #region ""      SMS     ""
                    index = 1;
                    pnlSMSCard.Visible = pnlSMS.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "SMS").IsNotVisible;
                    Label lblSMS = (Label)ucGlobalPreference.FindControl("lblSMS");
                    RadioButton rbSMS = (RadioButton)ucGlobalPreference.FindControl("rbSMS");
                    if (pnlSMS.Visible)
                    {
                        bool isFirst = true;
                        lblSMS.Visible = true;
                        rbSMS.Visible = true;
                        foreach (var sms in SmsList)
                        {
                            var userCont = (ucPlayerSMS)LoadControl("~/Player Enrollment/ucPlayerSMS.ascx");
                            userCont.ID = sms.Value;
                            bool HideBad = true;
                            if (SmsIds.Keys.Any(x => x.Equals(sms.Key)))
                                HideBad = false;
                            userCont.BindData(HideBad);
                            pnlSMS.Controls.AddAt(index, userCont);
                            if (isFirst)
                            {
                                if (SmsIds.Keys.Any(x => x.Equals(sms.Key)))
                                    userCont.ShowDelete(sms.Key);
                            }
                            else
                                userCont.ShowDelete(sms.Key);
                            index++;
                        }
                    }
                    else
                    {
                        lblSMS.Visible = false;
                        rbSMS.Visible = false;
                    }
                    #endregion

                    #region ""      PIN     ""
                    if (Request.QueryString["Mode"] != "Edit")
                    {
                        pnlPIN.Visible = _objGroupPermission.PINADD;
                        pnlPIN.Visible = pnlPIN.Visible && !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "PIN").IsNotVisible;
                        divPin.Visible = pnlPIN.Visible;
                        if (ucPlayerPin != null)
                        {
                            ucPlayerPin.BindData();
                        }
                    }
                    else
                    {
                        pnlPIN.Visible = false;
                        divPin.Visible = pnlPIN.Visible;
                    }
                    #endregion

                    #region ""      Global Preference     ""
                    pnlGlobalPreference.Visible = OtherCriterias.EnableContactPreference;
                    #endregion

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InitializeControls", ENROLLNEWPLAYER, ex.Message);
            }
        }

        private bool isDap()
        {
            PlayerRestriction playerRestriction = new PlayerRestriction(); ;
            if (Session[DEFAULTPROP] != null)
            {
                propertyID = Convert.ToInt64(Session[DEFAULTPROP]);
                playerRestriction = IsExcluded(Restrictions.EditPatronData, propertyID.Value, PlayerId, false);
            }
            return playerRestriction.IsRestricted;
        }

        /// <summary>
        /// Edits this instance.
        /// </summary>
        private void Edit()
        {
            try
            {
                pnlPlayerIdentity.Enabled = true;
                pnlAddress.Enabled = true;
                pnlIdentification.Enabled = true;

                var identifications = EnrollmentDAL.GetIdentification(PlayerId, null);
                var address = EnrollmentDAL.GetAddress(PlayerId, null);
                var telephones = EnrollmentDAL.GetPhone(PlayerId, null);
                var emails = EnrollmentDAL.GetEmail(PlayerId, null);
                var socials = EnrollmentDAL.GetSocial(PlayerId, null);
                var messages = EnrollmentDAL.GetSms(PlayerId, null);
                var ds = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session[DEFAULTPROP]));

                Guid lastKey = Guid.NewGuid();
                int index = 1;

                if (pnlSubSection.Visible)
                {
                    #region Player Identity
                    if (pnlPlayerIdentity.Visible)
                    {
                        ucPlayerIdentity.BindData(Info.EnrollmentPropertyId, Info.TitleId);
                        ucPlayerIdentity.BindIdentity(Info);

                        lblMsgIdentity.Visible = Convert.ToBoolean(Session["IsCreditOrLimited"]);
                        if (Convert.ToBoolean(Session["IsCreditOrLimited"]) && (!_objGroupPermission.EDITCREDITACCOUNT))
                        {
                            if (Session["IsCredit"] != null && Convert.ToBoolean(Session["IsCredit"]))
                                lblMsgIdentity.Text = Resource.CrLtPermissionDeniedErrMsg;
                            else if (Session["IsLimited"] != null && Convert.ToBoolean(Session["IsLimited"]))
                                lblMsgIdentity.Text = Resource.CrLtPermissionDeniedErrMsg;
                            else
                                lblMsgIdentity.Text = "";
                        }
                    }
                    #endregion

                    #region Identification
                    if (pnlIdentification.Visible)
                    {
                        var identTypeIds = new Dictionary<Guid, long>();
                        foreach (var identi in identifications)
                        {
                            if (identi.IsSSN)
                            {
                                string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                string Originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                                ExistingSSNText = string.IsNullOrWhiteSpace(Originalvalue) ? ssnMaskedValue : GetFormattedSsn(Originalvalue.ToUpper().Replace("-", string.Empty));
                                ViewSSNRequired();
                                hdnSSNId.Value = Convert.ToString(identi.ID);
                                chkNonUsCitizen.Checked = identi.NonUSCitizen;
                                chkNonUsCitizen_CheckedChanged(null, null);
                            }
                            else
                            {
                                tempList = IdentificationList;
                                tempList[lastKey] = "ucPlayerIdentification" + lastKey.ToString().Replace('-', '_');
                                IdentificationList = tempList;
                                var userCont = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                                ((HiddenField)userCont.FindControl("hdnCounter")).Value = IdentificationList.Count.ToString();
                                userCont.ID = IdentificationList[lastKey];
                                userCont.BindData(IdentificationList[lastKey], false, identi.PropertyId);
                                userCont.BindIdentification(identi);
                                pnlIdentification.Controls.AddAt(index, userCont);
                                BindIdentificationCalendar(userCont);
                                tempIds = IdentificationIds;
                                tempIds.Add(lastKey, identi.ID);
                                identTypeIds.Add(lastKey, identi.PropertyId);
                                IdentificationIds = tempIds;
                                userCont.ShowDelete(lastKey);
                                index++;
                                lastKey = Guid.NewGuid();
                                if (Session["ExpiredId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["ExpiredId"])) && Convert.ToInt64(Session["ExpiredId"]) == identi.ID)
                                    hdnExpiryDateControl.Value = userCont.ExpireDate.ClientID;

                            }
                        }
                        IdentificationTypeIDList = identTypeIds;
                        if (identifications.Where(x => !x.IsSSN).Count() == 0)
                            btnAdd_Click(btnIdentification, null);
                    }
                    #endregion

                    #region Address
                    index = 1;
                    lastKey = Guid.NewGuid();
                    if (pnlAddress.Visible)
                    {
                        var addressPropertyIDList = new Dictionary<Guid, long>();
                        PlayerAddressesViewState = address;
                        foreach (var addr in address)
                        {
                            var userContAdd = new ucPlayerAddress();
                            tempList = AddressList;
                            tempList[lastKey] = "ucPlayerAddress" + lastKey.ToString().Replace('-', '_');
                            AddressList = tempList;
                            userContAdd = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                            ((HiddenField)userContAdd.FindControl("hdnCounter")).Value = AddressList.Count.ToString();
                            userContAdd.ID = AddressList[lastKey];
                            Session[userContAdd.ClientID] = addr.CountryCodeID.ToString();
                            userContAdd.BindData(false, addr.PropertyId, true);
                            userContAdd.BindAddress(addr);
                            pnlAddress.Controls.AddAt(index, userContAdd);
                            BindAddressCalendar(userContAdd);
                            userContAdd.ShowDelete(lastKey);
                            tempIds = AddressIds;
                            tempIds.Add(lastKey, addr.ID);
                            addressPropertyIDList.Add(lastKey, addr.PropertyId);
                            AddressIds = tempIds;
                            index++;
                            lastKey = Guid.NewGuid();
                        }
                        AddressPropertyIDList = addressPropertyIDList;
                        if (address.Count == 0)
                            btnAdd_Click(btnAddress, null);
                    }
                    #endregion

                    #region Telephone
                    index = 1;
                    lastKey = Guid.NewGuid();
                    if (pnlTelephone.Visible)
                    {
                        var phoneTypeIds = new Dictionary<Guid, long>();
                        foreach (var telephone in telephones)
                        {
                            tempList = TelephoneList;
                            tempList[lastKey] = "ucPlayerTelephone" + lastKey.ToString().Replace('-', '_');
                            TelephoneList = tempList;
                            var userCont = (ucPlayerTelephone)LoadControl("~/Player Enrollment/ucPlayerTelephone.ascx");
                            userCont.ID = TelephoneList[lastKey];
                            userCont.BindData(telephone.PropertyId);
                            userCont.BindTelephone(telephone);
                            pnlTelephone.Controls.AddAt(index, userCont);
                            tempIds = TelephoneIds;
                            tempIds.Add(lastKey, telephone.ID);
                            phoneTypeIds.Add(lastKey, telephone.PropertyId);
                            TelephoneIds = tempIds;
                            userCont.ShowDelete(lastKey);
                            index++;
                            lastKey = Guid.NewGuid();

                        }
                        PhoneTypeIDList = phoneTypeIds;
                        if (telephones.Count == 0)
                            btnAdd_Click(btnTelephone, null);
                    }
                    #endregion

                    #region Email
                    index = 1;
                    lastKey = Guid.NewGuid();
                    if (pnlEmail.Visible)
                    {
                        PlayerEmailAddressesViewState = emails;
                        var emailTypeIds = new Dictionary<Guid, long>();
                        foreach (var email in emails)
                        {
                            tempList = EmailList;
                            tempList[lastKey] = "ucPlayerEmail" + lastKey.ToString().Replace('-', '_');
                            EmailList = tempList;
                            var userCont = (ucPlayerEmail)LoadControl("~/Player Enrollment/ucPlayerEmail.ascx");
                            userCont.ID = EmailList[lastKey];
                            userCont.BindData(email.PropertyId);
                            userCont.BindEmail(email);
                            pnlEmail.Controls.AddAt(index, userCont);
                            tempIds = EmailIds;
                            tempIds.Add(lastKey, email.ID);
                            emailTypeIds.Add(lastKey, email.PropertyId);
                            EmailIds = tempIds;
                            userCont.ShowDelete(lastKey);
                            index++;
                            lastKey = Guid.NewGuid();

                        }
                        EmailTypeIDList = emailTypeIds;
                        if (emails.Count == 0)
                            btnAdd_Click(btnEmail, null);
                    }
                    #endregion

                    #region Social
                    index = 1;
                    lastKey = Guid.NewGuid();
                    if (pnlSocial.Visible)
                    {
                        foreach (var social in socials)
                        {
                            tempList = SocialList;
                            tempList[lastKey] = "ucPlayerSocial" + lastKey.ToString().Replace('-', '_');
                            SocialList = tempList;
                            var userCont = (ucPlayerSocial)LoadControl("~/Player Enrollment/ucPlayerSocial.ascx");
                            userCont.ID = SocialList[lastKey];
                            userCont.BindData(false);
                            userCont.BindSocialPlayer(social);
                            pnlSocial.Controls.AddAt(index, userCont);
                            tempIds = SocialIds;
                            tempIds.Add(lastKey, social.PlayerSocialID);
                            SocialIds = tempIds;
                            userCont.ShowDelete(lastKey);
                            index++;
                            lastKey = Guid.NewGuid();

                        }
                        if (socials.Count == 0)
                            btnAdd_Click(btnSocial, null);
                    }
                    #endregion

                    #region SMS
                    index = 1;
                    lastKey = Guid.NewGuid();
                    if (pnlSMS.Visible)
                    {
                        foreach (var sms in messages)
                        {
                            tempList = SmsList;
                            tempList[lastKey] = "ucPlayerSMS" + lastKey.ToString().Replace('-', '_');
                            SmsList = tempList;
                            var userCont = (ucPlayerSMS)LoadControl("~/Player Enrollment/ucPlayerSMS.ascx");
                            userCont.ID = SmsList[lastKey];
                            userCont.BindData(false);
                            userCont.BindSMSPlayer(sms);
                            pnlSMS.Controls.AddAt(index, userCont);
                            tempIds = SmsIds;
                            tempIds.Add(lastKey, sms.PlayerSMSID);
                            SmsIds = tempIds;
                            userCont.ShowDelete(lastKey);
                            index++;
                            lastKey = Guid.NewGuid();

                        }
                        if (messages.Count == 0)
                            btnAdd_Click(btnSMS, null);
                    }
                    #endregion

                    #region Global Preference
                    if (ucGlobalPreference.Visible)
                    {
                        if (address.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                            ucGlobalPreference.BindData("rbAddress");
                        else if (emails.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                            ucGlobalPreference.BindData("rbEmail");
                        else if (messages.Any(x => Convert.ToBoolean(x.GlobalPreferences)))
                            ucGlobalPreference.BindData("rbSMS");
                        else if (socials.Any(x => Convert.ToBoolean(x.GlobalPreferences)))
                            ucGlobalPreference.BindData("rbSocial");
                        else if (telephones.Any(x => Convert.ToBoolean(x.GlobalPrefrence)))
                            ucGlobalPreference.BindData("rbTelephone");
                    }


                    #endregion

                    #region Player Flags(Do Not Contact)

                    PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
                    DataSet dsStatus = EnrollmentDAL.GetPlayerStatusFlagsList(PlayerId);
                    objPlayerStatusFlags.Active = (bool)dsStatus.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<string>("FlagTypeName") == "Do Not Contact").Field<bool>("Active");
                    CheckBox objchckDoNotContact = (CheckBox)ucGlobalPreference.FindControl("chckDoNotContact");
                    objchckDoNotContact.Checked = objPlayerStatusFlags.Active;

                    #endregion Do Not Contact

                    pnlPIN.Visible = false;
                    divPin.Visible = pnlPIN.Visible;
                    if (!_objGroupPermission.EDITCREDITACCOUNT && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                    {
                        pnlPlayerIdentity.Enabled = false;
                        pnlAddress.Enabled = false;
                        pnlIdentification.Enabled = false;
                        DisableClendar = true;
                        pnlTelephone.Enabled = false;
                        pnlEmail.Enabled = false;
                        pnlSocial.Enabled = false;
                        pnlSMS.Enabled = false;
                    }
                }
                btnEnrollPrint.Attributes.CssStyle.Add("display", "none");
                btnEnrollOnly.Text = "Save";
                dvPnlSubSection.Visible = true;
                GetPlayerImage();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(EDIT, ENROLLNEWPLAYER, ex.Message);
            }
        }

        private void GetPlayerImage()
        {
            byte[] objArray = null;
            objArray = ImageUploadDAL.getImagefromDatabase(PlayerId, "I");

            hdnImagease64.Value = objArray != null ? Convert.ToBase64String(objArray, 0, objArray.Length) : string.Empty;

            if (!string.IsNullOrWhiteSpace(hdnImagease64.Value))
            {
                playerImage.ImageUrl = imgCard.ImageUrl = "data:image/jpeg;base64," + hdnImagease64.Value;
            }
        }

        /// <summary>
        /// Generates the image script.
        /// </summary>
        /// <param name="txt">The text.</param>
        /// <param name="monthcal">The monthcal.</param>
        /// <param name="secondMonthcal">The second monthcal.</param>
        /// <returns>System.String.</returns>
        private string GenerateImageScript(TextBox txt, WebMonthCalendar monthcal, WebMonthCalendar secondMonthcal)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendFormat("function ImgCalendar{0}() ", txt.ClientID);
                sb.AppendLine(" {");
                sb.AppendFormat(" if(document.getElementById('{0}') != 'undefined' && document.getElementById('{0}') != null)", secondMonthcal.ClientID);
                sb.AppendFormat(" document.getElementById('{0}').style.display = 'none';", secondMonthcal.ClientID);
                sb.AppendFormat(" if (document.getElementById('{0}') != null && document.getElementById('{0}') != 'undefined' &&document.getElementById('{0}').style.display == 'block') ", monthcal.ClientID);
                sb.AppendLine(" {");
                sb.AppendFormat(" if(document.getElementById('{0}') != 'undefined' && document.getElementById('{0}') != null)", monthcal.ClientID);
                sb.AppendFormat(" document.getElementById('{0}').style.display = 'none';", monthcal.ClientID);
                sb.AppendLine(" }");
                sb.AppendLine(" else {");
                sb.AppendFormat(" if(document.getElementById('{0}') != 'undefined' && document.getElementById('{0}') != null)", monthcal.ClientID);
                sb.AppendFormat("document.getElementById('{0}').style.display = 'block';", monthcal.ClientID);
                sb.AppendLine(" }");
                sb.AppendLine(" };");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GenerateImageScript", ENROLLNEWPLAYER, ex.Message);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Genderates the calender script.
        /// </summary>
        /// <param name="txt">The text.</param>
        /// <param name="monthcal">The monthcal.</param>
        /// <returns>System.String.</returns>
        private string GenderateCalenderScript(TextBox txt, WebMonthCalendar monthcal)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendFormat("function WebCalendar{0}(sender, args) ", txt.ClientID);
                sb.AppendLine(" {");
                sb.AppendFormat(" var vardate = new String(args.get_dates()[0]);");
                sb.AppendFormat(" var Dt = args.get_dates()[0];");
                sb.AppendFormat(" document.getElementById('{0}').focus();", txt.ClientID);
                sb.AppendFormat(" document.getElementById('{0}').value = Dt.format('MM/dd/yyyy'); ", txt.ClientID);
                sb.AppendFormat(" document.getElementById('{0}').style.display = 'none'; ", monthcal.ClientID);
                sb.AppendLine(" }");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GenderateCalenderScript", ENROLLNEWPLAYER, ex.Message);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Binds the identification calendar.
        /// </summary>
        /// <param name="identi">The identi.</param>
        private void BindIdentificationCalendar(ucPlayerIdentification identi)
        {
            try
            {
                //todo :need to review below code
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptFrom" + identi.ID, GenerateImageScript(identi.Dob, identi.CalendarView, identi.WebMonthCalendar), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptTo" + identi.ID, GenerateImageScript(identi.ExpireDate, identi.WebMonthCalendar, identi.CalendarView), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptDateFrom" + identi.ID, GenderateCalenderScript(identi.Dob, identi.CalendarView), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptDateTo" + identi.ID, GenderateCalenderScript(identi.ExpireDate, identi.WebMonthCalendar), true);
                //identi.imgDob.Attributes.Add("onclick", "javascript:ImgCalendar" + identi.Dob.ClientID + "();");
                //identi.imgExpire.Attributes.Add("onclick", "javascript:ImgCalendar" + identi.ExpireDate.ClientID + "();");
                //identi.CalendarView.ClientEvents.SelectionChanged = "WebCalendar" + identi.Dob.ClientID;
                //identi.WebMonthCalendar.ClientEvents.SelectionChanged = "WebCalendar" + identi.ExpireDate.ClientID;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindIdentificationCalendar", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Binds the address calendar.
        /// </summary>
        /// <param name="addre">The addre.</param>
        private void BindAddressCalendar(ucPlayerAddress addre)
        {
            try
            {
                //todo :need to review below code 
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptFrom" + addre.ID, GenerateImageScript(addre.FromDate, addre.CalendarView, addre.WebMonthCalendar), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptTo" + addre.ID, GenerateImageScript(addre.ToDate, addre.WebMonthCalendar, addre.CalendarView), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptDateFrom" + addre.ID, GenderateCalenderScript(addre.FromDate, addre.CalendarView), true);
                //Page.ClientScript.RegisterClientScriptBlock(GetType(), "scriptDateTo" + addre.ID, GenderateCalenderScript(addre.ToDate, addre.WebMonthCalendar), true);
                //addre.imgFrom.Attributes.Add("onclick", "javascript:ImgCalendar" + addre.FromDate.ClientID + "();");
                //addre.imgTo.Attributes.Add("onclick", "javascript:ImgCalendar" + addre.ToDate.ClientID + "();");
                //addre.CalendarView.ClientEvents.SelectionChanged = "WebCalendar" + addre.FromDate.ClientID;
                //addre.WebMonthCalendar.ClientEvents.SelectionChanged = "WebCalendar" + addre.ToDate.ClientID;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAddressCalendar", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Gets the enrollment configuration.
        /// </summary>
        private void GetEnrollmentConfiguration()
        {
            try
            {
                EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
                if (ddlEnrolType.SelectedValue != NEGONE)
                    EnrollmentTypeFields = manager.GetEnrollmentTypeCriteria(Convert.ToInt64(ddlEnrolType.SelectedValue));
                OtherCriterias = manager.GetOtherCriteria();
                DuplicateCriterias = manager.GetDuplicateCriteria();
                duplicateFirstName.Value = DuplicateCriterias.IsFirstName.ToString();
                duplicateLastName.Value = DuplicateCriterias.IsLastName.ToString();
                duplicateGender.Value = DuplicateCriterias.IsGender.ToString();
                duplicateDateOfBirth.Value = DuplicateCriterias.IsBirthday.ToString();
                duplicateState.Value = DuplicateCriterias.IsState.ToString();
                duplicateCity.Value = DuplicateCriterias.IsCity.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEnrollmentConfiguration", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Resets the popup panel.
        /// </summary>
        private void ResetPopupPanel()
        {
            try
            {
                btnNo.Visible = btnYes.Visible = btnOk.Visible = dlMessingField.Visible = lblMissingMessage.Visible = pnlCancelNotify.Visible = pnlDuplicate.Visible = lblNotifyMessage.Visible = pnlViewPatron.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetPopupPanel", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Binds the drop down.
        /// </summary>
        /// <param name="drpObject">The DRP object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>
        /// <param name="customSelectText">The custom select text.</param>
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                if (!string.IsNullOrWhiteSpace(customSelectText))
                {
                    var li = new ListItem { Text = customSelectText, Value = NEGONE };
                    drpObject.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Validates the global preference.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateGlobalPreference()
        {
            string message = string.Empty;
            try
            {
                if ((ucGlobalPreference.GetRadio("rbAddress").Visible) && (ucGlobalPreference.GetRadio("rbAddress").Checked))
                {
                    var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                    if (!address.Any(x => Convert.ToBoolean(x.Prefered.Checked)))
                        message = ",Address cannot be Global Preferred until it mark as preferred.";

                    if (!address.Any(x => x.Prefered.Checked && Convert.ToInt64(x.DropDownType.SelectedValue) > 0 && !string.IsNullOrEmpty(x.AddressLine1.Text)) && message == string.Empty)
                        message = ",Address cannot be Global Preferred without address detail.";
                }
                else if ((ucGlobalPreference.GetRadio("rbEmail").Visible) && (ucGlobalPreference.GetRadio("rbEmail").Checked))
                {
                    var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList();
                    if (!emails.Any(x => Convert.ToBoolean(x.Prefered.Checked)))
                        message = ",Email cannot be Global Preferred until it mark as preferred.";

                    if (!emails.Any(x => x.Prefered.Checked && Convert.ToInt64(x.DropDownType.SelectedValue) > 0 && !string.IsNullOrEmpty(x.EmailAddress.Text)) && message == string.Empty)
                        message = ",Email cannot be Global Preferred without email details.";
                }
                else if ((ucGlobalPreference.GetRadio("rbSMS").Visible) && (ucGlobalPreference.GetRadio("rbSMS").Checked))
                {
                    var sms = pnlSMS.Controls.OfType<ucPlayerSMS>().ToList();
                    if (!sms.Any(x => Convert.ToBoolean(x.Prefered.Checked)))
                        message = ",SMS cannot be Global Preferred until it mark as preferred.";

                    if (!sms.Any(x => x.Prefered.Checked && Convert.ToInt64(x.DropDownType.SelectedValue) > 0 && !string.IsNullOrEmpty(x.SMSNumber.Text)) && message == string.Empty)
                        message = ",SMS cannot be Global Preferred without sms details.";
                }
                else if ((ucGlobalPreference.GetRadio("rbSocial").Visible) && (ucGlobalPreference.GetRadio("rbSocial").Checked))
                {
                    var socials = pnlSocial.Controls.OfType<ucPlayerSocial>().ToList();
                    if (!socials.Any(x => Convert.ToBoolean(x.Prefered.Checked)))
                        message = ",Social cannot be Global Preferred until it mark as preferred.";

                    if (!socials.Any(x => x.Prefered.Checked && Convert.ToInt64(x.DropDownType.SelectedValue) > 0 && !string.IsNullOrEmpty(x.SocialAccount.Text)) && message == string.Empty)
                        message = ",Social cannot be Global Preferred without social details.";
                }
                else if ((ucGlobalPreference.GetRadio("rbTelephone").Visible) && (ucGlobalPreference.GetRadio("rbTelephone").Checked))
                {
                    var telephones = pnlTelephone.Controls.OfType<ucPlayerTelephone>().ToList();
                    if (!telephones.Any(x => Convert.ToBoolean(x.Prefered.Checked)))
                        message = ",Telephone cannot be Global Preferred until it mark as preferred.";

                    if (!telephones.Any(x => x.Prefered.Checked && Convert.ToInt64(x.DropDownType.SelectedValue) > 0 && !string.IsNullOrEmpty(x.PhoneNumber.Text)) && message == string.Empty)
                        message = ",Telephone cannot be Global Preferred without telephone details.";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateGlobalPreference", ENROLLNEWPLAYER, ex.Message);
            }
            return message;
        }

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateType()
        {
            string message = string.Empty;
            string msg = string.Empty;
            try
            {
                if (pnlAddress.Visible)
                {
                    var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                    var anyDuplicate = address.Where(y => y.Temporary.Checked == false).GroupBy(x => x.DropDownType.SelectedItem.Text).Any(g => g.Count() > 1);
                    if (anyDuplicate)
                    {
                        message += ",Address Type cannot be duplicate.";
                        address.ForEach(x => msg += x.AddValidateType());
                    }
                    else
                    {
                        address.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
                if (pnlEmail.Visible)
                {
                    var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList();
                    var anyDuplicate = emails.GroupBy(x => x.DropDownType.SelectedItem.Text).Any(g => g.Count() > 1);
                    if (anyDuplicate)
                    {
                        message += ",Email Type cannot be duplicate.";
                        emails.ForEach(x => msg += x.AddValidateType());
                    }
                    else
                    {
                        emails.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
                if (pnlSMS.Visible)
                {
                    var sms = pnlSMS.Controls.OfType<ucPlayerSMS>().ToList();
                    var anyDuplicate = sms.GroupBy(x => x.DropDownType.SelectedItem.Text).Any(g => g.Count() > 1);
                    if (anyDuplicate)
                    {
                        message += ",SMS Type cannot be duplicate.";
                        sms.ForEach(x => msg += x.AddValidateType());
                    }
                    else
                    {
                        sms.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
                if (pnlSocial.Visible)
                {
                    var socials = pnlSocial.Controls.OfType<ucPlayerSocial>().ToList();
                    var anyDuplicate = socials.GroupBy(x => x.DropDownType.SelectedItem.Text).Any(g => g.Count() > 1);
                    if (anyDuplicate)
                    {
                        message += ",Social Type cannot be duplicate.";
                        socials.ForEach(x => msg += x.AddValidateType());
                    }
                    else
                    {
                        socials.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
                if (pnlTelephone.Visible)
                {
                    var telephones = pnlTelephone.Controls.OfType<ucPlayerTelephone>().ToList();
                    var anyDuplicate = telephones.GroupBy(x => x.DropDownType.SelectedItem.Text).Any(g => g.Count() > 1);
                    if (anyDuplicate)
                    {
                        message += ",Phone Type cannot be duplicate.";
                        telephones.ForEach(x => msg += x.AddValidateType());
                    }
                    else
                    {
                        telephones.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateType", ENROLLNEWPLAYER, ex.Message);
            }
            return message;
        }


        public long DefaultEnrollmentValueId(EnrollmentDefaultEnums enrollmentDefaultEnums)
        {
            long defaultValue = 0;
            long propertyId = Convert.ToInt64(Session["DefaultProp"]);
            if (EnrollmentDefaultList?.Any() == true)
            {
                var enrollmentDefault = EnrollmentDefaultList.Where(x => x.EnrollmentDefaultKey == enrollmentDefaultEnums.ToString());
                if (enrollmentDefault != null)
                {
                    switch (enrollmentDefaultEnums)
                    {
                        case EnrollmentDefaultEnums.EmailType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                DataSet emailTypeDSet;
                                emailTypeDSet = EnrollmentDAL.GetEmailTypeList(propertyId, null);
                                if (emailTypeDSet.HasData())
                                {
                                    var rowCol = emailTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.EMAIL_TYPE_MASTER_ID) == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        defaultValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.EMAIL_TYPE_ID]);
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.SMSType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                DataSet smsTypeDSet;
                                smsTypeDSet = EnrollmentDAL.GetSmsTypeList();
                                if (smsTypeDSet.HasData())
                                {
                                    var rowCol = smsTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.SMS_TYPE_ID) == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                        defaultValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.SMS_TYPE_ID]);
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.TelephoneType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                DataSet telephoneTypeDSet;
                                telephoneTypeDSet = EnrollmentDAL.GetPhoneTypeList(propertyId, null);
                                if (telephoneTypeDSet.HasData())
                                {
                                    var rowCol = telephoneTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<Int64>(GlobalConstants.PHONE_TYPE_MASTER_ID) == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        defaultValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.PHONE_TYPE_ID]);
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.SocialNetworkType:
                            if (enrollmentDefault.FirstOrDefault().Active)
                            {
                                DataSet smsTypeDSet;
                                smsTypeDSet = EnrollmentDAL.GetSocialTypeList();
                                if (smsTypeDSet.HasData())
                                {
                                    var rowCol = smsTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.SOCIAL_TYPE_ID) == enrollmentDefault.FirstOrDefault().EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        defaultValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.SOCIAL_TYPE_ID]);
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
        /// <summary>
        /// Validates the prefered.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidatePrefered()
        {
            string message = string.Empty;
            try
            {
                var addressList = EnrollmentDAL.GetAddress(PlayerId, null);
                var telephonesList = EnrollmentDAL.GetPhone(PlayerId, null);
                var emailsList = EnrollmentDAL.GetEmail(PlayerId, null);
                var socialsList = EnrollmentDAL.GetSocial(PlayerId, null);
                var smsList = EnrollmentDAL.GetSms(PlayerId, null);

                if (pnlAddress.Visible)
                {
                    var addresses = pnlAddress.Controls
                                            .OfType<ucPlayerAddress>()
                                            .Where(x => x.IsValidAddress())
                                            .ToList();
                    if (addresses.Any())
                    {
                        if (addresses.Where(x => x.Prefered.Checked).Count() > 1)
                            message += ",more than 1 address cannot be prefered.";

                        if ((string.IsNullOrEmpty(Request.QueryString[MODE])
                                    && !addresses.Any(x => x.Prefered.Checked))
                            || (Request.QueryString[MODE].IsIn(EDIT)
                                    && addresses.Count > addressList.Count
                                    && !addresses.Any(x => x.Prefered.Checked)))
                        {
                            message += string.Format(",{0}", GlobalConstants.PlayerPreferredRequired);
                        }
                    }
                }
                if (pnlEmail.Visible)
                {
                    var emails = pnlEmail.Controls
                                    .OfType<ucPlayerEmail>()
                                    .Where(x => !x.DropDownStatus.SelectedValue.IsIn("-1")
                                                        || !x.DropDownType.SelectedValue.IsIn("-1")
                                                        || !string.IsNullOrEmpty(x.EmailAddress.Text))
                                    .ToList();

                    //Check for enrollmnet defaults and filter out the list

                    long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.EmailType);
                    if (defaultValue != 0)
                    {
                        var existingDefaultEmails = emails.Where(x => x.DropDownType.SelectedValue == defaultValue.ToString());
                        if (existingDefaultEmails?.Any() == true)
                        {
                            var existingDefaultEmail = existingDefaultEmails.FirstOrDefault();
                            if (existingDefaultEmail != null && string.IsNullOrEmpty(existingDefaultEmail.EmailAddress.Text) && existingDefaultEmail.DropDownStatus.SelectedValue.IsIn("-1"))
                            {
                                emails = emails.Except(existingDefaultEmails).ToList();
                            }
                        }
                    }
                    if (emails.Any())
                    {
                        if (emails.Where(x => x.Prefered.Checked).Count() > 1)
                            message += ",more than 1 email cannot be prefered.";

                        var validEmailsStatusList = emails.Where(x => x.DropDownStatus.SelectedValue.IsIn("2"));

                        if (validEmailsStatusList != null && validEmailsStatusList.Where(x => string.IsNullOrEmpty(x.EmailAddress.Text)).Any())
                        {
                            message += ",blank value of Email Address is not allowed in case of selected status Yes.";
                        }

                        if (validEmailsStatusList.Any() && !validEmailsStatusList.Any(x => x.Prefered.Checked)
                            || (string.IsNullOrEmpty(Request.QueryString[MODE])
                                    && !validEmailsStatusList.Any(x => x.Prefered.Checked))
                            || (Request.QueryString[MODE].IsIn(EDIT)
                                    && emails.Count > emailsList.Count
                                    && !validEmailsStatusList.Any(x => x.Prefered.Checked)))
                        {
                            message += ",1 preferred email is required.";
                        }
                    }
                }
                if (pnlSMS.Visible)
                {
                    var sms = pnlSMS.Controls
                                .OfType<ucPlayerSMS>()
                                .Where(x => !x.DropDownStatus.SelectedValue.IsIn("-1")
                                                        || !x.DropDownType.SelectedValue.IsIn("-1")
                                                        || !string.IsNullOrEmpty(x.SMSNumber.Text))
                                .ToList();
                    //Check for enrollmnet defaults and filter out the list

                    long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.SMSType);
                    if (defaultValue != 0)
                    {
                        var existingDefaultSMSes = sms.Where(x => x.DropDownType.SelectedValue == defaultValue.ToString());
                        if (existingDefaultSMSes?.Any() == true)
                        {
                            var existingDefaultSMS = existingDefaultSMSes.FirstOrDefault();
                            if (existingDefaultSMS != null && string.IsNullOrEmpty(existingDefaultSMS.SMSNumber.Text) && existingDefaultSMS.DropDownStatus.SelectedValue.IsIn("-1"))
                            {
                                sms = sms.Except(existingDefaultSMSes).ToList();
                            }
                        }
                    }
                    if (sms.Any())
                    {
                        if (sms.Where(x => x.Prefered.Checked).Count() > 1)
                            message += ",more than 1 sms cannot be prefered.";

                        var validSMSStatusList = sms.Where(x => x.DropDownStatus.SelectedValue.IsIn("2"));

                        if (validSMSStatusList != null && validSMSStatusList.Where(x => string.IsNullOrEmpty(x.SMSNumber.Text)).Any())
                        {
                            message += ",blank value of SMS number is not allowed in case of selected status Yes.";
                        }

                        if (validSMSStatusList.Any() && !validSMSStatusList.Any(x => x.Prefered.Checked)
                            || (string.IsNullOrEmpty(Request.QueryString[MODE])
                                    && !validSMSStatusList.Any(x => x.Prefered.Checked))
                            || (Request.QueryString[MODE].IsIn(EDIT)
                                    && sms.Count > smsList.Count
                                    && !validSMSStatusList.Any(x => x.Prefered.Checked)))
                        {
                            message += ",1 preferred sms is required.";
                        }
                    }
                }
                if (pnlSocial.Visible)
                {
                    var socials = pnlSocial.Controls
                                        .OfType<ucPlayerSocial>()
                                        .Where(x => !x.DropDownStatus.SelectedValue.IsIn("-1")
                                                        || !x.DropDownType.SelectedValue.IsIn("-1")
                                                        || !string.IsNullOrEmpty(x.SocialAccount.Text))
                                        .ToList();
                    //Check for enrollmnet defaults and filter out the list

                    long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.SocialNetworkType);
                    if (defaultValue != 0)
                    {
                        var existingDefaultSocials = socials.Where(x => x.DropDownType.SelectedValue == defaultValue.ToString());
                        if (existingDefaultSocials?.Any() == true)
                        {
                            var existingDefaultSocial = existingDefaultSocials.FirstOrDefault();
                            if (existingDefaultSocial != null && string.IsNullOrEmpty(existingDefaultSocial.SocialAccount.Text) && existingDefaultSocial.DropDownStatus.SelectedValue.IsIn("-1"))
                            {
                                socials = socials.Except(existingDefaultSocials).ToList();
                            }
                        }
                    }
                    if (socials.Any())
                    {
                        if (socials.Where(x => x.Prefered.Checked).Count() > 1)
                            message += ",more than 1 social cannot be prefered.";

                        var validSocialStatusList = socials.Where(x => x.DropDownStatus.SelectedValue.IsIn("2"));

                        if (validSocialStatusList != null && validSocialStatusList.Where(x => string.IsNullOrEmpty(x.SocialAccount.Text)).Any())
                        {
                            message += ",blank value of Social Account number is not allowed in case of selected status Yes.";
                        }

                        if (validSocialStatusList.Any() && !validSocialStatusList.Any(x => x.Prefered.Checked)
                            || (string.IsNullOrEmpty(Request.QueryString[MODE])
                                    && !validSocialStatusList.Any(x => x.Prefered.Checked))
                            || (Request.QueryString[MODE].IsIn(EDIT)
                                    && socials.Count > socialsList.Count
                                    && !validSocialStatusList.Any(x => x.Prefered.Checked)))
                        {
                            message += ",1 preferred social is required.";
                        }
                    }
                }
                if (pnlTelephone.Visible)
                {
                    var telephones = pnlTelephone.Controls
                                            .OfType<ucPlayerTelephone>()
                                            .Where(x => !x.DropDownStatus.SelectedValue.IsIn("-1")
                                                        || !x.DropDownType.SelectedValue.IsIn("-1")
                                                        || !string.IsNullOrEmpty(x.PhoneNumber.Text))
                                            .ToList();
                    //Check for enrollmnet defaults and filter out the list

                    long defaultValue = DefaultEnrollmentValueId(EnrollmentDefaultEnums.TelephoneType);
                    if (defaultValue != 0)
                    {
                        var existingDefaultPhones = telephones.Where(x => x.DropDownType.SelectedValue == defaultValue.ToString());
                        if (existingDefaultPhones?.Any() == true)
                        {
                            var existingDefaultPhone = existingDefaultPhones.FirstOrDefault();
                            if (existingDefaultPhone != null && string.IsNullOrEmpty(existingDefaultPhone.PhoneNumber.Text) && existingDefaultPhone.DropDownStatus.SelectedValue.IsIn("-1"))
                            {
                                telephones = telephones.Except(existingDefaultPhones).ToList();
                            }
                        }
                    }
                    if (telephones.Any())
                    {
                        if (telephones.Where(x => x.Prefered.Checked).Count() > 1)
                            message += ",more than 1 telephone cannot be prefered.";

                        var validTelephoneStatusList = telephones.Where(x => x.DropDownStatus.SelectedValue.IsIn("2"));

                        if (validTelephoneStatusList != null && validTelephoneStatusList.Where(x => string.IsNullOrEmpty(x.PhoneNumber.Text)).Any())
                        {
                            message += ",blank value of Phone number is not allowed in case of selected status Yes.";
                        }

                        if (validTelephoneStatusList.Any() && !validTelephoneStatusList.Any(x => x.Prefered.Checked)
                            || (string.IsNullOrEmpty(Request.QueryString[MODE])
                                    && !validTelephoneStatusList.Any(x => x.Prefered.Checked))
                            || (Request.QueryString[MODE].IsIn(EDIT)
                                    && telephones.Count > telephonesList.Count
                                    && !validTelephoneStatusList.Any(x => x.Prefered.Checked)))
                        {
                            message += ",1 preferred telephone is required.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePrefered", ENROLLNEWPLAYER, ex.Message);
            }
            return message;
        }
        /// <summary>
        /// Validates the check temporary.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateCheckTemp()
        {
            string message = string.Empty;
            try
            {

                var Currentaddress = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                int CurrentaddressCount = Currentaddress.Count;
                List<PlayerAddress> liTempAddress = new List<PlayerAddress>();
                if (CurrentaddressCount > 1)
                {
                    if (Currentaddress.Where(x => x.Temporary.Checked).Count() > 1)
                    {
                        var tempaddress = Currentaddress.Where(x => x.Temporary.Checked);
                        foreach (var item in tempaddress)
                        {
                            List<ucPlayerAddress> overlap = tempaddress.Where(a => (Convert.ToDateTime(a.FromDate.Text) >= Convert.ToDateTime(item.FromDate.Text) &&
                                                                Convert.ToDateTime(a.FromDate.Text) <= Convert.ToDateTime(item.ToDate.Text))).ToList();
                            int count = overlap.Count;
                            if (count > 1)
                            {
                                message += ",Temp addresses are Overlapped.";
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateCheckTemp", ENROLLNEWPLAYER, ex.Message);
            }
            return message;
        }

        /// <summary>
        /// Enrolls this instance.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        private bool Enroll()
        {
            Session["IsEnroll"] = true;
            rescanButtonClicked.Value = "";
            hdnCurrentElement.Value = string.Empty;
            SessionInfo _objSessionInfo = new SessionInfo();

            bool result = false;
            bool isUpdate = false;
            var objEnrollmentDto = new EnrollmentDto();
            try
            {

                #region ""          Get all controls data           ""

                EnrollmentManager objEnrollmentManager = new EnrollmentManager();
                string errorMessages = string.Empty;
                var playerIdentity = pnlPlayerIdentity.Controls.OfType<ucPlayerIdentity>().FirstOrDefault();
                var identifications = pnlIdentification.Controls.OfType<ucPlayerIdentification>().ToList();
                var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var telephones = pnlTelephone.Controls.OfType<ucPlayerTelephone>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var socials = pnlSocial.Controls.OfType<ucPlayerSocial>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var sms = pnlSMS.Controls.OfType<ucPlayerSMS>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var pin = pnlPIN.Controls.OfType<ucPlayerPin>().FirstOrDefault();
                var global = pnlGlobalPreference.Controls.OfType<ucGlobalPreference>().FirstOrDefault();
                Session[PLAYERPIN] = null;
                Session[PLAYERPIN] = pin.PlayerPin.ToString().Trim();
                #endregion

                DataSet ds = new DataSet();

                #region ""          Validation Check            ""

                if (pnlPlayerIdentity.Visible)
                    errorMessages += playerIdentity.Validate();

                if (pnlIdentification.Visible)
                {
                    identifications.ForEach(x => errorMessages += x.Validate());
                    errorMessages += ValidateIdentification();

                    ds = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session[DEFAULTPROP]));
                    if (ds != null && ds.Tables.Count > 0 && !ds.Tables[0].AsEnumerable().Any(x => x.Field<bool>(ISSSN)))
                        errorMessages += NOIDACCEPTSSN;

                    string sDOB = "";
                    if (!string.IsNullOrWhiteSpace(playerIdentity.Dob.Text))
                    {
                        try
                        {
                            DateTime birthDateConvert = Convert.ToDateTime(playerIdentity.Dob.Text);
                            if (IsValidDateTimeOnly(playerIdentity.Dob))
                            {
                                var dateTime = GetDateByCulture(playerIdentity.Dob.Text);
                                sDOB = Convert.ToDateTime(dateTime).ToString(MMDDYYYY);
                            }
                        }
                        catch
                        {
                            playerIdentity.Dob.Text = string.Empty;
                        }
                    }

                    string sGender = playerIdentity.gender;
                    int primaryCount = 0;

                    foreach (var id in identifications)
                    {
                        if (!string.IsNullOrWhiteSpace(id.Dob.Text))
                        {
                            if ((IsValidDateTimeOnly(playerIdentity.Dob)) && (IsValidDateTimeOnly(id.Dob)))
                            {
                                if (Convert.ToDateTime(id.Dob.Text).ToString(MMDDYYYY) != string.Empty)
                                {
                                    if (Convert.ToDateTime(GetDateByCulture(id.Dob.Text)).ToString(MMDDYYYY) != sDOB)
                                    {
                                        if (sDOB != "")
                                        {
                                            errorMessages += DOBDOESNOTMATCH;
                                            id.AddValidateDOB();
                                            playerIdentity.AddValidateDOB();
                                        }
                                        else
                                        {
                                            sDOB = id.Dob.Text;
                                            id.RemoveValidateDOB();
                                            playerIdentity.RemoveValidateDOB();
                                        }
                                    }
                                }
                            }
                        }

                        if (id.gender != NEGONE)
                        {
                            if (id.gender != sGender)
                            {
                                if (sGender != NEGONE)
                                {
                                    errorMessages += GENDOESNOTMATCH;
                                    id.AddValidateGender();
                                    playerIdentity.AddValidateGender();
                                }
                                else
                                {
                                    sGender = id.gender;
                                    id.RemoveValidateGender();
                                    playerIdentity.RemoveValidateGender();
                                }
                            }
                        }

                        if (id.IsPrimary)
                        {
                            primaryCount++;
                        }
                    }
                    if (primaryCount > ONERECORD)
                    {
                        // only one primary ID allowed.
                        errorMessages += ONEPRIMARYALLOWED;
                    }
                }

                if (pnlAddress.Visible)
                    address.ForEach(x => errorMessages += x.Validate());
                if (pnlTelephone.Visible)
                    telephones.ForEach(x => errorMessages += x.Validate());
                if (pnlEmail.Visible)
                    emails.ForEach(x => errorMessages += x.Validate());
                if (pnlSocial.Visible)
                    socials.ForEach(x => errorMessages += x.Validate());
                if (pnlSMS.Visible)
                    sms.ForEach(x => errorMessages += x.Validate());
                if (pnlPIN.Visible)
                    errorMessages += pin.Validate();

                errorMessages += ValidateType();
                errorMessages += ValidatePrefered();
                errorMessages += ValidateAddress();
                errorMessages += ValidateSSN();
                errorMessages += ValidateCheckTemp();

                if (pnlGlobalPreference.Visible)
                    errorMessages += ValidateGlobalPreference();

                #endregion

                if (string.IsNullOrEmpty(errorMessages))
                {
                    pnlDuplicate.Visible = false;
                    CheckDuplicateCriteria();

                    #region ""      Enroll Or Save Player       ""
                    if (!pnlDuplicate.Visible)
                    {
                        #region " Addres/Email Verification Started "

                        if (OpenContactVerificationPopup()) return false;

                        #endregion

                        string universalPlayerId = string.Empty;

                        objEnrollmentDto = playerIdentity.Save(PlayerId, out universalPlayerId, UniversalPlayerId, Convert.ToInt64(ddlEnrolType.SelectedValue), out isUpdate);
                        PlayerId = objEnrollmentDto.PlayerId;

                        if (string.IsNullOrEmpty(UniversalPlayerId))
                            UniversalPlayerId = universalPlayerId;

                        if (PlayerId == 0 && string.IsNullOrEmpty(UniversalPlayerId))
                        {
                            ResetPopupPanel();
                            errorMessages = objEnrollmentDto.ErrorDescription ?? SOMETHINGWENTWRONG;
                            Label3.Text = ENROLLMENTERROR_NORMAL;
                            pnlCancelNotify.Visible = lblMissingMessage.Visible = dlMessingField.Visible = btnOk.Visible = true;
                            dlMessingField.DataSource = errorMessages.Split(',').ToList();
                            dlMessingField.DataBind();
                            lblEnrollMessage.Text = errorMessages;
                            wdwNotificationEnroll.Header.CaptionText = NOTIFICATION;
                            wdwNotificationEnroll.InitialLocation = DialogWindowPosition.Centered;
                            wdwNotificationEnroll.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

                            return false;
                        }

                        if (PlayerId > 0 && !isUpdate)
                        {
                            //Add a Dominant Property for the Enrolled Player. The same is done in PatronLogix while enrolling from Super.
                            int propertyId = Session[GlobalConstants.EnrollmentPropertyString] != null ? Convert.ToInt32(Session[GlobalConstants.EnrollmentPropertyString]) : 0;
                            _enrollmentManager.AddPlayerDominantProperty(PlayerId, propertyId, _objSessionInfoPage.LoginName, DateTime.Now, _objSessionInfoPage.LoginName, DateTime.Now);
                        }
                        if (UniversalPlayerId.Trim().Length < 9)
                        {
                            int count = 9 - UniversalPlayerId.Trim().Length;
                            int i = 0;
                            while (i < count)
                            {
                                UniversalPlayerId = ZERO + UniversalPlayerId;
                                i++;
                            }
                        }
                        Session[STRUNIVID] = UniversalPlayerId;

                        if (pnlIdentification.Visible)
                        {
                            _objSessionInfo = new SessionInfo();

                            if (Session[USERSESSIONDATA] != null)
                            {
                                _objSessionInfo = (SessionInfo)Session[USERSESSIONDATA];
                            }
                            identifications.ForEach(x => x.Save(PlayerId));

                            #region ""      SSN Save        ""

                            if (ds != null && ds.Tables.Count > 0)
                            {
                                var IdentificationTypeId = ds.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<bool>(ISSSN) == true).Field<long>(IDENTIFICATIONTYPEID);
                                string hexvalue = string.Empty;
                                if (!string.IsNullOrEmpty(txtSSN.Text) && txtSSN.Text != ssnMaskedValue)
                                {
                                    string ssn = txtSSN.Text.Trim();
                                    string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                    hexvalue = EncryptionUtil.Encrypt(ssn, encryptionKey);
                                }

                                if(!_objGroupPermission.VIEWSSN && !string.IsNullOrEmpty(ExistingSSNText) && !chkNonUsCitizen.Checked)
                                {
                                    hexvalue = EncryptionUtil.Encrypt(ExistingSSNText, StaticGlobalInfo.objConfigInfo.EncryptionKey);
                                }
                                
                                PlayerIdentification playerIdentification = new PlayerIdentification();
                                playerIdentification.PlayerId = PlayerId;
                                playerIdentification.IdentificationTypeId = IdentificationTypeId;
                                playerIdentification.IDNumber = Convert.ToString(hexvalue);
                                playerIdentification.Primary = false;
                                playerIdentification.ExpireDate = new DateTime(2079, 6, 6);
                                playerIdentification.NonUSCitizen = chkNonUsCitizen.Checked;
                                playerIdentification.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                                if (txtSSN.Visible && !string.IsNullOrEmpty(hdnSSNId.Value))
                                {
                                    playerIdentification.ID = Convert.ToInt64(hdnSSNId.Value);
                                    playerIdentification.UpdatedBy = _objSessionInfo.LoginName;
                                    playerIdentification.UpdatedDate = DateTime.Now;
                                    playerIdentification.sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                                    playerIdentification.userId = _objSessionInfo.LoginName;
                                    result = Convert.ToBoolean(EnrollmentDAL.UpdateIdentification(playerIdentification));
                                }
                                else if (!string.IsNullOrEmpty(hexvalue))
                                {
                                    // only insert ssn as id when user put it in, don't save an empty record.
                                    playerIdentification.CreatedBy = _objSessionInfo.LoginName;
                                    playerIdentification.CreatedDate = DateTime.Now;
                                    playerIdentification.sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                                    playerIdentification.userId = _objSessionInfo.LoginName;
                                    result = Convert.ToBoolean(EnrollmentDAL.InsertIdentification(playerIdentification));
                                }
                            }
                            #endregion
                        }

                        PlayerRestriction playerRestriction = new PlayerRestriction();
                        if (Session[DEFAULTPROP] != null)
                        {
                            propertyID = Convert.ToInt64(Session[DEFAULTPROP]);
                            playerRestriction = IsExcluded(Restrictions.EditContactPreferences, propertyID.Value, PlayerId, false);
                        }
                        if (!playerRestriction.IsRestricted)
                        {
                            if (pnlAddress.Visible)
                                address.ForEach(x => x.Save(PlayerId));
                            if (pnlTelephone.Visible)
                                telephones.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                            if (pnlEmail.Visible)
                                emails.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                            if (pnlSocial.Visible)
                                socials.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                            if (pnlSMS.Visible)
                                sms.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                            if (pnlGlobalPreference.Visible)
                                global.Save(PlayerId, AddressId, EmailId, TelephoneId, SocialId, SMSId);
                        }

                        if (!string.IsNullOrEmpty(hdnImagease64.Value))
                        {
                            byte[] playerIDImage = new byte[0];
                            byte[] CardIDImageBytes = System.Convert.FromBase64String(hdnImagease64.Value);
                            int resultInsert = ImageUploadDAL.ImageToDatabase(PlayerId, playerIDImage, CardIDImageBytes);
                        }

                        if (pnlPIN.Visible)
                            pin.Save(PlayerId);

                        result = true;
                        Session[SECONDARY_AUTH_CONFIG_CODE] = null;

                        #endregion
                        bool.TryParse(ViewState[App_Constants.AppConstants.TemporaryPlayer]?.ToString(), out bool isTemporaryAccount);
                        if (isUpdate && !isTemporaryAccount)
                        {
                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);

                            if (pnlPIN.Visible)
                            {
                                if (!string.IsNullOrEmpty(pin.PlayerPin))
                                {
                                    long loginUserId;
                                    var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                                    long.TryParse(loginId, out loginUserId);
                                    try
                                    {
                                        new Thread(() =>
                                        {
                                            try
                                            {
                                                string encryptedKey = EncryptionUtil.Encrypt(pin.PlayerPin, StaticGlobalInfo.objConfigInfo.EncryptionKey);
                                                //Sending 0 propertyID so that it can send the request to own CMS as well
                                                SyncPlayerData syncPlayer = new SyncPlayerData(PlayerId, UniversalPlayerId, string.Empty, _objSessionInfoPage.LoginName, 0, true, true, true, true, false, true, true);
                                                syncPlayer.SyncPlayerPin(encryptedKey, Convert.ToInt64(Session[DEFAULTPROP]), loginUserId);
                                            }
                                            catch (Exception ex)
                                            {
                                                ErrorLoggerDAL.ErrorLog(SYNCPLAYERPIN, ENROLLNEWPLAYER, ex.Message);
                                            }
                                        }
                                        ).Start();
                                    }
                                    catch (Exception ex)
                                    {
                                        ErrorLoggerDAL.ErrorLog(SYNCPLAYERPIN, ENROLLNEWPLAYER, ex.Message);
                                    }
                                }
                            }
                        }
                        else
                        {
                            SyncPlayerAfterEnrollment(objEnrollmentDto);
                        }
                    }
                }
                else
                {
                    #region ""      Show Validation PopUp       ""

                    ResetPopupPanel();
                    pnlCancelNotify.Visible = lblMissingMessage.Visible = dlMessingField.Visible = btnOk.Visible = true;
                    if (errorMessages.Length > 1)
                        errorMessages = errorMessages.Substring(1, errorMessages.Length - 1);
                    dlMessingField.DataSource = errorMessages.Split(',').ToList();
                    dlMessingField.DataBind();
                    lblMissingMessage.Text = ENROLLMENTERROR;

                    wdwNotification.Header.CaptionText = NOTIFICATION;
                    btnEnrollOnly.Focus();
                    wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                    wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Session[SECONDARY_AUTH_CONFIG_CODE] = null;
                ErrorLoggerDAL.ErrorLog(ENROLL, ENROLLNEWPLAYER, ex.Message);
            }
            return result;
        }

        public bool OpenContactVerificationPopup()
        {
            bool isEnabled = false;
            try
            {

                if (!StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
                    return isEnabled;

                var ucPlayerAddresses = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var ucPlayerEmails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList().OrderBy(i => i.Prefered.Checked).ToList();

                List<PlayerAddress> playerAddresses = new List<PlayerAddress>();
                List<PlayerEmail> playerEmails = new List<PlayerEmail>();

                if (Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT)
                {
                    var address = EnrollmentDAL.GetAddress(PlayerId, null);
                    foreach (var addr in address)
                    {
                        var addressUserControl = ucPlayerAddresses.Where(x => x.HdnId.Value.Equals(addr.ID.ToString(), StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                        var isChanged = addressUserControl.IsAddressChanged(addr);
                        if (!(string.IsNullOrWhiteSpace(addressUserControl.AddressLine1.Text) && string.IsNullOrWhiteSpace(addressUserControl.AddressLine2.Text)) && isChanged)
                        {
                            PlayerAddress playerAdd = addressUserControl.GetAddress();
                            playerAdd.ReferenceNumber = addressUserControl.ID;
                            if (playerAdd.AddressTypeID != -1)
                            {
                                playerAddresses.Add(playerAdd);
                            }
                        }

                    }

                    var emails = EnrollmentDAL.GetEmail(PlayerId, null);
                    foreach (var email in emails)
                    {
                        var emailUserControl = ucPlayerEmails.Where(x => x.HdnId.Value.Equals(email.ID.ToString(), StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(emailUserControl.EmailAddress.Text) && emailUserControl.IsEmailChanged(email))
                        {
                            PlayerEmail playerEmail = emailUserControl.GetEmail();
                            if (playerEmail.EmailTypeId != -1)
                            {
                                playerEmail.ReferenceNumber = emailUserControl.ID;
                                playerEmails.Add(playerEmail);
                            }
                        }
                    }

                }

                foreach (var address in ucPlayerAddresses)
                {
                    if (!(string.IsNullOrWhiteSpace(address.AddressLine1.Text) && string.IsNullOrWhiteSpace(address.AddressLine2.Text)) && string.IsNullOrWhiteSpace(address.HdnContactVerificationId.Value)
                        && !playerAddresses.Any(x => x.ReferenceNumber.Equals(address.ID, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        PlayerAddress playerAdd = address.GetAddress();
                        playerAdd.ReferenceNumber = address.ID;
                        if (playerAdd.AddressTypeID != -1)
                        {
                            playerAddresses.Add(playerAdd);
                        }
                    }
                }

                foreach (var ucPlayerEmail in ucPlayerEmails)
                {
                    if (!string.IsNullOrWhiteSpace(ucPlayerEmail.EmailAddress.Text) && string.IsNullOrWhiteSpace(ucPlayerEmail.HdnContactVerificationId.Value)
                        && !playerEmails.Any(x => x.ReferenceNumber.Equals(ucPlayerEmail.ID, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        PlayerEmail playerEmail = ucPlayerEmail.GetEmail();
                        if (playerEmail.EmailTypeId != -1)
                        {
                            playerEmail.ReferenceNumber = ucPlayerEmail.ID;
                            playerEmails.Add(playerEmail);
                        }
                    }
                }

                if (playerAddresses.Count > 0 || playerEmails.Count > 0)
                {
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] = Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT ? ContactVerificationConstant.EDIT : ContactVerificationConstant.ENROLL;
                    uc_ContactVerificationPopup.BindAddressAndEmailInGrid(playerAddresses, playerEmails);
                    if (uc_ContactVerificationPopup.ContactVerifications.Count() > 0)
                    {
                        uc_ContactVerificationPopup.ShowContactVerification();
                        isEnabled = true;
                        wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(ENROLL, ENROLLNEWPLAYER, ex.Message);
            }
            return isEnabled;
        }

        private int GetContactVerificationStatusId(string contactVerificationId)
        {
            int ContactVerificationStatusId = (int)ContactVerificationStatusEnum.NOTVERIFIED;
            if (!string.IsNullOrEmpty(contactVerificationId))
            {
                ContactVerificationStatusId = Convert.ToInt32(contactVerificationId);
            }
            return ContactVerificationStatusId;
        }

        /// <summary>
        /// This method is used for adding Account Status to Duplicate Account Details Dataset.
        /// </summary>
        /// <param name="duplicateAccountDetails"></param>
        /// <returns></returns>
        private DataSet AddAccountStatusColumn(DataSet duplicateAccountDetails)
        {
            try
            {
                if (dBUtil.HasData(duplicateAccountDetails))
                {
                    string encryptedIdNumber;
                    string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    duplicateAccountDetails.Tables[0].Columns.Add(GlobalConstants.ACCOUNT_STATUS, typeof(string)); //Add Account Status Column
                    duplicateAccountDetails.Tables[0].Columns[GlobalConstants.ACCOUNT_STATUS].DefaultValue = string.Empty;
                    duplicateAccountDetails.Tables[0].Columns.Add(GlobalConstants.HAS_DAP_PLAN, typeof(int)); //Add HasDapPlan Column.
                    duplicateAccountDetails.Tables[0].Columns[GlobalConstants.HAS_DAP_PLAN].DefaultValue = 0;
                    duplicateAccountDetails.Tables[0].AcceptChanges();

                    foreach (DataRow row in duplicateAccountDetails.Tables[0].Rows)
                    {
                        row[GlobalConstants.ACCOUNT_STATUS] = CommonMethods.GetAccountStatusString(row);

                        if (dBUtil.Parse<bool>(row[GlobalConstants.IS_DAP]) || dBUtil.Parse<bool>(row[GlobalConstants.IS_SELF_EXCLUSION]))
                        {
                            row[GlobalConstants.HAS_DAP_PLAN] = 1;
                        }
                        else
                        {
                            row[GlobalConstants.HAS_DAP_PLAN] = 0;
                        }

                        //Decrypting ID Number
                        encryptedIdNumber = Convert.ToString(row[AppConstants.IDNumber]);
                        if (!string.IsNullOrEmpty(encryptedIdNumber))
                        {
                            row[AppConstants.IDNumber] = Convert.ToBoolean(row[AppConstants.Primary]) ? EncryptionUtil.Decrypt(encryptedIdNumber, encryptionKey) : string.Empty;
                        }
                        duplicateAccountDetails.Tables[0].AcceptChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return duplicateAccountDetails;
        }

        /// <summary>
        /// Sync player details after new enrollemnt
        /// </summary>
        /// <param name="objEnrollmentDto"></param>
        private static void SyncPlayerAfterEnrollment(EnrollmentDto objEnrollmentDto)
        {
            EnrollmentDAL.SyncPlayerAfterUpdate(objEnrollmentDto.PlayerId, objEnrollmentDto.UniversalPlayerID, objEnrollmentDto.EnrolledPropertyId);
        }

        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        private bool ValidateData()
        {
            SessionInfo _objSessionInfo = new SessionInfo();
            try
            {

                #region ""          Get all controls data           ""

                EnrollmentManager objEnrollmentManager = new EnrollmentManager();
                string errorMessages = string.Empty;
                var playerIdentity = pnlPlayerIdentity.Controls.OfType<ucPlayerIdentity>().FirstOrDefault();
                var identifications = pnlIdentification.Controls.OfType<ucPlayerIdentification>().ToList();
                var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var telephones = pnlTelephone.Controls.OfType<ucPlayerTelephone>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var socials = pnlSocial.Controls.OfType<ucPlayerSocial>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var sms = pnlSMS.Controls.OfType<ucPlayerSMS>().ToList().OrderBy(i => i.Prefered.Checked).ToList();
                var pin = pnlPIN.Controls.OfType<ucPlayerPin>().FirstOrDefault();
                var global = pnlGlobalPreference.Controls.OfType<ucGlobalPreference>().FirstOrDefault();
                Session[PLAYERPIN] = null;
                Session[PLAYERPIN] = pin.PlayerPin.ToString().Trim();
                #endregion

                DataSet ds = new DataSet();

                #region ""          Validation Check            ""

                if (pnlPlayerIdentity.Visible)
                    errorMessages += playerIdentity.Validate();

                if (pnlIdentification.Visible)
                {
                    identifications.ForEach(x => errorMessages += x.Validate());
                    errorMessages += ValidateIdentification();

                    ds = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session[DEFAULTPROP]));
                    if (ds != null && ds.Tables.Count > 0 && !ds.Tables[0].AsEnumerable().Any(x => x.Field<bool>(ISSSN)))
                        errorMessages += NOIDACCEPTSSN;

                    string sDOB = "";
                    if (!string.IsNullOrWhiteSpace(playerIdentity.Dob.Text))
                    {
                        if (IsValidDateTimeOnly(playerIdentity.Dob))
                            sDOB = Convert.ToDateTime(playerIdentity.Dob.Text).ToString(MMDDYYYY);
                    }

                    string sGender = playerIdentity.gender;

                    foreach (var id in identifications)
                    {
                        if (!string.IsNullOrWhiteSpace(id.Dob.Text))
                        {
                            if ((IsValidDateTimeOnly(playerIdentity.Dob)) && (IsValidDateTimeOnly(id.Dob)))
                            {
                                if (Convert.ToDateTime(id.Dob.Text).ToString(MMDDYYYY) != string.Empty)
                                    if (Convert.ToDateTime(id.Dob.Text).ToString(MMDDYYYY) != sDOB)
                                        if (sDOB != "")
                                        {
                                            errorMessages += DOBDOESNOTMATCH;
                                            id.AddValidateDOB();
                                            playerIdentity.AddValidateDOB();
                                        }
                                        else
                                        {
                                            sDOB = id.Dob.Text;
                                            id.RemoveValidateDOB();
                                            playerIdentity.RemoveValidateDOB();
                                        }
                            }
                        }

                        if (id.gender != NEGONE)
                            if (id.gender != sGender)
                                if (sGender != NEGONE)
                                {
                                    errorMessages += GENDOESNOTMATCH;
                                    id.AddValidateGender();
                                    playerIdentity.AddValidateGender();
                                }
                                else
                                {
                                    sGender = id.gender;
                                    id.RemoveValidateGender();
                                    playerIdentity.RemoveValidateGender();
                                }

                    }

                }

                if (pnlAddress.Visible)
                    address.ForEach(x => errorMessages += x.Validate());
                if (pnlTelephone.Visible)
                    telephones.ForEach(x => errorMessages += x.Validate());
                if (pnlEmail.Visible)
                    emails.ForEach(x => errorMessages += x.Validate());
                if (pnlSocial.Visible)
                    socials.ForEach(x => errorMessages += x.Validate());
                if (pnlSMS.Visible)
                    sms.ForEach(x => errorMessages += x.Validate());
                if (pnlPIN.Visible)
                    errorMessages += pin.Validate();

                errorMessages += ValidateType();
                errorMessages += ValidatePrefered();
                errorMessages += ValidateAddress();
                errorMessages += ValidateSSN();
                errorMessages += ValidateCheckTemp();

                if (pnlGlobalPreference.Visible)
                    errorMessages += ValidateGlobalPreference();

                if (!string.IsNullOrEmpty(errorMessages))
                {
                    #region ""      Show Validation PopUp       ""

                    ResetPopupPanel();
                    pnlCancelNotify.Visible = lblMissingMessage.Visible = dlMessingField.Visible = btnOk.Visible = true;
                    if (errorMessages.Length > 1)
                        errorMessages = errorMessages.Substring(1, errorMessages.Length - 1);
                    dlMessingField.DataSource = errorMessages.Split(',').ToList();
                    dlMessingField.DataBind();
                    lblMissingMessage.Text = ENROLLMENTERROR;

                    wdwNotification.Header.CaptionText = NOTIFICATION;
                    btnEnrollOnly.Focus();
                    wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                    wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    #endregion
                }

                return string.IsNullOrEmpty(errorMessages);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(ENROLL, ENROLLNEWPLAYER, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupSubmit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string externalPlayerID = string.Empty;
                Rewards.DAL.OverrideDAL overrideDal = new Rewards.DAL.OverrideDAL();
                overridetype = overrideDal.GetUC_X_OverrideTypeList(Convert.ToInt64(OverRideType.InactiveAccountAuthorization))[0];
                if (overridetype.ShowPassword && overridetype.RequirePassword && (TxtAuthorisationPwd.Text == string.Empty || (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)))
                {
                    if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Text == string.Empty)
                    {
                        lblError.Text = "Enter Your Username/Password";
                    }
                    else
                    {
                        lblError.Text = "Enter Your Password";
                    }
                }
                else if (overridetype.ShowReason && overridetype.RequireReason && ddlEditDapAccount.SelectedValue == "0")
                {
                    lblError.Text = "Select Your Reason";
                }
                else if (overridetype.ShowComment && overridetype.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                }
                else if ((overridetype.ShowPassword && TxtAuthorisationPwd.Text != string.Empty) || (overridetype.ShowPassword && overridetype.RequirePassword))
                {
                    GetUsers();
                }
                else
                {
                    if (Enroll())
                    {
                        if (isDap())
                            _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "Completed : LoyaltyWebApp_EditDappedProfile");
                        Session["IsCloseButton"] = null;
                        Response.Redirect(PLAYERDASHBOARD +
                                               StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out externalPlayerID) + AMP_PLAYERID +
                                               PlayerId, false);
                    }
                    else
                    {
                        if (Request.QueryString.AllKeys.Contains(MODE) && isDap())
                        {
                            _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                        }
                    }
                }
            }
            catch (ThreadAbortException)
            { }
            catch (Exception ex)
            {
                if (isDap())
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                ErrorLoggerDAL.ErrorLog("~", "PlayerDashBoard.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopProgressBar", "StopProgressBar();", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
            txtUserID.Text = string.Empty;
            ddlEditDapAccount.SelectedIndex = -1;
            lblError.Text = string.Empty;
            Session[PLAYERPIN] = null;
            wdwAuthorization.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        long SessionId = 0;
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;
            lblError.Text = "";
            SessionInfo objSessionInfoNew;

            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfoNew.LoginName : txtUserID.Text;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "PlayerDashBoard.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            StringBuilder adsgroup = new StringBuilder();
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups

                domainName = objUserSessionInfo.ADGroupName;
                ATI.Loyalty.Common.Authentication.ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ATI.Loyalty.Common.Authentication.ActiveDirectoryGroupInfo> lstActiveDirGrpInfo;
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim());
                #endregion
                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup.Append(lstActiveDirGrpInfo[i].GroupName);
                        adsgroup.Append(",");
                    }
                    #region Set User Property Access
                    if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && txtUserID.Visible)
                    {

                        DataSet dsProperty = null;
                        try
                        {
                            ///Cache the Properties associated with user groups where the signed on user belongs
                            ///
                            dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(adsgroup.ToString());
                            var Properties = from myRow in dsProperty.Tables[0].AsEnumerable() select myRow[0];

                            StringBuilder sb = new StringBuilder();
                            StringBuilder sbDefaultFlag = new StringBuilder();
                            foreach (int value in Properties)
                            {
                                sb.Append(Convert.ToString(value) + ",");
                            }

                            DataView dv = dsProperty.Tables[0].DefaultView;
                            dv.RowFilter = "DefaultFlag = 1";
                            if (dv.Table.Rows.Count > 0)
                            {
                                SecondaryAuth_DefaultProperty = Convert.ToInt64(dv[0][0]);
                            }
                            else
                            {
                                SecondaryAuth_DefaultProperty = Convert.ToInt64(dsProperty.Tables[0].Rows[0][0]);
                            }
                        }
                        catch
                        {
                            SecondaryAuth_DefaultProperty = 1; // Handle bad scenario
                        }
                    }
                    #endregion
                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on";
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup.ToString();
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";
                            string Message = "Your password has expired. Do you wish to change?";
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }

                    #endregion
                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
                }
            }
            catch (Exception)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
            }

            if (_loginSuccess)
            {
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                FormDAL.InsertOverridingLog
                    (
                        Request.UserHostAddress,
                        TxtAuthComment.Text,
                        string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text,
                        objSessionInfo.LoginName,
                        "",
                        "",
                        Convert.ToInt64(Session[PLAYERID]),
                        Convert.ToInt64(Session[DEFAULTPROP]),
                        OverRideType.InactiveAccountAuthorization,
                        GlobalConstants.OasisLoyaltyApp,
                        0,
                        FormDAL.longornull(ddlEditDapAccount.SelectedValue),
                        FormDAL.longornull(!string.IsNullOrWhiteSpace(TxtAuthorisationPwd.Text))
                    );

                Session[SECONDARY_AUTH_CONFIG_CODE] = string.IsNullOrEmpty(txtUserID.Text) ? objSessionInfo.LoginName : txtUserID.Text;
                if (hdnOverrideTypeID.Value == Convert.ToInt64(OverRideType.InactiveAccountAuthorization).ToString() && overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
                {
                    GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                    GroupPermissionInfo objGroupPermissionInfo;
                    objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(adsgroup.ToString(), Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

                    if (objGroupPermissionInfo.INACTIVEACCOUNTAUTH && objSessionInfo.LoginName != txtUserID.Text)
                    {
                        Save();
                    }
                    else
                    {
                        if (Request.QueryString.AllKeys.Contains(MODE) && isDap())
                        {
                            _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                        }
                        lblError.Text = "Unauthorized Access.";
                        ViewState["password1"] = string.Empty;
                    }
                }
                else
                {
                    Save();
                }
            }
            else
            {
                if (Request.QueryString.AllKeys.Contains(MODE) && isDap())
                {
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                }
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }

        private void Save()
        {
            try
            {
                string externalPlayerID = string.Empty;
                if (Enroll())
                {
                    if (isDap())
                        _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", false, "Completed : LoyaltyWebApp_EditDappedProfile");
                    Session["IsCloseButton"] = null;
                    Response.Redirect(PLAYERDASHBOARD +
                                           StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out externalPlayerID) + AMP_PLAYERID +
                                           PlayerId, false);
                }
                else
                {
                    if (Request.QueryString.AllKeys.Contains(MODE) && isDap())
                    {
                        _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                    }
                }
            }
            catch (Exception ex)
            {
                if (isDap())
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, UniversalPlayerId, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? txtUserID.Text : _objSessionInfoPage.LoginName, (pnlLoginName.Visible && !string.IsNullOrEmpty(txtUserID.Text.Trim())) ? SecondaryAuth_DefaultProperty : Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "Failed : LoyaltyWebApp_EditDappedProfile");
                ErrorLoggerDAL.ErrorLog("Save", "PlayerDashBoard.aspx.cs", ex.Message);
            }
        }


        /// <summary>
        /// Synchronizes the player after new enroll.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        private void SyncPlayerAfterNewEnroll(long playerID, string universalPlayerID)
        {
            try
            {
                var properties = new List<propertyIdDet>();
                String propList = String.Empty;
                PropertyPlayManager propPlayManager = new PropertyPlayManager();
                DataSet dsPropertyPlay = propPlayManager.GetPropertyPlay(playerID);

                if (dsPropertyPlay.Tables.Count > 0)
                {
                    DataTable dtPropertyPlay = dsPropertyPlay.Tables[0];
                    DataRow dtrow;
                    if (Session[DEFAULTPROP].ToString() != ZERO)
                    {
                        bool exists = dtPropertyPlay.Select().ToList().Exists(row => row["PropertyID"].ToString().ToUpper() == Session[DEFAULTPROP].ToString());
                        if (!exists)
                        {
                            dtrow = dtPropertyPlay.NewRow();
                            dtrow["PropertyID"] = Session[DEFAULTPROP];
                            dtPropertyPlay.Rows.Add(dtrow);
                        }
                        foreach (DataRow row in dtPropertyPlay.Rows)
                        {
                            properties.Add(new propertyIdDet { PropertyID = Convert.ToInt64(row["PropertyID"]) });
                        }
                        if (properties.Count > 0)
                        {
                            foreach (var prop in properties)
                                propList += String.Format("{0},", prop.PropertyID);
                            propList = propList.Substring(0, propList.Length - 1);  // remove last comma
                            new PlayerManager().SyncPlayer(universalPlayerID, propList, null);
                        }
                    }
                }
                else
                {
                    properties.Add(new propertyIdDet { PropertyID = Convert.ToInt64(Session[DEFAULTPROP]) });
                    new PlayerManager().SyncPlayer(universalPlayerID, Session[DEFAULTPROP].ToString(), null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Synchronizes the player after update.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        private void SyncPlayerAfterUpdate(long playerID, string universalPlayerID)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                new Thread(() =>
                {
                    try
                    {
                        if (playerID > 0)
                        {
                            //Sending 0 propertyID so that it can send the request to own CMS as well
                            SyncPlayerData syncPlayer = new SyncPlayerData(playerID, UniversalPlayerId, "", _objSessionInfoPage.LoginName, 0, true, true, true, true, false, true, true);
                            syncPlayer.SyncPlayer(loginUserId);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("SyncPlayer", "UpdateContactInformation_PopUP", ex.Message);
                    }
                }
                ).Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Ignores the and save.
        /// </summary>
        public void IgnoreAndSave(List<PlayerAddress> playerAddresses = null, List<PlayerEmail> playerEmails = null)
        {
            try
            {
                wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

                if (Session["IsEnroll"] != null && Session["IsEnroll"].ToString() == "True")
                {
                    SetUserControlData(playerAddresses, playerEmails);
                    bool isUpdate = false;
                    SessionInfo _objSessionInfo;
                    string universalPlayerId = string.Empty;
                    var playerIdentity = pnlPlayerIdentity.Controls.OfType<ucPlayerIdentity>().FirstOrDefault();
                    var identifications = pnlIdentification.Controls.OfType<ucPlayerIdentification>().ToList();
                    var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                    var telephones = pnlTelephone.Controls.OfType<ucPlayerTelephone>().ToList();
                    var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList();
                    var socials = pnlSocial.Controls.OfType<ucPlayerSocial>().ToList();
                    var sms = pnlSMS.Controls.OfType<ucPlayerSMS>().ToList();
                    var pin = pnlPIN.Controls.OfType<ucPlayerPin>().FirstOrDefault();
                    var global = pnlGlobalPreference.Controls.OfType<ucGlobalPreference>().FirstOrDefault();
                    var ds = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session[DEFAULTPROP]));

                    EnrollmentDto objEnrollmentDto = playerIdentity.Save(PlayerId, out universalPlayerId, UniversalPlayerId, Convert.ToInt64(ddlEnrolType.SelectedValue), out isUpdate);
                    PlayerId = objEnrollmentDto.PlayerId;

                    if (!string.IsNullOrEmpty(universalPlayerId))
                        UniversalPlayerId = string.Empty;

                    if (string.IsNullOrEmpty(UniversalPlayerId))
                        UniversalPlayerId = universalPlayerId;

                    if (PlayerId == 0 && string.IsNullOrEmpty(UniversalPlayerId))
                    {
                        string errorMessages = string.Empty;
                        ResetPopupPanel();
                        errorMessages = objEnrollmentDto.ErrorDescription ?? SOMETHINGWENTWRONG;
                        Label3.Text = ENROLLMENTERROR_NORMAL;
                        btnEnrollOnly.Focus();
                        lblEnrollMessage.Text = errorMessages;
                        wdwNotificationEnroll.Header.CaptionText = NOTIFICATION;
                        wdwNotificationEnroll.InitialLocation = DialogWindowPosition.Centered;
                        wdwNotificationEnroll.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    }
                    else
                    {

                        if (pnlIdentification.Visible)
                        {
                            _objSessionInfo = new SessionInfo();

                            if (Session[USERSESSIONDATA] != null)
                            {
                                _objSessionInfo = (SessionInfo)Session[USERSESSIONDATA];
                            }
                            identifications.ForEach(x => x.Save(PlayerId));

                            #region ""      SSN Save        ""

                            if (ds != null && ds.Tables.Count > 0)
                            {
                                var IdentificationTypeId = ds.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<bool>(ISSSN) == true).Field<long>(IDENTIFICATIONTYPEID);
                                string hexvalue = string.Empty;
                                if (!string.IsNullOrEmpty(txtSSN.Text) && txtSSN.Text != ssnMaskedValue)
                                {
                                    string ssn = txtSSN.Text.Replace("-", string.Empty);
                                    string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                    hexvalue = EncryptionUtil.Encrypt(ssn, encryptionKey);
                                }

                                PlayerIdentification playerIdentification = new PlayerIdentification();
                                playerIdentification.PlayerId = PlayerId;
                                playerIdentification.IdentificationTypeId = IdentificationTypeId;
                                playerIdentification.IDNumber = Convert.ToString(hexvalue);
                                playerIdentification.Primary = false;
                                playerIdentification.ExpireDate = new DateTime(2079, 6, 6);
                                playerIdentification.NonUSCitizen = chkNonUsCitizen.Checked;

                                if (txtSSN.Visible && !string.IsNullOrEmpty(hdnSSNId.Value))
                                {
                                    playerIdentification.ID = Convert.ToInt64(hdnSSNId.Value);
                                    playerIdentification.UpdatedBy = _objSessionInfo.LoginName;
                                    playerIdentification.UpdatedDate = DateTime.Now;
                                    playerIdentification.sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                                    playerIdentification.userId = _objSessionInfo.LoginName;
                                    playerIdentification.authorizerID = null;
                                    Convert.ToBoolean(EnrollmentDAL.UpdateIdentification(playerIdentification));
                                }
                                else if (!string.IsNullOrEmpty(hexvalue))
                                {
                                    playerIdentification.CreatedBy = _objSessionInfo.LoginName;
                                    playerIdentification.CreatedDate = DateTime.Now;
                                    playerIdentification.sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                                    playerIdentification.userId = _objSessionInfo.LoginName;
                                    playerIdentification.authorizerID = null;
                                    Convert.ToBoolean(EnrollmentDAL.InsertIdentification(playerIdentification));
                                }
                            }


                            #endregion
                        }

                        if (pnlAddress.Visible)
                            address.ForEach(x => x.Save(PlayerId));
                        if (pnlTelephone.Visible)
                            telephones.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                        if (pnlEmail.Visible)
                            emails.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                        if (pnlSocial.Visible)
                            socials.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                        if (pnlSMS.Visible)
                            sms.OrderByDescending(x => x.Prefered.Checked == false).ToList().ForEach(x => x.Save(PlayerId));
                        if (pnlPIN.Visible)
                            pin.Save(PlayerId);
                        if (pnlGlobalPreference.Visible)
                            global.Save(PlayerId, AddressId, EmailId, TelephoneId, SocialId, SMSId);

                        bool.TryParse(ViewState[App_Constants.AppConstants.TemporaryPlayer]?.ToString(), out bool isTemporaryAccount);
                        if (isUpdate && !isTemporaryAccount)
                        {
                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);

                            if (pnlPIN.Visible)
                            {
                                if (!string.IsNullOrEmpty(Session[PLAYERPIN_CAPS].ToString()))
                                {
                                    try
                                    {
                                        long loginUserId;
                                        var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                                        long.TryParse(loginId, out loginUserId);
                                        new Thread(() =>
                                        {
                                            try
                                            {
                                                string encryptedKey = EncryptionUtil.Encrypt(Session[PLAYERPIN_CAPS].ToString(), StaticGlobalInfo.objConfigInfo.EncryptionKey);
                                                //Sending 0 propertyID so that it can send the request to own CMS as well
                                                SyncPlayerData syncPlayer = new SyncPlayerData(PlayerId, UniversalPlayerId, "", _objSessionInfoPage.LoginName, 0, true, true, true, true, false, true, true);
                                                syncPlayer.SyncPlayerPin(encryptedKey, Convert.ToInt64(Session[DEFAULTPROP]), loginUserId);
                                            }
                                            catch (Exception ex)
                                            {
                                                ErrorLoggerDAL.ErrorLog(SYNCPLAYERPIN, ENROLLNEWPLAYER, ex.Message);
                                            }
                                        }
                                        ).Start();
                                    }
                                    catch (Exception ex)
                                    {
                                        ErrorLoggerDAL.ErrorLog(SYNCPLAYERPIN, ENROLLNEWPLAYER, ex.Message);
                                    }
                                }
                            }
                        }
                        else
                        {
                            SyncPlayerAfterEnrollment(objEnrollmentDto);
                        }

                        Session[STRUNIVID] = UniversalPlayerId;
                        Session[PLAYERID] = PlayerId.ToString();
                        hidplayer.Value = UniversalPlayerId;
                        hdnPlayer.Value = PlayerId.ToString();

                        wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                        if (hdnAction.Value == ENROLLPRINT)
                        {
                            #region Show Print Card PopUp

                            ResetPopupPanel();
                            if (OtherCriterias.PromptDefault)
                            {
                                txtNumberOfCard.Text = Convert.ToString(OtherCriterias.DefaultCount);
                            }
                            hdnMaxCardCount.Value = Convert.ToString(OtherCriterias.MaxActiveCards);
                            lblMaxNumberOfCard.Text = (OtherCriterias.MaxActiveCards == 0) ? Localize("NOLIMIT") : string.Format(Localize("MAXIMUM"), OtherCriterias.MaxActiveCards.ToString());
                            btnNUmberOfCard.Enabled = true;

                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowPrintCardPopup", "ShowPrintCardPopup('" + NOTIFICATION + "');", true);
                            updPnlPrintCard.Update();
                            #endregion
                        }
                        else
                        {
                            string externalPlayerID = string.Empty;
                            Session["IsCloseButton"] = null;
                            Response.Redirect(PLAYERDASHBOARD +
                                                   StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out externalPlayerID) + AMP_PLAYERID +
                                                   PlayerId, false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(IGNORE_SAVE, ENROLLNEWPLAYER, ex.Message);
            }
        }

        private void SetUserControlData(List<PlayerAddress> playerAddresses = null, List<PlayerEmail> playerEmails = null)
        {
            try
            {
                ContactVerificationStatusDAL contactVerificationStatusDAL = new ContactVerificationStatusDAL();
                List<ContactVerificationStatus> contactVerificationStatuses = contactVerificationStatusDAL.GetAllContactVerificationStatus();
                var contactVerificationStatus = contactVerificationStatuses.Where(x => x.Id == (int)ContactVerificationStatusEnum.VERIFIED).FirstOrDefault();

                var addresses = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                if (addresses != null && addresses.Count > 0 && playerAddresses != null)
                {
                    foreach (var playerAddress in playerAddresses)
                    {
                        var addressUserControl = addresses.Where(x => x.ID.Equals(playerAddress.ReferenceNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                        if (addressUserControl != null)
                        {
                            if (playerAddress.ContactVerificationStatusId == contactVerificationStatus.Id)
                            {
                                addressUserControl.AddressLine1.Text = playerAddress.Address1;
                                addressUserControl.AddressLine2.Text = playerAddress.Address2;
                                addressUserControl.City.Text = playerAddress.City;
                                addressUserControl.ZipCode.Text = playerAddress.ZipCode;
                                addressUserControl.ZipPlusFour.Text = playerAddress.ZipPlusFour;
                                addressUserControl.State.SelectedValue = playerAddress.StateCodeID.ToString();
                                addressUserControl.Country.SelectedValue = playerAddress.CountryCodeID.ToString();
                            }
                            addressUserControl.HdnContactVerificationId.Value = playerAddress.ContactVerificationStatusId.ToString();
                        }
                    }
                }

                var emails = pnlEmail.Controls.OfType<ucPlayerEmail>().ToList();
                if (emails != null && emails.Count > 0 && playerEmails != null)
                {
                    foreach (var playerEmail in playerEmails)
                    {
                        var emailUserControl = emails.Where(x => x.ID.Equals(playerEmail.ReferenceNumber, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                        if (emailUserControl != null)
                        {
                            if (playerEmail.ContactVerificationStatusId == contactVerificationStatus.Id)
                            {
                                emailUserControl.EmailAddress.Text = playerEmail.EmailAddress;
                            }
                            emailUserControl.HdnContactVerificationId.Value = playerEmail.ContactVerificationStatusId.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Views the patron account.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        public void ViewPatronAccount(long playerId, string universalPlayerId)
        {
            try
            {
                ResetPopupPanel();
                pnlViewPatron.Visible = true;
                UniversalPlayerId = universalPlayerId;
                PlayerId = Convert.ToInt64(playerId);
                ucPatronAccount.BindPlayerDetails(playerId);
                wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                wdwNotification.Header.CaptionText = "View Patron Account";
                wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ViewPatronAccount", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Closes the view patron.
        /// </summary>
        public void CloseViewPatron()
        {
            try
            {
                ResetPopupPanel();
                pnlDuplicate.Visible = true;
                wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                wdwNotification.Header.CaptionText = NOTPOSSDUPACCNT;
                wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CloseViewPatron", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Cancels the and open account.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="windowName">Name of the window.</param>
        /// <param name="unversalPlayereID">The unversal playere identifier.</param>
        public void CancelAndOpenAccount(long playerId, string windowName, string unversalPlayereID)
        {
            try
            {
                hdnOpenWindow.Value = windowName;
                PlayerId = Convert.ToInt64(playerId);
                UniversalPlayerId = unversalPlayereID;
                ResetPopupPanel();
                btnYes.Visible = btnNo.Visible = lblNotifyMessage.Visible = pnlCancelNotify.Visible = true;
                lblNotifyMessage.Text = "Are you sure you want to cancel the current enrollment? Click YES to cancel and go to the selected patron account. Click NO to return to the previous screen.";
                wdwNotification.Header.CaptionText = NOTIFICATION;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CancelAndOpenAccount", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Refreshes the contact info controls after deletion.
        /// </summary>
        private void DeleteRefreshContactInfoControls()
        {
            try
            {
                int index = 1;
                Guid lastKey = Guid.NewGuid();

                if (EnrollmentTypeFields != null && EnrollmentTypeFields.EnrollmentTypeFieldList != null && EnrollmentTypeFields.EnrollmentTypeFieldList.Count() > 0)
                {
                    #region ""      Player Identity     ""
                    pnlPlayerIdentity.Visible = !(EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 1").IsNotVisible && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 2").IsNotVisible && EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Gender").IsNotVisible);
                    #endregion

                    #region ""      Identification      ""
                    pnlIdentification.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Identification").IsNotVisible;
                    if (pnlIdentification.Visible)
                    {
                        bool isFirst = true;
                        if (IsPostBack && pnlSubSection.Visible && Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT && (!_objGroupPermission.EDITCREDITACCOUNT) && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                        {

                            var identifications = EnrollmentDAL.GetIdentification(PlayerId, null);
                            #region Identification
                            if (pnlIdentification.Visible)
                            {
                                var identTypeIds = new Dictionary<Guid, long>();
                                foreach (var identi in identifications)
                                {
                                    if (identi.IsSSN)
                                    {
                                        string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                                        string Originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                                        ExistingSSNText = string.IsNullOrWhiteSpace(Originalvalue) ? ssnMaskedValue : GetFormattedSsn(Originalvalue.ToUpper().Replace("-", string.Empty));
                                        ViewSSNRequired();
                                        hdnSSNId.Value = Convert.ToString(identi.ID);
                                        chkNonUsCitizen.Checked = identi.NonUSCitizen;
                                        chkNonUsCitizen_CheckedChanged(null, null);
                                    }
                                    else
                                    {
                                        tempList = IdentificationList;
                                        tempList[lastKey] = "ucPlayerIdentification" + lastKey.ToString().Replace('-', '_');
                                        IdentificationList = tempList;
                                        var userCont = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                                        userCont.ID = IdentificationList[lastKey];
                                        userCont.BindData(IdentificationList[lastKey], false, identi.PropertyId);
                                        userCont.BindIdentification(identi);
                                        pnlIdentification.Controls.AddAt(index, userCont);
                                        BindIdentificationCalendar(userCont);
                                        tempIds = IdentificationIds;
                                        tempIds.Add(lastKey, identi.ID);
                                        identTypeIds.Add(lastKey, identi.PropertyId);
                                        IdentificationIds = tempIds;
                                        userCont.ShowDelete(lastKey);
                                        index++;
                                        lastKey = Guid.NewGuid();
                                        if (Session["ExpiredId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["ExpiredId"])) && Convert.ToInt64(Session["ExpiredId"]) == identi.ID)
                                            hdnExpiryDateControl.Value = userCont.ExpireDate.ClientID;

                                    }
                                }
                                IdentificationTypeIDList = identTypeIds;
                                if (identifications.Where(x => !x.IsSSN).Count() == 0)
                                    btnAdd_Click(btnIdentification, null);
                            }
                            #endregion

                        }
                        else
                        {
                            foreach (var identi in IdentificationList)
                            {
                                var userCont = (ucPlayerIdentification)LoadControl("~/Player Enrollment/ucPlayerIdentification.ascx");
                                userCont.ID = identi.Value;
                                bool HideBad = true;
                                if (IdentificationIds.Keys.Any(x => x.Equals(identi.Key)))
                                    HideBad = false;

                                if (IdentificationTypeIDList.Any(X => X.Key == identi.Key))
                                    userCont.BindData(identi.Value, HideBad, IdentificationTypeIDList[identi.Key]);
                                else
                                    userCont.BindData(identi.Value, HideBad);

                                pnlIdentification.Controls.AddAt(index, userCont);
                                BindIdentificationCalendar(userCont);
                                if (isFirst)
                                {
                                    if (IdentificationIds.Keys.Any(x => x.Equals(identi.Key)))
                                        userCont.ShowDelete(identi.Key);
                                }
                                else
                                    userCont.ShowDelete(identi.Key);
                                isFirst = false;
                                index++;
                            }
                        }
                    }
                    #endregion

                    #region ""      Address     ""
                    index = 1;
                    pnlAddressCard.Visible = pnlAddress.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Address").IsNotVisible;

                    Label lblAddress = (Label)ucGlobalPreference.FindControl("lblAddress");
                    RadioButton rbAddress = (RadioButton)ucGlobalPreference.FindControl("rbAddress");
                    if (pnlAddress.Visible)
                    {
                        if (IsPostBack && pnlSubSection.Visible && Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT && (!_objGroupPermission.EDITCREDITACCOUNT) && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                        {
                            var address = EnrollmentDAL.GetAddress(PlayerId, null);
                            #region Address
                            index = 1;
                            lastKey = Guid.NewGuid();
                            if (pnlAddress.Visible)
                            {
                                PlayerAddressesViewState = address;
                                var addressPropertyIDList = new Dictionary<Guid, long>();
                                foreach (var addr in address)
                                {
                                    var userContAdd = new ucPlayerAddress();
                                    tempList = AddressList;
                                    tempList[lastKey] = "ucPlayerAddress" + lastKey.ToString().Replace('-', '_');
                                    AddressList = tempList;
                                    userContAdd = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                                    userContAdd.ID = AddressList[lastKey];
                                    userContAdd.BindData(false, addr.PropertyId, true);
                                    userContAdd.BindAddress(addr);
                                    pnlAddress.Controls.AddAt(index, userContAdd);
                                    BindAddressCalendar(userContAdd);
                                    userContAdd.ShowDelete(lastKey);
                                    tempIds = AddressIds;
                                    tempIds.Add(lastKey, addr.ID);
                                    addressPropertyIDList.Add(lastKey, addr.PropertyId);
                                    AddressIds = tempIds;
                                    index++;
                                    lastKey = Guid.NewGuid();
                                }
                                AddressPropertyIDList = addressPropertyIDList;
                                if (address.Count == 0)
                                    btnAdd_Click(btnAddress, null);
                            }
                            #endregion
                        }
                        else
                        {
                            index = 1;
                            lastKey = Guid.NewGuid();
                            if (pnlAddress.Visible)
                            {
                                lblAddress.Visible = true;
                                rbAddress.Visible = true;
                                if (AddressList.Any())
                                {
                                    Enumerable.Range(1, pnlAddress.Controls.Count - 1)
                                        .ToList()
                                        .ForEach(x => pnlAddress.Controls.RemoveAt(x));

                                    bool isEditMode = Request.QueryString[MODE] == EDIT && hdnPanelEdit.Value == EDIT;
                                    bool isFirst = true;

                                    foreach (var address in AddressList)
                                    {
                                        var userCont = (ucPlayerAddress)LoadControl("~/Player Enrollment/ucPlayerAddress.ascx");
                                        userCont.ID = address.Value;
                                        bool HideBad = true;
                                        if (AddressIds.Keys.Any(x => x.Equals(address.Key)))
                                            HideBad = false;

                                        if (AddressPropertyIDList.Any(X => X.Key == address.Key))
                                            userCont.BindData(HideBad, AddressPropertyIDList[address.Key], isEditMode);
                                        else
                                            userCont.BindData(HideBad, 0, isEditMode);

                                        pnlAddress.Controls.AddAt(index, userCont);
                                        BindAddressCalendar(userCont);
                                        if (isFirst)
                                        {
                                            if (AddressIds.Keys.Any(x => x.Equals(address.Key)))
                                                userCont.ShowDelete(address.Key);
                                        }
                                        else
                                            userCont.ShowDelete(address.Key);
                                        isFirst = false;
                                        index++;
                                    }
                                }
                                else
                                {
                                    btnAdd_Click(btnAddress, null);
                                }
                            }
                        }
                    }
                    else
                    {
                        lblAddress.Visible = false;
                        rbAddress.Visible = false;
                    }
                    #endregion

                    #region  ""       Telephone       ""

                    lastKey = Guid.NewGuid();
                    pnlTelephoneCard.Visible = pnlTelephone.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Telephone").IsNotVisible;
                    Label lblTelephone = (Label)ucGlobalPreference.FindControl("lblTelephone");
                    RadioButton rbTelephone = (RadioButton)ucGlobalPreference.FindControl("rbTelephone");
                    if (pnlTelephone.Visible)
                    {
                        lblTelephone.Visible = true;
                        rbTelephone.Visible = true;
                        index = 1;

                        if (TelephoneList.Any())
                        {
                            Enumerable.Range(1, pnlTelephone.Controls.Count - 1)
                                .ToList()
                                .ForEach(x => pnlTelephone.Controls.RemoveAt(x));
                            var phoneTypeIds = new Dictionary<Guid, long>();
                            var telephones = new List<PlayerPhone>();
                            bool isFirst = true;

                            foreach (var telephone in TelephoneList)
                            {
                                var userCont = (ucPlayerTelephone)LoadControl("~/Player Enrollment/ucPlayerTelephone.ascx");
                                userCont.ID = telephone.Value;
                                if (PhoneTypeIDList.Any(X => X.Key == telephone.Key))
                                    userCont.BindData(PhoneTypeIDList[telephone.Key]);
                                else
                                    userCont.BindData();
                                pnlTelephone.Controls.AddAt(index, userCont);
                                if (isFirst)
                                {
                                    if (TelephoneIds.Keys.Any(x => x.Equals(telephone.Key)))
                                        userCont.ShowDelete(telephone.Key);
                                }
                                else
                                    userCont.ShowDelete(telephone.Key);
                                isFirst = false;
                                index++;
                            }

                            if (TelephoneList.Count <= 0) // add atleast one phone control if all are deleted 
                            {
                                btnAdd_Click(btnTelephone, null);
                            }
                        }
                    }
                    else
                    {
                        lblTelephone.Visible = false;
                        rbTelephone.Visible = false;
                    }
                    #endregion

                    #region ""      Email       ""
                    pnlEmailCard.Visible = pnlEmail.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Email address").IsNotVisible;
                    Label lblEmail = (Label)ucGlobalPreference.FindControl("lblEmail");
                    RadioButton rbEmail = (RadioButton)ucGlobalPreference.FindControl("rbEmail");

                    lastKey = Guid.NewGuid();
                    if (pnlEmail.Visible)
                    {
                        lblEmail.Visible = true;
                        rbEmail.Visible = true;
                        bool isFirst = true;
                        index = 1;
                        if (EmailList.Any())
                        {
                            Enumerable.Range(1, pnlEmail.Controls.Count - 1)
                                .ToList()
                                .ForEach(x => pnlEmail.Controls.RemoveAt(x));

                            foreach (var email in EmailList)
                            {
                                var userCont = (ucPlayerEmail)LoadControl("~/Player Enrollment/ucPlayerEmail.ascx");
                                userCont.ID = email.Value;

                                if (EmailTypeIDList.Any(X => X.Key == email.Key))
                                    userCont.BindData(EmailTypeIDList[email.Key]);
                                else
                                    userCont.BindData();

                                pnlEmail.Controls.AddAt(index, userCont);
                                if (isFirst)
                                {
                                    if (EmailIds.Keys.Any(x => x.Equals(email.Key)))
                                        userCont.ShowDelete(email.Key);
                                }
                                else
                                    userCont.ShowDelete(email.Key);

                                isFirst = false;
                                index++;
                            }
                            if (EmailList.Count <= 0)
                            {
                                btnAdd_Click(btnEmail, null);
                            }
                        }
                    }
                    else
                    {
                        lblEmail.Visible = false;
                        rbEmail.Visible = false;
                    }

                    #endregion

                    #region ""      Social      ""
                    index = 1;
                    pnlSocialCard.Visible = pnlSocial.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Social Network").IsNotVisible;
                    Label lblSocial = (Label)ucGlobalPreference.FindControl("lblSocial");
                    RadioButton rbSocial = (RadioButton)ucGlobalPreference.FindControl("rbSocial");
                    var socials = new List<ContactSocial>();
                    if (PlayerId > 0)
                    {
                        socials = UpdateContactInformationDAL.getPlayerSocial(PlayerId, null);
                    }
                    lastKey = Guid.NewGuid();
                    if (pnlSocial.Visible)
                    {
                        lblSocial.Visible = true;
                        rbSocial.Visible = true;
                        index = 1;
                        if (SocialList.Any())
                        {
                            Enumerable.Range(1, pnlSocial.Controls.Count - 1)
                                .ToList()
                                .ForEach(x => pnlSocial.Controls.RemoveAt(x));
                            bool isFirst = true;
                            lblSocial.Visible = true;
                            rbSocial.Visible = true;
                            foreach (var social in SocialList)
                            {
                                var userCont = (ucPlayerSocial)LoadControl("~/Player Enrollment/ucPlayerSocial.ascx");
                                userCont.ID = social.Value;
                                bool HideBad = true;
                                if (SocialIds.Keys.Any(x => x.Equals(social.Key)))
                                    HideBad = false;
                                userCont.BindData(HideBad);
                                pnlSocial.Controls.AddAt(index, userCont);
                                if (isFirst)
                                {
                                    if (SocialIds.Keys.Any(x => x.Equals(social.Key)))
                                        userCont.ShowDelete(social.Key);
                                }
                                else
                                    userCont.ShowDelete(social.Key);
                                isFirst = false;
                                index++;
                            }
                            if (SocialList.Count <= 0)
                            {
                                btnAdd_Click(btnSocial, null);
                            }
                        }
                    }
                    else
                    {
                        lblSocial.Visible = false;
                        rbSocial.Visible = false;
                    }

                    #endregion

                    #region ""      SMS     ""
                    pnlSMSCard.Visible = pnlSMS.Visible = !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "SMS").IsNotVisible;
                    Label lblSMS = (Label)ucGlobalPreference.FindControl("lblSMS");
                    RadioButton rbSMS = (RadioButton)ucGlobalPreference.FindControl("rbSMS");
                    if (pnlSMS.Visible)
                    {
                        index = 1;
                        bool isFirst = true;
                        lblSMS.Visible = true;
                        rbSMS.Visible = true;
                        foreach (var sms in SmsList)
                        {
                            var userCont = (ucPlayerSMS)LoadControl("~/Player Enrollment/ucPlayerSMS.ascx");
                            userCont.ID = sms.Value;
                            bool HideBad = true;
                            if (SmsIds.Keys.Any(x => x.Equals(sms.Key)))
                                HideBad = false;
                            userCont.BindData(HideBad);
                            pnlSMS.Controls.AddAt(index, userCont);
                            if (isFirst)
                            {
                                if (SmsIds.Keys.Any(x => x.Equals(sms.Key)))
                                    userCont.ShowDelete(sms.Key);
                            }
                            else
                                userCont.ShowDelete(sms.Key);
                            index++;
                        }

                        if (SmsList.Count <= 0)
                        {
                            btnAdd_Click(btnSMS, null);
                        }
                    }

                    else
                    {
                        lblSMS.Visible = false;
                        rbSMS.Visible = false;
                    }

                    #endregion

                    #region ""      PIN     ""
                    if (Request.QueryString["Mode"] != "Edit")
                    {
                        pnlPIN.Visible = _objGroupPermission.PINADD;
                        pnlPIN.Visible = pnlPIN.Visible && !EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "PIN").IsNotVisible;
                        divPin.Visible = pnlPIN.Visible;
                        if (ucPlayerPin != null)
                        {
                            ucPlayerPin.BindData();
                        }
                    }
                    else
                    {
                        pnlPIN.Visible = false;
                        divPin.Visible = pnlPIN.Visible;
                    }
                    #endregion

                    #region ""      Global Preference     ""
                    pnlGlobalPreference.Visible = OtherCriterias.EnableContactPreference;
                    #endregion

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InitializeControls", ENROLLNEWPLAYER, ex.Message);
            }
        }

        /// <summary>
        /// Deletes the controls.
        /// </summary>
        /// <param name="controlName">Name of the control.</param>
        /// <param name="control">The control.</param>
        /// <param name="id">The identifier.</param>
        private void DeleteControls(string controlName, string control, long id)
        {
            try
            {
                Guid controlId = new Guid(control);
                var isPreferred = false;
                switch (controlName)
                {
                    case "Identification":
                        if (id != 0)
                        {
                            EnrollmentDAL.DeleteIdentification(new PlayerIdentification
                            {
                                ID = id,
                                sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null,
                                userId = _objSessionInfoPage.LoginName,
                                authorizerID = null
                            });
                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);
                        }
                        tempIds = IdentificationIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        IdentificationIds = tempIds;
                        tempList = IdentificationList;
                        tempList.Remove(controlId);
                        IdentificationList = tempList;
                        InitializeControls();
                        btnIdentification.Visible = true;
                        if (IdentificationList.Count == 0)
                            btnAdd_Click(btnIdentification, null);
                        break;
                    case "Address":
                        List<PlayerAddress> lstObjPlayerInfo = new List<PlayerAddress>();
                        PlayerAddress lstObjPlayerInfo1 = new PlayerAddress();
                        if (PlayerId > 0)
                        {
                            lstObjPlayerInfo = UpdateContactInformationDAL.GetPlayerAddress(PlayerId);
                        }
                        if (id != 0)
                            lstObjPlayerInfo1 = lstObjPlayerInfo.FirstOrDefault(x => x.ID == id);
                        lstObjPlayerInfo = lstObjPlayerInfo.Where(x => x.TempAddressStartDateTime == DateTime.MinValue && x.TempAddressEndDateTime == DateTime.MinValue).ToList();
                        if (id != 0 && lstObjPlayerInfo1 != null)
                        {
                            isPreferred = lstObjPlayerInfo != null && lstObjPlayerInfo.Any(x => x.ID == id && x.Active == true && x.Preferred == true);
                            lstObjPlayerInfo1.IsTempAddress = !(lstObjPlayerInfo1.TempAddressEndDateTime == DateTime.MinValue && lstObjPlayerInfo1.TempAddressStartDateTime == DateTime.MinValue);
                            EnrollmentDAL.DeleteAddress(new PlayerAddress
                            {
                                ID = id,
                                PlayerId = PlayerId,
                                Address1 = lstObjPlayerInfo1.Address1,
                                Address2 = lstObjPlayerInfo1.Address2,
                                City = lstObjPlayerInfo1.City,
                                StateCodeID = lstObjPlayerInfo1.StateCodeID,
                                ZipCode = lstObjPlayerInfo1.ZipCode,
                                ZipPlusFour = lstObjPlayerInfo1.ZipPlusFour,
                                CountryCodeID = lstObjPlayerInfo1.CountryCodeID,
                                Active = false,
                                AddressTypeID = lstObjPlayerInfo1.AddressTypeID,
                                IsTempAddress = lstObjPlayerInfo1.IsTempAddress,
                                sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null,
                                userId = _objSessionInfoPage.LoginName,
                                authorizerID = null
                            });

                            if (isPreferred)
                            {
                                var newPreferredInfo = lstObjPlayerInfo.Where(x => x.ID != id)?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                                if (newPreferredInfo != null)
                                {
                                    newPreferredInfo.Preferred = true;
                                    newPreferredInfo.UpdatedDate = DateTime.Now;
                                    UpdateContactInformationDAL.UpdateContactInformationMailDefault(newPreferredInfo);
                                    hdnSelectedPrefferedTypeId.Value = newPreferredInfo.AddressTypeID.ToString();
                                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "resetPrefferdId", "resetPrefferdId('ddlAddressType','rbtPerferred')", true);
                                }
                            }
                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);


                        }
                        tempIds = AddressIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        AddressIds = tempIds;
                        tempList = AddressList;
                        tempList.Remove(controlId);
                        AddressList = tempList;
                        DeleteRefreshContactInfoControls();
                        if (AddressList.Count == 0)
                            btnAdd_Click(btnAddress, null);
                        break;
                    case "Email":
                        var lstPlayerEmailCI = new List<PlayerEmail>();
                        if (PlayerId > 0)
                        {
                            lstPlayerEmailCI = UpdateContactInformationDAL.GetAllEmail(UniversalPlayerId);
                        }
                        if (id != 0)
                        {
                            isPreferred = lstPlayerEmailCI != null && lstPlayerEmailCI.Any(x => x.ID == id && x.Active == true && x.Preferred == true);
                            EnrollmentDAL.DeleteEmail(new PlayerEmail
                            {
                                ID = id,
                                Active = false,
                                sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null,
                                userId = _objSessionInfoPage.LoginName,
                                authorizerID = null

                            });

                            if (isPreferred && lstPlayerEmailCI.Any(x => x.ID == id))
                            {
                                var newPreferredInfo = lstPlayerEmailCI.Where(x => x.ID != id && !x.BadEmail && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                                if (newPreferredInfo != null)
                                {
                                    newPreferredInfo.Preferred = true;
                                    newPreferredInfo.UpdatedDate = DateTime.Now;
                                    UpdateContactInformationDAL.UpdateContactInformationEmail(newPreferredInfo);

                                    hdnSelectedPrefferedTypeId.Value = newPreferredInfo.EmailTypeId.ToString();
                                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "resetPrefferdId", "resetPrefferdId('ddlEmailType','rbtPerferred')", true);
                                }
                            }

                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);

                        }
                        tempIds = EmailIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        EmailIds = tempIds;
                        tempList = EmailList;
                        tempList.Remove(controlId);
                        EmailList = tempList;
                        DeleteRefreshContactInfoControls();
                        if (EmailList.Count == 0)
                            btnAdd_Click(btnEmail, null);
                        break;
                    case "Telephone":
                        var lstPlayerPhoneCI = new List<PlayerPhone>();
                        if (!string.IsNullOrWhiteSpace(UniversalPlayerId))
                        {
                            lstPlayerPhoneCI = UpdateContactInformationDAL.getPlayerPhone(UniversalPlayerId);
                        }
                        if (id != 0)
                        {
                            isPreferred = lstPlayerPhoneCI != null && lstPlayerPhoneCI.Any(x => x.ID == id && x.Active == true && x.Preferred == true);
                            EnrollmentDAL.DeletePhone(new PlayerPhone
                            {
                                ID = id,
                                Active = false,
                                sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null,
                                userId = _objSessionInfoPage.LoginName,
                                authorizerID = null
                            });

                            if (isPreferred && lstPlayerPhoneCI.Any(x => x.ID == id))
                            {
                                var newPreferredInfo = lstPlayerPhoneCI.Where(x => x.ID != id && !x.BadPhone && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                                if (newPreferredInfo != null)
                                {
                                    newPreferredInfo.Preferred = true;
                                    newPreferredInfo.UpdatedDate = DateTime.Now;
                                    UpdateContactInformationDAL.UpdatePlayerPhone(newPreferredInfo);

                                    hdnSelectedPrefferedTypeId.Value = newPreferredInfo.PhoneTypeID.ToString();
                                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "resetPrefferdId", "resetPrefferdId('ddlType','rbtPreferred')", true);
                                }
                            }
                            SyncPlayerAfterUpdate(PlayerId, UniversalPlayerId);

                        }
                        tempIds = TelephoneIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        TelephoneIds = tempIds;
                        tempList = TelephoneList;
                        tempList.Remove(controlId);
                        TelephoneList = tempList;

                        DeleteRefreshContactInfoControls();
                        if (TelephoneList.Count == 0)
                            btnAdd_Click(btnTelephone, null);
                        break;
                    case "Social":
                        var listPlayerSocial = new List<ContactSocial>();
                        if (PlayerId > 0)
                        {
                            listPlayerSocial = UpdateContactInformationDAL.getPlayerSocial(PlayerId, null);
                        }
                        if (id != 0)
                        {
                            isPreferred = listPlayerSocial != null && listPlayerSocial.Any(x => x.PlayerSocialID == id && x.Status == true && x.Preferred == true);
                            EnrollmentDAL.DeleteSocial(new ContactSocial { PlayerSocialID = id, Status = false });

                            if (isPreferred && listPlayerSocial.Any(x => x.PlayerSocialID == id))
                            {
                                var newPreferredInfo = listPlayerSocial.Where(x => x.PlayerSocialID != id && !x.BadSocial && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                                if (newPreferredInfo != null)
                                {
                                    newPreferredInfo.Preferred = true;
                                    newPreferredInfo.UpdatedDate = DateTime.Now;
                                    UpdateContactInformationDAL.UpdateContactInfoSocial(newPreferredInfo);
                                    hdnSelectedPrefferedTypeId.Value = newPreferredInfo.SocialTypeID.ToString();
                                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "resetPrefferdId", "resetPrefferdId('ddlSocialType','rbtPreferred')", true);
                                    InvalidateCache();
                                }
                            }

                        }
                        tempIds = SocialIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        SocialIds = tempIds;
                        tempList = SocialList;
                        tempList.Remove(controlId);
                        SocialList = tempList;
                        DeleteRefreshContactInfoControls();
                        if (SocialList.Count == 0)
                            btnAdd_Click(btnSocial, null);
                        break;
                    case "SMS":
                        var lstPlayerSMSCI = new List<ContactSMS>();
                        if (PlayerId > 0)
                        {
                            lstPlayerSMSCI = UpdateContactInformationDAL.getPlayerSMS(PlayerId, null);
                        }
                        if (id != 0)
                        {
                            isPreferred = lstPlayerSMSCI != null && lstPlayerSMSCI.Any(x => x.PlayerSMSID == id && x.Status == true && x.Preferred == true);
                            EnrollmentDAL.DeleteSms(new ContactSMS { PlayerSMSID = id, Status = false });

                            if (isPreferred && lstPlayerSMSCI.Any(x => x.PlayerSMSID == id))
                            {
                                var newPreferredInfo = lstPlayerSMSCI.Where(x => x.PlayerSMSID != id && !x.BadSMS && !x.ContactStatusTypeID.GetValueOrDefault(4).IsIn(4, 5))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                                if (newPreferredInfo != null)
                                {
                                    newPreferredInfo.Preferred = true;
                                    newPreferredInfo.UpdatedDate = DateTime.Now;
                                    UpdateContactInformationDAL.UpdateContactInfoSMS(newPreferredInfo);
                                    hdnSelectedPrefferedTypeId.Value = newPreferredInfo.SmsTypeID.ToString();
                                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "resetPrefferdId", "resetPrefferdId('ddlSMSType','rbtPreferred')", true);
                                    InvalidateCache();
                                }
                            }

                        }
                        tempIds = SmsIds;
                        if (tempIds.Keys.Any(x => x.Equals(controlId)))
                            tempIds.Remove(controlId);
                        SmsIds = tempIds;
                        tempList = SmsList;
                        tempList.Remove(controlId);
                        SmsList = tempList;
                        DeleteRefreshContactInfoControls();
                        if (SmsList.Count == 0)
                            btnAdd_Click(btnSMS, null);
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteControls", ENROLLNEWPLAYER, ex.Message);
            }
        }

        private void InvalidateCache()
        {
            //Invalidating Cache
            List<string> cacheKey = new List<string>
                                    {
                                        UniversalPlayerId.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo
                                    };
            try
            {
                CachingHelper.InvalidatePlayerInfoCache(cacheKey);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog($"Invalidating cache - SyncPlayer for key {string.Join(",", cacheKey)}", GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Validates the identification.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateIdentification()
        {
            string message = string.Empty;
            string msg = string.Empty;
            if (pnlIdentification.Visible)
            {
                var type = pnlIdentification.Controls.OfType<ucPlayerIdentification>().ToList();
                var anyDuplicate = type.GroupBy(x => x.ddlType1.SelectedValue).Any(g => g.Count() > 1);

                if (anyDuplicate)
                {
                    message += ",Identification type should be different.";
                    type.ForEach(x => msg += x.AddValidateType());
                }
                else
                {
                    type.ForEach(x => msg += x.RemoveValidateType());
                }
            }
            return message;
        }

        /// <summary>
        /// Validates the temporary address.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        private bool ValidateTempAddress()
        {
            try
            {
                string msg = string.Empty;
                if (pnlAddress.Visible)
                {
                    var addrs = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                    var count = addrs.Where(x => x.Temporary.Checked).Count();
                    if (addrs.Count == count)
                    {
                        addrs.ForEach(x => msg += x.AddValidateType());
                        return false;
                    }
                    else
                    {
                        addrs.ForEach(x => msg += x.RemoveValidateType());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateAddress", ENROLLNEWPLAYER, ex.Message);
            }
            return true;
        }

        /// <summary>
        /// Validates the address.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateAddress()
        {
            string message = string.Empty;
            try
            {
                if (pnlAddress.Visible)
                {
                    var addrs = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList();
                    var count = addrs.Where(x => x.Temporary.Checked).Count();
                    if (addrs.Count == count)
                    {
                        message += ",Atleast a single address should be permanent.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidateAddress", ENROLLNEWPLAYER, ex.Message);
            }
            return message;
        }

        /// <summary>
        /// Validates the SSN.
        /// </summary>
        /// <returns>System.String.</returns>
        private string ValidateSSN()
        {
            string message = string.Empty;
            string ssn = txtSSN.Text == ssnMaskedValue ? string.Empty : txtSSN.Text;
            txtSSN.ToolTip = string.Empty;

            txtSSN.CssClass = txtSSN.CssClass.Replace("ValidationError", "");

            try
            {
                if (lblSSNRequired.Visible)
                {
                    if (!string.IsNullOrEmpty(ssn))
                    {
                        if (!FormatUtility.IsSSNFormatValid(ssn))
                        {
                            message = ",Social Security #";
                            txtSSN.CssClass += " ValidationError";
                            txtSSN.ToolTip = Localize(SSN_FORMAT_MSG);
                        }
                    }
                    else
                    {
                        if (!chkNonUsCitizen.Checked)
                        {
                            message = ",Social Security #";
                            txtSSN.CssClass += " ValidationError";
                        }
                    }

                }
                else
                {
                    if (!string.IsNullOrEmpty(ssn))
                    {
                        if (!FormatUtility.IsSSNFormatValid(ssn))
                        {
                            message = ",Social Security #";
                            txtSSN.CssClass += " ValidationError";
                            txtSSN.ToolTip = Localize(SSN_FORMAT_MSG);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return message;
        }

        /// <summary>
        /// Views the SSN required.
        /// </summary>
        private void ViewSSNRequired(bool ssnOverridenFlag = false)
        {
            try
            {
                if (Convert.ToInt64(ddlEnrolType.SelectedValue) > 0)
                {
                    lblSSNRequired.Visible = pnlSSN.Visible && this.IsSSNTextEnabled(considerRequired: true);
                    bool isSSNTextShouldBeEnabled = this.IsSSNTextEnabled();
                    txtSSN.Enabled = isSSNTextShouldBeEnabled;
                    spanOpenIcon.Visible = isSSNTextShouldBeEnabled;
                    if (isSSNTextShouldBeEnabled)
                    {
                        if (Request.QueryString.AllKeys.Contains(MODE) && Request.QueryString[MODE] == EDIT)
                        {
                            if (!ssnOverridenFlag)
                            {
                                txtSSN.Text = ExistingSSNText;
                            }
                        }
                        else
                        {
                            txtSSN.Text = ExistingSSNText;
                        }
                    }
                    else
                    {
                        txtSSN.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ViewSSNRequired", ENROLLNEWPLAYER, ex.Message);
            }
        }

        //private string ValidateDob()
        //{
        //    string message = string.Empty;
        //    if (pnlPlayerIdentity.Visible)
        //    {
        //        if (pnlIdentification.Visible)
        //        {
        //            var identifications = pnlIdentification.Controls.OfType<ucPlayerIdentification>().ToList();
        //            var count = identifications.Where(x => x.Dob.Text != ucPlayerIdentity.Dob.Text).ToList();
        //            if (count.Count > 0)
        //                message += ",Date of Birth should be same on Identification and Player Identity.";
        //        }
        //    }
        //    return message;
        //}

        /// <summary>
        /// Prinds the card.
        /// </summary>
        /// <param name="count">The count.</param>
        void PrindCard(int count)
        {
            string script = string.Empty;
            hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings["LoyaltyConnString"].ConnectionString);
            hidplayer.Value = Convert.ToString(Session[STRUNIVID]);
            hdnPlayer.Value = Convert.ToString(PlayerId);

            script = "printcardEnroll(" + count + ");";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PrintCard", script, true);
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            string externalPlayerID = string.Empty;
            if (Request.QueryString.AllKeys.Contains(MODE))
            {
                Session["IsCloseButton"] = null;
                Response.Redirect(PLAYERDASHBOARD +
                                               StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId, out externalPlayerID) + AMP_PLAYERID +
                                               PlayerId, false);
            }
            else
                Response.Redirect("Home.aspx", false);
        }

        /// <summary>
        /// Gets the scan data.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>System.String.</returns>
        [WebMethod]
        public static string GetScanData(string key)
        {
            StringBuilder scanData = new StringBuilder();

            try
            {
                DataSet ds = EnrollmentDAL.GetScanDataByKey(key, PropIdForScan);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow drow = ds.Tables[0].Rows[0];

                    scanData.AppendFormat("{0}|{1};", "DNO", drow["IDNumber"]);
                    //scanData.AppendFormat("{0}|{1};", "TITLE", args.Title);
                    scanData.AppendFormat("{0}|{1};", "FNAME", drow["FirstName"]);
                    scanData.AppendFormat("{0}|{1};", "LNAME", drow["LastName"]);
                    scanData.AppendFormat("{0}|{1};", "MNAME", drow["Middlename"]);
                    scanData.AppendFormat("{0}|{1};", "ADD", drow["Address"]);
                    scanData.AppendFormat("{0}|{1};", "ST", drow["State"]);
                    scanData.AppendFormat("{0}|{1};", "CITY", drow["City"]);
                    scanData.AppendFormat("{0}|{1};", "DOE", drow["ExpireDate"]);
                    scanData.AppendFormat("{0}|{1};", "DOB", drow["BirthDay"]);
                    scanData.AppendFormat("{0}|{1};", "ZIP", drow["Zip"]);
                    scanData.AppendFormat("{0}|{1};", "DTYPE", drow["IDType"]);
                    scanData.AppendFormat("{0}|{1};", "SEX", drow["Gender"]);
                    scanData.AppendFormat("{0}|{1};", "STATUS", drow["Status"]);
                    scanData.AppendFormat("{0}|{1};", "CT", drow["Country"]);//TODO
                }
            }
            catch (Exception ex)
            {
                scanData.AppendFormat("{0}|{1};", "STATUS", "failed");
                ErrorLoggerDAL.ErrorLog("GetScanData", ENROLLNEWPLAYER, ex.Message);
            }
            return scanData.ToString();
        }

        /// <summary>
        /// Determines whether [is valid date time only] [the specified one].
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns><c>true</c> if [is valid date time only] [the specified one]; otherwise, <c>false</c>.</returns>
        public static bool IsValidDateTimeOnly(TextBox one)
        {
            DateTime tmp;
            var dateTime = GetDateByCulture(one.Text);
            if (!DateTime.TryParse(dateTime, out tmp))
            {
                return false;
            }
            else if (tmp < new DateTime(1900, 1, 1) || tmp > new DateTime(2900, 1, 1))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static string GetDateByCulture(string date)
        {
            return DateTime.ParseExact(date, new EnrollNewPlayer().CultureDateFormat, null).ToString();
        }


        /// <summary>
        /// Handles the CheckedChanged event of the chkNonUsCitizen control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkNonUsCitizen_CheckedChanged(object sender, EventArgs e)
        {
            ViewSSNRequired();
        }

        /// <summary>
        /// Gets the formatted SSN.
        /// </summary>
        /// <param name="ssn">The SSN.</param>
        /// <returns></returns>
        private string GetFormattedSsn(string ssn)
        {
            return string.Format("{0}-{1}-{2}", ssn.Substring(0, 3), ssn.Substring(3, 2), ssn.Substring(5));
        }

        private bool IsSSNTextEnabled(bool considerRequired = false)
        {
            bool ssnRequired = false;
            if (considerRequired)
            {
                ssnRequired = EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == SSN).IsRequired;
            }

            return _objGroupPermission.VIEWSSN && !chkNonUsCitizen.Checked && (considerRequired ? ssnRequired : true);
        }

        /// <summary>
        /// Retrieves the control that caused the postback.
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private Control GetControlThatCausedPostBack(Page page)
        {
            //initialize a control and set it to null
            Control ctrl = null;

            //get the event target name and find the control
            string ctrlName = page.Request.Params.Get("__EVENTTARGET");
            if (!String.IsNullOrEmpty(ctrlName))
                ctrl = page.FindControl(ctrlName);

            //return the control to the calling method
            return ctrl;
        }

        private PlayerRestriction IsExcluded(Restrictions restriction, long propertyId, long playerId, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestriction != null ? playerRestriction : new PlayerRestriction() { IsRestricted = false };
        }

        public void SetDefaultEnrollmentType()
        {
            try
            {
                foreach (var enrollmentDefault in EnrollmentDefaultList)
                {
                    switch (extensionInvoke.StringParseToEnum(enrollmentDefault.EnrollmentDefaultKey, EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.AccountType:
                            if (enrollmentDefault.Active)
                            {
                                if (dBUtil.HasData(EnrollmentTypeList))
                                {
                                    var rowCol = EnrollmentTypeList.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<Int64>(GlobalConstants.ACCOUNT_TYPE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         && r.Field<bool>(GlobalConstants.IS_ENROLLMENT_DEFAULT)
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        ddlEnrolType.SelectedValue = dBUtil.Parse<Int64>(SelectedValue[GlobalConstants.ID]).ToString();
                                        ddlEnrolType_SelectedIndexChanged(null, null);
                                    }
                                    else
                                    {
                                        var SelectedValueRandom = (from r in rowCol
                                                                   where r.Field<Int64>(GlobalConstants.ACCOUNT_TYPE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                                   select r).FirstOrDefault();
                                        if (SelectedValueRandom != null)
                                        {
                                            ddlEnrolType.SelectedValue = dBUtil.Parse<Int64>(SelectedValueRandom[GlobalConstants.ID]).ToString();
                                            ddlEnrolType_SelectedIndexChanged(null, null);
                                        }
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


        public void CheckDuplicateCriteria(bool isIdentification = false, string prefferedCity = null, string preferredStateCodeId = null, string sender = null)
        {
            if (OtherCriterias.EnableDuplicateCheck
                && !Request.QueryString.AllKeys.Contains(MODE)
                && hdnCurrentElement.Value != "ctl00_ContentPlaceHolder1_btnEnrollOnly"
                && hdnCurrentElement.Value != "ctl00_ContentPlaceHolder1_btnEnrollPrint")
            {
                LoggingManager.WriteInfo("Duplicate criteria check is enabled.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                bool isDupeCheckDone = Session["IsDupeCheckDone"] != null && Session["IsDupeCheckDone"].ToString() == "True";
                var playerIdentity = pnlPlayerIdentity.Controls.OfType<ucPlayerIdentity>().FirstOrDefault();
                var address = pnlAddress.Controls.OfType<ucPlayerAddress>().ToList().OrderByDescending(i => i.Prefered.Checked).ToList();
                PlayerInfo playerIden = playerIdentity.GetPlayerIdentiy();
                PlayerAddress playerAdd = address.Count > 0 ? address.FirstOrDefault().GetAddress() : new PlayerAddress();
                string add = playerAdd.Address1;
                string firstName = playerIden.FIRSTNAME;
                string lastName = playerIden.LASTNAME;

                string identificationTypeId = string.Empty;
                string idNumber = string.Empty;
                bool isPrimaryChecked = false;
                string hexValue = string.Empty;

                //Product Backlog Item 574088: Enrollment Duplicate Criteria - Add Identification
                var identifications = pnlIdentification.Controls.OfType<ucPlayerIdentification>().FirstOrDefault();
                PlayerIdentification identification = identifications.GetIdentification();
                identificationTypeId = identification.IdentificationTypeId.ToString();
                idNumber = identification.IDNumber;
                isPrimaryChecked = identification.Primary;

                string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                hexValue = EncryptionUtil.Encrypt(idNumber, encryptionKey);

                DateTime? birthDate = null;
                if (playerIden.DATEOFBIRTH != DateTime.MinValue)
                {
                    birthDate = playerIden.DATEOFBIRTH;
                }
                string gender = playerIden.Gender;
                string city = string.IsNullOrEmpty(prefferedCity) ? playerAdd.City : prefferedCity;

                string state = "";
                if (Convert.ToString(playerAdd.StateCodeID) != NEGONE)
                    state = string.IsNullOrEmpty(preferredStateCodeId) ? Convert.ToString(playerAdd.StateCodeID) : preferredStateCodeId;

                #region Check all duplicate creteria first

                if (DuplicateCriterias.IsFirstName && string.IsNullOrEmpty(firstName)
                     || (DuplicateCriterias.IsLastName && string.IsNullOrEmpty(lastName))
                     || (DuplicateCriterias.IsGender && gender.Contains("Select"))
                     || (DuplicateCriterias.IsBirthday && birthDate == null)
                     || (!DuplicateCriterias.IsFirstName && !DuplicateCriterias.IsBirthday && !DuplicateCriterias.IsLastName
                        && !DuplicateCriterias.IsGender && !DuplicateCriterias.IsState && !DuplicateCriterias.IsCity
                        && !DuplicateCriterias.IsIdentification)
                     || (DuplicateCriterias.IsCity && string.IsNullOrEmpty(city))
                     || (DuplicateCriterias.IsState && string.IsNullOrEmpty(state))
                     || (DuplicateCriterias.IsIdentification && string.IsNullOrEmpty(idNumber)))
                {
                    LoggingManager.WriteInfo("Duplicate criteria check required fields criteria is not fulfilled.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                    return;
                }

                #endregion

                if (sender == "Preferred")
                {
                    if (DuplicateCriterias.IsFirstName && string.IsNullOrEmpty(firstName)
                       || (DuplicateCriterias.IsLastName && string.IsNullOrEmpty(lastName))
                       || (DuplicateCriterias.IsGender && gender.Contains("Select"))
                       || (DuplicateCriterias.IsBirthday && birthDate == null)
                       || (!DuplicateCriterias.IsFirstName && !DuplicateCriterias.IsBirthday && !DuplicateCriterias.IsLastName && !DuplicateCriterias.IsGender && !DuplicateCriterias.IsState && !DuplicateCriterias.IsCity && !DuplicateCriterias.IsIdentification)
                       || (DuplicateCriterias.IsCity && string.IsNullOrEmpty(city))
                       || (DuplicateCriterias.IsState && string.IsNullOrEmpty(state))
                       || (DuplicateCriterias.IsIdentification && string.IsNullOrEmpty(idNumber)))
                    {
                        LoggingManager.WriteInfo("Duplicate criteria check required fields criteria is not fulfilled.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                        return;
                    }
                }

                if ((!isDupeCheckDone || rescanButtonClicked.Value == "True") && !isIdentification)
                {
                    LoggingManager.WriteInfo("Duplicate criteria check since it has not been  done.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                    DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, add, identificationTypeId, Convert.ToString(hexValue));
                }

                if (isDupeCheckDone && (DuplicateCriterias.IsFirstName && Session["FirstNameInput"] != null && firstName != null && Session["FirstNameInput"].ToString().Trim() != firstName.Trim() ||
                        DuplicateCriterias.IsLastName && Session["LastNameInput"] != null && lastName != null && Session["LastNameInput"].ToString().Trim() != lastName.Trim() ||
                        DuplicateCriterias.IsGender && Session["GenderInput"] != null && gender != null && Session["GenderInput"].ToString().Trim() != gender.Trim() ||
                        DuplicateCriterias.IsCity && Session["CityInput"] != null && city != null && Session["CityInput"].ToString().Trim() != city.Trim() ||
                        DuplicateCriterias.IsState && Session["StateInput"] != null && state != null && Session["StateInput"].ToString().Trim() != state.Trim() ||
                        DuplicateCriterias.IsBirthday && Session["BirthdayInput"] != null && Session["BirthdayInput"].ToString() != (birthDate.HasValue ? birthDate.Value.ToString() : string.Empty) ||
                        DuplicateCriterias.IsIdentification && Session["IdentificationId"] != null && !string.IsNullOrEmpty(hexValue.ToString()) && Session["IdentificationId"].ToString().Trim() != hexValue.ToString().Trim()
                         ))
                {
                    LoggingManager.WriteInfo("Duplicate criteria check since one/more fields have been changed.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                    DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, add, identificationTypeId, Convert.ToString(hexValue));
                }

                //Check when identification type changed
                if (isIdentification && !string.IsNullOrEmpty(sender) && sender.Equals("IdentityTypeCheck", StringComparison.InvariantCulture))
                {
                    LoggingManager.WriteInfo("Duplicate criteria checking for Type identification.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                    DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, add, identificationTypeId, Convert.ToString(hexValue));
                }
                //check when Identification ID changed
                else if (isIdentification && !string.IsNullOrEmpty(sender) && sender.Equals("IdentityCheck", StringComparison.InvariantCulture))
                {
                    //duplicate popup close via cross(X)
                    if (Session["IdentificationId"] != null
                        && !string.IsNullOrEmpty(hexValue.ToString())
                        && Session["IdentificationId"].ToString().Trim() == hexValue.ToString().Trim()
                        && string.IsNullOrWhiteSpace(dupidentificationNumber.Value))
                    {
                        return;
                    }
                    else
                    {
                        LoggingManager.WriteInfo("Duplicate criteria checking for identification.", "CheckDuplicateCriteria", ENROLLNEWPLAYER);
                        DoDuplicateCheck(firstName, lastName, gender, birthDate, city, state, add, identificationTypeId, Convert.ToString(hexValue));
                    }
                }
            }
        }


        public void DoDuplicateCheck(string firstName, string lastName, string gender, DateTime? birthDate, string city, string state, string add, string typeId, string identificationId)
        {
            if(!DuplicateCriterias.IsIdentification)
            {
                typeId = string.Empty;
            }
            EnrollmentManager objEnrollmentManager = new EnrollmentManager();
            Session["IsDupeCheckDone"] = true;
            Session["FirstNameInput"] = firstName;
            Session["LastNameInput"] = lastName;
            Session["BirthdayInput"] = birthDate.HasValue ? birthDate.Value.ToString() : string.Empty;
            Session["GenderInput"] = gender;
            Session["CityInput"] = city;
            Session["StateInput"] = state;
            Session["IdentificationId"] = identificationId;
            Session["IdentificationTypeId"] = typeId;
            dupidentificationNumber.Value = string.Empty;
            DataSet dsDuplicateAccount = objEnrollmentManager.GetDuplicateAccount(firstName, lastName, birthDate, gender, city, state, add, typeId, identificationId);

            //Add Account Status Column to Duplicate Account Dataset.
            dsDuplicateAccount = AddAccountStatusColumn(dsDuplicateAccount);

            if (dsDuplicateAccount != null && dsDuplicateAccount.Tables.Count > 0 && dsDuplicateAccount.Tables[0].Rows.Count > 0)
            {
                LoggingManager.WriteInfo("Duplicate accounts found.", "DoDuplicateCheck", ENROLLNEWPLAYER);
                ResetPopupPanel();
                pnlDuplicate.Visible = true;
                Session["DuplicateAccountData"] = null;
                ucDuplicateAccount.BindDuplicateAccountGrid(dsDuplicateAccount);
                wdwNotification.InitialLocation = DialogWindowPosition.Centered;
                wdwNotification.Header.CaptionText = NOTPOSSDUPACCNT;
                wdwNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                LoggingManager.WriteInfo("No Duplicate accounts found.", "DoDuplicateCheck", ENROLLNEWPLAYER);
            }
        }

        #endregion

        protected void hdnLinkButton_Click(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("Entered to check the duplicate criteria.", "hdnLinkButton_Click", ENROLLNEWPLAYER);
            CheckDuplicateCriteria();
            LoggingManager.WriteInfo("Duplicate criteria check finished.", "hdnLinkButton_Click", ENROLLNEWPLAYER);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

    }
}

