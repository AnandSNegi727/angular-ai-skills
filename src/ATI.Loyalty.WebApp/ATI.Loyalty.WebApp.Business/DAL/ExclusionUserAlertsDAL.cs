using System;
using System.Collections.Generic;
using System.Data.Common;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;

namespace BUSINESS.DAL
{
    public class ExclusionUserAlertsDAL
    {

        /// <summary>
        ///Get Exclusion User Alerts
        /// </summary>
        /// <param name="objEntity"></param>
        /// <param name="loadExclusionUserAlerts"></param>
        /// <returns></returns>
        public static List<ExclusionUserAlertsEntity> GetExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            var objReturn = new List<ExclusionUserAlertsEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_UserExclusionAlerts_Get]");
            if (objEntity.UserExclusionAlertsID > 0)
                db.AddInParameter(dbCommand, "@UserExclusionAlertsID", DbType.Int64, objEntity.UserExclusionAlertsID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new ExclusionUserAlertsEntity();
                        result.UserExclusionAlertsID = DataParser.GetSafeLong(dataReader, "UserExclusionAlertsID", 0);
                        result.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        result.EmailAddress = DataParser.GetSafeString(dataReader, "Email", string.Empty);
                        result.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        result.ExclusionPlansIds = DataParser.GetSafeString(dataReader, "ExclusionPlanIDs", string.Empty);
                        result.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        result.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        result.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now);

                        if (!string.IsNullOrEmpty(result.ExclusionPlansIds))
                        {
                            result.ExclusionPlansList = new List<ExclusionPlanList>(GetAssociatedExclusionPlan(result.UserExclusionAlertsID));//todo
                        }
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExclusionUserAlerts", "ExclusionUserAlertsDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Insert Exclusion User Alerts
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long InsertExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_UserExclusionAlerts_InsUpd]");
            db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, objEntity.Name);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.AnsiString, objEntity.EmailAddress);
            db.AddInParameter(dbCommand, "@ExclusionPlanIDs", DbType.AnsiString, objEntity.ExclusionPlansIds);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objEntity.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, objEntity.CreatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExclusionUserAlerts", "ExclusionUserAlertsDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Exclusion User Alerts
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long UpdateExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            long update = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_UserExclusionAlerts_InsUpd]");
            db.AddInParameter(dbCommand, "@UserExclusionAlertsID", DbType.Int64, objEntity.UserExclusionAlertsID);
            db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, objEntity.Name);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.AnsiString, objEntity.EmailAddress);
            db.AddInParameter(dbCommand, "@ExclusionPlanIDs", DbType.AnsiString, objEntity.ExclusionPlansIds);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objEntity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objEntity.UpdatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    update = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateExclusionUserAlerts", "ExclusionUserAlertsDAL", ex.Message);
            }
            return update;
        }

        /// <summary>
        /// Get Group Associated ExclusionPlan
        /// </summary>
        /// <param name="ExclusionPlanId"></param>
        /// <returns></returns>
        private static IEnumerable<ExclusionPlanList> GetAssociatedExclusionPlan(long UserExclusionAlertsID)
        {
            var objReturn = new List<ExclusionPlanList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_UserExclusionAlertsPlanXRef_GetAll]");
            db.AddInParameter(dbCommand, "@UserExclusionAlertsID", DbType.Int64, UserExclusionAlertsID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new ExclusionPlanList
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            ExclusionPlanName = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssociatedExclusionPlan", "ExclusionUserAlertsDAL", ex.Message);
            }
            return objReturn;
        }
        public static DataSet GetAllListExclusionPlans(bool Active)
        {
            DataSet dsExclusionPlans = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_ExclusionPlan_Get]");
            db.AddInParameter(dbCommand, "@Active", DbType.Int32, Active);

            try
            {
                dsExclusionPlans = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllListExclusionPlans", "ExclusionUserAlertsDAL", ex.Message);
            }

            return dsExclusionPlans;
        }
        /// <summary>
        ///  Get Exclusion User Alerts SideList
        /// </summary>
        /// <param name="ExclusionPlanId"></param>
        /// <returns></returns>
        public static List<ExclusionUserAlertsEntity> GetExclusionUserAlertsSideList(ExclusionUserAlertsEntity objEntity)
        {
            var objReturn = new List<ExclusionUserAlertsEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_UserExclusionAlerts_FilterSearch]");
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new ExclusionUserAlertsEntity();
                        result.UserExclusionAlertsID = DataParser.GetSafeLong(dataReader, "UserExclusionAlertsID", 0);
                        result.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        result.EmailAddress = DataParser.GetSafeString(dataReader, "Email", string.Empty);
                        result.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExclusionUserAlertsSideList", "ExclusionUserAlertsDAL", ex.Message);
            }
            return objReturn;
        }

    }
}
