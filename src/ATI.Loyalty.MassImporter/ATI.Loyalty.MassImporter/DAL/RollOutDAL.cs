using System;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ATI.Loyalty.BulkUpdateUtility.DAL
{
    public class RollOutDAL
    {
        private static readonly Database Db = null;

        static RollOutDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Db = factory.Create(GlobalConstants.LOYALTY_DB);
        }

        public static long RollBackAddress(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronAddress_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);                
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackPhone(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronPhone_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackTier(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronTier_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackTierPoint(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronTierPointDetail_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackComp(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronCompEarnedBalance_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackBucketAdjustment(long runId)
        {
            byte _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.dbo.usp_UC_MU_BucketAdjustment_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                Db.AddOutParameter(dbCommand, "@Result", DbType.Byte, 2);
                Db.ExecuteNonQuery(dbCommand);
                if (!(dbCommand.Parameters["@Result"].Value is DBNull))
                    _out = Convert.ToByte(dbCommand.Parameters["@Result"].Value);
            }
            catch (Exception)
            {
                _out = 0;
            }
            return _out;
        }

        public static long RollBackComment(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronComment_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }

        public static long RollBackEmail(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronEmail_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }

        public static long RollBackOfferMaster(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_OFFERMASTER_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }

        public static long RollBackPlayerOffer(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PlayerOffer_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }
        public static long RollBackOfferExclusion(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("[dbo].[usp_UC_MU_OfferExclusion_RollBack]");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }
        public static long RollBackBucketAwardExclusion(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("[dbo].[usp_UC_MU_BucketAwardExclusion_RollBack]");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }
        public static long RollBackPlayerOptin(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronOptin_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }
        public static long RollBackPOSTerminalGroups(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.usp_UC_MU_POSOfferGroupMapping_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }

        /// <summary>
        /// RollBack Gifts.
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static long RollBackGifts(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_UC_MU_PatronGift_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }

            return _out;
        }
		
		public static long RollBackPlayerComps(long runId)
        {
            long _out = 0;

            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("usp_UC_MU_PL_CompDetail_RollBack");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                _out = Convert.ToInt64(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception)
            {
                _out = -1;
            }
            return _out;
        }
    }
}