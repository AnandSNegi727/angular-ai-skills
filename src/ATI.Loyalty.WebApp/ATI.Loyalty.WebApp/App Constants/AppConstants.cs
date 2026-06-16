using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.App_Constants
{
    public static class AppConstants
    {
        #region DashBoardOffer

        internal const string Group_Permissions = "GROUPPERMISSIONS";
        internal const string Player_Id = "PlayerId";
        internal const string ADGroup_List = "ADGroupList";
        internal const string Active_CommandButton = "CommandButton";
        internal const string Inactive_CommandButton = "InactiveCommandButton";
        internal const string Reserve_Offer = "Reserve Offer";
        internal const string Unreserve_Offer = "Unreserve Offer";
        internal const string Player_OfferId = "PlayerOfferId";
        internal const string Str_UniversalPlayerID = "str_UniversalPlayerID";
        internal const string Lnk_EmailAddress = "lnkEmailAddress";
        internal const string Email = "Email";
        internal const string Lnk_Phone = "lnkPhone";
        internal const string Telephone = "Phone";
        internal const string Lnk_Social = "lnkSocial";
        internal const string Social = "Social";
        internal const string Lnk_SMS = "lnkSMS";
        internal const string SMS = "SMS";
        internal const string PANELTOSHOW = "PANELTOSHOW";
        internal const string ONE = "1";
        internal const string FOUR = "4";
        internal const string FIVE = "5";
        internal const string TWO = "2";
        internal const string Remove = "Remove";
        internal const string Add = "Add";
        internal const string ID_SortOrderASC = "ID asc";
        internal const string Reserve = "Reserve";
        internal const string Unreserve = "Unreserve";
        internal const string Default_Prop = "DefaultProp";
        internal const string Assigned_Properties = "AssignedProperties";
        internal const string DashBoard_Offer = "DashBoardOffer.aspx.cs";
        internal const string Warning = "WARNING!";
        internal const string Void = "Void";
        internal const string User_SessionData = "UserSessionData";
        internal const string Description = "description";
        internal const string Assigned = "Assigned";
        internal const string Active_Upr = "ACTIVE";
        internal const string Reserve_Upr = "RESERVED";
        internal const string True_Upr = "TRUE";
        internal const string Active = "Active";
        internal const string Zero = "0";
        internal const string One = "1";
        internal const int NumericOne = 1;
        internal const string Two = "2";
        internal const string Three = "3";
        internal const int min_count = 0;
        internal const long Seven = 7;        
        /// <summary>
        /// The promo award
        /// </summary>
        internal const string PromoAward = "Promo Award";
        /// <summary>
        /// The promo offer
        /// </summary>
        internal const string PromoOffer = "Promo Offer";
        internal const string Remove_Button_Hover = "RemoveButtonhover";
        internal const string Remove_Button_HoverPOS = "RemoveButtonhoverPOS";
        internal const string STOP_PARENT = "StopParent";
        internal const string STOP_PARENT_METHOD = "StopParent();";
        internal const string ISCREDIT_OR_LIMITED = "IsCreditOrLimited";
        internal const string MatchPhonePattern = @"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$";
        public const string IDToken_key = "idToken";
        public const string AutoConfigAddress = "AutoConfig.Address";
        public const string MarketingInfoApiAddress = "MarketingInfo.Api.Address";
        #endregion

        #region Player Enrollment
        internal const string Enroll_Command = "EnrollCommand";
        public const string TemporaryPlayer = "TempPlayer";
        public const string IDNumber = "IDNumber";
        public const string Primary = "Primary";
        #endregion

        #region Promo Awards
        /// <summary>
        /// Constant for BucketTypeName
        /// </summary>
        public static string BucketTypeName = "Promo";
        #endregion Promo Awards

        #region MGMD
        public const string IS_MGMD_ENABLED = "Y";
        public const string MGMD_ENABLED = "MGMDEnabled";
        public const string GAME_SEQUENCE = "GameSequence";
        public const string GAME_PAR_PERCENTAGE = "GameParPercentage";
        public const string PAYTABLE_ID = "PayTableID";
        public const string ADDITIONALGAME_ID = "AdditionalGameID";
        public const string SUBGAME_NUMBER = "SubGameNumber";
        public const string SUBGAME_DESCRIPTION = "SubGameDescription";
        public const string METER_DENOMINATION = "MeterDenomination";
        public const string PLAYED_DENOM_INMONEY = "PlayedDenomInMoney";
        #endregion

        #region Issue Comp
        public const string COMP_REQUIRE_PASSWORD = "Comp_RequirePassword";
        public const string COMP_REQUIRE_COMMENT = "Comp_RequireComment";
        public const string PLEASE_ENTER_LOGIN_NAME = "Please enter login name.";
        public const string PLEASE_ENTER_LOGIN_PASSWORD = "Please enter login password.";
        public const string PLEASE_ENTER_A_COMMENT = "Please enter a comment.";
        public const string COMP_SHOW_PASSWORD = "Comp_ShowPassword";
        public const string DISPLAY_USER_LOGIN = "DisplayUserLogin";
        public const string DISPLAY_USER_LOGIN_FUNCTION = "DisplayUserLogin(1);";
        public const string STR_PWD = "StrPwd";
        public const string USER_NAME = "username";
        public const string CURRENT_PASSWORD = "currentpassword";
        public const string GROUP_PERMISSION = "GROUPPERMISSIONS";
        public const string AD_GROUP_LIST = "ADGroupList";
        public const string SERVER_VARIABLE = "HTTP_X_FORWARDED_FOR";
        public const string REMOTE_ADDRESS = "REMOTE_ADDR";
        public const string MAX_COMP_QTY = "MAXCOMPQTY";
        public const string COMP_AVAILABLE_SESSION_VAR = "dec_CompAvailability";
        public const string LOGIN_PAGE = "Login.aspx";
        public const string PLAYER_FUNCTION = "PlayerFunction";
        public const string LOGIN_PROPERTIES = "LoginProperties";
        public const string COMP_SECONDARY_AUTH = "Comp Secondary Auth";
        public const string DCOMP_SECONDARY_AUTH = "Dcomp Secondary Auth";
        public const string COMP_AUTH = "Comp Auth";
        public const string DCOMP_AUTH = "Dcomp Auth";
        public const string COMP_ISSUE_STATUS = "ISSUE";
        public const string DCOMP_ISSUE_STATUS = "DISSUE";
        public const string COMP_REDEEM_STATUS = "REDEEM";
        public const string DCOMP_REDEEM_STATUS = "DREDEEM";
        public const string APPLICATION_NAME = "Oasis Loyalty";
        public const string RESULT = "RESULT";
        public const string COMP_NUMBER = "CompNumber";
        public const string BucketActivation = "BucketObjectForAfterAuthorization";

        public const string FALSE = "false";
        public const string TRUE = "true";
        public const string HIDE_PROGRESS_BAR_METHOD = "HideProgressBar();";
        public const string HIDE_PROGRESS_BAR_HEADER = "HideProgressBar";

        public const string TYPE_NAME = "TypeName";
        public const string TYPE_ID = "TypeID";
        public const string COMP_ITEM = "CompItem";
        public const string COMP_ITEM_ID = "CompItemID";
        public const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        public const string AUTH_COMMENTS = "AuthComments";
        public const string AUTH_PASSWORD = "AuthPassword";
        public const string AUTH_REASON = "AuthReason";
        public const string HIDE_CALENDAR_METHOD = "HideCalender();";
        public const string HIDE_CALENDAR_HEADER = "HideCalender";
        public const string COMMA = ",";
        public const string AD_GROUP_ID = "ADGroupId";
        public const string AD_GROUP = "AdGroup";
        public const string DAPOVERRIDE = "DAPOVERRIDE";
        public const string FunctionName = "FunctionName";
        public const string PLAYER_INFO = "PlayerInfoData";
        #endregion

        #region Seeded Bucket

        public const string SeededBucket_TierPoints = "Tier Points";
        public const string SeededBucket_UniversalPoints = "Universal Promo";

        #endregion

        #region Card Art Image


        public const string DefaultImageName = "Default.png";
        public const string DefaultCopyPath = @"~\Images\Images\";
        public const string CardArtImagePath = @"~\Images\CardArtImage\";
        public const string SideBarCardArtImagePath = @"Images/CardArtImage/";

        #endregion

        #region Trip Summary Views
        public const string LastTripPeriodAttribute = "Last Trip";
        public const string LastDaysPeriodAttribute = "Last Days";
        public const string LastMonthPeriodAttribute = "Last Month";
        public const string CURRENT_TRIP = "Current Trip";
        public const string MTD = "MTD";
        public const string YTD = "YTD";
        public const string LTD = "LTD";
        public const string Custom = "Custom";
        public const int ComparisionPeriodCount = 6;
        public const int MaxDataPointsCount = 12;
        public const string PropertySettingKey = "Property";
        public const string RatingSettingKey = "RatingType";
        public const string PrecisionSettingKey = "Precision";
        public const string PeriodAttribute = "PeriodAttribute";
        public const string RatingDataField = "RatingTypeName";
        public const string RatingValueField = "RatingTypeID";
        public const string TYPE = "Type";
        public const string DataPointName = "DataPointName";

        public const int MaxTripCountAllowed = 999;
        public const int MaxDaysAllowed = 550;
        public const int MaxMonthAllowed = 18;
        public const int UniversalPropertyId = 21;
        public const string ManTableRatingType = "Man.Table";
        public const string ManSlotRatingType = "Man.Slot";
        public const string VoidTableRatingType = "Void Table";
        public const string OtherRatingType = "Other";
        public const string CardSpendRatingType = "CardSpend";
        public const string Parimutuel = "Parimutuel";
        public const string Seeding = "Seeding";
        public const string Hotel = "Hotel";
        public const string Retail = "Retail";
        public const string RaceAndSports = "Race and Sports";
    
        public const int DetailViewMaxLastTripAllowed = 999;
        public const int DetailViewMaxLastDaysAllowed = 2600;
        public const int DetailViewMaxLastMonthAllowed = 84;

        public const int DetailViewOverrideMaxLastDaysAllowed = 2600;
        public const int DetailViewOverrideMaxLastMonthAllowed = 84;

        public const string TRIP_SUMMARY_VIEW_CACHE_CONFIG = "TripSummaryViewCacheConfig";
        public const string TRIP_SELECTED_RATING_TYPE = "TripSelectedRatingTypes";
        public const string TRIP_SELECTED_TripNumber = "TripNumber";
        public const string TRIP_SELECTED_PROPERTIES = "TripSelectedProperties";
        public const string PLAYER_TRIP_SUMMARY_VIEW_CONFIG = "PlayerTripSummaryViewConfig";

        public const string TRIP_DATE_RANGE = "TripDateRange";
        public const string TRIP_PERIOD_VALUE = "TripPeriodValue";
        public const string IS_TRIP_SUMMARY_NAVIGATION = "IsTripSummaryNavigation";      
        public const string TRIP_DATA_POINT = "TRIP_DATA_POINT";


        public const string TOTAL = "Total";
        public const string TRIP = "Trip";

        #endregion

        // TODO, setting default as USD, disscusion is under process 
        public const string TRIPS_CURRENCY_SYMBOL = "$";

        public const string IS_CREATE_MODE = "IsCreateMode";

        public const string GlobalResourceKey = "Global";

        #region PIN Validation 

        public const string ASCSequentialPinValidationMsgKey = "ASCSequentialPinValidationMsg";
        public const string DESCSequentialPinValidationMsgKey = "DESCSequentialPinValidationMsg";
        public const string SameDigitPinValidationMsgKey = "SameDigitPinValidationMsg";
        public const string BDayCombinationPinValidationMsgKey = "BDayCombinationPinValidationMsg";
        public const string NumericalPinValidationMsgKey = "NumericalPinValidationMsg";
        public const string SameAsPreviousPinValidationMsg = "SameAsPreviousPinValidationMsg";

        #endregion

        public static class ContactVerificationConstant
        {
            public const string TITLE = "CONTACT VERIFICATION";
            public const string ENROLL = "ENROLL";
            public const string EDIT = "EDIT";
            public const string ADDRESS = "ADDRESS";
            public const string EMAIL = "EMAIL";
            public const string ENABLECONTACTVERIFICATION = "ENABLECONTACTVERIFICATION";
            public const string CONTACTVERIFICATIONSOURCE = "CONTACTVERIFICATIONSOURCE";
            public const string CONTACTINFORMATIONADDRESSSOURCE = "CONTACTADDRESSUPDATE";

            public const string VerifiedIconPath = @"~/Images/tick.png";
            public const string UnVerifiedIconPath = @"~/Images/cross2.png";
            public const string VerifedToolTip = "Verified by external provider";
            public const string NotVerifed = "Not Verified";
            public const string UnVerifiedToolTip = "Not verified by external provider";
        }

        #region Windows/IANATimeZoneId

        public const string IANAARIZONATIMEZONE = "America/Phoenix";
        public const string WINDOWSTIMEZONEID = "US Mountain Standard Time";

        #endregion
    }
}
