using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Constants
{
    public static class DoormanConstants
    {
        /// <summary>
        /// The Doorman service URI configuration name
        /// </summary>
        public const string DoormanServiceURIConfigName = "DoormanServiceURI";

        /// <summary>
        /// The player activity service URL configuration name
        /// </summary>
        public const string PlayerActivityServiceURLConfigName = "PlayerActivityServiceURL";

        /// <summary>
        /// The player comp service URL configuration name
        /// </summary>
        public const string PlayerCompServiceURLConfigName = "PlayerCompServiceURL";

        /// <summary>
        /// The employee identifier attribute configuration name
        /// </summary>
        public const string EmployeeIDAttributeConfigName = "EmployeeIDAttribute";

        /// <summary>
        /// The authentication user name
        /// </summary>
        public const string AuthUserName = "AuthUserName";

        /// <summary>
        /// The authentication password
        /// </summary>
        public const string AuthPassword = "AuthPassword";

        /// <summary>
        /// The user security enabled
        /// </summary>
        public const string UserSecurityEnabled = "UserSecurityEnabled";

        /// <summary>
        /// The single property mode
        /// </summary>
        public const string SinglePropertyMode = "singlepropertymode";

        /// <summary>
        /// The single property corp property
        /// </summary>
        public const string SinglePropertyCorpProp = "corpprop";

        /// <summary>
        /// The Doorman employee identifier
        /// </summary>
        public const string DoormanEmployeeID = "DoormanEmployeeID";

        /// <summary>
        /// The Doorman default purpose identifier
        /// </summary>
        public const string DoormanDefaultPurposeID = "DoormanDefaultPurposeID";

        /// <summary>
        /// The s2 s money151
        /// </summary>
        public const string S2SMoney151 = "S2SMoney151";

        /// <summary>
        /// The host mode
        /// </summary>
        public const string HostMode = "HostMode";

        /// <summary>
        /// The tier display name
        /// </summary>
        public const string TierDisplayName = "TierDisplayName";

        /// <summary>
        /// The nine digit player identifier
        /// </summary>
        public const string NineDigitPlayerID = "NINEDIGITPLAYERID";

        /// <summary>
        /// The Doorman excluded override type identifier
        /// </summary>
        public const long DoormanExcludedOverrideTypeID = 10017;

        /// <summary>
        /// The Doorman DNQ override type identifier
        /// </summary>
        public const long DoormanDNQOverrideTypeID = 10019;

        /// <summary>
        /// The Doorman guest exceed override type identifier
        /// </summary>
        public const long DoormanGuestExceedOverrideTypeID = 10020;

        /// <summary>
        /// The single transaction limit reached
        /// </summary>
        public const long SingleTransactionLimitReached = -14;

        /// <summary>
        /// The daily redemption limit reached
        /// </summary>
        public const long DailyRedemptionLimitReached = -15;

        /// <summary>
        /// The void Doorman trip override type identifier
        /// </summary>
        public const long VoidDoormanTripOverrideTypeID = 10018;

        /// <summary>
        /// Bucket transaction failed message code
        /// </summary>
        public const int BuckectTrnsId= -16;

        /// <summary>
        /// Bucket transaction failed message
        /// </summary>
        public const string BuckectTrnsFailed = "Bucket Redemption failed.";

    }
}

