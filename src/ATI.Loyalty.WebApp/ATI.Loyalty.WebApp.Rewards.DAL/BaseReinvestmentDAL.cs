using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace ATI.Loyalty.Rewards.DAL
{
    public class BaseReinvestmentDAL
    {
        Database db;
        LogDAL logger = null;

        public BaseReinvestmentDAL()
        {
            logger = new LogDAL();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }

        public List<TheoWinRange> GetTheoWinRangeList(long? ID)
        {
            List<TheoWinRange> list = new List<TheoWinRange>();

            DbCommand dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_TheoWinRange_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new TheoWinRange();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Name = reader.GetString(reader.GetOrdinal("Name"));
                        data.FromValue = reader.GetDecimal(reader.GetOrdinal("FromValue"));
                        data.ToValue = reader.GetDecimal(reader.GetOrdinal("ToValue"));
                        data.AndGreater = reader.GetBoolean(reader.GetOrdinal("AndGreater"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetTheoWinRangeList", ex);
            }

            return list;
        }

        private TheoWinRange insertTheoWinRange(TheoWinRange one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_TheoWinRange_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@FromValue", DbType.Decimal, one.FromValue);
            db.AddInParameter(dbCommand, "@ToValue", DbType.Decimal, one.ToValue);
            db.AddInParameter(dbCommand, "@AndGreater", DbType.Boolean, one.AndGreater);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "insertTheoWinRange", ex);
            }

            return one;
        }

        private TheoWinRange updateTheoWinRange(TheoWinRange one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_TheoWinRange_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@FromValue", DbType.Decimal, one.FromValue);
            db.AddInParameter(dbCommand, "@ToValue", DbType.Decimal, one.ToValue);
            db.AddInParameter(dbCommand, "@AndGreater", DbType.Boolean, one.AndGreater);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "updateTheoWinRange", ex);
            }

            return one;
        }

        public TheoWinRange SaveTheoWinRange(TheoWinRange one)
        {
            TheoWinRange twr = new TheoWinRange();

            if (one.ID != -1)
            {
                twr = updateTheoWinRange(one);
            }
            else
            {
                twr = insertTheoWinRange(one);
            }

            return twr;
        }
        public List<BaseReinvestment> GetBaseReinvestmentList(long? ID)
        {
            List<BaseReinvestment> brList = new List<BaseReinvestment>();

            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestment_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        BaseReinvestment br = new BaseReinvestment();

                        br.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        br.Name = reader.GetString(reader.GetOrdinal("Name"));
                        br.FromDate = reader.GetDateTime(reader.GetOrdinal("FromDate"));
                        br.ToDate = reader.GetDateTime(reader.GetOrdinal("ToDate"));
                        br.RatingTypeID = reader.GetInt64(reader.GetOrdinal("RatingTypeID"));
                        br.AccrualBasisTypeID = reader.GetInt64(reader.GetOrdinal("AccrualBasisTypeID"));
                        br.Trips = reader.GetInt32(reader.GetOrdinal("Trips"));
                        br.Months = reader.GetInt32(reader.GetOrdinal("Months"));
                        br.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        br.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);

                        brList.Add(br);
                    }
                }
            }
            catch(Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetBaseReinvestmentList", ex);
            }

            return brList;
        }

        private BaseReinvestment insertBaseReinvestment(BaseReinvestment one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestment_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, one.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, one.ToDate);
            db.AddInParameter(dbCommand, "@RatingTypeID", DbType.Int64, one.RatingTypeID);
            db.AddInParameter(dbCommand, "@AccrualBucketID", DbType.Int64, DBNull.Value);    // AccrualBucketID is not used anymore, cage 11/18
            db.AddInParameter(dbCommand, "@AccrualBasisTypeID", DbType.Int64, one.AccrualBasisTypeID);
            db.AddInParameter(dbCommand, "@Trips", DbType.Int32, one.Trips);
            db.AddInParameter(dbCommand, "@Months", DbType.Int32, one.Months);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "insertBaseReinvestment", ex);
            }

            return one;
        }

        private BaseReinvestment updateBaseReinvestment(BaseReinvestment one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestment_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, one.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, one.ToDate);
            db.AddInParameter(dbCommand, "@RatingTypeID", DbType.Int64, one.RatingTypeID);
            db.AddInParameter(dbCommand, "@AccrualBucketID", DbType.Int64, DBNull.Value);   // AccrualBucketID is not used anymore, cage 11/18
            db.AddInParameter(dbCommand, "@AccrualBasisTypeID", DbType.Int64, one.AccrualBasisTypeID);
            db.AddInParameter(dbCommand, "@Trips", DbType.Int32, one.Trips);
            db.AddInParameter(dbCommand, "@Months", DbType.Int32, one.Months);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);
            

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "updateBaseReinvestment", ex);
            }

            return one;
        }

        public BaseReinvestment SaveBaseReinvestment(BaseReinvestment one) {

            BaseReinvestment br = new BaseReinvestment();

            if (one.ID != -1)
            {
                br = updateBaseReinvestment(one);
            }
            else
            {
                br = insertBaseReinvestment(one);
            }

            return br;
        }

        public List<LookupInfo> GetRatingTypeList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_RatingType_Get");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int64, 0);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("RatingTypeID"));
                        data.Name = reader.GetString(reader.GetOrdinal("RatingType"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetRatingTypeList", ex);
            }

            return list;
        }

        public List<LookupInfo> GetAccrualBucketTypeList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_BucketType_Get");
            db.AddInParameter(dbCommand, "@BucketTypeID", DbType.Int64, 0);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("BucketTypeID"));
                        data.Name = reader.GetString(reader.GetOrdinal("BucketTypeName"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetAccrualBucketTypeList", ex);
            }

            return list;
        }

        //public List<LookupInfo> GetAccrualBasisTypeList()
        //{
        //    List<LookupInfo> list = new List<LookupInfo>();

        //    DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_AccrualBasisType_Get");
        //    db.AddInParameter(dbCommand, "@ID", DbType.Int64, DBNull.Value);

        //    try
        //    {
        //        using (var reader = db.ExecuteReader(dbCommand))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new LookupInfo();

        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("Name"));

        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.InsertLog("BaseReinvestmentDAL", "GetAccrualBasisTypeList", ex);
        //    }

        //    return list;
        //}

        public List<LookupInfo> GetPropertyList()
        {
            List<LookupInfo> propertyList = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_GetActive");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.Name = reader.GetString(reader.GetOrdinal("PropertyName"));

                        propertyList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetPropertyList", ex);
            }

            return propertyList;
        }

        public List<BaseReinvestmentGameCode> GetInitialExcludedBaseReinvestmentGameCodeList()
        {
            List<BaseReinvestmentGameCode> brpList = new List<BaseReinvestmentGameCode>();

            DbCommand dbCommand = db.GetStoredProcCommand("flx.USP_UC_X_GameCode_GetActive");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BaseReinvestmentGameCode();

                        //data.ID = -1;
                        // PropertyID removed from storedprocedure
                        //data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.GameCode = reader.GetString(reader.GetOrdinal("GameCode"));

                        brpList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetInitialExcludedBaseReinvestmentGameCodeList", ex);
            }

            return brpList;
        }

        public List<BaseReinvestmentGameCode> GetBaseReinvestmentGameCodeList(long ID)
        {
            List<BaseReinvestmentGameCode> brpList = new List<BaseReinvestmentGameCode>();

            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentGameCode_Get");
            db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BaseReinvestmentGameCode();

                        //data.ID = reader.GetInt64(reader.GetOrdinal("BaseReinvestmentID"));
                        data.ID = reader.GetInt64(reader.GetOrdinal("GameCodeID"));
                        data.GameCode = reader.GetString(reader.GetOrdinal("Name"));

                        brpList.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "GetBaseReinvestmentMatrixList", ex);
            }

            return brpList;
        }

        /// <summary>
        /// Saves the base reinvestment game code.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public bool SaveBaseReinvestmentGameCode(BaseReinvestmentGameCode one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentGameCode_Insert");
            //db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@GameCodeID", DbType.Int64, one.ID);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "SaveBaseReinvestmentGameCode", ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Deletes the base reinvestment game code.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public bool DeleteBaseReinvestmentGameCode(BaseReinvestmentGameCode one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentGameCode_Delete");
            //db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@GameCodeID", DbType.Int64, one.ID);
            //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "DeleteBaseReinvestmentGameCode", ex);
                return false;
            }

            return true;
        }

        //public List<BaseReinvestmentMatrix> GetBaseReinvestmentMatrixList(long? ID)
        //{
        //    List<BaseReinvestmentMatrix> brmList = new List<BaseReinvestmentMatrix>();

        //    DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentMatrix_Get");
        //    db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);

        //    try
        //    {
        //        using (var reader = db.ExecuteReader(dbCommand))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new BaseReinvestmentMatrix();

        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.BaseReinvestmentID = reader.GetInt64(reader.GetOrdinal("BaseReinvestmentID"));
        //                data.TheoWinRangeID = reader.GetInt64(reader.GetOrdinal("TheoWinRangeID"));
        //                data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
        //                data.ReinvestmentValue = reader.GetDecimal(reader.GetOrdinal("ReinvestmentValue"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));

        //                data.ColName = reader.GetString(reader.GetOrdinal("ColName"));
        //                data.RowName = reader.GetString(reader.GetOrdinal("RowName"));
        //                brmList.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.InsertLog("BaseReinvestmentDAL", "GetBaseReinvestmentMatrixList", ex);
        //    }

        //    return brmList;
        //}

        private bool insertBaseReinvestmentMatrix(BaseReinvestmentMatrix one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentMatrix_Insert");
            db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, one.BaseReinvestmentID);
            db.AddInParameter(dbCommand, "@TheoWinRangeID", DbType.Int64, one.TheoWinRangeID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@ReinvestmentValue", DbType.Decimal, one.ReinvestmentValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "insertBaseReinvestmentMatrix", ex);
                return false;
            }

            return true;
        }

        private bool updateBaseReinvestmentMatrix(BaseReinvestmentMatrix one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("flx.usp_UC_X_BaseReinvestmentMatrix_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, one.BaseReinvestmentID);
            db.AddInParameter(dbCommand, "@TheoWinRangeID", DbType.Int64, one.TheoWinRangeID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@ReinvestmentValue", DbType.Decimal, one.ReinvestmentValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BaseReinvestmentDAL", "updateBaseReinvestmentMatrix", ex);
                return false;
            }

            return true;
        }

        public bool SaveBaseReinvestmentMatrixList(List<BaseReinvestmentMatrix> list)
        {
            foreach (BaseReinvestmentMatrix brm in list)
            {
                if (brm.ID != -1)
                {
                    if(!updateBaseReinvestmentMatrix(brm))
                        return false;
                }
                else
                {
                    if(!insertBaseReinvestmentMatrix(brm))
                        return false;
                }
            }

            return true;
        }


    }
}