using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace BUSINESS.DAL
{
    class ExclusionPlanDAL
    {

        #region Add/Edit Dap Plan
        public static DataSet GetTimePeriod(long? TimePeriodID = null, string TimePeriod = null, string TimePeriodName = null, string TimePeriodDesc = null, bool? Active = null, DateTime? CreatedDate = null, string CreatedBy = null, DateTime? UpdatedDate = null, string UpdatedBy = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TimePeriod_Get");
            
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTimePeriod", "ExclusionPlanDAL", ex.Message);
            }
            return ds;
        }


        public static DataSet GetConfigurationProperty()
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetAll");
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive"); 
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigurationProperty", "ExclusionPlanDAL", ex.Message);
            }
            return dsProperty;
        }

        public static DataSet GetStatusCodeByProperty(long propertyId)
        {
            DataSet dsCode = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_StatusCode_GetByPropertyID");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);

            try
            {
                dsCode = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetStatusCodeByProperty", "ExclusionPlanDAL", ex.Message);
            }
            return dsCode;
        }
        public static long AddUpdateExclusionPlan(ExclusionPlan objExclusionEntity)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExclusionPlan_InsUpd");
            if (objExclusionEntity.ExclusionPlanId != null)
                db.AddInParameter(dbCommand, "@ExclusionPlanID", DbType.Int64, objExclusionEntity.ExclusionPlanId);
            db.AddInParameter(dbCommand, "@ExclusionPlanName", DbType.String, objExclusionEntity.ExclusionPlanName);
            db.AddInParameter(dbCommand, "@TimeperiodID", DbType.Int64, objExclusionEntity.Timeframe);
            db.AddInParameter(dbCommand, "@TimePeriodValue", DbType.Int32, objExclusionEntity.Value);
            if (objExclusionEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objExclusionEntity.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objExclusionEntity.CreatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objExclusionEntity.UpdatedBy);
            db.AddInParameter(dbCommand, "@CreatedPropertyID", DbType.Int64, objExclusionEntity.CreatedPropertyID);
            try
            {
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddUpdateExclusionPlan", "ExclusionPlanDAL", ex.Message);
            }

            return iret;
        }

        public static long AddUpdateExclusionProperty(long ExclusionPlanID, long PropertyId, long StatusCode, long dapID, bool isSave, string EncryptedPropertyKey = null, string EncryptedExclusionPlanID = null)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExclusionPlanProp_InsUpdDel");
            db.AddInParameter(dbCommand, "@ExclusionPlanID", DbType.Int64, ExclusionPlanID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyId);
            db.AddInParameter(dbCommand, "@StatusCodeId", DbType.Int64, StatusCode);
            db.AddInParameter(dbCommand, "@DapID", DbType.Int64, dapID);
            db.AddInParameter(dbCommand, "@isSave", DbType.Boolean, isSave);
            db.AddInParameter(dbCommand, "@EncryptedPropertyKey", DbType.AnsiString, EncryptedPropertyKey);
            db.AddInParameter(dbCommand, "@EncryptedExclusionPlanID", DbType.AnsiString, EncryptedExclusionPlanID);
            try
            {
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddUpdateExclusionProperty", "ExclusionPlanDAL", ex.Message);
            }

            return iret;
        }
        #endregion

        #region Dap Plan Details
        public static List<ExclusionPlan> GetExclusionPlanDetails(bool? Active)
        {
            List<ExclusionPlan> lstExclusionPlan = new List<ExclusionPlan>();
            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ExclusionPlan_Get");
                if (Active != null)
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        ExclusionPlan objExclusionPlan = new ExclusionPlan();
                        objExclusionPlan.ExclusionPlanId = DataParser.GetSafeLong(dataReader, "ID", 0);
                        objExclusionPlan.ExclusionPlanName = DataParser.GetSafeString(dataReader, "ExclusionPlanName", string.Empty);
                        objExclusionPlan.Property = DataParser.GetSafeString(dataReader, "Property", string.Empty);
                        objExclusionPlan.Expiration = DataParser.GetSafeString(dataReader, "Expiration", string.Empty);
                        objExclusionPlan.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        objExclusionPlan.SortOrder = DataParser.GetSafeInt(dataReader, "SortOrder", 0);
                        lstExclusionPlan.Add(objExclusionPlan);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDAPPlanDetails", "ExclusionPlanDAL", ex.Message);
            }
            return lstExclusionPlan;
        }

        public static DataSet GetPropertyDetails(long exclusionPlanId)
        {
            DataSet dsPropertyDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ExclusionPlan_GetByID");
            db.AddInParameter(dbCommand, "@exclusionPlanID", DbType.Int64, exclusionPlanId);
            try
            {
                dsPropertyDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyDetails", "ExclusionPlanDAL", ex.Message);
            }
            return dsPropertyDetails;
        }

        /// <summary>
        /// Deletes the exclusion plan.
        /// </summary>
        /// <param name="ExclusionPlanID">The exclusion plan identifier.</param>
        /// <returns></returns>
        public static long DeleteExclusionPlan(long ExclusionPlanID)
        {
            long affectedRows = 0;
             try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ExclusionPlan_Delete");
                db.AddInParameter(dbCommand, "@ExclusionPlanID", DbType.Int64, ExclusionPlanID);

                affectedRows = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteExclusionPlan", "ExclusionPlanDAL", ex.Message);
            }
            return affectedRows;
        }

        /// <summary>
        /// Determines whether [is patrons assigned in exclusion plan] [the specified decrypt exclusion plan identifier].
        /// </summary>
        /// <param name="DecryptExclusionPlanID">The decrypt exclusion plan identifier.</param>
        /// <returns></returns>
        public static long IsPatronsAssignedInExclusionPlan(string DecryptExclusionPlanID)
        {
            long iret = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_IsPatronsAssignedInExclusionPlan");
                db.AddInParameter(dbCommand, "@DecryptExclusionPlanID", DbType.String, DecryptExclusionPlanID);

                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsPatronsAssignedInExclusionPlan", "ExclusionPlanDAL", ex.Message);
            }
            return iret;
        }

        public static void DeleteExclusionProperty(long ExclusionPlanID, long PropertyId)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ExclusionPlanPropXRef_Delete");
                db.AddInParameter(dbCommand, "@ExclusionPlanID", DbType.Int64, ExclusionPlanID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyId);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteExclusionProperty", "ExclusionPlanDAL", ex.Message);
            }
        }

        public static bool UpdateExclusionSortOrder(long moveTo, long moveFrom, bool moveUp)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_ExclusionPlanSortOrder");
                db.AddInParameter(dbCommand, "@MoveFrom", DbType.Int64, moveFrom);
                db.AddInParameter(dbCommand, "@MoveTo", DbType.Int64, moveTo);
                db.AddInParameter(dbCommand, "@MoveUp", DbType.Boolean, moveUp);

                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateExclusionSortOrder", "ExclusionPlanDAL", ex.Message);
                return false;
            }

            return true;
        }

        #endregion
    }
}