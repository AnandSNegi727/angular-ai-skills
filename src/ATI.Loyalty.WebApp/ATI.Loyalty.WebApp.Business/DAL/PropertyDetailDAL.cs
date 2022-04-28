using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Business;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    public class PropertyDetailDAL: IPropertyDetailDAL
    {
        #region Get PropertyInfo
        /// <summary>
        /// Gets the configuration property details information.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigPropertyDetailsInfo()
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_GetAll_WithPopertyDetails");
                db.AddInParameter(dbCommand, "@ConfigID", DbType.String);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigPropertyDetailsInfo", "PropertyDetailDAL", ex.Message);
            }

            return dsConfig;

        }
        #endregion

        #region Get Config ID
        /// <summary>
        /// Gets the property identifier.
        /// </summary>
        /// <returns></returns>
        public DataSet GetPropertyID()
        {
            DataSet dsConfigID = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_GetParentPropertyID");
                dsConfigID = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyID", "PropertyDetailDAL", ex.Message);
            }
            return dsConfigID;

        }

        #endregion

        #region Insert Property Detail
        /// <summary>
        /// Inserts the property details.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void InsertPropertyDetails(long configID, long propertyID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string createdBy, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigPropDetail_Ins");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, activeFlag);

            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            if (string.IsNullOrEmpty(configValue3) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue3", DbType.String, configValue3);
            }
            if (string.IsNullOrEmpty(configValue4) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue4", DbType.String, configValue4);
            }

            if (string.IsNullOrEmpty(configValue5) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue5", DbType.String, configValue5);
            }
            if (string.IsNullOrEmpty(configValue6) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue6", DbType.String, configValue6);
            }
            if (string.IsNullOrEmpty(createdBy) == false)
            {
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);
            }

            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPropertyDetails", "PropertyDetailDAL", ex.Message);
            }


        }
        #endregion

        #region Upadate Property Detail
        /// <summary>
        /// Updates the property detail.
        /// </summary>
        /// <param name="configPropertyID">The configuration property identifier.</param>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void UpdatePropertyDetail(long configPropertyID, long configID, long PropertyId, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigPropDetail_Upd");
            db.AddInParameter(dbCommand, "@ConfigPropDetailID", DbType.Int32, configPropertyID);
            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int32, configID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int32, PropertyId);
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, activeFlag);

            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            if (string.IsNullOrEmpty(configValue3) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue3", DbType.String, configValue3);
            }
            if (string.IsNullOrEmpty(configValue4) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue4", DbType.String, configValue4);
            }

            if (string.IsNullOrEmpty(configValue5) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue5", DbType.String, configValue5);
            }
            if (string.IsNullOrEmpty(configValue6) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue6", DbType.String, configValue6);
            }
            //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, updatedDate);

            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePropertyDetail", "PropertyDetailDAL", ex.Message);
            }


        }
        #endregion

        #region Delete Property Detail
        /// <summary>
        /// Deletes the property details.
        /// </summary>
        /// <param name="PropertyDetailId">The property detail identifier.</param>
        /// <returns></returns>
        public bool DeletePropertyDetails(long PropertyDetailId)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigPropDetail_Del");
            db.AddInParameter(dbCommand, "@ConfigPropDetailID", DbType.Int32, PropertyDetailId);
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeletePropertyDetails", "PropertyDetailDAL", ex.Message);
            }

            return (ret > 0);
        }
        #endregion


        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");
            if (lnPropId != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, lnPropId);
            }

            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyByPropID", "PropertyDetailDAL", ex.Message);
            }

            return dsProperty;

        }
    }
}
