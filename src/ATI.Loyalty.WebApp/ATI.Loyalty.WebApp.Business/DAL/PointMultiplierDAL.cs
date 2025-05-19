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
        /// Gets the asset identifier.
        /// </summary>
        /// <returns></returns>
        public List<AssetsIdentifier> GetAssetIdentifier()
        {
            List<AssetsIdentifier> events = new List<AssetsIdentifier>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_Asset_GetAll");
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        AssetsIdentifier eventDetail = new AssetsIdentifier();
                        eventDetail.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        eventDetail.AssetIdentifier = reader.GetString(reader.GetOrdinal("AssetIdentifier"));
                        events.Add(eventDetail);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssetIdentifier", "PointMultiplierDAL", ex.Message);
            }
            return events;
        }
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

            db.AddInParameter(dbCommand, "@PointMultiplierStatusID", DbType.Int64, objEntity.PointMultiplierStatusID);
            try
            {
                DataSet allPointMultipliersDataSet = db.ExecuteDataSet(dbCommand);

                if (DBUtil.HasData(allPointMultipliersDataSet, 0))
                {
                    for (int i = 0; i < allPointMultipliersDataSet.Tables[0].Rows.Count; i++)
                    {
                        PointMultiplier onePointMultiplierItem = new PointMultiplier();
                        onePointMultiplierItem.PointMultiplierID = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["PointMultiplierID"]);
                        onePointMultiplierItem.PointMultiplierStatusID = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["PointMultiplierStatusID"]);
                        onePointMultiplierItem.Name = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["Name"]);
                        onePointMultiplierItem.MaxEarningLimit = DBUtil.Parse<decimal>(allPointMultipliersDataSet.Tables[0].Rows[i]["MaxEarningLimit"]);
                        onePointMultiplierItem.IsTierFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsTierFilterEnabled"]);
                        onePointMultiplierItem.IsAssetFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsAssetFilterEnabled"]);
                        onePointMultiplierItem.IsGameFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsGameFilterEnabled"]);
                        onePointMultiplierItem.IsUserGroupFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsUserGroupFilterEnabled"]);
                        onePointMultiplierItem.IsAssetGroupIncluded = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsAssetGroupIncluded"]);
                        onePointMultiplierItem.IsGameFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsGameFilterEnabled"]);
                        onePointMultiplierItem.IsUserGroupFilterEnabled = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsUserGroupFilterEnabled"]);
                        onePointMultiplierItem.IsAssetGroupIncluded = DBUtil.Parse<bool>(allPointMultipliersDataSet.Tables[0].Rows[i]["IsAssetGroupIncluded"]);
                        onePointMultiplierItem.AssetGroupID = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["AssetGroupID"]);
                        onePointMultiplierItem.Multiplier = DBUtil.Parse<int>(allPointMultipliersDataSet.Tables[0].Rows[i]["Multiplier"]);
                        onePointMultiplierItem.GameFilterText = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["GameFilterText"]);
                        onePointMultiplierItem.UserGroupID = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["UserGroupID"]);
                        onePointMultiplierItem.CreatedDate = DBUtil.Parse<DateTime>(allPointMultipliersDataSet.Tables[0].Rows[i]["CreatedDate"]);
                        onePointMultiplierItem.CreatedBy = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["CreatedBy"]);
                        onePointMultiplierItem.UpdatedDate = DBUtil.Parse<DateTime>(allPointMultipliersDataSet.Tables[0].Rows[i]["UpdatedDate"]);
                        onePointMultiplierItem.UpdatedBy = DBUtil.Parse<string>(allPointMultipliersDataSet.Tables[0].Rows[i]["UpdatedBy"]);
                        onePointMultiplierItem.TimeFrameId = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["TimeFrameId"]);
                        onePointMultiplierItem.GenderID = DBUtil.Parse<long>(allPointMultipliersDataSet.Tables[0].Rows[i]["GenderID"]);
                        onePointMultiplierItem.AgeFilterTypeID = DBUtil.Parse<byte>(allPointMultipliersDataSet.Tables[0].Rows[i]["AgeFilterTypeID"]);
                        onePointMultiplierItem.FromAge = DBUtil.Parse<byte>(allPointMultipliersDataSet.Tables[0].Rows[i]["FromAge"]);
                        onePointMultiplierItem.ToAge = DBUtil.Parse<byte>(allPointMultipliersDataSet.Tables[0].Rows[i]["ToAge"]);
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
        /// Gets the name of the point multiplier.
        /// </summary>
        /// <returns></returns>
        public List<AssetsIdentifier> GetPointMultiplierName()
        {
            List<AssetsIdentifier> events = new List<AssetsIdentifier>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("FLX.usp_UC_X_PointMultiplier_GetAllName");
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        AssetsIdentifier eventDetail = new AssetsIdentifier();
                        eventDetail.ID = reader.GetInt64(reader.GetOrdinal("PointMultiplierID"));
                        eventDetail.AssetIdentifier = reader.GetString(reader.GetOrdinal("Name"));
                        events.Add(eventDetail);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPointMultiplierName", "PointMultiplierDAL", ex.Message);
            }
            return events;
        }

        /// <summary>
        /// Gets the earning timeframe.
        /// </summary>
        /// <param name="earningtimeframedetail">The earningtimeframedetail.</param>
        /// <returns></returns>
        public DataSet GetEarningTimeframe(bool active = true)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            DataSet ds = new DataSet();
            dbCommand = db.GetStoredProcCommand("[RewardRule].[USP_UC_X_PointMultiplier_EarningTimeframe_Get]");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEarningTimeframe", "PointMultiplierDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the point multiplierfilters.
        /// </summary>
        /// <returns></returns>
        public DataSet GetPointMultiplierfilters()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            DataSet ds = new DataSet();
            dbCommand = db.GetStoredProcCommand("[RewardRule].[usp_UC_X_PointMultiplierStatus_GetAll]");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPointMultiplierfilters", "PointMultiplierDAL", ex.Message);
            }

            return ds;

        }

        /// <summary>
        /// Gets the age filter.
        /// </summary>
        /// <returns></returns>
        public List<AgeFilterType> GetAgeFilter()
        {
            List<AgeFilterType> listAgeFilterType = new List<AgeFilterType>();

            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_AgeFilterType_Get");

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        AgeFilterType objAgeFilterType = new AgeFilterType();
                        objAgeFilterType.AgeFilterTypeID = reader.GetByte(reader.GetOrdinal("AgeFilterTypeID"));
                        objAgeFilterType.Description = reader.GetString(reader.GetOrdinal("Description"));
                        objAgeFilterType.Operator = reader.GetString(reader.GetOrdinal("Operator"));

                        listAgeFilterType.Add(objAgeFilterType);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgeFilter", "GetAgeFilter", ex.Message);
            }
            return listAgeFilterType;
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