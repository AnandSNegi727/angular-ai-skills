using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Web.Configuration;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IConfigurationPropertyDAL" />
    class ConfigurationPropertyDAL : IConfigurationPropertyDAL
    {
        string LoyaltyDBConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

        private const int DuplicatePropertyNameErrorCode = 90067;

        #region New Get/Ins/Upd/Del
        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet getConfigurationPropertyDetails(long propertyID)
        {
            DataSet dsPropertyConfigDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");
            db.AddInParameter(dbCommand, "PropertyID", DbType.Int64, propertyID);
            try
            {
                dsPropertyConfigDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getConfigurationPropertyDetails", "ConfigurationPropertyDAL", ex.Message);
            }

            return dsPropertyConfigDetails;
        }

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet getConfigurationChildPropertyByParentIdDetails(long parentPropertyId)
        {
            DataSet dsPropertyConfigDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyChildProperty_sel");
            db.AddInParameter(dbCommand, "@ParentPropertyID", DbType.Int64, parentPropertyId);

            try
            {
                dsPropertyConfigDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getConfigurationPropertyDetails", "ConfigurationPropertyDAL", ex.Message);
            }

            return dsPropertyConfigDetails;
        }

        #endregion

        #region GET CONFIGURATION PROPERTY

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        public DataSet getConfigurationProperty(string strPropertyList, bool blGlobalPrivilagr)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            if (blGlobalPrivilagr)
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetAll");
                db.AddInParameter(dbCommand, "propertyid", DbType.Int64, null);
                db.AddInParameter(dbCommand, "propertyname", DbType.String, null);
                db.AddInParameter(dbCommand, "createddate", DbType.DateTime, null);
                db.AddInParameter(dbCommand, "updateddate", DbType.DateTime, null);
                try
                {
                    dsProperty = db.ExecuteDataSet(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
                }
            }
            else
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
                db.AddInParameter(dbCommand, "PropertyList", DbType.String, strPropertyList);
                db.AddInParameter(dbCommand, "Global", DbType.Boolean, blGlobalPrivilagr);
                try
                {
                    dsProperty = db.ExecuteDataSet(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
                }
            }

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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            if (blGlobalPrivilagr)
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_sel");
                db.AddInParameter(dbCommand, "propertyid", DbType.Int64, null);
                db.AddInParameter(dbCommand, "propertyname", DbType.String, null);
                db.AddInParameter(dbCommand, "createddate", DbType.DateTime, null);
                db.AddInParameter(dbCommand, "updateddate", DbType.DateTime, null);
                try
                {
                    dsProperty = db.ExecuteDataSet(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
                }
            }
            else
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_sel");
                db.AddInParameter(dbCommand, "PropertyList", DbType.String, strPropertyList);
                db.AddInParameter(dbCommand, "Global", DbType.Boolean, blGlobalPrivilagr);
                try
                {
                    dsProperty = db.ExecuteDataSet(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
                }
            }

            return dsProperty;
        }

        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        public DataSet getConfigurationPropertyWithCasinoCode(long PropertyId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_sel");
            db.AddInParameter(dbCommand, "propertyid", DbType.Int64, PropertyId);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
            }

            return dsProperty;
        }

        /// Gets the property.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        public DataSet GetProperty(string propertyList, bool global)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
            db.AddInParameter(dbCommand, "PropertyList", DbType.String, propertyList);
            db.AddInParameter(dbCommand, "Global", DbType.Boolean, global);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigPropDetail_GetByPropIdList");
            db.AddInParameter(dbCommand, "PropertyList", DbType.String, strPropertyList);
            try
            {
                dsPropertyConfigDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getConfigurationPropertyDetails", "ConfigurationPropertyDAL", ex.Message);
            }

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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_PrinterDetail_GetAll");
            db.AddInParameter(dbCommand, "PropertyID", DbType.Int64, PropertyID);
            try
            {
                dsPrinterDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllPrintersInProperty", "ConfigurationPropertyDAL", ex.Message);
            }

            return dsPrinterDetails;
        }


        #endregion

        #region GET CONFIGURATION HOST PROPERTY DETAILS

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
                                                            String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino, out string errorMessage)
        {
            bool ret = true;
            errorMessage = string.Empty;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_UpdateByCode");
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertID);
                    db.AddInParameter(dbCommand, "@PropertyName", DbType.String, PropertyName);
                    db.AddInParameter(dbCommand, "@PropertyDesc", DbType.String, Description);
                    if (Active != "")
                    {
                        if (Active == "Active")
                        {
                            db.AddInParameter(dbCommand, "@Active", DbType.String, "True");
                        }
                        else if (Active == "Inactive")
                        {
                            db.AddInParameter(dbCommand, "@Active", DbType.String, "False");
                        }
                        else
                        {
                            db.AddInParameter(dbCommand, "@Active", DbType.String, Active);
                        }
                    }

                    db.AddInParameter(dbCommand, "@Region", DbType.String, Region);
                    db.AddInParameter(dbCommand, "@CalcTierPoints", DbType.Boolean, TierPoints);
                    db.AddInParameter(dbCommand, "@CalcComps", DbType.Boolean, Comps);
                    db.AddInParameter(dbCommand, "@CalcPoints", DbType.Boolean, Points);
                    db.AddInParameter(dbCommand, "@IncludeFreePlay", DbType.Boolean, Freeplay);
                    db.AddInParameter(dbCommand, "@TimeZone", DbType.String, Timezone);
                    db.AddInParameter(dbCommand, "@CorpProp", DbType.String, CorpProp);
                    db.AddInParameter(dbCommand, "@CorpPropMsg", DbType.String, CorpPropMsg);
                    db.AddInParameter(dbCommand, "@TimeZoneDiff", DbType.String, TimezoneDiff);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);

                    db.AddInParameter(dbCommand, "@DayLightSavingEnabled", DbType.Boolean, DayLightSavingEnabled);
                    db.AddInParameter(dbCommand, "@CompOnDAP", DbType.Boolean, CompOnDAP);
                    db.AddInParameter(dbCommand, "@CompXchEnabled", DbType.Boolean, CompXchEnabled);
                    db.AddInParameter(dbCommand, "@CompXchLevel", DbType.String, CompXchLevel);
                    db.AddInParameter(dbCommand, "@CompXchContributeForeign", DbType.Boolean, CompXchContributeForeign);
                    db.AddInParameter(dbCommand, "@ZipCode", DbType.String, ZipCode);
                    db.AddInParameter(dbCommand, "@DiscMethod", DbType.String, DiscMethod);
                    db.AddInParameter(dbCommand, "@DiscComp", DbType.Boolean, DiscComp);
                    db.AddInParameter(dbCommand, "@PropCode", DbType.String, PropCode);
                    db.AddInParameter(dbCommand, "@DiscCompByTier", DbType.Boolean, DiscCompByTier);
                    db.AddInParameter(dbCommand, "@PBTPromoMethod", DbType.String, PBTPromoMethod);
                    db.AddInParameter(dbCommand, "@IsPromoPlayedMGMD", DbType.Boolean, includePromoPlayed);
                    if (ParentPropertyID != -1 && ChildProperty.Value)
                    {
                        db.AddInParameter(dbCommand, "@ChildProperty", DbType.Boolean, ChildProperty);
                        db.AddInParameter(dbCommand, "@ParentPropertyID", DbType.Int64, ParentPropertyID);
                    }

                    Regex r = new Regex("^[a-zA-Z0-9]*$");
                    if (r.IsMatch(OasisCasinoCode) && !string.IsNullOrEmpty(OasisCasinoCode))
                    {
                        db.AddInParameter(dbCommand, "@OasisCasinoCode", DbType.String, OasisCasinoCode);
                    }
                    db.AddInParameter(dbCommand, "@IsNonCasino", DbType.Boolean, isNonCasino);
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (SqlException ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                if (ex.Number.Equals(DuplicatePropertyNameErrorCode))
                {
                    errorMessage = ex.Message;
                }                
                ret = false;
            }
            catch (Exception ex)
            {
                ret = false;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ret;
        }

        #endregion

        #region ADD CONFIGURATION PROPERTY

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
        /// <param name="PBTPromoMethod"></param>
        /// <param name="includePromoPlayed"></param>
        /// <param name="isNonCasino"></param>
        /// <returns></returns>
        public bool AddConfigurationProperty(Int64 PropertID, string PropertyName, string Description, string Region, bool TierPoints,
                                                   bool Comps, bool Points, bool Freeplay, string Timezone, string TimezoneDiff, string SysType,
                                                   string Active, DateTime CreatedDate, string CreatedBy, Boolean? DayLightSavingEnabled,
                                                   Boolean? CompOnDAP, Boolean? CompXchEnabled, String CompXchLevel, Boolean? CompXchContributeForeign,
                                                   String ZipCode, String DiscMethod, Boolean? DiscComp, String PropCode, string CorpProp, string CorpPropMsg,
                                                   Boolean? DiscCompByTier, Boolean? ChildProperty, Int64 ParentPropertyID, string OasisCasinoCode,
                                                   String PBTPromoMethod, bool includePromoPlayed, bool? isNonCasino, out string errorMessage)
        {
            bool ret = true;            
            errorMessage = string.Empty;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_InsertByCode");
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertID);
                    db.AddInParameter(dbCommand, "@PropertyName", DbType.String, PropertyName);
                    db.AddInParameter(dbCommand, "@PropertyDesc", DbType.String, Description);
                    db.AddInParameter(dbCommand, "@Active", DbType.String, Active);
                    db.AddInParameter(dbCommand, "@Region", DbType.String, Region);
                    db.AddInParameter(dbCommand, "@CalcTierPoints", DbType.Boolean, TierPoints);
                    db.AddInParameter(dbCommand, "@CalcComps", DbType.Boolean, Comps);
                    db.AddInParameter(dbCommand, "@CalcPoints", DbType.Boolean, Points);
                    db.AddInParameter(dbCommand, "@IncludeFreePlay", DbType.Boolean, Freeplay);
                    db.AddInParameter(dbCommand, "@TimeZone", DbType.String, Timezone);
                    db.AddInParameter(dbCommand, "@CorpProp", DbType.String, CorpProp);
                    db.AddInParameter(dbCommand, "@CorpPropMsg", DbType.String, CorpPropMsg);
                    db.AddInParameter(dbCommand, "@TimeZoneDiff", DbType.String, TimezoneDiff);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);

                    db.AddInParameter(dbCommand, "@DayLightSavingEnabled", DbType.Boolean, DayLightSavingEnabled);
                    db.AddInParameter(dbCommand, "@CompOnDAP", DbType.Boolean, CompOnDAP);
                    db.AddInParameter(dbCommand, "@CompXchEnabled", DbType.Boolean, CompXchEnabled);
                    db.AddInParameter(dbCommand, "@CompXchLevel", DbType.String, CompXchLevel);
                    db.AddInParameter(dbCommand, "@CompXchContributeForeign", DbType.Boolean, CompXchContributeForeign);
                    db.AddInParameter(dbCommand, "@ZipCode", DbType.String, ZipCode);
                    db.AddInParameter(dbCommand, "@DiscMethod", DbType.String, DiscMethod);
                    db.AddInParameter(dbCommand, "@DiscComp", DbType.Boolean, DiscComp);
                    db.AddInParameter(dbCommand, "@PropCode", DbType.String, PropCode);
                    db.AddInParameter(dbCommand, "@DiscCompByTier", DbType.Boolean, DiscCompByTier);

                    if (ParentPropertyID != -1 && ChildProperty.Value)
                    {
                        db.AddInParameter(dbCommand, "@ParentPropertyID", DbType.Int64, ParentPropertyID);
                        db.AddInParameter(dbCommand, "@ChildProperty", DbType.Boolean, ChildProperty);
                    }

                    Regex r = new Regex("^[a-zA-Z0-9]*$");
                    if (r.IsMatch(OasisCasinoCode) && !string.IsNullOrEmpty(OasisCasinoCode))
                    {
                        db.AddInParameter(dbCommand, "@OasisCasinoCode", DbType.String, OasisCasinoCode);
                    }

                    db.AddInParameter(dbCommand, "@PBTPromoMethod", DbType.String, PBTPromoMethod);
                    db.AddInParameter(dbCommand, "@IsPromoPlayedMGMD", DbType.Boolean, includePromoPlayed);
                    db.AddInParameter(dbCommand, "@IsNonCasino", DbType.Boolean, isNonCasino);

                    db.ExecuteScalar(dbCommand);                   
                    scope.Complete();
                }
            }
            catch (SqlException ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                if (ex.Number.Equals(DuplicatePropertyNameErrorCode))
                {
                    errorMessage = ex.Message;
                }
                ret = false;
            }
            catch (Exception ex)
            {
                ret = false;
                errorMessage = ex.Message;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ret;
        }

        public void UpdateExclusionPropertyGroup(long propertyID, bool active, string userName)
        {
           
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_StatusCodePropertyGroup_Upd");
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
                    db.AddInParameter(dbCommand, "@User", DbType.String, userName);
                    db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }

            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateExclusionPropertyGroup", "ConfigurationPropertyDAL", ex.Message);
            } 
           
        }

        /// <summary>
        /// Adds the configuration property.
        /// </summary>
        /// <param name="PropertID">The propert identifier.</param>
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
            bool ret = false;
            int res = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyChildProperty_sel");
                db.AddInParameter(dbCommand, "@ParentPropertyID", DbType.Int64, ParentPropertyID);
                db.AddInParameter(dbCommand, "@ChildPropertyID", DbType.Int64, ChildPropertyID);
                db.AddInParameter(dbCommand, "@PropertyName", DbType.String, PropertyName);
                db.AddInParameter(dbCommand, "@PropertyDesc", DbType.String, Description);
                db.AddInParameter(dbCommand, "@Active", DbType.String, Active);
                db.AddInParameter(dbCommand, "@Region", DbType.String, Region);
                db.AddInParameter(dbCommand, "@CalcTierPoints", DbType.Boolean, TierPoints);
                db.AddInParameter(dbCommand, "@CalcComps", DbType.Boolean, Comps);
                db.AddInParameter(dbCommand, "@CalcPoints", DbType.Boolean, Points);
                db.AddInParameter(dbCommand, "@IncludeFreePlay", DbType.Boolean, Freeplay);
                db.AddInParameter(dbCommand, "@TimeZone", DbType.String, Timezone);
                db.AddInParameter(dbCommand, "@CorpProp", DbType.String, CorpProp);
                db.AddInParameter(dbCommand, "@CorpPropMsg", DbType.String, CorpPropMsg);
                db.AddInParameter(dbCommand, "@TimeZoneDiff", DbType.String, TimezoneDiff);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);

                db.AddInParameter(dbCommand, "@DayLightSavingEnabled", DbType.Boolean, DayLightSavingEnabled);
                db.AddInParameter(dbCommand, "@CompOnDAP", DbType.Boolean, CompOnDAP);
                db.AddInParameter(dbCommand, "@CompXchEnabled", DbType.Boolean, CompXchEnabled);
                db.AddInParameter(dbCommand, "@CompXchLevel", DbType.String, CompXchLevel);
                db.AddInParameter(dbCommand, "@CompXchContributeForeign", DbType.Boolean, CompXchContributeForeign);
                db.AddInParameter(dbCommand, "@ZipCode", DbType.String, ZipCode);
                db.AddInParameter(dbCommand, "@DiscMethod", DbType.String, DiscMethod);
                db.AddInParameter(dbCommand, "@DiscComp", DbType.Boolean, DiscComp);
                db.AddInParameter(dbCommand, "@PropCode", DbType.String, PropCode);
                db.AddInParameter(dbCommand, "@DiscCompByTier", DbType.Boolean, DiscCompByTier);


                using (TransactionScope scope = new TransactionScope())
                {
                    res = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                    ret = res > 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
            }
            return res;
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
        public bool updateConfigurationPropertyDetail(Int64 PropertID, Int64 HostConnectID, Int64 HostID, string HostEndPoint, string HostDescription, string HostDirection, bool HostPollEnabled, string UpdatedBy)
        {
            bool ret = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_HostConnect_UpdateByCode");
                db.AddInParameter(dbCommand, "@HostConnectID", DbType.Int64, HostConnectID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertID);
                db.AddInParameter(dbCommand, "@HostEndPoint", DbType.String, HostEndPoint);
                db.AddInParameter(dbCommand, "@HostDescription", DbType.String, HostDescription);
                db.AddInParameter(dbCommand, "@HostDirection", DbType.String, HostDirection);
                db.AddInParameter(dbCommand, "@HostPollEnabled", DbType.Boolean, HostPollEnabled);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);

                int res = db.ExecuteNonQuery(dbCommand);
                ret = res > 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("updateConfigurationPropertyDetail", "ConfigurationPropertyDAL", ex.Message);
            }
            return ret;
        }

        #endregion

        #region ADD CONFIGURATION PROPERTY DETAIL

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
            bool ret = false;
            int res = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_HostConnect_InsertByCode");
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@HostEndPoint", DbType.String, HostEndPoint);
                db.AddInParameter(dbCommand, "@HostDescription", DbType.String, HostDescription);
                db.AddInParameter(dbCommand, "@HostDirection", DbType.String, HostDirection);
                db.AddInParameter(dbCommand, "@HostPollEnabled", DbType.Boolean, HostPollEnabled);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);

                res = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                ret = res > 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddConfigurationPropertyDetail", "ConfigurationPropertyDAL", ex.Message);
            }
            return res;
        }

        #endregion

        #region GET REGIONS

        /// <summary>
        /// Gets the regions.
        /// </summary>
        /// <returns></returns>
        public DataSet getRegions()
        {
            DataSet dsRegion = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Region_Get");
            try
            {
                dsRegion = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getRegions", "ConfigurationPropertyDAL", ex.Message);
            }
            return dsRegion;
        }

        #endregion

        #region GET HOST

        /// <summary>
        /// Gets the universe host.
        /// </summary>
        /// <returns></returns>
        public DataSet getUniverseHost()
        {
            DataSet dsHost = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Host_GetAll");
            db.AddInParameter(dbCommand, "@IsUniverse", DbType.Boolean, true);
            try
            {
                dsHost = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getUniverseHost", "ConfigurationPropertyDAL", ex.Message);
            }
            return dsHost;
        }

        /// <summary>
        /// Gets the host.
        /// </summary>
        /// <returns></returns>
        public DataSet getHost()
        {
            DataSet dsHost = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Host_Get");
            try
            {
                dsHost = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getHost", "ConfigurationPropertyDAL", ex.Message);
            }
            return dsHost;
        }

        #endregion

        #region GET TimeZones

        public DataSet GetTimeZones()
        {
            DataSet dsTimeZone = new DataSet();
            using (SqlConnection connection = new SqlConnection(LoyaltyDBConnectionString))
            {
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }                
                using (SqlCommand cmd = new SqlCommand("dbo.usp_UCXTimezones_sel", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(dsTimeZone);
                }
            }
            return dsTimeZone;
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
            bool ret = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Delete");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            try
            {
                int rs = db.ExecuteNonQuery(dbCommand);
                ret = rs > 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("deleteProperty", "ConfigurationPropertyDAL", ex.Message);
            }
            return ret;
        }

        #endregion
    }
}