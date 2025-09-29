#region Namespaces

using System;
using Entity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;
using System.Collections.Generic;
using Ati.Buckets.Models.BO.BucketView;
using System.Linq;
using System.Transactions;


#endregion Namespaces

namespace BUSINESS.DAL
{
    public class CountDownDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public CountDownDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetCountDownList(string active, string dummy,short bucketViewId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_CountDown_GetList");
                if (active!="2") _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active=="1");
                _db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int16, bucketViewId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "GetCountDownList", ex.ToString());
            }
            return ds;
        }

        public bool UpdateSortOrder(long moveFrom, long moveTo, string updatedBy, bool moveUp = true)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                var cmd = db.GetStoredProcCommand("dbo.usp_UC_X_CountDown_SortOrder");
                db.AddInParameter(cmd, "@MoveFrom", DbType.Int64, moveFrom);
                db.AddInParameter(cmd, "@MoveTo", DbType.Int64, moveTo);
                db.AddInParameter(cmd, "@MoveUp", DbType.Boolean, moveUp);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, updatedBy);
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(cmd);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "UpdateSortOrder", ex.ToString());
                return false;
            }

            return true;
        }

        public DataSet GetTierList()
        {
            DataSet ds = new DataSet();
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_Tier_GetAll");
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            try
            {
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "GetTierList", ex.ToString());
            }

            return ds;

        }

        public long CountDown_Save(CountDown CountDown)
        {
            if (CountDown.ID == 0)
                return CountDown_Insert(CountDown);
            else
                return CountDown_Update(CountDown);
        }

        private long CountDown_Insert(CountDown CountDown)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CountdownConfig_Insert");
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, CountDown.Name??"CountDown Rule");
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, CountDown.Description??"CountDown Rule Desc");
            _db.AddInParameter(dbCommand, "@PointAward", DbType.Decimal, CountDown.PointAward);
            _db.AddInParameter(dbCommand, "@CoinCount", DbType.Decimal, CountDown.CoinCount);
            _db.AddInParameter(dbCommand, "@Denom", DbType.Decimal, CountDown.Denom);
            
            _db.AddInParameter(dbCommand, "@GameType", DbType.AnsiString, CountDown.GameType);
            if (CountDown.PropertyID != 0) _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, CountDown.PropertyID);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, CountDown.Active);
            if (CountDown.TierID != 0) _db.AddInParameter(dbCommand, "@TierID", DbType.Int64, CountDown.TierID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, CountDown.UpdatedBy);
            _db.AddInParameter(dbCommand, "@SubGameDenom", DbType.Decimal, CountDown.SubGameDenom);
            _db.AddInParameter(dbCommand, "@SubGameType", DbType.AnsiString, CountDown.SubGameType);
            if (CountDown.BucketViewId > 0) _db.AddInParameter(dbCommand, "@BucketViewId", DbType.Int64, CountDown.BucketViewId);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    var obj = _db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "CountDown_Insert", ex.ToString());
                saved = 0;
            }
            return saved;
        }


        private long CountDown_Update(CountDown CountDown)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CountdownConfig_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, CountDown.ID);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, CountDown.Name);
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, CountDown.Description);
            _db.AddInParameter(dbCommand, "@PointAward", DbType.Decimal, CountDown.PointAward);
            _db.AddInParameter(dbCommand, "@CoinCount", DbType.Decimal, CountDown.CoinCount);
            _db.AddInParameter(dbCommand, "@Denom", DbType.Decimal, CountDown.Denom);
            _db.AddInParameter(dbCommand, "@GameType", DbType.AnsiString, CountDown.GameType);
            if (CountDown.PropertyID != 0) _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, CountDown.PropertyID);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, CountDown.Active);
            if (CountDown.TierID != 0) _db.AddInParameter(dbCommand, "@TierID", DbType.Int64, CountDown.TierID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, CountDown.UpdatedBy);
            _db.AddInParameter(dbCommand, "@SortOrder", DbType.Int64, CountDown.SortOrder);
            _db.AddInParameter(dbCommand, "@SubGameDenom", DbType.Decimal, CountDown.SubGameDenom);
            _db.AddInParameter(dbCommand, "@SubGameType", DbType.AnsiString, CountDown.SubGameType);
            _db.AddInParameter(dbCommand, "@BucketViewId", DbType.Int64, CountDown.BucketViewId);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    var obj = _db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "CountDown_Update", ex.ToString());
                saved = 0;
            }
            return saved;
        }

        #endregion CRUD Operations

        #region Get Default BucketViews
        //public List<BucketViewInfo> GetBucketViews()
        //{
        //    List<BucketViewInfo> result = new List<BucketViewInfo>();
        //    DbCommand dbCommand = _db.GetStoredProcCommand("FLX.usp_BucketViewsListRewardRules_sel");
        //    try
        //    {
        //        var reader = _db.ExecuteReader(dbCommand);
        //        while (reader.Read())
        //        {
        //            short id = 0;
        //            short.TryParse(reader["ID"].ToString(), out id);
        //            result.Add(
        //                new BucketViewInfo
        //                {

        //                    Name = reader["Name"].ToString(),
        //                    Id = id
        //                }
        //            );
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result = new List<BucketViewInfo>();
        //        ErrorLoggerDAL.ErrorLog("CountDownTypeDAL", "GetBucketViews", ex.ToString());
        //    }
        //    return (result).Count > 0 ? result.OrderBy(x => x.Name).ToList() : result;
        //}
        #endregion
    }
}