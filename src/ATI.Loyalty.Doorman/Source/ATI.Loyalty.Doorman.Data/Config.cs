using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data.DAL;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Data
{
    public class Config : IConfig
    {
        #region Private Constants
        private const string OASIS_LOYALTY = "OasisLoyalty";
        private const string MOHEGUN_SUN = "MoheganSun";
        #endregion

        #region Variables
        IDoormanDAL db = null;
        private ILogger _logger = null;
        private static long? _doormanConfigId = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="Config"/> class.
        /// </summary>
        public Config()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
            db = ContainerUnity.Resolve<IDoormanDAL>();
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
        /// Gets the Doorman employee identifier.
        /// </summary>
        /// <value>
        /// The Doorman employee identifier.
        /// </value>
        public String DoormanEmployeeID { get; private set; }

        /// <summary>
        /// Gets the Doorman default purpose identifier.
        /// </summary>
        /// <value>
        /// The Doorman default purpose identifier.
        /// </value>
        public String DoormanDefaultPurposeID { get; private set; }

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
                var hostmode = GetConfigDetailValue(DoormanConstants.HostMode);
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
        /// Gets the Doorman detail.
        /// </summary>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <returns></returns>
        public List<DoormanLocation> GetDoormanDetail(long doormanID)
        {
            List<DoormanLocation> location = new List<DoormanLocation>();
            try
            {
                _logger.LogMessage(LogLevel.Info, "Get Doorman Detail Called", 0, doormanID);
                location = db.usp_UC_X_Doorman_Get(doormanID);
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.ToString(), 0, doormanID);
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
        /// <param name="corpProp"></param>
        /// <returns></returns>
        public String AuthUserName(string corpProp)
        {
            var encUserName = GetConfigPropDetailValue(DoormanConstants.AuthUserName, corpProp);
            if (!String.IsNullOrEmpty(encUserName))
                return Cryptography.DecryptString(encUserName);

            return String.Empty;
        }

        /// <summary>
        /// Authentications the password.
        /// </summary>
        /// <param name="corpProp"></param>
        /// <returns></returns>
        public String AuthPassword(string corpProp)
        {
            var encPassword = GetConfigPropDetailValue(DoormanConstants.AuthPassword, corpProp);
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
            UC_X_ConfigDetail configDetail = db.USP_UC_X_ConfigDetail_GetByConfigDetailCode("DOORMAN_CONFIG", configDetailCode);
            if (configDetail != null)
            {
                return configDetail.ConfigValue3;
            }

            return string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configPropDetailCode"></param>
        /// <param name="corpProp"></param>
        /// <returns></returns>
        public string GetConfigPropDetailValue(string configPropDetailCode, string corpProp)
        {
            string retunValue = string.Empty;
            Common.Entity.UC_X_Property objProperty = GetPropertyByCorpProp(corpProp);
            if (objProperty != null)
            {
                List<Common.Entity.UC_X_ConfigPropDetail> configPropDetails = db.USP_UC_X_ConfigPropDetail_GetAllByConfigCode(this.GetDoormanConfigID(), objProperty.PropertyID);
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
        public Common.Entity.UC_X_Property GetPropertyByCorpProp(string corpProp)
        {
            List<Common.Entity.UC_X_Property> propertyList = db.GetProperties(corpProp);
            if (propertyList != null && propertyList.Count > 0)
                return propertyList.First();

            return null;
        }

        /// <summary>
        /// Users the security enabled.
        /// </summary>
        /// <param name="corpProp"></param>
        /// <returns></returns>
        public bool UserSecurityEnabled(string corpProp)
        {
            var enabled = GetConfigPropDetailValue(DoormanConstants.UserSecurityEnabled, corpProp);
            if (enabled.Trim().ToUpper() == "Y")
                return true;

            return false;
        }
        /// <summary>
        /// Gets the Doorman configuration identifier.
        /// </summary>
        /// <returns></returns>
        public long GetDoormanConfigID()
        {
            if (!_doormanConfigId.HasValue)
            {
                var objConfig = db.USP_UC_X_Config_Get(null, "DOORMAN_CONFIG");
                if (objConfig != null)
                {
                    _doormanConfigId = objConfig.ConfigID;
                }
            }

            return _doormanConfigId == null ? 0 : _doormanConfigId.Value;
        }

        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <param name="corpProp"></param>
        /// <returns></returns>
        public ApplicationData GetApplicationData(string corpProp)
        {
            _logger.LogMessage(LogLevel.Info, "Get Application Info Called");
            ApplicationData appData = new ApplicationData();
            SafeData data = new SafeData();
            try
            {
                Common.Entity.UC_X_Property objProperty = GetPropertyByCorpProp(corpProp);

                appData = new ApplicationData
                {
                    ADDomains = db.USP_UC_U_ADDomains_GetAll(),
                    ApplicationVersion = "",
                    Locations = db.usp_UC_X_Doorman_Get(null, objProperty.PropertyID),
                    ReasonCodes = db.usp_UC_X_ReasonCode_Get_Doorman(),
                    TierDisplayText = "Tier",
                    PropCodes = db.usp_uc_x_property_getAll(),
                    Success = true,
                    PropertyId = objProperty.PropertyID,
                };

                appData.TierDisplayText = data.SafeString(GetConfigValue(DoormanConstants.TierDisplayName));
                S2SMoney = data.SafeLong(GetConfigValue(DoormanConstants.S2SMoney151), 100000);
                string IsNineDigit = data.SafeString(GetConfigValue(DoormanConstants.NineDigitPlayerID));
                if (IsNineDigit == "Y")
                    NineDigitPlayerId = true;
                else
                    NineDigitPlayerId = false;
                SingleProperty = data.SafeBool(GetConfigPropDetailValue(DoormanConstants.SinglePropertyMode, corpProp), false);
                SinglePropertyCorpProp = data.SafeString(corpProp);
                DoormanEmployeeID = data.SafeString(GetConfigPropDetailValue(DoormanConstants.DoormanEmployeeID, corpProp));
                DoormanDefaultPurposeID = data.SafeString(GetConfigPropDetailValue(DoormanConstants.DoormanDefaultPurposeID, corpProp));

                StringBuilder logdata = new StringBuilder();
                logdata.Append("Configuration: ");
                logdata.Append(String.Format("singleProperty {0}; ", SingleProperty));
                logdata.Append(String.Format("singlePropertyCorpProp {0}; ", SinglePropertyCorpProp));
                logdata.Append(String.Format("DoormanEmployeeID {0}; ", DoormanEmployeeID));
                logdata.Append(String.Format("DoormanDefaultPurposeID {0}; ", DoormanDefaultPurposeID));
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
