using System;
using System.Data;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IConfigurationPropertyDAL
    {
        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        DataSet getConfigurationPropertyDetails(long propertyID);

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        DataSet getConfigurationChildPropertyByParentIdDetails(long parentPropertyId);

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        DataSet getConfigurationProperty(string strPropertyList, bool blGlobalPrivilagr);

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        DataSet getConfigurationPropertyWithCasinoCode(string strPropertyList, bool blGlobalPrivilagr);

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        DataSet getConfigurationPropertyWithCasinoCode(long propertyId);

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <returns></returns>
        DataSet getConfigurationPropertyDetails(string strPropertyList);
        /// <summary>
        /// Gets all printers in property.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        DataSet GetAllPrintersInProperty(long PropertyID);
        /// <summary>
        /// Gets the configuration host property details.
        /// </summary>
        /// <returns></returns>
        DataSet getConfigurationHostPropertyDetails();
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
        bool updateConfigurationProperty(Int64 PropertID, string PropertyName, string Description, string Region, bool TierPoints, bool Comps,
                                                            bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType, string Active,
                                                            DateTime UpdatedDate, string UpdatedBy, Boolean? DayLightSavingEnabled,
                                                            Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                            String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                            Boolean? DiscCompByTier, Boolean? ChildProperty, Int64 ParentPropertyID, string OasisCasinoCode,
                                                            String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino);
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
        int AddConfigurationProperty(Int64 PropertID, string PropertyName, string Description, string Region, bool TierPoints,
                                                   bool Comps, bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType,
                                                   string Active, DateTime CreatedDate, string CreatedBy, Boolean? DayLightSavingEnabled,
                                                   Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                   String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                   Boolean? DiscCompByTier, Boolean? ChildProperty, Int64 ParentPropertyID, string OasisCasinoCode,
                                                   String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino);

        void UpdateExclusionPropertyGroup(long propertyID, bool active, string userName);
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
        int AddConfigurationChildProperty(Int64 ParentPropertyID, Int64 ChildPropertyID, string PropertyName, string Description, string Region, bool TierPoints,
                                                   bool Comps, bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType,
                                                   string Active, DateTime CreatedDate, string CreatedBy, Boolean? DayLightSavingEnabled,
                                                   Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                   String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                   Boolean? DiscCompByTier);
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
        bool updateConfigurationPropertyDetail(Int64 PropertID, Int64 HostConnectID, Int64 HostID, string HostEndPoint, string HostDescription, string HostDirection, bool HostPollEnabled, string UpdatedBy);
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
        int AddConfigurationPropertyDetail(Int64 PropertyID, Int64 HostID, string HostEndPoint, string HostDescription, string HostDirection, bool HostPollEnabled, string CreatedBy);
        /// <summary>
        /// Gets the regions.
        /// </summary>
        /// <returns></returns>
        DataSet getRegions();
        /// <summary>
        /// Gets the universe host.
        /// </summary>
        /// <returns></returns>
        DataSet getUniverseHost();
        /// <summary>
        /// Gets the host.
        /// </summary>
        /// <returns></returns>
        DataSet getHost();

        DataSet GetTimeZones();


        /// <summary>
        /// Deletes the property.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        bool deleteProperty(Int64 PropertyID);

        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        DataSet GetProperty(string propertyList, bool global);
    }
}
