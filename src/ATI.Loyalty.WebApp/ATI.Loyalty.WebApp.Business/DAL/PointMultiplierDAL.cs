using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Transactions;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.DAL
{
    public class PointMultiplierDAL : IPointMultiplierDAL
    {
        private const string USP_UC_PL_ReprocessPointMultipliers_MRG = "RewardRule.USP_UC_PL_ReprocessPointMultipliers_MRG";        
        /// <summary>
        /// Gets the point multiplier by identifier.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<PointMultiplier> GetPointMultiplierById(PointMultiplier objEntity)
        {
            var lstReturn = new List<PointMultiplier>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_PointMultiplier_GetAll");
            if (objEntity.PointMultiplierID > 0)
                db.AddInParameter(dbCommand, "@PointMultiplierID", DbType.Int64, objEntity.PointMultiplierID);

            if (!string.IsNullOrEmpty(objEntity.Name))
                db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);            
            try
            {
                DataSet allPointMultipliersDataSet = db.ExecuteDataSet(dbCommand);

                if (DBUtil.HasData(allPointMultipliersDataSet, 0))
                {
                    for (int i = 0; i < allPointMultipliersDataSet.Tables[0].Rows.Count; i++)
                    {
                        PointMultiplier onePointMultiplierItem = new PointMultiplier();
                        onePointMultiplierItem.PointMultiplierID = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["PointMultiplierID"]);                        
                        onePointMultiplierItem.Name = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["Name"]);
                        onePointMultiplierItem.MaxEarningLimit = DBUtil.Parse<decimal>(allPointMultipliersDataSet.Tables[0].Rows[i]["MaxEarningLimit"]);
                        onePointMultiplierItem.IsTierFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsTierFilterEnabled"]);                        
                        onePointMultiplierItem.Multiplier = DBUtil.Parse<int>(allPointMultipliersDataSet.Tables[0].Rows[i]["Multiplier"]);                        
                        onePointMultiplierItem.CreatedDate = DBUtil.Parse<DateTime>(allPointMultipliersDataSet.Tables[0].Rows[i]["CreatedDate"]);
                        onePointMultiplierItem.CreatedBy = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["CreatedBy"]);
                        onePointMultiplierItem.UpdatedDate = DBUtil.Parse<DateTime>(allPointMultipliersDataSet.Tables[0].Rows[i]["UpdatedDate"]);
                        onePointMultiplierItem.UpdatedBy = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["UpdatedBy"]);
                        onePointMultiplierItem.TimeFrameId = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["TimeFrameId"]);                        
                        onePointMultiplierItem.IsAssocciatedToActiveRule = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsAssocciatedToActiveRule"]);
                        onePointMultiplierItem.ReprocessFromDateTime = DBUtil.Parse<DateTimeOffset>(allPointMultipliersDataSet.Tables[0].Rows[i]["ReprocessFromDateTime"]);
                        onePointMultiplierItem.ReprocessToDateTime = DBUtil.Parse<DateTimeOffset>(allPointMultipliersDataSet.Tables[0].Rows[i]["ReprocessToDateTime"]);
                        onePointMultiplierItem.LastestReprocessedDateTime = DBUtil.Parse<DateTimeOffset>(allPointMultipliersDataSet.Tables[0].Rows[i]["LastestReprocessedDateTime"]);
                        lstReturn.Add(onePointMultiplierItem);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodicAwardById", "PeriodicAwardDAL", ex.Message);
            }
            return lstReturn;
        }           
        /// <summary>
        /// Initiates the reprocess point multiplier.
        /// </summary>
        /// <param name="pointMultiplierID">The point multiplier identifier.</param>
        /// <param name="reprocessStartDateTime">The reprocess start date time.</param>
        /// <param name="reprocessEndDateTime">The reprocess end date time.</param>
        /// <param name="userID">The user identifier.</param>
        /// <param name="userPropertyID">The user property identifier.</param>
        /// <param name="interfaceID">The interface identifier.</param>
        /// <returns></returns>
        public (byte resultCode, DataSet dsTransaction) InitiateReprocessPointMultiplier(long pointMultiplierID, DateTimeOffset reprocessStartDateTime, DateTimeOffset reprocessEndDateTime, int userID, int userPropertyID, short interfaceID, bool dapOverride)
        {
            byte result = 4;
            DataSet dsTransaction = new DataSet();
            int timeout = 1200; // 20 Min CommandTimeOut as Reprocess might take time.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(timeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_ReprocessPointMultipliers_MRG))
                    {
                        dbCommand.CommandTimeout = timeout;
                        db.AddInParameter(dbCommand, "@PointMultiplierID", DbType.Int64, pointMultiplierID);
                        db.AddInParameter(dbCommand, "@ReprocessFromDate", DbType.DateTimeOffset, reprocessStartDateTime);
                        db.AddInParameter(dbCommand, "@ReprocessToDate", DbType.DateTimeOffset, reprocessEndDateTime);
                        db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userID);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int32, userPropertyID);
                        db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceID);
                        db.AddInParameter(dbCommand, "@IsDapOverride", DbType.Boolean, dapOverride);
                        db.AddOutParameter(dbCommand, "@ResultCode", DbType.Byte, 0);

                        dsTransaction = db.ExecuteDataSet(dbCommand);
                        result = (byte)db.GetParameterValue(dbCommand, "@ResultCode");
                    }
                    scope.Complete();
                }

            }
            catch (Exception ex)
            {
                result = 4;
                ErrorLoggerDAL.ErrorLog("InitiateReprocessPointMultiplier", "PointMultiplierDAL", ex.ToString());
            }

            return (result, dsTransaction);
        }
    }
}