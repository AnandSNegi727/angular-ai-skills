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

    }
}