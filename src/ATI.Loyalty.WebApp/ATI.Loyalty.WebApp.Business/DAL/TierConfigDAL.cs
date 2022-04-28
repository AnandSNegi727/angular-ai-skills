using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Reflection;

namespace BUSINESS.DAL
{
    public class TierConfigDAL : ITierConfigDAL
    {
        #region Private Constants

        private const string USP_UC_X_TIERBONUS_MRG = "USP_UC_X_TierBonus_Mrg";
        private const string USP_UC_X_TIERBONUS_GET = "USP_UC_X_TierBonus_Get";

        #endregion

        #region GET ALL UC_X_TIER

        public DataSet GetAllUC_X_Tiers()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Tier_GetAllByFilter");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }
            return ds;
        }
        #endregion

        #region GET TIER CONFIG SLICE DETAILS

        public DataSet GetTierConfigSliceDetails()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_Get");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }
            return ds;
        }
        #endregion

        #region GET TIER CONFIG SLICEOFF DETAILS

        public DataSet GetTierConfigSliceOffDetails()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("SP");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    //objInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception)
            {

            }
            return ds;
        }
        #endregion

        #region UPDATE TIER CONFIG SLICE DETAIL

        public int UpdateConfig(long tierID, string tierName, decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string user, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_Update");
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tierID);
            db.AddInParameter(dbCommand, "@TierName", DbType.String, tierName);
            db.AddInParameter(dbCommand, "@TierThreshold", DbType.Decimal, TierThreshold);
            db.AddInParameter(dbCommand, "@AutoPromote", DbType.Boolean, autoPromote);
            db.AddInParameter(dbCommand, "@AutoDemote", DbType.Boolean, autoDemote);
            db.AddInParameter(dbCommand, "@InvitationOnly", DbType.Boolean, InvitationOnly);
            db.AddInParameter(dbCommand, "@Visible", DbType.Boolean, Visible);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int32, SortOrder);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, activeFlag);
            db.AddInParameter(dbCommand, "@ATITierID", DbType.String, ATITierID);
            db.AddInParameter(dbCommand, "@BallyTierID", DbType.String, BallyTierID);
            db.AddInParameter(dbCommand, "@BallyTierID2", DbType.String, BallyTierID2);
            db.AddInParameter(dbCommand, "@DiaplayExpiration", DbType.Boolean, DiaplayExpiration);
            db.AddInParameter(dbCommand, "@PrintExpirationDate", DbType.Boolean, PrintExpirationDate);
            if (string.IsNullOrEmpty(user) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, user);
            }


            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception)
            {

            }
            return ret;

        }
        #endregion

        #region DELETE TIER CONFIG SLICE DETAIL


        public int DeleteTierConfig(long tierID)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_Delete");
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tierID);
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ret;

        }
        #endregion

        #region INSERT TIER CONFIG DETAIL
        public void insertTierConfig(long tierID, string tierName, decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string user, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_Insert");
            if (string.IsNullOrEmpty(tierName) == false)
            {
                db.AddInParameter(dbCommand, "@TierName", DbType.String, tierName);
            }
            db.AddInParameter(dbCommand, "@TierThreshold", DbType.Decimal, TierThreshold);
            db.AddInParameter(dbCommand, "@AutoPromote", DbType.Boolean, autoPromote);
            db.AddInParameter(dbCommand, "@AutoDemote", DbType.Boolean, autoDemote);
            db.AddInParameter(dbCommand, "@InvitationOnly", DbType.Boolean, InvitationOnly);
            db.AddInParameter(dbCommand, "@Visible", DbType.Boolean, Visible);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int32, SortOrder);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, activeFlag);
            if (string.IsNullOrEmpty(user) == false)
            {
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, user);
            }
            if (string.IsNullOrEmpty(user) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, user);
            }
            db.AddInParameter(dbCommand, "@ATITierID", DbType.String, ATITierID);
            db.AddInParameter(dbCommand, "@BallyTierID", DbType.String, BallyTierID);
            db.AddInParameter(dbCommand, "@BallyTierID2", DbType.String, BallyTierID2);
            db.AddInParameter(dbCommand, "@DiaplayExpiration", DbType.Boolean, DiaplayExpiration);
            db.AddInParameter(dbCommand, "@PrintExpirationDate", DbType.Boolean, PrintExpirationDate);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region TIER BONUS CONFIGURATION

        /// <summary>
        /// Saves the tier bonus data.
        /// </summary>
        /// <param name="tierBonusId">The tier bonus identifier.</param>
        /// <param name="tierId">The tier identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="bonus">The bonus.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        public bool SaveTierBonusData(int? tierBonusId, long? tierId, decimal? bonus, string userName, int? expirationDays = null, char action = 'I', int? bucketViewId = null)
        {
            bool success = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_TIERBONUS_MRG);

            db.AddInParameter(dbCommand, "@TierBonusId", DbType.Int32, tierBonusId);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tierId);
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, bucketViewId);
            db.AddInParameter(dbCommand, "@Bonus", DbType.Decimal, bonus);
            db.AddInParameter(dbCommand, "@Action", DbType.String, action);
            db.AddInParameter(dbCommand, "@UserName", DbType.String, userName);
            db.AddInParameter(dbCommand, "@ExpirationDays", DbType.Int32, expirationDays);
            db.AddOutParameter(dbCommand, "@Result", DbType.Boolean, 1);
            db.ExecuteScalar(dbCommand);
            success = (bool)db.GetParameterValue(dbCommand, "@Result");
            return success;
        }

        /// <summary>
        /// Gets the tier bonuses.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        public DataSet GetTierBonuses(long tierID)
        {
            DataSet tierBonusList = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_TIERBONUS_GET);
            db.AddInParameter(dbCommand, "@TierId", DbType.Int64, tierID);
            try
            {
                DataSet dsTierBonus = db.ExecuteDataSet(dbCommand);
                tierBonusList = dsTierBonus;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return tierBonusList;
        }

        #endregion

        #region READER TO LIST
        internal List<TierConfigInfo> ReaderToList(IDataReader dataReader)
        {
            List<TierConfigInfo> lstTierConfigInfo = new List<TierConfigInfo>();

            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    TierConfigInfo objTierConfigInfo = new TierConfigInfo();
                    objTierConfigInfo.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                    objTierConfigInfo.AutoDemote = DataParser.GetSafeBool(dataReader, "AutoDemote", false);
                    objTierConfigInfo.AutoPromote = DataParser.GetSafeBool(dataReader, "AutoPromote", false);
                    objTierConfigInfo.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                    objTierConfigInfo.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                    objTierConfigInfo.InvitationOnly = DataParser.GetSafeBool(dataReader, "InvitationOnly", false);
                    objTierConfigInfo.SortOrder = DataParser.GetSafeInt(dataReader, "SortOrder", 0);
                    objTierConfigInfo.TierName = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                    objTierConfigInfo.TierThreshold = DataParser.GetSafeDecimal(dataReader, "TierThreshold", 0);
                    objTierConfigInfo.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                    objTierConfigInfo.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    objTierConfigInfo.Visible = DataParser.GetSafeBool(dataReader, "Visible", false);
                    objTierConfigInfo.ATITierID = DataParser.GetSafeString(dataReader, "ATITierID", string.Empty);
                    objTierConfigInfo.BallyTierID = DataParser.GetSafeString(dataReader, "BallyTierID", string.Empty);
                    objTierConfigInfo.BallyTierID2 = DataParser.GetSafeString(dataReader, "BallyTierID2", string.Empty);
                    objTierConfigInfo.DiaplayExpiration = DataParser.GetSafeBool(dataReader, "DiaplayExpiration", false);
                    objTierConfigInfo.PrintExpirationDate = DataParser.GetSafeBool(dataReader, "PrintExpirationDate", false);
                    lstTierConfigInfo.Add(objTierConfigInfo);

                }
            }

            return lstTierConfigInfo;
        }
        #endregion
    }
}
