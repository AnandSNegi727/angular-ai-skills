using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class ConfigInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ActiveDirectoryDomain
        /// </summary>
        public string ActiveDirectoryDomain
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GroupSyncInterval
        /// </summary>
        public int GroupSyncInterval
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ActiveDirectoryEnabled
        /// </summary>
        public int ActiveDirectoryEnabled
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MLIFESYNC
        /// </summary>
        public int MLIFESYNC
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the AppTimeOut
        /// </summary>
        public int AppTimeOut
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PwdExpNotifyPeriod
        /// </summary>
        public int PwdExpNotifyPeriod
        {
            get;
            set;
        }

        public int MSGEXPPERIOD
        {
            get;
            set;
        }

        public string IGTPORT
        {
            get;
            set;
        }
        public long LMEHost
        {
            get;
            set;
        }
        public long IGTHost
        {
            get;
            set;
        }

        public long PlayerManagementHost
        {
            get;
            set;
        }
        public string IGTUserLogin
        {
            get;
            set;
        }
        public string ABSUser
        {
            get;
            set;
        }
        public string OACPATH
        {
            get;
            set;
        }
        public long PM_LME_REPL
        {
            get;
            set;
        }
        public string MAXRECORDCOUNT
        {
            get;
            set;
        }

        public string IGTCardPrtCnt
        {
            get;
            set;
        }

        public string EXPDATEPRT
        {
            get;
            set;
        }
        public string EXPDATEPRTLOW
        {
            get;
            set;
        }
        public string EXPDATEHARD
        {
            get;
            set;
        }
        public string EXPDATEHARDVAL
        {
            get;
            set;
        }
        public string CardPrintLimit
        {
            get;
            set;
        }
        public string CardTemplate
        {
            get;
            set;
        }
        public string CardPrinter
        {
            get;
            set;
        }
        public string JointComping
        {
            get;
            set;
        }

        public string LMELinkedAccountSupport
        {
            get;
            set;
        }

        public long TIBCOHostAUX
        {
            get;
            set;
        }

        public string PrintUsingWidget
        {
            get;
            set;
        }

        public int CacheRefreshTime
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the EncryptionKey
        /// </summary>

        public string EncryptionKey
        {
            get;
            set;
        }

        public int MERGEINQUIRYDURATION
        {
            get;
            set;

        }
        public string ReportServer
        {
            get;
            set;
        }
        public long ReportServerId
        {
            get;
            set;
        }
        public long BucketViewTierId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DapPropertyid
        /// </summary>
        public int DapDeletePropertyId
        {
            get;
            set;
        }

        public long CONNTIMEOUT
        {
            get;
            set;
        }

        public string GAMINGTAX
        {
            get;
            set;
        }

        public string CARDPRINTTEMPLATE
        {
            get;
            set;
        }

        public string CARDPRINTEROCXCLSID
        {
            get;
            set;
        }

        public long PRINTCARDLIMITEXCEED
        {
            get;
            set;
        }
        public string CardPrinterName
        {
            get;
            set;
        }

        public long SOFTMESSAGEID
        {
            get;
            set;
        }

        public long MERGESCREENEXPIRETIME
        {
            get;
            set;
        }

        public int PATRONLOGIX_ENGINE_PLAYERMOD
        {
            get;
            set;
        }

        public int PINVERIFY
        {
            get;
            set;
        }

        public long WebAppDashboardPieChartId
        {
            get;
            set;
        }

        public int DefaultCommentExpirationDays
        {
            get;
            set;
        }

        public bool DefaultCommentExpirationDaysSet
        {
            get;
            set;
        }

        public string WebAppDashboardPieChartTitle
        {
            get;
            set;
        }

        public int BadPinLimitValidate
        {
            get;set;
        }
        public long DOORMAN_CONFIG_ID { get; set; }
        public string REWARDSACTIVE { get; set; }

        public bool SinglePropertyMode { get; set; }
        public bool UniversalMergeOnly { get; set; }
        public bool RetrieveCompBalanceLocally { get; set; }
        public string CorpProp { get; set; }

        public string TierDisplayName { get; set; }
        public string CARDTRACK { get; set; }
        public int MinimumAge { get; set; }

        public string UNIVERSALDAP
        {
            get;
            set;
        }
        public bool NineDigitPlayerId { get; set; }
        public bool EXTERNAL_BALANCE_ACTIVE { get; set; }
        public bool IsBCOPackageEnabled { get; set; }
        public int PlayerFirstNameMaxLength { get; set; }
        public int PlayerLastNameMaxLength { get; set; }

        public bool CustomContentSecurity { get; set; }
        public bool EnforceForeignLogin { get; set; }
        public bool RestrictTransaction { get; set; }
        public bool IsEncoreSearchEnabled { get; set; }

        public bool Is_Hybrid_Cms { get; set; }

        public string HYBRID_CMS_PROPERTY { get; set; }

        public bool IsAccountDigitConversion { get; set; }

        public string DIGIT_CONVERSION_PROPERTY { get; set; }

        public string TodaysTierPoint { get; set; }
        public bool TodaysTierPointEnables { get; set; }
        public int DecimalScalingValue { get; set; }

        public bool UseGamingDateForTrips { get; set; }

        
        public bool DisplayCaptureIdImage { get; set; }

        public int BatchSizeGroupPatronUpload { get; set; }
        public bool ENABLECONTACTVERIFICATION { get; set; }

        #endregion
    }

    /// <summary>
    /// configuration infomation
    /// </summary>
    public class LoyaltyConfiguration
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ID
        /// </summary>
        public Int64 ID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigCode
        /// </summary>
        public string Code
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigDescription
        /// </summary>
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue1
        /// </summary>
        public string ConfigValue1
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue2
        /// </summary>
        public string ConfigValue2
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GroupFalg  
        /// </summary>
        public bool GroupFalg
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GroupDictionary
        /// </summary>
        public string GroupDictionary
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdateDate
        /// </summary>
        public DateTime UpdateDate
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdateBy  
        /// </summary>
        public string UpdateBy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Visible
        /// </summary>
        public bool Visible
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Editable
        /// </summary>
        public bool Editable
        {
            get;
            set;
        }

        #endregion
    }

    /// <summary>
    /// Config detail object
    /// </summary>
    public class ConfigDetailValues
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the ConfigValue1
        /// </summary>
        public string ConfigValue1
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue2
        /// </summary>
        public string ConfigValue2
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue3
        /// </summary>
        public string ConfigValue3
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue4
        /// </summary>
        public string ConfigValue4
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue5
        /// </summary>
        public string ConfigValue5
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue6
        /// </summary>
        public string ConfigValue6
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue7
        /// </summary>
        public string ConfigValue7
        {
            get;
            set;
        }

        #endregion
    }

    public class ConfigDisplayName
    {
        public string DisplayNameTierPoints { get; set; }
        public string DisplayNameCashbackPoints { get; set; }
        public string DisplayNameComps { get; set; }
        public string DisplayNameGiftPoints { get; set; }
        public string DisplayNameBucket { get; set; }
        public string NumberFormatTierPoints { get; set; }
        public string NumberFormatCashbackPoints { get; set; }
        public string NumberFormatComps { get; set; }
        public string NumberFormatChoiceCredits { get; set; }
        public string DisplayNameGift { get; set; }
        public string DisplayNameUniversalPromo { get; set; }
    }
}



