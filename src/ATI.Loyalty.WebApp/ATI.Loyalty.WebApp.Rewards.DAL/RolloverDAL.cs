using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.Rewards.DAL
{
    public class RolloverDAL
    {
        Database db;
        LogDAL logger = null;

        public RolloverDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            logger = new LogDAL();
        }

        public List<UC_X_TierPointRollover> Get_UC_X_TierPointRolloverList(long? RolloverTypeID)
        {
            List<UC_X_TierPointRollover> list = new List<UC_X_TierPointRollover>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TierPointRollover_Get");
            if (RolloverTypeID != null) db.AddInParameter(dbCommand, "@RolloverTypeID", DbType.Int64, RolloverTypeID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new UC_X_TierPointRollover();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                        data.TierPointTreshold = SafeDataUtil.SafeDecimal(reader["TierPointTreshold"]);
                        data.RolloverCap = SafeDataUtil.SafeDecimal(reader["RolloverCap"]);
                        data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("RolloverDAL", "Get_UC_X_TierPointRolloverList", ex);
            }

            return list;
        }
        public long Insert_UC_X_TierPointRollover(long TierID, decimal TierPointTreshold, decimal RolloverCap, bool Active, string UpdatedBy = null)
        {
            long savedID = 0;

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TierPointRollover_Insert");
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.AnsiString, UpdatedBy);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "TierID", DbType.Int64, TierID);
            db.AddInParameter(dbCommand, "TierPointTreshold", DbType.Decimal, TierPointTreshold);
            db.AddInParameter(dbCommand, "RolloverCap", DbType.Decimal, RolloverCap);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        savedID = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("RolloverDAL", "Insert_UC_X_TierPointRollover", ex);
                savedID = 0;
            }

            return savedID;
        }
        public long Update_UC_X_TierPointRollover(long ID, long TierID, decimal TierPointTreshold, decimal RolloverCap, bool Active, string UpdatedBy = null)
        {
            long savedID = 0;

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TierPointRollover_Update");
            db.AddInParameter(dbCommand, "ID", DbType.Int64, ID);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.AnsiString, UpdatedBy);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "TierID", DbType.Int64, TierID);
            db.AddInParameter(dbCommand, "TierPointTreshold", DbType.Decimal, TierPointTreshold);
            db.AddInParameter(dbCommand, "RolloverCap", DbType.Decimal, RolloverCap);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        savedID = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("RolloverDAL", "Update_UC_X_TierPointRollover", ex);
                savedID = 0;
            }

            return savedID;
        }

    }

}