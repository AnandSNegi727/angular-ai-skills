using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Utilities;
using HA.HALo.Lounge.Common.Constants;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common.Enums;
using HA.HALo.Lounge.Common.Interfaces;

namespace HA.HALo.Lounge.Data
{
    public class Config : IConfig
    {
        #region Private Constants
        private const string OASIS_LOYALTY = "OasisLoyalty";
        private const string MOHEGUN_SUN = "MoheganSun";
        #endregion

        #region Variables
        static HALoLoungeDBDB db = new HALoLoungeDBDB();
        private ILogger _logger = null;
        private static long? _loungeConfigId = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="Config"/> class.
        /// </summary>
        public Config()
        {
            _logger = Unity.Resolve<ILogger>();
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets a value indicating whether [single property].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [single property]; otherwise, <c>false</c>.
        /// </value>
        public bool SingleProperty { get; private set; }

        /// <summary>
        /// Gets the single property corp property.
        /// </summary>
        /// <value>
        /// The single property corp property.
        /// </value>
        public String SinglePropertyCorpProp { get; private set; }

        /// <summary>
        /// Gets the s2 s money.
        /// </summary>
        /// <value>
        /// The s2 s money.
        /// </value>
        public long S2SMoney { get; private set; }

        /// <summary>
        /// Gets the lounge employee identifier.
        /// </summary>
        /// <value>
        /// The lounge employee identifier.
        /// </value>
        public String LoungeEmployeeID { get; private set; }

        /// <summary>
        /// Gets the lounge default purpose identifier.
        /// </summary>
        /// <value>
        /// The lounge default purpose identifier.
        /// </value>
        public String LoungeDefaultPurposeID { get; private set; }

        /// <summary>
        /// Gets a value indicating whether [nine digit player identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [nine digit player identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool NineDigitPlayerId { get; private set; }

        /// <summary>
        /// Gets the host mode.
        /// </summary>
        /// <value>
        /// The host mode.
        /// </value>
        public HostMode HostMode
        {
            get
            {
                HostMode mode = HostMode.MOHEGUNSUN; //default Value
                var hostmode = GetConfigDetailValue(LoungeConstants.HostMode);
                switch (hostmode)
                {
                    case OASIS_LOYALTY:
                        mode = HostMode.OASISLOYALTY;
                        break;
                    case MOHEGUN_SUN:
                        mode = HostMode.MOHEGUNSUN;
                        break;
                }

                return mode;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets the lounge detail.
        /// </summary>
        /// <param name="loungeID">The lounge identifier.</param>
        /// <returns></returns>
        public List<LoungeLocation> GetLoungeDetail(long loungeID)
        {
            List<LoungeLocation> location = new List<LoungeLocation>();
            try
            {
                _logger.LogMessage(LogLevel.Info, "Get Lounge Detail Called", 0, loungeID);
                location = db.usp_UC_X_Lounge_Get(loungeID);
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message, 0, loungeID);
            }
            return location;
        }

        /// <summary>
        /// Gets the type of the o verride.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public OverrideInfo GetOVerrideType(long overrideTypeId)
        {
            OverrideInfo overrideInfo = new OverrideInfo();
            try
            {
                // lookup OverrideTypeInfo            
                overrideInfo = db.usp_UC_X_OverrideType_GetAll(overrideTypeId);

                if (overrideInfo == null)
                {
                    overrideInfo = new OverrideInfo();
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message);
            }

            return overrideInfo;
        }

        /// <summary>
        /// Authentications the name of the user.
        /// </summary>
        /// <returns></returns>
        public String AuthUserName()
        {
            var encUserName = GetConfigPropDetailValue(LoungeConstants.AuthUserName);
            if (!String.IsNullOrEmpty(encUserName))
                return Cryptography.DecryptString(encUserName);

            return String.Empty;
        }

        /// <summary>
        /// Authentications the password.
        /// </summary>
        /// <returns></returns>
        public String AuthPassword()
        {
            var encPassword = GetConfigPropDetailValue(LoungeConstants.AuthPassword);
            if (!String.IsNullOrEmpty(encPassword))
                return Cryptography.DecryptString(encPassword);

            return String.Empty;
        }

        /// <summary>
        /// Gets the configuration value.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <returns></returns>
        public string GetConfigValue(string configCode)
        {
            UC_X_Config config = db.USP_UC_X_Config_Get(null, configCode);
            if (config != null)
            {
                return config.ConfigValue1;
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets the configuration detail value.
        /// </summary>
        /// <param name="configDetailCode">The configuration detail code.</param>
        /// <returns></returns>
        public string GetConfigDetailValue(string configDetailCode)
        {
            UC_X_ConfigDetail configDetail = db.USP_UC_X_ConfigDetail_GetByConfigDetailCode("LOUNGE_CONFIG", configDetailCode);
            if (configDetail != null)
            {
                return configDetail.ConfigValue3;
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets the configuration property detail value.
        /// </summary>
        /// <param name="configPropDetailCode">The configuration property detail code.</param>
        /// <returns></returns>
        public string GetConfigPropDetailValue(string configPropDetailCode)
        {
            string retunValue = string.Empty;
            UC_X_Property objProperty = GetPropertyByCorpProp(System.Configuration.ConfigurationManager.AppSettings["CorpProp"]);
            if (objProperty != null)
            {
                List<UC_X_ConfigPropDetail> configPropDetails = db.USP_UC_X_ConfigPropDetail_GetAllByConfigCode(this.GetLoungeConfigID(), objProperty.PropertyID);
                if (configPropDetails != null && configPropDetails.Count > 0)
                {
                    var objConfigProp = (from p in configPropDetails where p.ConfigValue1.ToUpper() == configPropDetailCode.ToUpper() select p).FirstOrDefault();
                    if (objConfigProp != null)
                    {
                        retunValue = objConfigProp.ConfigValue2;
                    }
                }
            }

            return retunValue;
        }

        /// <summary>
        /// Gets the property by corp property.
        /// </summary>
        /// <param name="corpProp">The corp property.</param>
        /// <returns></returns>
        public UC_X_Property GetPropertyByCorpProp(string corpProp)
        {
            List<UC_X_Property> propertyList = db.GetProperties(corpProp);
            if (propertyList != null && propertyList.Count > 0)
                return propertyList.First();

            return null;
        }

        /// <summary>
        /// Users the security enabled.
        /// </summary>
        /// <returns></returns>
        public bool UserSecurityEnabled()
        {
            var enabled = GetConfigPropDetailValue(LoungeConstants.UserSecurityEnabled);
            if (enabled.Trim().ToUpper() == "Y")
                return true;

            return false;
        }
        /// <summary>
        /// Gets the lounge configuration identifier.
        /// </summary>
        /// <returns></returns>
        public long GetLoungeConfigID()
        {
            if (!_loungeConfigId.HasValue)
            {
                var objConfig = db.USP_UC_X_Config_Get(null, "LOUNGE_CONFIG");
                if (objConfig != null)
                {
                    _loungeConfigId = objConfig.ConfigID;
                }
            }

            return _loungeConfigId == null ? 0 : _loungeConfigId.Value;
        }

        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <returns></returns>
        public ApplicationData GetApplicationData()
        {
            _logger.LogMessage(LogLevel.Info, "Get Application Info Called");
            ApplicationData appData = new ApplicationData();
            SafeData data = new SafeData();
            try
            {
                UC_X_Property objProperty = GetPropertyByCorpProp(System.Configuration.ConfigurationManager.AppSettings["CorpProp"]);

                appData = new ApplicationData
                {
                    ADDomains = db.USP_UC_U_ADDomains_GetAll(),
                    ApplicationVersion = "",
                    Locations = db.usp_UC_X_Lounge_Get(null, objProperty.PropertyID),
                    ReasonCodes = db.usp_UC_X_ReasonCode_Get_Lounge(),
                    TierDisplayText = "Tier",
                    PropCodes = db.usp_uc_x_property_getAll(),
                    Success = true,
                    PropertyId = objProperty.PropertyID,
                };

                appData.TierDisplayText = data.SafeString(GetConfigValue(LoungeConstants.TierDisplayName));
                S2SMoney = data.SafeLong(GetConfigValue(LoungeConstants.S2SMoney151), 100000);
                string IsNineDigit = data.SafeString(GetConfigValue(LoungeConstants.NineDigitPlayerID));
                if (IsNineDigit == "Y")
                    NineDigitPlayerId = true;
                else
                    NineDigitPlayerId = false;
                SingleProperty = data.SafeBool(GetConfigPropDetailValue(LoungeConstants.SinglePropertyMode), false);
                SinglePropertyCorpProp = data.SafeString(System.Configuration.ConfigurationManager.AppSettings["CorpProp"]);
                LoungeEmployeeID = data.SafeString(GetConfigPropDetailValue(LoungeConstants.LoungeEmployeeID));
                LoungeDefaultPurposeID = data.SafeString(GetConfigPropDetailValue(LoungeConstants.LoungeDefaultPurposeID));

                StringBuilder logdata = new StringBuilder();
                logdata.Append("Configuration: ");
                logdata.Append(String.Format("singleProperty {0}; ", SingleProperty));
                logdata.Append(String.Format("singlePropertyCorpProp {0}; ", SinglePropertyCorpProp));
                logdata.Append(String.Format("LoungeEmployeeID {0}; ", LoungeEmployeeID));
                logdata.Append(String.Format("LoungeDefaultPurposeID {0}; ", LoungeDefaultPurposeID));
                logdata.Append(String.Format("S2SMoney {0}; ", S2SMoney));
                logdata.Append(String.Format("TierDisplayText {0}; ", appData.TierDisplayText));

                _logger.LogMessage(LogLevel.Info, logdata.ToString());

                _logger.LogMessage(LogLevel.Info, "Get Application Info Completed");
            }
            catch (Exception ex)
            {
                appData.Success = false;
                _logger.LogMessage(LogLevel.Error, ex.Message);
            }
            return appData;
        }
        #endregion
    }
}
