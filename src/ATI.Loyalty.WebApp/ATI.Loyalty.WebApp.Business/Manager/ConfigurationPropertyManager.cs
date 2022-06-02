using System;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    /// <summary>
    /// 
    /// </summary>
    public class ConfigurationPropertyManager
    {
        #region Private Variables
        /// <summary>
        /// The configuration property dal
        /// </summary>
        private readonly IConfigurationPropertyDAL _configurationPropertyDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationPropertyManager" /> class.
        /// </summary>
        public ConfigurationPropertyManager()
        {
            _configurationPropertyDAL = new ConfigurationPropertyDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationPropertyManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ConfigurationPropertyManager(IConfigurationPropertyDAL _dbop)
        {
            _configurationPropertyDAL = _dbop;
        }
        #endregion

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet getConfigurationPropertyDetails(long propertyID)
        {
            DataSet dsPropertyConfigDetails = new DataSet();
            dsPropertyConfigDetails = _configurationPropertyDAL.getConfigurationPropertyDetails(propertyID);
            return dsPropertyConfigDetails;
        }

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet getConfigurationChildPropertyDetails(long parentPropertyId)
        {
            DataSet dsPropertyConfigDetails = new DataSet();
            dsPropertyConfigDetails = _configurationPropertyDAL.getConfigurationChildPropertyByParentIdDetails(parentPropertyId);
            return dsPropertyConfigDetails;
        }

        #region GET CONFIGURATION PROPETY

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        public DataSet getConfigurationProperty(string strPropertyList, bool blGlobalPrivilagr)
        {
            DataSet dsProperty = new DataSet();
            dsProperty = _configurationPropertyDAL.getConfigurationProperty(strPropertyList, blGlobalPrivilagr);
            return dsProperty;
        }

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        public DataSet getConfigurationPropertyWithCasinoCode(string strPropertyList, bool blGlobalPrivilagr)
        {
            DataSet dsProperty = new DataSet();
            dsProperty = _configurationPropertyDAL.getConfigurationPropertyWithCasinoCode(strPropertyList, blGlobalPrivilagr);
            return dsProperty;
        }

        public DataSet getSingleConfigurationPropertyWithCasinoCode(long propertyId)
        {
            DataSet dsProperty = new DataSet();
            dsProperty = _configurationPropertyDAL.getConfigurationPropertyWithCasinoCode(propertyId);
            return dsProperty;
        }

        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        public DataSet GetProperty(string propertyList, bool global)
        {
            DataSet dsProperty = _configurationPropertyDAL.GetProperty(propertyList, global);
            return dsProperty;
        }

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <returns></returns>
        public DataSet getConfigurationPropertyDetails(string strPropertyList)
        {
            DataSet dsPropertyConfigDetails = new DataSet();
            dsPropertyConfigDetails = _configurationPropertyDAL.getConfigurationPropertyDetails(strPropertyList);
            return dsPropertyConfigDetails;
        }


        /// <summary>
        /// Gets all printers in property.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet GetAllPrintersInProperty(long PropertyID)
        {
            DataSet dsPrinterDetails = new DataSet();
            dsPrinterDetails = _configurationPropertyDAL.GetAllPrintersInProperty(PropertyID);
            return dsPrinterDetails;
        }


        #endregion

        #region GET CONFIGURATION HOST PROPERTY DETAILS

        /// <summary>
        /// Gets the configuration host property details.
        /// </summary>
        /// <returns></returns>
        public DataSet getConfigurationHostPropertyDetails()
        {
            DataSet dsHostProperty = new DataSet();
            dsHostProperty = _configurationPropertyDAL.getConfigurationHostPropertyDetails();
            return dsHostProperty;
        }

        #endregion

        #region UPDATE CONFIGURATION PROPERTY

        /// <summary>
        /// Updates the configuration property.
        /// </summary>
        /// <param name="PropertID"></param>
        /// <param name="PropertyName"></param>
        /// <param name="Description"></param>
        /// <param name="Region"></param>
        /// <param name="TierPoints"></param>
        /// <param name="Comps"></param>
        /// <param name="Points"></param>
        /// <param name="Freeplay"></param>
        /// <param name="Timezone"></param>
        /// <param name="TimezoneDiff"></param>
        /// <param name="SysType"></param>
        /// <param name="Active"></param>
        /// <param name="UpdatedDate"></param>
        /// <param name="UpdatedBy"></param>
        /// <param name="DayLightSavingEnabled"></param>
        /// <param name="CompOnDAP"></param>
        /// <param name="CompXchEnabled"></param>
        /// <param name="CompXchLevel"></param>
        /// <param name="CompXchContributeForeign"></param>
        /// <param name="ZipCode"></param>
        /// <param name="DiscMethod"></param>
        /// <param name="DiscComp"></param>
        /// <param name="PropCode"></param>
        /// <param name="CorpProp"></param>
        /// <param name="CorpPropMsg"></param>
        /// <param name="DiscCompByTier"></param>
        /// <param name="PBTPromoMethod"></param>
        /// <param name="includePromoPlayed"></param>
        /// <param name="isNonCasino"></param>
        /// <returns></returns>
        public bool updateConfigurationProperty(Int64 PropertID, string PropertyName, string Description, string Region, bool TierPoints, bool Comps,
                                                            bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType, string Active,
                                                            DateTime UpdatedDate, string UpdatedBy, Boolean? DayLightSavingEnabled,
                                                            Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                            String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                            Boolean? DiscCompByTier, Boolean? ChildProperty, Int64 ParentPropertyID, string OasisCasinoCode,
                                                            String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino)
        {
            bool ret = _configurationPropertyDAL.updateConfigurationProperty(PropertID, PropertyName, Description, Region, TierPoints, Comps, Points,
                                                                            Freeplay, Timezone, TimezoneDiff, SysType, Active, UpdatedDate, UpdatedBy,
                                                                            DayLightSavingEnabled, CompOnDAP, CompXchEnabled, CompXchLevel, CompXchContributeForeign,
                                                                            ZipCode, DiscMethod, DiscComp, PropCode, CorpProp, CorpPropMsg, DiscCompByTier, ChildProperty,
                                                                            ParentPropertyID, OasisCasinoCode, PBTPromoMethod, includePromoPlayed, isNonCasino);
            return ret;
        }

        #endregion

        #region INSERT CONFIGURATION PROPERTY

        /// <summary>
        /// Adds the configuration property.
        /// </summary>
        /// <param name="PropertID"></param>
        /// <param name="PropertyName"></param>
        /// <param name="Description"></param>
        /// <param name="Region"></param>
        /// <param name="TierPoints"></param>
        /// <param name="Comps"></param>
        /// <param name="Points"></param>
        /// <param name="Freeplay"></param>
        /// <param name="Timezone"></param>
        /// <param name="TimezoneDiff"></param>
        /// <param name="SysType"></param>
        /// <param name="Active"></param>
        /// <param name="CreatedDate"></param>
        /// <param name="CreatedBy"></param>
        /// <param name="DayLightSavingEnabled"></param>
        /// <param name="CompOnDAP"></param>
        /// <param name="CompXchEnabled"></param>
        /// <param name="CompXchLevel"></param>
        /// <param name="CompXchContributeForeign"></param>
        /// <param name="ZipCode"></param>
        /// <param name="DiscMethod"></param>
        /// <param name="DiscComp"></param>
        /// <param name="PropCode"></param>
        /// <param name="CorpProp"></param>
        /// <param name="CorpPropMsg"></param>
        /// <param name="DiscCompByTier"></param>
        /// <param name="ChildProperty"></param>
        /// <param name="ParentPropertyID"></param>
        /// <param name="OasisCasinoCode"></param>
        /// <param name="PBTPromoMethod"></param>
        /// <param name="includePromoPlayed"></param>
        /// <param name="isNonCasino"></param>
        /// <returns></returns>
        public int AddConfigurationProperty(Int64 PropertID, string PropertyName, string Description, string Region, bool TierPoints,
                                                   bool Comps, bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType,
                                                   string Active, DateTime CreatedDate, string CreatedBy, Boolean? DayLightSavingEnabled,
                                                   Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                   String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                   Boolean? DiscCompByTier, Boolean? ChildProperty, Int64 ParentPropertyID, string OasisCasinoCode,
                                                   String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino)
        {
            int ret = _configurationPropertyDAL.AddConfigurationProperty(PropertID, PropertyName, Description, Region, TierPoints, Comps, Points,
                                                                        Freeplay, Timezone, TimezoneDiff, SysType, Active, CreatedDate, CreatedBy,
                                                                        DayLightSavingEnabled, CompOnDAP, CompXchEnabled, CompXchLevel, CompXchContributeForeign,
                                                                        ZipCode, DiscMethod, DiscComp, PropCode, CorpProp, CorpPropMsg, DiscCompByTier, ChildProperty,
                                                                        ParentPropertyID, OasisCasinoCode, PBTPromoMethod, includePromoPlayed, isNonCasino);
            return ret;
        }

        public void UpdateExclusionPropertyGroup(long propertyID, bool active, string userName)
        {
            _configurationPropertyDAL.UpdateExclusionPropertyGroup(propertyID, active, userName);
        }
        /// <summary>
        /// Adds the configuration property.
        /// </summary>
        /// <param name="ParentPropertyID">The parent property identifier.</param>
        /// <param name="ChildPropertyID">The child property identifier.</param>
        /// <param name="PropertyName">Name of the property.</param>
        /// <param name="Description">The description.</param>
        /// <param name="Region">The region.</param>
        /// <param name="TierPoints">if set to <c>true</c> [tier points].</param>
        /// <param name="Comps">if set to <c>true</c> [comps].</param>
        /// <param name="Points">if set to <c>true</c> [points].</param>
        /// <param name="Freeplay">if set to <c>true</c> [freeplay].</param>
        /// <param name="Timezone">The timezone.</param>
        /// <param name="TimezoneDiff">The timezone difference.</param>
        /// <param name="SysType">Type of the system.</param>
        /// <param name="Active">The active.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="DayLightSavingEnabled">The day light saving enabled.</param>
        /// <param name="CompOnDAP">The comp on dap.</param>
        /// <param name="CompXchEnabled">The comp XCH enabled.</param>
        /// <param name="CompXchLevel">The comp XCH level.</param>
        /// <param name="CompXchContributeForeign">The comp XCH contribute foreign.</param>
        /// <param name="ZipCode">The zip code.</param>
        /// <param name="DiscMethod">The disc method.</param>
        /// <param name="DiscComp">The disc comp.</param>
        /// <param name="PropCode">The property code.</param>
        /// <param name="CorpProp">The corp property.</param>
        /// <param name="CorpPropMsg">The corp property MSG.</param>
        /// <param name="DiscCompByTier">The disc comp by tier.</param>
        /// <returns></returns>
        public int AddConfigurationChildProperty(Int64 ParentPropertyID, Int64 ChildPropertyID, string PropertyName, string Description, string Region, bool TierPoints,
                                                   bool Comps, bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType,
                                                   string Active, DateTime CreatedDate, string CreatedBy, Boolean? DayLightSavingEnabled,
                                                   Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                   String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                   Boolean? DiscCompByTier)
        {
            int ret = _configurationPropertyDAL.AddConfigurationChildProperty(ParentPropertyID, ChildPropertyID, PropertyName, Description, Region, TierPoints, Comps, Points,
                                                                        Freeplay, Timezone, TimezoneDiff, SysType, Active, CreatedDate, CreatedBy,
                                                                        DayLightSavingEnabled, CompOnDAP, CompXchEnabled, CompXchLevel, CompXchContributeForeign,
                                                                        ZipCode, DiscMethod, DiscComp, PropCode, CorpProp, CorpPropMsg, DiscCompByTier);
            return ret;
        }

        #endregion

        #region UPDATE CONFIGURATION PROPERTY DETAIL

        /// <summary>
        /// Updates the configuration property detail.
        /// </summary>
        /// <param name="PropertID">The propert identifier.</param>
        /// <param name="HostConnectID">The host connect identifier.</param>
        /// <param name="HostID">The host identifier.</param>
        /// <param name="HostEndPoint">The host end point.</param>
        /// <param name="HostDescription">The host description.</param>
        /// <param name="HostDirection">The host direction.</param>
        /// <param name="HostPollEnabled">if set to <c>true</c> [host poll enabled].</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public bool UpdateConfigurationPropertyDetail(Int64 PropertID, Int64 HostConnectID, Int64 HostID, string HostEndPoint, string HostDescription, string HostDirection, bool HostPollEnabled, string UpdatedBy)
        {
            bool ret = _configurationPropertyDAL.updateConfigurationPropertyDetail(PropertID, HostConnectID, HostID, HostEndPoint, HostDescription, HostDirection, HostPollEnabled, UpdatedBy);
            return ret;
        }

        #endregion

        #region INSERT CONFIGURATION PROPERTY DETAIL

        /// <summary>
        /// Adds the configuration property detail.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="HostID">The host identifier.</param>
        /// <param name="HostEndPoint">The host end point.</param>
        /// <param name="HostDescription">The host description.</param>
        /// <param name="HostDirection">The host direction.</param>
        /// <param name="HostPollEnabled">if set to <c>true</c> [host poll enabled].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public int AddConfigurationPropertyDetail(Int64 PropertyID, Int64 HostID, string HostEndPoint, string HostDescription, string HostDirection, bool HostPollEnabled, string CreatedBy)
        {
            int ret = _configurationPropertyDAL.AddConfigurationPropertyDetail(PropertyID, HostID, HostEndPoint, HostDescription, HostDirection, HostPollEnabled, CreatedBy);
            return ret;
        }

        #endregion

        #region GET REGIONS

        /// <summary>
        /// Gets the regions.
        /// </summary>
        /// <returns></returns>
        public DataSet getRegions()
        {
            return _configurationPropertyDAL.getRegions();
        }

        #endregion

        #region GET HOST

        /// <summary>
        /// Gets the host.
        /// </summary>
        /// <returns></returns>
        public DataSet getHost()
        {
            return _configurationPropertyDAL.getHost();
        }
        /// <summary>
        /// Gets the universe host.
        /// </summary>
        /// <returns></returns>
        public DataSet getUniverseHost()
        {
            return _configurationPropertyDAL.getUniverseHost();
        }

        #endregion

        #region GET TimeZone

        /// <summary>
        /// Gets the regions.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTimeZones()
        {
            return _configurationPropertyDAL.GetTimeZones();
        }

        #endregion

        #region DELETE PROPERTY

        /// <summary>
        /// Deletes the property.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public bool deleteProperty(Int64 PropertyID)
        {
            return _configurationPropertyDAL.deleteProperty(PropertyID);
        }

        #endregion
    }
}
